using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmSaveDriver
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tcWizard;
        private TabPage tpPersonSelection;
        private GroupBox gbSearchFilter;
        private Label lblSearchNationalNo;
        private TextBox txtSearchNationalNo;
        private Button btnSearchPerson;
        private Button btnSelectPerson;
        private Button btnAddNewPerson;
        private CtrlPersonCard ctrlPersonCard;
        private LinkLabel lnkEditPerson;
        private Button btnNext;
        private TabPage tpDriverConfirmation;
        private Label lblConfirmTitle;
        private Label lblPersonIdHeader;
        private Label lblPersonIdValue;
        private Label lblPersonNameHeader;
        private Label lblConfirmPersonName;
        private Label lblCreatedDateHeader;
        private Label lblCreatedDateValue;
        private Label lblCreatedByHeader;
        private Label lblCreatedByValue;
        private Button btnBack;
        private Button btnSave;
        private Button btnCancel;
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
            tcWizard = new TabControl();
            tpPersonSelection = new TabPage();
            gbSearchFilter = new GroupBox();
            lblSearchNationalNo = new Label();
            txtSearchNationalNo = new TextBox();
            btnSearchPerson = new Button();
            btnSelectPerson = new Button();
            btnAddNewPerson = new Button();
            ctrlPersonCard = new CtrlPersonCard();
            lnkEditPerson = new LinkLabel();
            btnNext = new Button();
            tpDriverConfirmation = new TabPage();
            lblConfirmTitle = new Label();
            lblPersonIdHeader = new Label();
            lblPersonIdValue = new Label();
            lblPersonNameHeader = new Label();
            lblConfirmPersonName = new Label();
            lblCreatedDateHeader = new Label();
            lblCreatedDateValue = new Label();
            lblCreatedByHeader = new Label();
            lblCreatedByValue = new Label();
            btnBack = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            toolTip = new ToolTip(components);
            tcWizard.SuspendLayout();
            tpPersonSelection.SuspendLayout();
            gbSearchFilter.SuspendLayout();
            tpDriverConfirmation.SuspendLayout();
            SuspendLayout();

            tcWizard.Controls.Add(tpPersonSelection);
            tcWizard.Controls.Add(tpDriverConfirmation);
            tcWizard.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tcWizard.Location = new Point(16, 16);
            tcWizard.Name = "tcWizard";
            tcWizard.SelectedIndex = 0;
            tcWizard.Size = new Size(828, 436);
            tcWizard.TabIndex = 0;

            tpPersonSelection.BackColor = Color.White;
            tpPersonSelection.Controls.Add(gbSearchFilter);
            tpPersonSelection.Controls.Add(ctrlPersonCard);
            tpPersonSelection.Controls.Add(lnkEditPerson);
            tpPersonSelection.Controls.Add(btnNext);
            tpPersonSelection.Location = new Point(4, 26);
            tpPersonSelection.Name = "tpPersonSelection";
            tpPersonSelection.Padding = new Padding(12);
            tpPersonSelection.Size = new Size(820, 406);
            tpPersonSelection.TabIndex = 0;
            tpPersonSelection.Text = "1. Person Selection";

            gbSearchFilter.Controls.Add(lblSearchNationalNo);
            gbSearchFilter.Controls.Add(txtSearchNationalNo);
            gbSearchFilter.Controls.Add(btnSearchPerson);
            gbSearchFilter.Controls.Add(btnSelectPerson);
            gbSearchFilter.Controls.Add(btnAddNewPerson);
            gbSearchFilter.ForeColor = Color.FromArgb(71, 85, 105);
            gbSearchFilter.Location = new Point(12, 8);
            gbSearchFilter.Name = "gbSearchFilter";
            gbSearchFilter.Size = new Size(796, 68);
            gbSearchFilter.TabIndex = 0;
            gbSearchFilter.TabStop = false;
            gbSearchFilter.Text = "Filter / Search Person";

            lblSearchNationalNo.AutoSize = true;
            lblSearchNationalNo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblSearchNationalNo.Location = new Point(16, 28);
            lblSearchNationalNo.Name = "lblSearchNationalNo";
            lblSearchNationalNo.Size = new Size(83, 17);
            lblSearchNationalNo.TabIndex = 0;
            lblSearchNationalNo.Text = "National No:";

            txtSearchNationalNo.BorderStyle = BorderStyle.FixedSingle;
            txtSearchNationalNo.Font = new Font("Segoe UI", 9.5F);
            txtSearchNationalNo.Location = new Point(105, 26);
            txtSearchNationalNo.MaxLength = 50;
            txtSearchNationalNo.Name = "txtSearchNationalNo";
            txtSearchNationalNo.Size = new Size(180, 24);
            txtSearchNationalNo.TabIndex = 1;
            txtSearchNationalNo.KeyDown += txtSearchNationalNo_KeyDown;

            btnSearchPerson.BackColor = Color.White;
            btnSearchPerson.BackgroundImage = Properties.Resources.search;
            btnSearchPerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnSearchPerson.Cursor = Cursors.Hand;
            btnSearchPerson.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSearchPerson.FlatAppearance.BorderSize = 1;
            btnSearchPerson.FlatStyle = FlatStyle.Flat;
            btnSearchPerson.Location = new Point(295, 24);
            btnSearchPerson.Name = "btnSearchPerson";
            btnSearchPerson.Size = new Size(32, 28);
            btnSearchPerson.TabIndex = 2;
            btnSearchPerson.UseVisualStyleBackColor = false;
            btnSearchPerson.Click += btnSearchPerson_Click;

            btnSelectPerson.BackColor = Color.White;
            btnSelectPerson.BackgroundImage = Properties.Resources.SelectPerson;
            btnSelectPerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnSelectPerson.Cursor = Cursors.Hand;
            btnSelectPerson.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnSelectPerson.FlatAppearance.BorderSize = 1;
            btnSelectPerson.FlatStyle = FlatStyle.Flat;
            btnSelectPerson.Location = new Point(716, 24);
            btnSelectPerson.Name = "btnSelectPerson";
            btnSelectPerson.Size = new Size(32, 28);
            btnSelectPerson.TabIndex = 3;
            btnSelectPerson.UseVisualStyleBackColor = false;
            btnSelectPerson.Click += btnSelectPerson_Click;

            btnAddNewPerson.BackColor = Color.White;
            btnAddNewPerson.BackgroundImage = Properties.Resources.add_person;
            btnAddNewPerson.BackgroundImageLayout = ImageLayout.Zoom;
            btnAddNewPerson.Cursor = Cursors.Hand;
            btnAddNewPerson.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnAddNewPerson.FlatAppearance.BorderSize = 1;
            btnAddNewPerson.FlatStyle = FlatStyle.Flat;
            btnAddNewPerson.Location = new Point(754, 24);
            btnAddNewPerson.Name = "btnAddNewPerson";
            btnAddNewPerson.Size = new Size(32, 28);
            btnAddNewPerson.TabIndex = 4;
            btnAddNewPerson.UseVisualStyleBackColor = false;
            btnAddNewPerson.Click += btnAddNewPerson_Click;

            ctrlPersonCard.BackColor = Color.White;
            ctrlPersonCard.Location = new Point(12, 82);
            ctrlPersonCard.MinimumSize = new Size(780, 270);
            ctrlPersonCard.Name = "ctrlPersonCard";
            ctrlPersonCard.Size = new Size(796, 272);
            ctrlPersonCard.TabIndex = 1;

            lnkEditPerson.AutoSize = true;
            lnkEditPerson.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lnkEditPerson.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkEditPerson.LinkColor = Color.FromArgb(79, 70, 229);
            lnkEditPerson.Location = new Point(16, 368);
            lnkEditPerson.Name = "lnkEditPerson";
            lnkEditPerson.Size = new Size(105, 17);
            lnkEditPerson.TabIndex = 2;
            lnkEditPerson.TabStop = true;
            lnkEditPerson.Text = "Edit Person Info";
            lnkEditPerson.Visible = false;
            lnkEditPerson.LinkClicked += lnkEditPerson_LinkClicked;

            btnNext.BackColor = Color.White;
            btnNext.Cursor = Cursors.Hand;
            btnNext.Enabled = false;
            btnNext.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnNext.FlatAppearance.BorderSize = 1;
            btnNext.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnNext.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnNext.ForeColor = Color.FromArgb(71, 85, 105);
            btnNext.Location = new Point(708, 360);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 34);
            btnNext.TabIndex = 3;
            btnNext.Text = "Next >";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;

            tpDriverConfirmation.BackColor = Color.White;
            tpDriverConfirmation.Controls.Add(lblConfirmTitle);
            tpDriverConfirmation.Controls.Add(lblPersonIdHeader);
            tpDriverConfirmation.Controls.Add(lblPersonIdValue);
            tpDriverConfirmation.Controls.Add(lblPersonNameHeader);
            tpDriverConfirmation.Controls.Add(lblConfirmPersonName);
            tpDriverConfirmation.Controls.Add(lblCreatedDateHeader);
            tpDriverConfirmation.Controls.Add(lblCreatedDateValue);
            tpDriverConfirmation.Controls.Add(lblCreatedByHeader);
            tpDriverConfirmation.Controls.Add(lblCreatedByValue);
            tpDriverConfirmation.Controls.Add(btnBack);
            tpDriverConfirmation.Location = new Point(4, 26);
            tpDriverConfirmation.Name = "tpDriverConfirmation";
            tpDriverConfirmation.Padding = new Padding(24);
            tpDriverConfirmation.Size = new Size(820, 406);
            tpDriverConfirmation.TabIndex = 1;
            tpDriverConfirmation.Text = "2. Driver Confirmation";

            lblConfirmTitle.AutoSize = true;
            lblConfirmTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblConfirmTitle.ForeColor = Color.FromArgb(15, 23, 42);
            lblConfirmTitle.Location = new Point(30, 25);
            lblConfirmTitle.Name = "lblConfirmTitle";
            lblConfirmTitle.Size = new Size(196, 21);
            lblConfirmTitle.TabIndex = 0;
            lblConfirmTitle.Text = "Confirm Driver Creation";

            lblPersonIdHeader.AutoSize = true;
            lblPersonIdHeader.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPersonIdHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonIdHeader.Location = new Point(30, 75);
            lblPersonIdHeader.Name = "lblPersonIdHeader";
            lblPersonIdHeader.Size = new Size(70, 17);
            lblPersonIdHeader.TabIndex = 1;
            lblPersonIdHeader.Text = "Person ID:";

            lblPersonIdValue.AutoSize = true;
            lblPersonIdValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPersonIdValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblPersonIdValue.Location = new Point(160, 75);
            lblPersonIdValue.Name = "lblPersonIdValue";
            lblPersonIdValue.Size = new Size(33, 17);
            lblPersonIdValue.TabIndex = 2;
            lblPersonIdValue.Text = "N/A";

            lblPersonNameHeader.AutoSize = true;
            lblPersonNameHeader.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblPersonNameHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblPersonNameHeader.Location = new Point(30, 115);
            lblPersonNameHeader.Name = "lblPersonNameHeader";
            lblPersonNameHeader.Size = new Size(107, 17);
            lblPersonNameHeader.TabIndex = 3;
            lblPersonNameHeader.Text = "Selected Person:";

            lblConfirmPersonName.AutoSize = true;
            lblConfirmPersonName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblConfirmPersonName.ForeColor = Color.FromArgb(79, 70, 229);
            lblConfirmPersonName.Location = new Point(160, 115);
            lblConfirmPersonName.Name = "lblConfirmPersonName";
            lblConfirmPersonName.Size = new Size(78, 17);
            lblConfirmPersonName.TabIndex = 4;
            lblConfirmPersonName.Text = "[Unknown]";

            lblCreatedDateHeader.AutoSize = true;
            lblCreatedDateHeader.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCreatedDateHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblCreatedDateHeader.Location = new Point(30, 155);
            lblCreatedDateHeader.Name = "lblCreatedDateHeader";
            lblCreatedDateHeader.Size = new Size(94, 17);
            lblCreatedDateHeader.TabIndex = 5;
            lblCreatedDateHeader.Text = "Creation Date:";

            lblCreatedDateValue.AutoSize = true;
            lblCreatedDateValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCreatedDateValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCreatedDateValue.Location = new Point(160, 155);
            lblCreatedDateValue.Name = "lblCreatedDateValue";
            lblCreatedDateValue.Size = new Size(33, 17);
            lblCreatedDateValue.TabIndex = 6;
            lblCreatedDateValue.Text = "N/A";

            lblCreatedByHeader.AutoSize = true;
            lblCreatedByHeader.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblCreatedByHeader.ForeColor = Color.FromArgb(100, 116, 139);
            lblCreatedByHeader.Location = new Point(30, 195);
            lblCreatedByHeader.Name = "lblCreatedByHeader";
            lblCreatedByHeader.Size = new Size(77, 17);
            lblCreatedByHeader.TabIndex = 7;
            lblCreatedByHeader.Text = "Created By:";

            lblCreatedByValue.AutoSize = true;
            lblCreatedByValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCreatedByValue.ForeColor = Color.FromArgb(15, 23, 42);
            lblCreatedByValue.Location = new Point(160, 195);
            lblCreatedByValue.Name = "lblCreatedByValue";
            lblCreatedByValue.Size = new Size(51, 17);
            lblCreatedByValue.TabIndex = 8;
            lblCreatedByValue.Text = "System";

            btnBack.BackColor = Color.White;
            btnBack.Cursor = Cursors.Hand;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnBack.ForeColor = Color.FromArgb(71, 85, 105);
            btnBack.Location = new Point(30, 355);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 34);
            btnBack.TabIndex = 9;
            btnBack.Text = "< Previous";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;

            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.Cursor = Cursors.Hand;
            btnSave.Enabled = false;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(608, 464);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(730, 464);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            toolTip.SetToolTip(btnSearchPerson, "Search for a person using National No.");
            toolTip.SetToolTip(btnSelectPerson, "Select a person from the list");
            toolTip.SetToolTip(btnAddNewPerson, "Add a new person record");
            toolTip.SetToolTip(btnSave, "Save and register driver");
            toolTip.SetToolTip(btnCancel, "Discard and close window");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(860, 518);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(tcWizard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(860, 518);
            Name = "FrmSaveDriver";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Driver";
            Load += FrmSaveDriver_Load;
            tcWizard.ResumeLayout(false);
            tpPersonSelection.ResumeLayout(false);
            tpPersonSelection.PerformLayout();
            gbSearchFilter.ResumeLayout(false);
            gbSearchFilter.PerformLayout();
            tpDriverConfirmation.ResumeLayout(false);
            tpDriverConfirmation.PerformLayout();
            ResumeLayout(false);
        }
    }
}