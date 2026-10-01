using System.Drawing;
using System.Windows.Forms;
using DVLD.PL.Properties;

namespace DVLD.PL
{
    partial class FrmPeopleManagement
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlMain;
        private Panel pnlTopBar;
        private CtrlPeopleSearch PeopleSearch;
        private Panel pnlActionsBar;
        private Button btnAddPerson;
        private Button btnEditPerson;
        private Button btnDeletePerson;
        private Button btnViewDetails;
        private Button btnRefresh;
        private Button btnSelect;
        private Label lblRecordCount;
        private DataGridView dgvPeople;
        private DataGridViewTextBoxColumn colPersonID;
        private DataGridViewTextBoxColumn colNationalNo;
        private DataGridViewTextBoxColumn colFullName;
        private DataGridViewTextBoxColumn colDateOfBirth;
        private DataGridViewTextBoxColumn colGender;
        private DataGridViewTextBoxColumn colNationality;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colEmail;
        private Panel pnlEmptyState;
        private Label lblEmptyMessage;
        private Button btnClearSearch;
        private ContextMenuStrip cmsRowActions;
        private ToolStripMenuItem tsmiSelect;
        private ToolStripSeparator tsmiSeparator1;
        private ToolStripMenuItem tsmiDetails;
        private ToolStripSeparator tsmiSeparator2;
        private ToolStripMenuItem tsmiEdit;
        private ToolStripMenuItem tsmiDelete;
        private ToolStripSeparator tsmiSeparator3;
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
            dgvPeople = new DataGridView();
            colPersonID = new DataGridViewTextBoxColumn();
            colNationalNo = new DataGridViewTextBoxColumn();
            colFullName = new DataGridViewTextBoxColumn();
            colDateOfBirth = new DataGridViewTextBoxColumn();
            colGender = new DataGridViewTextBoxColumn();
            colNationality = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colEmail = new DataGridViewTextBoxColumn();
            cmsRowActions = new ContextMenuStrip(components);
            tsmiSelect = new ToolStripMenuItem();
            tsmiSeparator1 = new ToolStripSeparator();
            tsmiDetails = new ToolStripMenuItem();
            tsmiSeparator2 = new ToolStripSeparator();
            tsmiEdit = new ToolStripMenuItem();
            tsmiDelete = new ToolStripMenuItem();
            tsmiSeparator3 = new ToolStripSeparator();
            tsmiAdd = new ToolStripMenuItem();
            tsmiRefresh = new ToolStripMenuItem();
            pnlTopBar = new Panel();
            pnlActionsBar = new Panel();
            btnAddPerson = new Button();
            btnEditPerson = new Button();
            btnDeletePerson = new Button();
            btnViewDetails = new Button();
            btnRefresh = new Button();
            btnSelect = new Button();
            lblRecordCount = new Label();
            PeopleSearch = new CtrlPeopleSearch();
            toolTip = new ToolTip(components);
            pnlMain.SuspendLayout();
            pnlEmptyState.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPeople).BeginInit();
            cmsRowActions.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlActionsBar.SuspendLayout();
            SuspendLayout();

            pnlMain.BackColor = Color.FromArgb(248, 250, 252);
            pnlMain.Controls.Add(pnlEmptyState);
            pnlMain.Controls.Add(dgvPeople);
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
            lblEmptyMessage.Text = "No people records found.";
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

            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.AllowUserToResizeRows = false;
            dgvPeople.BackgroundColor = Color.White;
            dgvPeople.BorderStyle = BorderStyle.None;
            dgvPeople.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPeople.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(71, 85, 105);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvPeople.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvPeople.ColumnHeadersHeight = 38;
            dgvPeople.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPeople.Columns.AddRange(new DataGridViewColumn[] {
                colPersonID,
                colNationalNo,
                colFullName,
                colDateOfBirth,
                colGender,
                colNationality,
                colPhone,
                colEmail
            });
            dgvPeople.ContextMenuStrip = cmsRowActions;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 23, 42);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvPeople.DefaultCellStyle = dataGridViewCellStyle2;
            dgvPeople.Dock = DockStyle.Fill;
            dgvPeople.EnableHeadersVisualStyles = false;
            dgvPeople.GridColor = Color.FromArgb(241, 245, 249);
            dgvPeople.Location = new Point(0, 112);
            dgvPeople.MultiSelect = false;
            dgvPeople.Name = "dgvPeople";
            dgvPeople.ReadOnly = true;
            dgvPeople.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(238, 242, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(67, 56, 202);
            dgvPeople.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvPeople.RowTemplate.Height = 34;
            dgvPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeople.Size = new Size(1120, 608);
            dgvPeople.TabIndex = 1;
            dgvPeople.CellDoubleClick += dgvPeople_CellDoubleClick;
            dgvPeople.SelectionChanged += dgvPeople_SelectionChanged;
            dgvPeople.MouseDown += dgvPeople_MouseDown;

            colPersonID.DataPropertyName = "PersonID";
            colPersonID.HeaderText = "ID";
            colPersonID.Name = "colPersonID";
            colPersonID.ReadOnly = true;
            colPersonID.Width = 70;

            colNationalNo.DataPropertyName = "NationalNo";
            colNationalNo.HeaderText = "National No";
            colNationalNo.Name = "colNationalNo";
            colNationalNo.ReadOnly = true;
            colNationalNo.Width = 110;

            colFullName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFullName.DataPropertyName = "FullName";
            colFullName.HeaderText = "Full Name";
            colFullName.Name = "colFullName";
            colFullName.ReadOnly = true;

            colDateOfBirth.DataPropertyName = "DateOfBirth";
            colDateOfBirth.HeaderText = "Birth Date";
            colDateOfBirth.Name = "colDateOfBirth";
            colDateOfBirth.ReadOnly = true;
            colDateOfBirth.Width = 110;

            colGender.DataPropertyName = "Gender";
            colGender.HeaderText = "Gender";
            colGender.Name = "colGender";
            colGender.ReadOnly = true;
            colGender.Width = 80;

            colNationality.DataPropertyName = "CountryName";
            colNationality.HeaderText = "Nationality";
            colNationality.Name = "colNationality";
            colNationality.ReadOnly = true;
            colNationality.Width = 130;

            colPhone.DataPropertyName = "Phone";
            colPhone.HeaderText = "Phone";
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.Width = 120;

            colEmail.DataPropertyName = "Email";
            colEmail.HeaderText = "Email";
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;
            colEmail.Width = 180;

            cmsRowActions.Font = new Font("Segoe UI", 9.5F);
            cmsRowActions.Items.AddRange(new ToolStripItem[] {
                tsmiSelect,
                tsmiSeparator1,
                tsmiDetails,
                tsmiSeparator2,
                tsmiEdit,
                tsmiDelete,
                tsmiSeparator3,
                tsmiAdd,
                tsmiRefresh
            });
            cmsRowActions.Name = "cmsRowActions";
            cmsRowActions.Size = new Size(181, 176);

            tsmiSelect.Image = Resources.has_found;
            tsmiSelect.Name = "tsmiSelect";
            tsmiSelect.Size = new Size(180, 22);
            tsmiSelect.Text = "Select Person";
            tsmiSelect.Click += tsmiSelect_Click;

            tsmiSeparator1.Name = "tsmiSeparator1";
            tsmiSeparator1.Size = new Size(177, 6);

            tsmiDetails.Image = Resources.details;
            tsmiDetails.Name = "tsmiDetails";
            tsmiDetails.Size = new Size(180, 22);
            tsmiDetails.Text = "Show Details";
            tsmiDetails.Click += tsmiDetails_Click;

            tsmiSeparator2.Name = "tsmiSeparator2";
            tsmiSeparator2.Size = new Size(177, 6);

            tsmiEdit.Image = Resources.edit_person;
            tsmiEdit.Name = "tsmiEdit";
            tsmiEdit.ShortcutKeys = Keys.Control | Keys.E;
            tsmiEdit.Size = new Size(180, 22);
            tsmiEdit.Text = "Edit Person";
            tsmiEdit.Click += tsmiEdit_Click;

            tsmiDelete.Image = Resources.bin;
            tsmiDelete.Name = "tsmiDelete";
            tsmiDelete.ShortcutKeys = Keys.Delete;
            tsmiDelete.Size = new Size(180, 22);
            tsmiDelete.Text = "Delete Person";
            tsmiDelete.Click += tsmiDelete_Click;

            tsmiSeparator3.Name = "tsmiSeparator3";
            tsmiSeparator3.Size = new Size(177, 6);

            tsmiAdd.Image = Resources.add_person;
            tsmiAdd.Name = "tsmiAdd";
            tsmiAdd.ShortcutKeys = Keys.Control | Keys.N;
            tsmiAdd.Size = new Size(180, 22);
            tsmiAdd.Text = "Add New Person";
            tsmiAdd.Click += tsmiAdd_Click;

            tsmiRefresh.Image = Resources.refresh;
            tsmiRefresh.Name = "tsmiRefresh";
            tsmiRefresh.ShortcutKeys = Keys.F5;
            tsmiRefresh.Size = new Size(180, 22);
            tsmiRefresh.Text = "Refresh";
            tsmiRefresh.Click += tsmiRefresh_Click;

            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(pnlActionsBar);
            pnlTopBar.Controls.Add(PeopleSearch);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1120, 112);
            pnlTopBar.TabIndex = 0;

            PeopleSearch.BackColor = Color.Transparent;
            PeopleSearch.Dock = DockStyle.Top;
            PeopleSearch.Location = new Point(0, 0);
            PeopleSearch.Margin = new Padding(0);
            PeopleSearch.MinimumSize = new Size(620, 68);
            PeopleSearch.Name = "PeopleSearch";
            PeopleSearch.Size = new Size(1120, 68);
            PeopleSearch.TabIndex = 0;
            PeopleSearch.OnSearchResultsReceived += PeopleSearch_OnSearchResultsReceived;
            PeopleSearch.OnTotalCountReceived += PeopleSearch_OnTotalCountReceived;

            pnlActionsBar.BackColor = Color.White;
            pnlActionsBar.Controls.Add(btnAddPerson);
            pnlActionsBar.Controls.Add(btnEditPerson);
            pnlActionsBar.Controls.Add(btnDeletePerson);
            pnlActionsBar.Controls.Add(btnViewDetails);
            pnlActionsBar.Controls.Add(btnRefresh);
            pnlActionsBar.Controls.Add(btnSelect);
            pnlActionsBar.Controls.Add(lblRecordCount);
            pnlActionsBar.Dock = DockStyle.Bottom;
            pnlActionsBar.Location = new Point(0, 68);
            pnlActionsBar.Name = "pnlActionsBar";
            pnlActionsBar.Padding = new Padding(12, 6, 12, 6);
            pnlActionsBar.Size = new Size(1120, 44);
            pnlActionsBar.TabIndex = 1;

            btnAddPerson.BackColor = Color.White;
            btnAddPerson.BackgroundImage = Resources.add_person;
            btnAddPerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddPerson.Cursor = Cursors.Hand;
            btnAddPerson.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnAddPerson.FlatAppearance.BorderSize = 1;
            btnAddPerson.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnAddPerson.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnAddPerson.FlatStyle = FlatStyle.Flat;
            btnAddPerson.Location = new Point(12, 6);
            btnAddPerson.Name = "btnAddPerson";
            btnAddPerson.Size = new Size(32, 32);
            btnAddPerson.TabIndex = 0;
            btnAddPerson.UseVisualStyleBackColor = false;
            btnAddPerson.Click += btnAddPerson_Click;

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

            btnDeletePerson.BackColor = Color.White;
            btnDeletePerson.BackgroundImage = Resources.bin;
            btnDeletePerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnDeletePerson.Cursor = Cursors.Hand;
            btnDeletePerson.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnDeletePerson.FlatAppearance.BorderSize = 1;
            btnDeletePerson.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDeletePerson.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnDeletePerson.FlatStyle = FlatStyle.Flat;
            btnDeletePerson.Location = new Point(88, 6);
            btnDeletePerson.Name = "btnDeletePerson";
            btnDeletePerson.Size = new Size(32, 32);
            btnDeletePerson.TabIndex = 2;
            btnDeletePerson.UseVisualStyleBackColor = false;
            btnDeletePerson.Click += btnDeletePerson_Click;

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

            btnSelect.BackColor = Color.White;
            btnSelect.BackgroundImage = Resources.has_found;
            btnSelect.BackgroundImageLayout = ImageLayout.Zoom;
            btnSelect.Cursor = Cursors.Hand;
            btnSelect.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnSelect.FlatAppearance.BorderSize = 1;
            btnSelect.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnSelect.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Location = new Point(202, 6);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(32, 32);
            btnSelect.TabIndex = 5;
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Visible = false;
            btnSelect.Click += btnSelect_Click;

            lblRecordCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRecordCount.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblRecordCount.ForeColor = Color.FromArgb(100, 116, 139);
            lblRecordCount.Location = new Point(948, 10);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(160, 24);
            lblRecordCount.TabIndex = 6;
            lblRecordCount.Text = "Records: 0";
            lblRecordCount.TextAlign = ContentAlignment.MiddleRight;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            toolTip.UseAnimation = true;
            toolTip.UseFading = true;
            toolTip.SetToolTip(btnAddPerson, "Add New Person");
            toolTip.SetToolTip(btnEditPerson, "Edit Person");
            toolTip.SetToolTip(btnDeletePerson, "Delete Person");
            toolTip.SetToolTip(btnViewDetails, "Show Details");
            toolTip.SetToolTip(btnRefresh, "Refresh");
            toolTip.SetToolTip(btnSelect, "Select Person");
            toolTip.SetToolTip(btnClearSearch, "Clear Filter");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 720);
            Controls.Add(pnlMain);
            MinimumSize = new Size(950, 600);
            Name = "frmPeopleManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "People Management";
            Load += frmPeopleManagement_Load;
            pnlMain.ResumeLayout(false);
            pnlEmptyState.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPeople).EndInit();
            cmsRowActions.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlActionsBar.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}