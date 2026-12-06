USE [PremierDB];
GO

/* Block supplier deactivation while open purchase orders exist. */
CREATE OR ALTER PROCEDURE dbo.usp_suppliers_update
    @supplier_id INT,
    @supplier_name VARCHAR(150),
    @contact_person VARCHAR(100) = NULL,
    @phone VARCHAR(20) = NULL,
    @email VARCHAR(100) = NULL,
    @address VARCHAR(255) = NULL,
    @is_active BIT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @current_is_active BIT;
        SELECT @current_is_active = is_active
        FROM dbo.suppliers WITH (UPDLOCK, HOLDLOCK)
        WHERE supplier_id = @supplier_id;

        IF @current_is_active IS NULL
            THROW 50008, 'Supplier not found.', 1;

        IF @current_is_active = 1 AND @is_active = 0
           AND EXISTS (
                SELECT 1
                FROM dbo.purchase_orders
                WHERE supplier_id = @supplier_id
                  AND status IN ('Open', 'Partially Delivered')
           )
            THROW 50009, 'This supplier can''t be deactivated while it has open purchase orders.', 1;

        UPDATE dbo.suppliers
        SET supplier_name = @supplier_name,
            contact_person = @contact_person,
            phone = @phone,
            email = @email,
            address = @address,
            is_active = @is_active
        WHERE supplier_id = @supplier_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

/* Keep the standalone deactivation procedure's message consistent. */
CREATE OR ALTER PROCEDURE dbo.usp_suppliers_deactivate
    @supplier_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM dbo.purchase_orders
        WHERE supplier_id = @supplier_id
          AND status IN ('Open', 'Partially Delivered')
    )
        THROW 50009, 'This supplier can''t be deactivated while it has open purchase orders.', 1;

    UPDATE dbo.suppliers SET is_active = 0 WHERE supplier_id = @supplier_id;
    IF @@ROWCOUNT = 0 THROW 50008, 'Supplier not found.', 1;
END;
GO

/* Preserve PO history by rejecting every physical delete through the database. */
CREATE OR ALTER TRIGGER dbo.tr_purchase_orders_prevent_delete
ON dbo.purchase_orders
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    THROW 50901, 'Purchase orders cannot be permanently deleted. Cancel the order to preserve its history.', 1;
END;
GO
