using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing.Printing;

namespace Premier_System
{
    public partial class RequisitionForm : Form
    {
        private TableLayoutPanel formLayout;
        private Panel contentPanel;
        private Panel actionsPanel;
        private TableLayoutPanel actionsLayout;
        private readonly RequisitionRepository repository = new RequisitionRepository();
        private DataTable items;
        private readonly int requisitionId;
        private string userRole;
        private string headerRemarks;
        private readonly Dictionary<int, string> lineRemarks = new Dictionary<int, string>();
        private bool reviewMode;
        private List<string> printLines;
        private int printLineIndex;

        public RequisitionForm()
            : this(0)
        {
        }

        public RequisitionForm(int id)
        {
            requisitionId = id;
            InitializeComponent();
            PremierTheme.Apply(this);
            BuildResponsiveLayout();
            ApplyDashboardStyle();
            PremierTheme.ApplyPalette(this);
            if (!(System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)) InitializeBackend();
            if (requisitionId > 0) lblFormTitle.Text = "Requisition Details";
        }

        private void InitializeBackend()
        {
            btnAddItem.Click += AddItem_Click;
            btnRemoveItem.Click += RemoveItem_Click;
            btnSubmit.Click += Submit_Click;
            btnResubmit.Click += ResubmitButton_Click;
            btnCancelRequisition.Click += (s, e) => { if (requisitionId == 0) Close(); };
            btnClose.Click += (s, e) => Close();
            btnPrint.Click += Print_Click;
            btnResubmit.Enabled = false;
            btnResubmit.Visible = false;
            btnResubmit.BackColor = PremierTheme.Accent;
            btnResubmit.ForeColor = Color.White;
            btnResubmit.FlatStyle = FlatStyle.Flat;
            btnResubmit.FlatAppearance.BorderSize = 0;
            btnResubmit.UseVisualStyleBackColor = false;
            btnCancelRequisition.Text = requisitionId == 0 ? "Discard" : "Cancel Requisition";
            txtRequestDate.Text = DateTime.Today.ToShortDateString();
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Columns.Add("ItemId", "Item ID");
            dgvItems.Columns["ItemId"].Visible = false;
            dgvItems.Columns.Add("DetailId", "Detail ID");
            dgvItems.Columns["DetailId"].Visible = false;
            dgvItems.Columns.Add("Item", "Item");
            dgvItems.Columns.Add("Quantity", "Quantity");
            try
            {
                var users = repository.GetUsers();
                if (users.Rows.Count == 0) throw new InvalidOperationException("The signed-in account is not active or could not be loaded.");
                txtRequestor.Text = Convert.ToString(users.Rows[0]["full_name"]);
                userRole = Convert.ToString(users.Rows[0]["role"]);
                var userDepartmentId = Convert.ToInt32(users.Rows[0]["department_id"]);
                var departments = repository.GetDepartments();
                cboDepartment.DataSource = departments;
                cboDepartment.DisplayMember = "department_name";
                cboDepartment.ValueMember = "department_id";
                cboDepartment.SelectedValue = userDepartmentId;
                cboDepartment.Enabled = UserSession.HasRole("Admin");
                items = repository.GetItems();
                cboItem.DataSource = items;
                cboItem.DisplayMember = "item_name";
                cboItem.ValueMember = "item_id";
                dataGridView1.DataSource = new DataTable();
                if (requisitionId > 0) LoadRequisition();
            }
            catch (Exception ex)
            {
                btnSubmit.Enabled = false;
                MessageBox.Show(this, "Could not initialize requisition data. Check the PremierDB connection and required database scripts.\n\n" + ex.Message,
                    "Database connection", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadRequisition()
        {
            var header = repository.GetRequisition(requisitionId);
            if (header.Rows.Count == 0) throw new InvalidOperationException("Requisition was not found.");
            var row = header.Rows[0];
            txtRequisitionNo.Text = Convert.ToString(row["requisition_no"]);
            txtRequestDate.Text = Convert.ToDateTime(row["request_date"]).ToString("g");
            txtRequestor.Text = Convert.ToString(row["requestor_name"]);
            cboDepartment.Text = Convert.ToString(row["department_name"]);
            txtPurpose.Text = Convert.ToString(row["purpose"]);
            headerRemarks = row["remarks"] == DBNull.Value ? null : Convert.ToString(row["remarks"]);
            var status = Convert.ToString(row["status_name"]);
            btnPrint.Visible = status != "Cancelled";
            var isRequestor = Convert.ToInt32(row["requestor_id"]) == repository.CurrentUserId;
            var editable = userRole == "Admin" || isRequestor;
            var canEditReturnedRequisition = isRequestor && status == "For Revision";
            reviewMode = (userRole == "Admin" || userRole == "Department Head" || userRole == "Staff In Charge") && status == "Pending" &&
                Convert.ToInt32(row["requestor_id"]) != repository.CurrentUserId;
            btnSubmit.Visible = reviewMode;
            btnSubmit.Text = reviewMode ? "Approve" : (requisitionId == 0 ? "Submit" : "Save Changes");
            var canResubmit = canEditReturnedRequisition;
            btnResubmit.Visible = canResubmit;
            if (canResubmit) btnResubmit.Text = "Resubmit";
            if (reviewMode)
            {
                btnResubmit.Visible = true;
                btnResubmit.Text = "Return for Revision";
            }
            btnCancelRequisition.Visible = editable && Array.IndexOf(new[] { "Pending", "For Revision", "Approved", "Reserved", "For Procurement" }, status) >= 0
                && repository.GetIssuances(requisitionId).Rows.Count == 0;
            cboDepartment.Enabled = false;
            txtPurpose.ReadOnly = reviewMode || !canEditReturnedRequisition;
            dgvItems.ReadOnly = !reviewMode && !canEditReturnedRequisition;
            cboItem.Enabled = !reviewMode && txtPurpose.ReadOnly == false;
            txtQuantity.Enabled = cboItem.Enabled;
            btnAddItem.Enabled = cboItem.Enabled;
            btnRemoveItem.Enabled = cboItem.Enabled;
            if (reviewMode)
            {
                lblPurpose.Text = "Purpose";
                dgvItems.Columns.Add("Approved", "Approved quantity");
                dgvItems.Columns["Item"].ReadOnly = true;
                dgvItems.Columns["Quantity"].ReadOnly = true;
            }
            else
            {
                btnSubmit.Visible = false;
                btnSubmit.Enabled = btnSubmit.Visible;
            }
            dgvItems.Rows.Clear();
            var lines = repository.GetDetails(requisitionId);
            foreach (DataRow line in lines.Rows)
            {
                var index = dgvItems.Rows.Add(Convert.ToInt32(line["item_id"]), Convert.ToInt32(line["requisition_detail_id"]), Convert.ToString(line["item_name"]), Convert.ToInt32(line["requested_qty"]));
                var detailId = Convert.ToInt32(line["requisition_detail_id"]);
                lineRemarks[detailId] = line["remarks"] == DBNull.Value ? null : Convert.ToString(line["remarks"]);
                if (reviewMode)
                    dgvItems.Rows[index].Cells["Approved"].Value = line["approved_qty"] == DBNull.Value ? line["requested_qty"] : line["approved_qty"];
            }
            var approvals = repository.GetApprovals(requisitionId);
            foreach (DataRow approval in approvals.Rows)
                if (!String.Equals(Convert.ToString(approval["decision"]), "Revision Requested", StringComparison.OrdinalIgnoreCase))
                    approval["remarks"] = DBNull.Value;
            dataGridView1.DataSource = approvals;
            ConfigureApprovalHistoryGrid();
            btnResubmit.Visible = reviewMode || canResubmit;
            btnResubmit.Enabled = reviewMode || canResubmit;
            if (reviewMode) btnResubmit.Text = "Return for Revision";
            else if (canResubmit) btnResubmit.Text = "Resubmit";
            btnResubmit.BringToFront();
            btnSubmit.Click -= Submit_Click;
            if (reviewMode) btnSubmit.Click += Review_Click;
            else btnSubmit.Click += Submit_Click;
            btnCancelRequisition.Click -= Cancel_Click;
            btnCancelRequisition.Click += Cancel_Click;
        }

        private void ConfigureApprovalHistoryGrid()
        {
            var visibleColumns = new[] { "approver_name", "requisition_no", "decision", "approval_date", "remarks" };
            foreach (DataGridViewColumn column in dataGridView1.Columns)
                column.Visible = Array.IndexOf(visibleColumns, column.Name) >= 0;
            for (var i = 0; i < visibleColumns.Length; i++)
                if (dataGridView1.Columns.Contains(visibleColumns[i]))
                    dataGridView1.Columns[visibleColumns[i]].DisplayIndex = i;

            if (dataGridView1.Columns.Contains("approver_name"))
                dataGridView1.Columns["approver_name"].HeaderText = "Approver";
            if (dataGridView1.Columns.Contains("requisition_no"))
                dataGridView1.Columns["requisition_no"].HeaderText = "Requisition Number";
            if (dataGridView1.Columns.Contains("decision"))
                dataGridView1.Columns["decision"].HeaderText = "Decision";
            if (dataGridView1.Columns.Contains("approval_date"))
                dataGridView1.Columns["approval_date"].HeaderText = "Approval Date";
            if (dataGridView1.Columns.Contains("remarks"))
                dataGridView1.Columns["remarks"].HeaderText = "Remarks";
        }

        private void AddItem_Click(object sender, EventArgs e)
        {
            int quantity;
            if (cboItem.SelectedValue == null || !int.TryParse(txtQuantity.Text, out quantity) || quantity < 1)
            {
                MessageBox.Show(this, "Select an item and enter a quantity greater than zero.", "Invalid line", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var itemId = Convert.ToInt32(cboItem.SelectedValue);
            foreach (DataGridViewRow row in dgvItems.Rows)
                if (Convert.ToInt32(row.Cells["ItemId"].Value) == itemId)
                {
                    MessageBox.Show(this, "An item can only appear once in a requisition.", "Duplicate item", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            dgvItems.Rows.Add(itemId, DBNull.Value, cboItem.Text, quantity);
            txtQuantity.Clear();
        }

        private void RemoveItem_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvItems.SelectedRows) dgvItems.Rows.Remove(row);
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(txtPurpose.Text) || cboDepartment.SelectedValue == null || dgvItems.Rows.Count == 0)
            {
                MessageBox.Show(this, "Enter a purpose, select a department, and add at least one item.", "Incomplete requisition", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            btnSubmit.Enabled = false;
            try
            {
                var lines = new List<KeyValuePair<int, int>>();
                foreach (DataGridViewRow row in dgvItems.Rows)
                    lines.Add(new KeyValuePair<int, int>(Convert.ToInt32(row.Cells["ItemId"].Value), Convert.ToInt32(row.Cells["Quantity"].Value)));
                if (requisitionId == 0)
                {
                    var created = repository.CreateWithLines(Convert.ToInt32(cboDepartment.SelectedValue), txtPurpose.Text.Trim(), null, lines);
                    txtRequisitionNo.Text = Convert.ToString(created.Rows[0]["requisition_no"]);
                }
                else
                {
                    repository.Update(requisitionId, txtPurpose.Text.Trim(), headerRemarks);
                    var originalIds = new HashSet<int>();
                    foreach (DataRow original in repository.GetDetails(requisitionId).Rows)
                        originalIds.Add(Convert.ToInt32(original["requisition_detail_id"]));
                    var currentIds = new HashSet<int>();
                    foreach (DataGridViewRow row in dgvItems.Rows)
                    {
                        if (row.Cells["DetailId"].Value == DBNull.Value)
                            repository.AddLine(requisitionId, Convert.ToInt32(row.Cells["ItemId"].Value), Convert.ToInt32(row.Cells["Quantity"].Value));
                        else
                        {
                            var lineId = Convert.ToInt32(row.Cells["DetailId"].Value);
                            currentIds.Add(lineId);
                            repository.UpdateLine(lineId, Convert.ToInt32(row.Cells["Quantity"].Value), lineRemarks[lineId]);
                        }
                    }
                    foreach (var lineId in originalIds)
                        if (!currentIds.Contains(lineId)) repository.DeleteLine(lineId);
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not submit the requisition.\n\n" + ex.Message, "Submit failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSubmit.Enabled = true;
            }
        }

        private void Review_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false;
            try
            {
                var statuses = repository.GetApprovalStatuses();
                var approvedStatus = 0;
                foreach (DataRow status in statuses.Rows)
                    if (String.Equals(Convert.ToString(status["status_name"]), "Approved", StringComparison.OrdinalIgnoreCase))
                        approvedStatus = Convert.ToInt32(status["approval_status_id"]);
                if (approvedStatus == 0) throw new InvalidOperationException("Approved approval status is missing from the database.");
                var quantities = new Dictionary<int, int>();
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    int approved;
                    if (!Int32.TryParse(Convert.ToString(row.Cells["Approved"].Value), out approved) || approved < 0 || approved > Convert.ToInt32(row.Cells["Quantity"].Value))
                        throw new InvalidOperationException("Approved quantity must be between zero and requested quantity.");
                    quantities.Add(Convert.ToInt32(row.Cells["DetailId"].Value), approved);
                }
                repository.Review(requisitionId, approvedStatus, null, quantities);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not approve the requisition.\n\n" + ex.Message, "Review failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSubmit.Enabled = true;
            }
        }

        private void Resubmit_Click(object sender, EventArgs e)
        {
            try
            {
                SaveRequisitionEdits();
                repository.Resubmit(requisitionId);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Resubmit failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SaveRequisitionEdits()
        {
            if (String.IsNullOrWhiteSpace(txtPurpose.Text) || dgvItems.Rows.Count == 0)
                throw new InvalidOperationException("Enter a purpose and keep at least one item before resubmitting.");

            repository.Update(requisitionId, txtPurpose.Text.Trim(), headerRemarks);
            var originalIds = new HashSet<int>();
            foreach (DataRow original in repository.GetDetails(requisitionId).Rows)
                originalIds.Add(Convert.ToInt32(original["requisition_detail_id"]));

            var currentIds = new HashSet<int>();
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                var detailValue = row.Cells["DetailId"].Value;
                var quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                if (detailValue == null || detailValue == DBNull.Value)
                    repository.AddLine(requisitionId, Convert.ToInt32(row.Cells["ItemId"].Value), quantity);
                else
                {
                    var lineId = Convert.ToInt32(detailValue);
                    currentIds.Add(lineId);
                    string remarks;
                    lineRemarks.TryGetValue(lineId, out remarks);
                    repository.UpdateLine(lineId, quantity, remarks);
                }
            }

            foreach (var lineId in originalIds)
                if (!currentIds.Contains(lineId)) repository.DeleteLine(lineId);
        }

        private void ResubmitButton_Click(object sender, EventArgs e)
        {
            if (reviewMode) ReviewForRevision_Click(sender, e);
            else Resubmit_Click(sender, e);
        }

        private void ReviewForRevision_Click(object sender, EventArgs e)
        {
            var remarks = PromptForRemarks();
            if (remarks == null)
            {
                return;
            }
            try
            {
                var statuses = repository.GetApprovalStatuses();
                var revisionStatus = 0;
                foreach (DataRow status in statuses.Rows)
                    if (String.Equals(Convert.ToString(status["status_name"]), "Revision Requested", StringComparison.OrdinalIgnoreCase))
                        revisionStatus = Convert.ToInt32(status["approval_status_id"]);
                if (revisionStatus == 0) throw new InvalidOperationException("Revision Requested approval status is missing from the database.");
                repository.Review(requisitionId, revisionStatus, remarks, null);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(this, "Could not return the requisition.\n\n" + ex.Message, "Review failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private string PromptForRemarks()
        {
            using (var dialog = new Form { Text = "Revision remarks", StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ClientSize = new Size(430, 150) })
            {
                var input = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };
                input.SetBounds(12, 12, 406, 82);
                var ok = new PremierButton { Text = "Return for Revision", DialogResult = DialogResult.OK };
                ok.SetBounds(278, 108, 140, 30);
                var cancel = new PremierButton { Text = "Cancel", DialogResult = DialogResult.Cancel };
                cancel.SetBounds(190, 108, 78, 30);
                dialog.Controls.AddRange(new Control[] { input, ok, cancel });
                PremierTheme.ApplyPalette(dialog);
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return null;
                if (String.IsNullOrWhiteSpace(input.Text))
                {
                    MessageBox.Show(this, "Remarks are required.", "Remarks required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }
                return input.Text.Trim();
            }
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            if (requisitionId == 0) { Close(); return; }
            if (MessageBox.Show(this, "Cancel this requisition?", "Cancel requisition", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                repository.Cancel(requisitionId);
                btnPrint.Visible = false;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Cancel failed", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Print_Click(object sender, EventArgs e)
        {
            try
            {
                printLines = new List<string>
                {
                    "PREMIER SYSTEM - REQUISITION FORM",
                    "Requisition No.: " + (String.IsNullOrWhiteSpace(txtRequisitionNo.Text) ? "(not submitted)" : txtRequisitionNo.Text),
                    "Request Date: " + txtRequestDate.Text,
                    "Requestor: " + txtRequestor.Text,
                    "Department: " + cboDepartment.Text,
                    "Purpose: " + txtPurpose.Text,
                    "",
                    "ITEMS",
                    "Item                                      Requested     Approved"
                };

                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (row.IsNewRow) continue;
                    var itemName = Convert.ToString(row.Cells["Item"].Value);
                    if (itemName.Length > 40) itemName = itemName.Substring(0, 37) + "...";
                    var requested = Convert.ToString(row.Cells["Quantity"].Value);
                    var approved = dgvItems.Columns.Contains("Approved") ? Convert.ToString(row.Cells["Approved"].Value) : "-";
                    printLines.Add(String.Format("{0,-42}{1,9}{2,14}", itemName, requested, approved));
                }

                printLines.Add("");
                printLines.Add("Approval history");
                foreach (DataRow approval in repository.GetApprovals(requisitionId).Rows)
                {
                    printLines.Add(String.Format("{0}: {1} ({2})", Convert.ToString(approval["approver_name"]),
                        Convert.ToString(approval["decision"]), Convert.ToString(approval["approval_date"])));
                    if (String.Equals(Convert.ToString(approval["decision"]), "Revision Requested", StringComparison.OrdinalIgnoreCase) &&
                        approval.Table.Columns.Contains("remarks") && approval["remarks"] != DBNull.Value)
                        printLines.Add("Remarks: " + Convert.ToString(approval["remarks"]));
                }

                printLineIndex = 0;
                using (var document = new PrintDocument())
                using (var preview = new PrintPreviewDialog { Document = document, Width = 900, Height = 700 })
                {
                    document.DocumentName = "Requisition " + txtRequisitionNo.Text;
                    document.PrintPage += PrintPage;
                    preview.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not prepare the requisition for printing.\n\n" + ex.Message,
                    "Print failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintPage(object sender, PrintPageEventArgs e)
        {
            using (var font = new Font("Consolas", 10F))
            using (var headingFont = new Font("Consolas", 12F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Black))
            {
                float y = e.MarginBounds.Top;
                var lineHeight = font.GetHeight(e.Graphics) + 4;
                while (printLineIndex < printLines.Count && y + lineHeight <= e.MarginBounds.Bottom)
                {
                    var line = printLines[printLineIndex++];
                    var currentFont = printLineIndex == 1 ? headingFont : font;
                    e.Graphics.DrawString(line, currentFont, brush, e.MarginBounds.Left, y);
                    y += lineHeight;
                }
                e.HasMorePages = printLineIndex < printLines.Count;
            }
        }

        private void BuildResponsiveLayout()
        {
            // Move the existing controls into layout containers. The controls themselves
            // are retained so their names, bindings, and event handlers remain intact.
            contentPanel = new Panel
            {
                Name = "pnlScrollableContent",
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = BackColor,
                Margin = Padding.Empty
            };

            actionsPanel = new Panel
            {
                Name = "pnlActions",
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(S(12), S(8), S(12), S(8)),
                Margin = Padding.Empty
            };

            actionsLayout = new TableLayoutPanel
            {
                Name = "tlpActions",
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            actionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            actionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));

            AddActionButton(btnClose, 0);
            AddActionButton(btnCancelRequisition, 1);
            AddActionButton(btnPrint, 2);
            AddActionButton(btnResubmit, 3);
            AddActionButton(btnSubmit, 4);
            actionsPanel.Controls.Add(actionsLayout);

            // Reparent the section controls. Existing section contents and behavior stay intact.
            contentPanel.Controls.Add(lblFormTitle);
            contentPanel.Controls.Add(pnlDetails);
            contentPanel.Controls.Add(panel1);
            contentPanel.Controls.Add(panel2);
            panel2.Visible = requisitionId > 0;

            formLayout = new TableLayoutPanel
            {
                Name = "tlpFormLayout",
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, S(64)));
            formLayout.Controls.Add(contentPanel, 0, 0);
            formLayout.Controls.Add(actionsPanel, 0, 1);

            Controls.Clear();
            Controls.Add(formLayout);

            lblFormTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnlDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            pnlDetails.Padding = new Padding(0);
            panel1.Padding = new Padding(0);
            panel2.Padding = new Padding(0);

            // Keep detail fields aligned while the section grows or shrinks horizontally.
            txtRequisitionNo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRequestDate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRequestor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboDepartment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPurpose.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

            contentPanel.Resize += (sender, e) => LayoutSections();
            DpiChanged += (sender, e) =>
            {
                formLayout.RowStyles[1].Height = S(64);
                LayoutSections();
            };
            LayoutSections();
        }

        private void AddActionButton(Button button, int column)
        {
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(S(4));
            button.MinimumSize = new Size(0, S(34));
            actionsLayout.Controls.Add(button, column, 0);
        }

        private void LayoutSections()
        {
            if (contentPanel == null || contentPanel.IsDisposed) return;

            var sideMargin = S(20);
            var sectionGap = S(12);
            var sectionWidth = Math.Max(S(700), contentPanel.ClientSize.Width - sideMargin * 2);
            var left = sideMargin;
            var y = S(16);

            lblFormTitle.Location = new Point(left, y);
            y += S(42);

            pnlDetails.SetBounds(left, y, sectionWidth, S(243));
            LayoutDetails(sectionWidth);
            y += pnlDetails.Height + sectionGap;

            var reservedBottomHeight = panel2.Visible ? sectionGap + S(112) : S(16);
            var availableItemsHeight = contentPanel.ClientSize.Height - y - reservedBottomHeight;
            var itemsPanelHeight = Math.Max(S(216), availableItemsHeight);
            panel1.SetBounds(left, y, sectionWidth, itemsPanelHeight);
            LayoutItems(sectionWidth, itemsPanelHeight);
            y += panel1.Height + sectionGap;

            panel2.SetBounds(left, y, sectionWidth, S(112));
            dataGridView1.SetBounds(S(16), S(43), sectionWidth - S(34), S(59));
        }

        private void LayoutDetails(int sectionWidth)
        {
            var left = S(15);
            var gap = S(12);
            var contentWidth = sectionWidth - left * 2 - gap * 2;
            var columnWidth = contentWidth / 3;
            var x1 = left;
            var x2 = x1 + columnWidth + gap;
            var x3 = x2 + columnWidth + gap;
            var lastWidth = sectionWidth - left - x3;

            lblRequisitionNo.Location = new Point(x1, S(49));
            txtRequisitionNo.SetBounds(x1, S(66), columnWidth, S(23));
            lblRequestDate.Location = new Point(x2, S(49));
            txtRequestDate.SetBounds(x2, S(66), columnWidth, S(23));
            lblRequestor.Location = new Point(x3, S(49));
            txtRequestor.SetBounds(x3, S(66), lastWidth, S(23));

            lblDepartment.Location = new Point(left, S(100));
            cboDepartment.SetBounds(left, S(115), sectionWidth - left * 2, S(24));
            lblPurpose.Location = new Point(left, S(150));
            txtPurpose.SetBounds(left, S(165), sectionWidth - left * 2, S(64));
        }

        private void LayoutItems(int sectionWidth, int panelHeight)
        {
            var left = S(15);
            var gap = S(8);
            var quantityWidth = S(72);
            var addWidth = S(84);
            var removeWidth = S(96);
            var itemWidth = sectionWidth - left * 2 - quantityWidth - addWidth - removeWidth - gap * 3;
            itemWidth = Math.Max(S(180), itemWidth);

            label6.Location = new Point(left, S(49));
            cboItem.SetBounds(left, S(66), itemWidth, S(24));
            label5.Location = new Point(left + itemWidth + gap, S(49));
            txtQuantity.SetBounds(left + itemWidth + gap, S(66), quantityWidth, S(24));
            btnAddItem.SetBounds(left + itemWidth + gap + quantityWidth + gap, S(62), addWidth, S(32));
            btnRemoveItem.SetBounds(left + itemWidth + gap + quantityWidth + gap + addWidth + gap, S(62), removeWidth, S(32));
            var gridHeight = Math.Max(S(98), panelHeight - S(118));
            dgvItems.SetBounds(left, S(104), sectionWidth - left * 2, gridHeight);
        }

        private int S(int logicalPixels)
        {
            return (int)Math.Round(logicalPixels * DeviceDpi / 96.0);
        }

        private void ApplyDashboardStyle()
        {
            var slate = PremierTheme.Ink;
            var blue = PremierTheme.Accent;
            BackColor = PremierTheme.Canvas;
            Font = new Font("Segoe UI", 9F);

            lblFormTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblFormTitle.ForeColor = slate;

            foreach (var card in new[] { pnlDetails, panel1, panel2 })
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (var heading in new[] { lblRequestDetails, lblItemsRequested, label13 })
            {
                heading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                heading.ForeColor = PremierTheme.Ink;
            }

            foreach (var label in new[] { lblRequisitionNo, lblRequestDate, lblRequestor, lblDepartment, lblPurpose, label5, label6 })
            {
                label.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
                label.ForeColor = PremierTheme.Ink;
            }

            StyleGrid(dgvItems);
            StyleGrid(dataGridView1);

            StyleButton(btnSubmit, blue, Color.White);
            StyleButton(btnResubmit, blue, Color.White);
            StyleButton(btnAddItem, blue, Color.White);
            StyleButton(btnRemoveItem, PremierTheme.HoverAccent, PremierTheme.Ink);
            StyleButton(btnClose, PremierTheme.HoverAccent, PremierTheme.Ink);
            StyleButton(btnCancelRequisition, PremierTheme.HoverAccent, PremierTheme.Ink);
            StyleButton(btnPrint, PremierTheme.HoverAccent, PremierTheme.Ink);
        }

        private void StyleGrid(DataGridView grid)
        {
            PremierTheme.StyleGrid(grid);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = PremierTheme.GridHeader;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = PremierTheme.Ink;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = PremierTheme.SelectionTint;
            grid.DefaultCellStyle.SelectionForeColor = PremierTheme.Ink;
        }

        private void StyleButton(Button button, Color background, Color foreground)
        {
            button.BackColor = background;
            button.ForeColor = foreground;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.UseVisualStyleBackColor = false;
            button.Resize += (sender, e) => SetRoundedRegion(button);
            SetRoundedRegion(button);
        }

        private static void SetRoundedRegion(Control control)
        {
            if (control.Width < 2 || control.Height < 2) return;
            var diameter = Math.Min(12, control.Height);
            using (var path = new GraphicsPath())
            {
                var bounds = new Rectangle(0, 0, control.Width, control.Height);
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                var oldRegion = control.Region;
                control.Region = new Region(path);
                if (oldRegion != null) oldRegion.Dispose();
            }
        }
    }
}
