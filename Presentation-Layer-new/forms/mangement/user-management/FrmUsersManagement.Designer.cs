using DVLD.PL.Properties;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames.Font;

namespace DVLD.PL
{
    partial class FrmUsersManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMain;
        private Panel pnlTopBar;
        private CtrlUsersSearch UsersSearch;
        private Panel pnlActionsBar;
        private Button btnAddUser;
        private Button btnEditUser;
        private Button btnDeleteUser;
        private Button btnViewDetails;
        private Button btnRefresh;
        private Label lblRecordCount;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn colUserID;
        private DataGridViewTextBoxColumn colPersonID;
        private DataGridViewTextBoxColumn colUserName;
        private DataGridViewTextBoxColumn colIsActive;
        private Panel pnlEmptyState;
        private Label lblEmptyMessage;
        private Button btnClearSearch;
        private ContextMenuStrip cmsRowActions;
        private ToolStripMenuItem tsmiDetails;
        private ToolStripSeparator tsmiSeparator1;
        private ToolStripMenuItem tsmiEdit;
        private ToolStripMenuItem tsmiDelete;
        private ToolStripSeparator tsmiSeparator2;
        private ToolStripMenuItem tsmiAdd;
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
            dgvUsers = new DataGridView();
            colUserID = new DataGridViewTextBoxColumn();
            colPersonID = new DataGridViewTextBoxColumn();
            colUserName = new DataGridViewTextBoxColumn();
            colIsActive = new DataGridViewTextBoxColumn();
            cmsRowActions = new ContextMenuStrip(components);
            tsmiDetails = new ToolStripMenuItem();
            tsmiSeparator1 = new ToolStripSeparator();
            tsmiEdit = new ToolStripMenuItem();
            tsmiDelete = new ToolStripMenuItem();
            tsmiSeparator2 = new ToolStripSeparator();
            tsmiAdd = new ToolStripMenuItem();
            tsmiRefresh = new ToolStripMenuItem();
            pnlTopBar = new Panel();
            pnlActionsBar = new Panel();
            btnAddUser = new Button();
            btnEditUser = new Button();
            btnDeleteUser = new Button();
            btnViewDetails = new Button();
            btnRefresh = new Button();
            lblRecordCount = new Label();
            UsersSearch = new CtrlUsersSearch();
            toolTip = new ToolTip(components);
            pnlMain.SuspendLayout();
            pnlEmptyState.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            cmsRowActions.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlActionsBar.SuspendLayout();
            SuspendLayout();

            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlEmptyState);
            pnlMain.Controls.Add(dgvUsers);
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
            lblEmptyMessage.Text = "No users found.";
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

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.BackgroundColor = Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvUsers.ColumnHeadersHeight = 38;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] {
                colUserID,
                colPersonID,
                colUserName,
                colIsActive
            });
            dgvUsers.ContextMenuStrip = cmsRowActions;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvUsers.DefaultCellStyle = dataGridViewCellStyle2;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.GridColor = Color.FromArgb(241, 245, 249);
            dgvUsers.Location = new Point(0, 112);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dgvUsers.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvUsers.RowTemplate.Height = 34;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1120, 608);
            dgvUsers.TabIndex = 1;
            dgvUsers.CellDoubleClick += dgvUsers_CellDoubleClick;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            dgvUsers.MouseDown += dgvUsers_MouseDown;

            colUserID.DataPropertyName = "UserID";
            colUserID.HeaderText = "User ID";
            colUserID.Name = "colUserID";
            colUserID.ReadOnly = true;
            colUserID.Width = 120;

            colPersonID.DataPropertyName = "PersonID";
            colPersonID.HeaderText = "Person ID";
            colPersonID.Name = "colPersonID";
            colPersonID.ReadOnly = true;
            colPersonID.Width = 120;

            colUserName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colUserName.DataPropertyName = "UserName";
            colUserName.HeaderText = "Username";
            colUserName.Name = "colUserName";
            colUserName.ReadOnly = true;

            colIsActive.DataPropertyName = "IsActive";
            colIsActive.HeaderText = "Is Active";
            colIsActive.Name = "colIsActive";
            colIsActive.ReadOnly = true;
            colIsActive.Width = 120;

            cmsRowActions.Font = new Font("Segoe UI", 9.5F);
            cmsRowActions.Items.AddRange(new ToolStripItem[] {
                tsmiDetails,
                tsmiSeparator1,
                tsmiEdit,
                tsmiDelete,
                tsmiSeparator2,
                tsmiAdd,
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

            tsmiEdit.Image = Resources.edit_person;
            tsmiEdit.Name = "tsmiEdit";
            tsmiEdit.ShortcutKeys = Keys.Control | Keys.E;
            tsmiEdit.Size = new Size(180, 22);
            tsmiEdit.Text = "Edit User";
            tsmiEdit.Click += tsmiEdit_Click;

            tsmiDelete.Image = Resources.bin;
            tsmiDelete.Name = "tsmiDelete";
            tsmiDelete.ShortcutKeys = Keys.Delete;
            tsmiDelete.Size = new Size(180, 22);
            tsmiDelete.Text = "Delete User";
            tsmiDelete.Click += tsmiDelete_Click;

            tsmiSeparator2.Name = "tsmiSeparator2";
            tsmiSeparator2.Size = new Size(177, 6);

            tsmiAdd.Image = Resources.add_person;
            tsmiAdd.Name = "tsmiAdd";
            tsmiAdd.ShortcutKeys = Keys.Control | Keys.N;
            tsmiAdd.Size = new Size(180, 22);
            tsmiAdd.Text = "Add New User";
            tsmiAdd.Click += tsmiAdd_Click;

            tsmiRefresh.Image = Resources.refresh;
            tsmiRefresh.Name = "tsmiRefresh";
            tsmiRefresh.ShortcutKeys = Keys.F5;
            tsmiRefresh.Size = new Size(180, 22);
            tsmiRefresh.Text = "Refresh";
            tsmiRefresh.Click += tsmiRefresh_Click;

            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(pnlActionsBar);
            pnlTopBar.Controls.Add(UsersSearch);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1120, 112);
            pnlTopBar.TabIndex = 0;

            UsersSearch.BackColor = Color.Transparent;
            UsersSearch.Dock = DockStyle.Top;
            UsersSearch.Location = new Point(0, 0);
            UsersSearch.Margin = new Padding(0);
            UsersSearch.MinimumSize = new Size(620, 68);
            UsersSearch.Name = "UsersSearch";
            UsersSearch.Size = new Size(1120, 68);
            UsersSearch.TabIndex = 0;
            UsersSearch.OnFilterChanged += UsersSearch_OnFilterChanged;

            pnlActionsBar.BackColor = Color.White;
            pnlActionsBar.Controls.Add(btnAddUser);
            pnlActionsBar.Controls.Add(btnEditUser);
            pnlActionsBar.Controls.Add(btnDeleteUser);
            pnlActionsBar.Controls.Add(btnViewDetails);
            pnlActionsBar.Controls.Add(btnRefresh);
            pnlActionsBar.Controls.Add(lblRecordCount);
            pnlActionsBar.Dock = DockStyle.Bottom;
            pnlActionsBar.Location = new Point(0, 68);
            pnlActionsBar.Name = "pnlActionsBar";
            pnlActionsBar.Padding = new Padding(12, 6, 12, 6);
            pnlActionsBar.Size = new Size(1120, 44);
            pnlActionsBar.TabIndex = 1;

            btnAddUser.BackColor = Color.White;
            btnAddUser.BackgroundImage = Resources.add_person;
            btnAddUser.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddUser.Cursor = Cursors.Hand;
            btnAddUser.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnAddUser.FlatAppearance.BorderSize = 1;
            btnAddUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnAddUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Location = new Point(12, 6);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(32, 32);
            btnAddUser.TabIndex = 0;
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;

            btnEditUser.BackColor = Color.White;
            btnEditUser.BackgroundImage = Resources.edit_person;
            btnEditUser.BackgroundImageLayout = ImageLayout.Zoom;
            btnEditUser.Cursor = Cursors.Hand;
            btnEditUser.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnEditUser.FlatAppearance.BorderSize = 1;
            btnEditUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnEditUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnEditUser.FlatStyle = FlatStyle.Flat;
            btnEditUser.Location = new Point(50, 6);
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(32, 32);
            btnEditUser.TabIndex = 1;
            btnEditUser.UseVisualStyleBackColor = false;
            btnEditUser.Click += btnEditUser_Click;

            btnDeleteUser.BackColor = Color.White;
            btnDeleteUser.BackgroundImage = Resources.bin;
            btnDeleteUser.BackgroundImageLayout = ImageLayout.Zoom;
            btnDeleteUser.Cursor = Cursors.Hand;
            btnDeleteUser.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnDeleteUser.FlatAppearance.BorderSize = 1;
            btnDeleteUser.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDeleteUser.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.Location = new Point(88, 6);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(32, 32);
            btnDeleteUser.TabIndex = 2;
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += btnDeleteUser_Click;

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
            toolTip.SetToolTip(btnAddUser, "Add New User");
            toolTip.SetToolTip(btnEditUser, "Edit User");
            toolTip.SetToolTip(btnDeleteUser, "Delete User");
            toolTip.SetToolTip(btnViewDetails, "Show Details");
            toolTip.SetToolTip(btnRefresh, "Refresh");
            toolTip.SetToolTip(btnClearSearch, "Clear Filter");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 720);
            Controls.Add(pnlMain);
            MinimumSize = new Size(950, 600);
            Name = "FrmUsersManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users Management";
            Load += FrmUsersManagement_Load;
            pnlMain.ResumeLayout(false);
            pnlEmptyState.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            cmsRowActions.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlActionsBar.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}