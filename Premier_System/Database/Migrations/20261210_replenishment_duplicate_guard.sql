-- Apply after 20261207_replenishment_stock_snapshot.sql. No existing records are deleted.
USE PremierDB;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
CREATE OR ALTER FUNCTION dbo.fn_active_replenishment_requests()
RETURNS TABLE
AS RETURN
(
    SELECT pr.purchase_request_id, pd.item_id, i.item_name, i.unit_of_measure,
        pr.replenishment_no, pr.pr_number, pr.requested_by, pd.quantity AS requested_quantity,
        CASE WHEN pr.approval_status<>'Approved' THEN pr.approval_status
             WHEN orders.ordered IS NULL THEN 'Approved'
             WHEN ISNULL(orders.accepted,0)>0 THEN 'Partially received' ELSE 'On order' END AS request_status,
        CASE WHEN orders.ordered IS NULL THEN CONVERT(BIGINT,pd.quantity)
             ELSE orders.ordered-ISNULL(orders.accepted,0) END AS outstanding_quantity
    FROM dbo.purchase_requests pr
    JOIN dbo.purchase_request_details pd ON pd.purchase_request_id=pr.purchase_request_id
    JOIN dbo.items i ON i.item_id=pd.item_id
    OUTER APPLY (
        SELECT SUM(CONVERT(BIGINT,pod.quantity_ordered)) AS ordered,
            SUM(ISNULL(receipts.accepted,0)) AS accepted
        FROM dbo.purchase_orders po
        JOIN dbo.purchase_order_details pod ON pod.purchase_order_id=po.purchase_order_id
        OUTER APPLY (SELECT SUM(CONVERT(BIGINT,dd.quantity_accepted)) AS accepted
            FROM dbo.delivery_details dd WHERE dd.po_detail_id=pod.po_detail_id) receipts
        WHERE po.purchase_request_id=pr.purchase_request_id AND pod.pr_detail_id=pd.pr_detail_id
            AND po.status<>'Cancelled'
    ) orders
    WHERE pr.source_type='Replenishment' AND pr.approval_status IN ('Pending','Returned','Approved')
      AND (orders.ordered IS NULL OR orders.ordered>ISNULL(orders.accepted,0))
);
GO
CREATE OR ALTER PROCEDURE dbo.usp_replenishment_guard
    @lines_xml XML, @exclude_request_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @@TRANCOUNT=0 THROW 50920, 'Replenishment guard requires a transaction.', 1;
    DECLARE @item INT,@resource NVARCHAR(255),@result INT;
    DECLARE items CURSOR LOCAL FAST_FORWARD FOR
        SELECT DISTINCT N.value('(ItemId/text())[1]','INT') AS item_id
        FROM @lines_xml.nodes('/Lines/Line') X(N) ORDER BY item_id;
    OPEN items;
    FETCH NEXT FROM items INTO @item;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @resource=N'Premier:Replenishment:Item:'+CONVERT(NVARCHAR(20),@item);
        EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',
            @LockOwner='Transaction',@LockTimeout=10000;
        IF @result<0 THROW 50921, 'Another user is submitting this item. Refresh and try again.', 1;
        FETCH NEXT FROM items INTO @item;
    END;
    CLOSE items;
    DEALLOCATE items;
    DECLARE @message NVARCHAR(2048);
    SELECT TOP(1) @message=CONCAT(a.item_name,' already has active request ',a.replenishment_no,
        ' (',a.request_status,', ',a.outstanding_quantity,' ',a.unit_of_measure,' outstanding). View the existing request.')
    FROM dbo.fn_active_replenishment_requests() a
    WHERE (@exclude_request_id IS NULL OR a.purchase_request_id<>@exclude_request_id)
      AND a.item_id IN (SELECT N.value('(ItemId/text())[1]','INT') FROM @lines_xml.nodes('/Lines/Line') X(N))
    ORDER BY a.item_id,a.purchase_request_id DESC;
    IF @message IS NOT NULL THROW 50922,@message,1;
END;
GO
-- Preserve the installed submit/resubmit logic and add the same transactional guard to both.
-- Fail clearly if their transaction structure differs; never silently deploy an unguarded procedure.
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @name SYSNAME,@definition NVARCHAR(MAX),@position INT,@call NVARCHAR(500);
    DECLARE procedures CURSOR LOCAL FAST_FORWARD FOR
        SELECT name FROM sys.procedures WHERE schema_id=SCHEMA_ID('dbo')
          AND name IN ('usp_inventory_replenishment_submit','usp_inventory_replenishment_resubmit');
    IF OBJECT_ID('dbo.usp_inventory_replenishment_submit','P') IS NULL
        THROW 50923,'Install the replenishment submission migration first.',1;
    OPEN procedures;
    FETCH NEXT FROM procedures INTO @name;
    WHILE @@FETCH_STATUS=0
    BEGIN
        SET @definition=OBJECT_DEFINITION(OBJECT_ID('dbo.'+@name));
        IF CHARINDEX('EXEC dbo.usp_replenishment_guard',@definition)=0
        BEGIN
            SET @position=CHARINDEX('BEGIN TRANSACTION;',@definition);
            IF @position=0 THROW 50924,'Replenishment procedure transaction was not recognized. Deployment stopped.',1;
            SET @call=CHAR(13)+CHAR(10)+'        EXEC dbo.usp_replenishment_guard @lines_xml, '+
                CASE WHEN @name='usp_inventory_replenishment_resubmit' THEN '@purchase_request_id;' ELSE 'NULL;' END;
            SET @definition=STUFF(@definition,@position+LEN('BEGIN TRANSACTION;'),0,@call);
            SET @position=CHARINDEX('PROCEDURE',UPPER(@definition));
            SET @definition='ALTER '+SUBSTRING(@definition,@position,LEN(@definition));
            EXEC sys.sp_executesql @definition;
        END;
        FETCH NEXT FROM procedures INTO @name;
    END;
    CLOSE procedures;
    DEALLOCATE procedures;
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;
GO

CREATE OR ALTER PROCEDURE dbo.usp_inventory_replenishment_edit_pending
    @purchase_request_id INT,@requested_by INT,@lines_xml XML,@remarks VARCHAR(500),
    @expected_lines_xml XML,@expected_remarks VARCHAR(500)=NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS(SELECT 1 FROM dbo.users WHERE user_id=@requested_by AND is_active=1 AND role IN ('Admin','Warehouse'))
            THROW 50930,'Only active Warehouse or Admin users can edit replenishment requests.',1;
        EXEC dbo.usp_replenishment_guard @lines_xml,@purchase_request_id;
        DECLARE @number VARCHAR(30),@rq VARCHAR(40),@old_remarks VARCHAR(500),@budget VARCHAR(30),@total DECIMAL(12,2),@old_lines XML;
        SELECT @number=pr_number,@rq=replenishment_no,@old_remarks=source_remarks,@budget=budget_status,@total=total_amount
        FROM dbo.purchase_requests WITH(UPDLOCK,HOLDLOCK)
        WHERE purchase_request_id=@purchase_request_id AND source_type='Replenishment'
          AND approval_status='Pending' AND approval_date IS NULL;
        IF @number IS NULL THROW 50931,'This request is no longer editable. Reopen the saved record.',1;
        IF EXISTS(SELECT 1 FROM dbo.purchase_request_details WITH(UPDLOCK,HOLDLOCK)
                  WHERE purchase_request_id=@purchase_request_id AND estimated_unit_price<>0)
           OR EXISTS(SELECT 1 FROM dbo.purchase_orders WITH(UPDLOCK,HOLDLOCK) WHERE purchase_request_id=@purchase_request_id AND status<>'Cancelled')
           OR EXISTS(SELECT 1 FROM dbo.supplier_quotations WITH(UPDLOCK,HOLDLOCK) WHERE purchase_request_id=@purchase_request_id)
            THROW 50932,'Purchasing has already started processing this request. It cannot be edited here.',1;
        IF ISNULL(@old_remarks,'')<>ISNULL(@expected_remarks,'')
            THROW 50933,'Another user changed this request. Reopen it before editing.',1;
        DECLARE @lines TABLE(item_id INT PRIMARY KEY,quantity INT NOT NULL);
        DECLARE @expected TABLE(item_id INT PRIMARY KEY,quantity INT NOT NULL);
        INSERT @lines SELECT N.value('(ItemId/text())[1]','INT'),N.value('(Quantity/text())[1]','INT') FROM @lines_xml.nodes('/Lines/Line') X(N);
        INSERT @expected SELECT N.value('(ItemId/text())[1]','INT'),N.value('(Quantity/text())[1]','INT') FROM @expected_lines_xml.nodes('/Lines/Line') X(N);
        IF NOT EXISTS(SELECT 1 FROM @lines) OR EXISTS(SELECT 1 FROM @lines WHERE quantity<=0)
            THROW 50934,'Every item requires a positive quantity.',1;
        IF EXISTS(SELECT item_id,quantity FROM @expected EXCEPT SELECT item_id,quantity FROM dbo.purchase_request_details WHERE purchase_request_id=@purchase_request_id)
           OR EXISTS(SELECT item_id,quantity FROM dbo.purchase_request_details WHERE purchase_request_id=@purchase_request_id EXCEPT SELECT item_id,quantity FROM @expected)
            THROW 50933,'Another user changed this request. Reopen it before editing.',1;
        IF EXISTS(SELECT item_id FROM @lines EXCEPT SELECT item_id FROM @expected)
           OR EXISTS(SELECT item_id FROM @expected EXCEPT SELECT item_id FROM @lines)
            THROW 50935,'The saved item list cannot be changed here.',1;
        IF EXISTS(SELECT 1 FROM @lines l JOIN dbo.items i ON i.item_id=l.item_id WHERE i.is_active=0)
            THROW 50936,'An item is inactive. Refresh the saved request.',1;
        IF NULLIF(LTRIM(RTRIM(@remarks)),'') IS NULL THROW 50937,'Select a replenishment reason.',1;
        SET @old_lines=(SELECT item_id AS ItemId,quantity AS Quantity FROM dbo.purchase_request_details
            WHERE purchase_request_id=@purchase_request_id ORDER BY item_id FOR XML PATH('Line'),ROOT('Lines'),TYPE);
        INSERT dbo.replenishment_revision_history(purchase_request_id,revised_by,previous_budget_status,previous_total,
            previous_request_remarks,revised_request_remarks,previous_lines,revised_lines)
        VALUES(@purchase_request_id,@requested_by,@budget,@total,@old_remarks,@remarks,@old_lines,@lines_xml);
        UPDATE pd SET quantity=l.quantity FROM dbo.purchase_request_details pd JOIN @lines l ON l.item_id=pd.item_id
        WHERE purchase_request_id=@purchase_request_id;
        UPDATE dbo.purchase_requests SET source_remarks=@remarks WHERE purchase_request_id=@purchase_request_id;
        COMMIT;
        SELECT @purchase_request_id AS purchase_request_id,@number AS pr_number,@rq AS replenishment_no;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK;
        THROW;
    END CATCH;
END;
GO
