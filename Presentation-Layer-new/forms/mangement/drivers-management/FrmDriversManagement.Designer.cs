using DVLD.PL.Properties;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames.Font;

namespace DVLD.PL
{
    partial class FrmDriversManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMain;
        private Panel pnlTopBar;
        private CtrlDriversSearch DriversSearch;
        private Panel pnlActionsBar;
        private Button btnAddDriver;
        private Button btnEditPerson;
        private Button btnDeleteDriver;
        private Button btnViewDetails;
        private Button btnRefresh;
        private Label lblRecordCount;
        private DataGridView dgvDrivers;
        private DataGridViewTextBoxColumn colDriverID;
        private DataGridViewTextBoxColumn colPersonID;
        private DataGridViewTextBoxColumn colCreatedByUserID;
        private DataGridViewTextBoxColumn colCreatedDate;
        private Panel pnlEmptyState;
        private Label lblEmptyMessage;
        private Button btnClearSearch;
        private ContextMenuStrip cmsRowActions;
        private ToolStripMenuItem tsmiDetails;
        private ToolStripSeparator tsmiSeparator1;
        private ToolStripMenuItem tsmiAdd;
        private ToolStripMenuItem tsmiEditPerson;
        private ToolStripMenuItem tsmiDelete;
        private ToolStripSeparator tsmiSeparator2;
        private ToolStripMenuItem tsmiRefresh;
        private ToolTip toolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlMain = new Panel();
            pnlEmptyState = new Panel();
            lblEmptyMessage = new Label();
            btnClearSearch = new Button();
            dgvDrivers = new DataGridView();
            colDriverID = new DataGridViewTextBoxColumn();
            colPersonID = new DataGridViewTextBoxColumn();
            colCreatedByUserID = new DataGridViewTextBoxColumn();
            colCreatedDate = new DataGridViewTextBoxColumn();
            cmsRowActions = new ContextMenuStrip(components);
            tsmiDetails = new ToolStripMenuItem();
            tsmiSeparator1 = new ToolStripSeparator();
            tsmiAdd = new ToolStripMenuItem();
            tsmiEditPerson = new ToolStripMenuItem();
            tsmiDelete = new ToolStripMenuItem();
            tsmiSeparator2 = new ToolStripSeparator();
            tsmiRefresh = new ToolStripMenuItem();
            pnlTopBar = new Panel();
            pnlActionsBar = new Panel();
            btnAddDriver = new Button();
            btnEditPerson = new Button();
            btnDeleteDriver = new Button();
            btnViewDetails = new Button();
            btnRefresh = new Button();
            lblRecordCount = new Label();
            DriversSearch = new CtrlDriversSearch();
            toolTip = new ToolTip(components);
            pnlMain.SuspendLayout();
            pnlEmptyState.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).BeginInit();
            cmsRowActions.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlActionsBar.SuspendLayout();
            SuspendLayout();

            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlEmptyState);
            pnlMain.Controls.Add(dgvDrivers);
            pnlMain.Controls.Add(pnlTopBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1120, 720);
            pnlMain.TabIndex = 0;
            pnlMain.Resize += pnlMain_Resize;

            pnlEmptyState.BackColor = Color.White;
            pnlEmptyState.BorderStyle = BorderStyle.FixedSingle;
            pnlEmptyState.Controls.Add(lblEmptyMessage);
            pnlEmptyState.Controls.Add(btnClearSearch);
            pnlEmptyState.Location = new Point(410, 320);
            pnlEmptyState.Name = "pnlEmptyState";
            pnlEmptyState.Size = new Size(300, 120);
            pnlEmptyState.TabIndex = 2;
            pnlEmptyState.Visible = false;

            lblEmptyMessage.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblEmptyMessage.ForeColor = Color.FromArgb(100, 116, 139);
            lblEmptyMessage.Location = new Point(10, 20);
            lblEmptyMessage.Name = "lblEmptyMessage";
            lblEmptyMessage.Size = new Size(280, 26);
            lblEmptyMessage.TabIndex = 0;
            lblEmptyMessage.Text = "No drivers found.";
            lblEmptyMessage.TextAlign = ContentAlignment.MiddleCenter;

            btnClearSearch.BackColor = Color.FromArgb(241, 245, 249);
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClearSearch.FlatAppearance.BorderSize = 1;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.FromArgb(71, 85, 105);
            btnClearSearch.Location = new Point(95, 62);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(110, 32);
            btnClearSearch.TabIndex = 1;
            btnClearSearch.Text = "Clear Filter";
            btnClearSearch.UseVisualStyleBackColor = false;
            btnClearSearch.Click += btnClearSearch_Click;

            dgvDrivers.AllowUserToAddRows = false;
            dgvDrivers.AllowUserToDeleteRows = false;
            dgvDrivers.AllowUserToResizeRows = false;
            dgvDrivers.BackgroundColor = Color.White;
            dgvDrivers.BorderStyle = BorderStyle.None;
            dgvDrivers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDrivers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDrivers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDrivers.ColumnHeadersHeight = 38;
            dgvDrivers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDrivers.Columns.AddRange(new DataGridViewColumn[] {
                colDriverID,
                colPersonID,
                colCreatedByUserID,
                colCreatedDate
            });
            dgvDrivers.ContextMenuStrip = cmsRowActions;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDrivers.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDrivers.Dock = DockStyle.Fill;
            dgvDrivers.EnableHeadersVisualStyles = false;
            dgvDrivers.GridColor = Color.FromArgb(241, 245, 249);
            dgvDrivers.Location = new Point(0, 112);
            dgvDrivers.MultiSelect = false;
            dgvDrivers.Name = "dgvDrivers";
            dgvDrivers.ReadOnly = true;
            dgvDrivers.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dgvDrivers.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvDrivers.RowTemplate.Height = 34;
            dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDrivers.Size = new Size(1120, 608);
            dgvDrivers.TabIndex = 1;
            dgvDrivers.CellDoubleClick += dgvDrivers_CellDoubleClick;
            dgvDrivers.SelectionChanged += dgvDrivers_SelectionChanged;
            dgvDrivers.MouseDown += dgvDrivers_MouseDown;

            colDriverID.DataPropertyName = "DriverID";
            colDriverID.HeaderText = "Driver ID";
            colDriverID.Name = "colDriverID";
            colDriverID.ReadOnly = true;
            colDriverID.Width = 120;

            colPersonID.DataPropertyName = "PersonID";
            colPersonID.HeaderText = "Person ID";
            colPersonID.Name = "colPersonID";
            colPersonID.ReadOnly = true;
            colPersonID.Width = 120;

            colCreatedByUserID.DataPropertyName = "CreatedByUserID";
            colCreatedByUserID.HeaderText = "Created By User ID";
            colCreatedByUserID.Name = "colCreatedByUserID";
            colCreatedByUserID.ReadOnly = true;
            colCreatedByUserID.Width = 160;

            colCreatedDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCreatedDate.DataPropertyName = "CreatedDate";
            colCreatedDate.HeaderText = "Created Date";
            colCreatedDate.Name = "colCreatedDate";
            colCreatedDate.ReadOnly = true;

            cmsRowActions.Font = new Font("Segoe UI", 9.5F);
            cmsRowActions.Items.AddRange(new ToolStripItem[] {
                tsmiDetails,
                tsmiSeparator1,
                tsmiAdd,
                tsmiEditPerson,
                tsmiDelete,
                tsmiSeparator2,
                tsmiRefresh
            });
            cmsRowActions.Name = "cmsRowActions";
            cmsRowActions.Size = new Size(181, 154);

            tsmiDetails.Image = Resources.details;
            tsmiDetails.Name = "tsmiDetails";
            tsmiDetails.Size = new Size(180, 22);
            tsmiDetails.Text = "Show Details";
            tsmiDetails.Click += tsmiDetails_Click;

            tsmiSeparator1.Name = "tsmiSeparator1";
            tsmiSeparator1.Size = new Size(177, 6);

            tsmiAdd.Image = Resources.add_person;
            tsmiAdd.Name = "tsmiAdd";
            tsmiAdd.ShortcutKeys = Keys.Control | Keys.N;
            tsmiAdd.Size = new Size(180, 22);
            tsmiAdd.Text = "Add New Driver";
            tsmiAdd.Click += tsmiAdd_Click;

            tsmiEditPerson.Image = Resources.edit_person;
            tsmiEditPerson.Name = "tsmiEditPerson";
            tsmiEditPerson.ShortcutKeys = Keys.Control | Keys.E;
            tsmiEditPerson.Size = new Size(180, 22);
            tsmiEditPerson.Text = "Edit Person Info";
            tsmiEditPerson.Click += tsmiEditPerson_Click;

            tsmiDelete.Image = Resources.bin;
            tsmiDelete.Name = "tsmiDelete";
            tsmiDelete.ShortcutKeys = Keys.Delete;
            tsmiDelete.Size = new Size(180, 22);
            tsmiDelete.Text = "Delete Driver";
            tsmiDelete.Click += tsmiDelete_Click;

            tsmiSeparator2.Name = "tsmiSeparator2";
            tsmiSeparator2.Size = new Size(177, 6);

            tsmiRefresh.Image = Resources.refresh;
            tsmiRefresh.Name = "tsmiRefresh";
            tsmiRefresh.ShortcutKeys = Keys.F5;
            tsmiRefresh.Size = new Size(180, 22);
            tsmiRefresh.Text = "Refresh";
            tsmiRefresh.Click += tsmiRefresh_Click;

            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(pnlActionsBar);
            pnlTopBar.Controls.Add(DriversSearch);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1120, 112);
            pnlTopBar.TabIndex = 0;

            DriversSearch.BackColor = Color.Transparent;
            DriversSearch.Dock = DockStyle.Top;
            DriversSearch.Location = new Point(0, 0);
            DriversSearch.Margin = new Padding(0);
            DriversSearch.MinimumSize = new Size(620, 68);
            DriversSearch.Name = "DriversSearch";
            DriversSearch.Size = new Size(1120, 68);
            DriversSearch.TabIndex = 0;
            DriversSearch.OnFilterChanged += DriversSearch_OnFilterChanged;

            pnlActionsBar.BackColor = Color.White;
            pnlActionsBar.Controls.Add(btnAddDriver);
            pnlActionsBar.Controls.Add(btnEditPerson);
            pnlActionsBar.Controls.Add(btnDeleteDriver);
            pnlActionsBar.Controls.Add(btnViewDetails);
            pnlActionsBar.Controls.Add(btnRefresh);
            pnlActionsBar.Controls.Add(lblRecordCount);
            pnlActionsBar.Dock = DockStyle.Bottom;
            pnlActionsBar.Location = new Point(0, 68);
            pnlActionsBar.Name = "pnlActionsBar";
            pnlActionsBar.Padding = new Padding(12, 6, 12, 6);
            pnlActionsBar.Size = new Size(1120, 44);
            pnlActionsBar.TabIndex = 1;

            btnAddDriver.BackColor = Color.White;
            btnAddDriver.BackgroundImage = Resources.add_person;
            btnAddDriver.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddDriver.Cursor = Cursors.Hand;
            btnAddDriver.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnAddDriver.FlatAppearance.BorderSize = 1;
            btnAddDriver.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnAddDriver.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnAddDriver.FlatStyle = FlatStyle.Flat;
            btnAddDriver.Location = new Point(12, 6);
            btnAddDriver.Name = "btnAddDriver";
            btnAddDriver.Size = new Size(32, 32);
            btnAddDriver.TabIndex = 0;
            btnAddDriver.UseVisualStyleBackColor = false;
            btnAddDriver.Click += btnAddDriver_Click;

            btnEditPerson.BackColor = Color.White;
            btnEditPerson.BackgroundImage = Resources.edit_person;
            btnEditPerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnEditPerson.Cursor = Cursors.Hand;
            btnEditPerson.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnEditPerson.FlatAppearance.BorderSize = 1;
            btnEditPerson.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnEditPerson.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnEditPerson.FlatStyle = FlatStyle.Flat;
            btnEditPerson.Location = new Point(50, 6);
            btnEditPerson.Name = "btnEditPerson";
            btnEditPerson.Size = new Size(32, 32);
            btnEditPerson.TabIndex = 1;
            btnEditPerson.UseVisualStyleBackColor = false;
            btnEditPerson.Click += btnEditPerson_Click;

            btnDeleteDriver.BackColor = Color.White;
            btnDeleteDriver.BackgroundImage = Resources.bin;
            btnDeleteDriver.BackgroundImageLayout = ImageLayout.Zoom;
            btnDeleteDriver.Cursor = Cursors.Hand;
            btnDeleteDriver.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnDeleteDriver.FlatAppearance.BorderSize = 1;
            btnDeleteDriver.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDeleteDriver.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnDeleteDriver.FlatStyle = FlatStyle.Flat;
            btnDeleteDriver.Location = new Point(88, 6);
            btnDeleteDriver.Name = "btnDeleteDriver";
            btnDeleteDriver.Size = new Size(32, 32);
            btnDeleteDriver.TabIndex = 2;
            btnDeleteDriver.UseVisualStyleBackColor = false;
            btnDeleteDriver.Click += btnDeleteDriver_Click;

            btnViewDetails.BackColor = Color.White;
            btnViewDetails.BackgroundImage = Resources.details;
            btnViewDetails.BackgroundImageLayout = ImageLayout.Zoom;
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnViewDetails.FlatAppearance.BorderSize = 1;
            btnViewDetails.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnViewDetails.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Location = new Point(126, 6);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(32, 32);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;

            btnRefresh.BackColor = Color.White;
            btnRefresh.BackgroundImage = Resources.refresh;
            btnRefresh.BackgroundImageLayout = ImageLayout.Zoom;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(164, 6);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(32, 32);
            btnRefresh.TabIndex = 4;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            lblRecordCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRecordCount.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRecordCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblRecordCount.Location = new Point(948, 10);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(160, 24);
            lblRecordCount.TabIndex = 5;
            lblRecordCount.Text = "Records: 0";
            lblRecordCount.TextAlign = ContentAlignment.MiddleRight;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            toolTip.UseAnimation = true;
            toolTip.UseFading = true;
            toolTip.SetToolTip(btnAddDriver, "Add New Driver");
            toolTip.SetToolTip(btnEditPerson, "Edit Person Info");
            toolTip.SetToolTip(btnDeleteDriver, "Delete Driver");
            toolTip.SetToolTip(btnViewDetails, "Show Details");
            toolTip.SetToolTip(btnRefresh, "Refresh");
            toolTip.SetToolTip(btnClearSearch, "Clear Filter");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 720);
            Controls.Add(pnlMain);
            MinimumSize = new Size(950, 600);
            Name = "FrmDriversManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Drivers Management";
            Load += FrmDriversManagement_Load;
            pnlMain.ResumeLayout(false);
            pnlEmptyState.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).EndInit();
            cmsRowActions.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlActionsBar.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}