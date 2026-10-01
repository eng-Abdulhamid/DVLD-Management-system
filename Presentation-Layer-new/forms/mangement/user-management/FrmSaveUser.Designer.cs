using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmSaveUser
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
        private TabPage tpLoginInfo;
        private Label lblTitleUserID;
        private Label lblUserID;
        private Label lblTitleUserName;
        private TextBox txtUserName;
        private Label lblTitlePassword;
        private TextBox txtPassword;
        private Label lblTitleConfirmPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPassword;
        private CheckBox chkIsActive;
        private LinkLabel lnkChangePassword;
        private Panel pnlRequirements;
        private Label lblRequirementsTitle;
        private Label lblReqLength;
        private Label lblReqUpper;
        private Label lblReqLower;
        private Label lblReqDigit;
        private Label lblReqSymbol;
        private Label lblReqMatch;
        private Button btnPrev;
        private Button btnSave;
        private Button btnCancel;
        private ToolTip toolTip;
        private ErrorProvider errorProvider;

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
            tpLoginInfo = new TabPage();
            lblTitleUserID = new Label();
            lblUserID = new Label();
            lblTitleUserName = new Label();
            txtUserName = new TextBox();
            lblTitlePassword = new Label();
            txtPassword = new TextBox();
            lblTitleConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            chkIsActive = new CheckBox();
            lnkChangePassword = new LinkLabel();
            pnlRequirements = new Panel();
            lblRequirementsTitle = new Label();
            lblReqLength = new Label();
            lblReqUpper = new Label();
            lblReqLower = new Label();
            lblReqDigit = new Label();
            lblReqSymbol = new Label();
            lblReqMatch = new Label();
            btnPrev = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            toolTip = new ToolTip(components);
            errorProvider = new ErrorProvider(components);
            tcWizard.SuspendLayout();
            tpPersonSelection.SuspendLayout();
            gbSearchFilter.SuspendLayout();
            tpLoginInfo.SuspendLayout();
            pnlRequirements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            tcWizard.Controls.Add(tpPersonSelection);
            tcWizard.Controls.Add(tpLoginInfo);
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

            tpLoginInfo.BackColor = Color.White;
            tpLoginInfo.Controls.Add(lblTitleUserID);
            tpLoginInfo.Controls.Add(lblUserID);
            tpLoginInfo.Controls.Add(lblTitleUserName);
            tpLoginInfo.Controls.Add(txtUserName);
            tpLoginInfo.Controls.Add(lblTitlePassword);
            tpLoginInfo.Controls.Add(txtPassword);
            tpLoginInfo.Controls.Add(lblTitleConfirmPassword);
            tpLoginInfo.Controls.Add(txtConfirmPassword);
            tpLoginInfo.Controls.Add(chkShowPassword);
            tpLoginInfo.Controls.Add(chkIsActive);
            tpLoginInfo.Controls.Add(lnkChangePassword);
            tpLoginInfo.Controls.Add(pnlRequirements);
            tpLoginInfo.Controls.Add(btnPrev);
            tpLoginInfo.Location = new Point(4, 26);
            tpLoginInfo.Name = "tpLoginInfo";
            tpLoginInfo.Padding = new Padding(12);
            tpLoginInfo.Size = new Size(820, 406);
            tpLoginInfo.TabIndex = 1;
            tpLoginInfo.Text = "2. Login Credentials";

            lblTitleUserID.AutoSize = true;
            lblTitleUserID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitleUserID.ForeColor = Color.FromArgb(71, 85, 105);
            lblTitleUserID.Location = new Point(30, 25);
            lblTitleUserID.Name = "lblTitleUserID";
            lblTitleUserID.Size = new Size(55, 17);
            lblTitleUserID.TabIndex = 0;
            lblTitleUserID.Text = "User ID:";

            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblUserID.ForeColor = Color.FromArgb(15, 23, 42);
            lblUserID.Location = new Point(160, 25);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(99, 17);
            lblUserID.TabIndex = 1;
            lblUserID.Text = "Auto Assigned";

            lblTitleUserName.AutoSize = true;
            lblTitleUserName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitleUserName.ForeColor = Color.FromArgb(71, 85, 105);
            lblTitleUserName.Location = new Point(30, 65);
            lblTitleUserName.Name = "lblTitleUserName";
            lblTitleUserName.Size = new Size(72, 17);
            lblTitleUserName.TabIndex = 2;
            lblTitleUserName.Text = "Username:";

            txtUserName.BorderStyle = BorderStyle.FixedSingle;
            txtUserName.Font = new Font("Segoe UI", 9.5F);
            txtUserName.Location = new Point(30, 88);
            txtUserName.MaxLength = 30;
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(340, 24);
            txtUserName.TabIndex = 3;
            txtUserName.TextChanged += txtUserName_TextChanged;

            lblTitlePassword.AutoSize = true;
            lblTitlePassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitlePassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblTitlePassword.Location = new Point(30, 125);
            lblTitlePassword.Name = "lblTitlePassword";
            lblTitlePassword.Size = new Size(69, 17);
            lblTitlePassword.TabIndex = 4;
            lblTitlePassword.Text = "Password:";

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 9.5F);
            txtPassword.Location = new Point(30, 148);
            txtPassword.MaxLength = 50;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '•';
            txtPassword.Size = new Size(340, 24);
            txtPassword.TabIndex = 5;
            txtPassword.TextChanged += txtPassword_TextChanged;

            lblTitleConfirmPassword.AutoSize = true;
            lblTitleConfirmPassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblTitleConfirmPassword.ForeColor = Color.FromArgb(71, 85, 105);
            lblTitleConfirmPassword.Location = new Point(30, 185);
            lblTitleConfirmPassword.Name = "lblTitleConfirmPassword";
            lblTitleConfirmPassword.Size = new Size(121, 17);
            lblTitleConfirmPassword.TabIndex = 6;
            lblTitleConfirmPassword.Text = "Confirm Password:";

            txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmPassword.Font = new Font("Segoe UI", 9.5F);
            txtConfirmPassword.Location = new Point(30, 208);
            txtConfirmPassword.MaxLength = 50;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '•';
            txtConfirmPassword.Size = new Size(340, 24);
            txtConfirmPassword.TabIndex = 7;
            txtConfirmPassword.TextChanged += txtConfirmPassword_TextChanged;

            chkShowPassword.AutoSize = true;
            chkShowPassword.Cursor = Cursors.Hand;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
            chkShowPassword.Location = new Point(30, 245);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(113, 19);
            chkShowPassword.TabIndex = 8;
            chkShowPassword.Text = "Show Passwords";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            chkIsActive.ForeColor = Color.FromArgb(15, 23, 42);
            chkIsActive.Location = new Point(30, 275);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(78, 21);
            chkIsActive.TabIndex = 9;
            chkIsActive.Text = "Is Active";
            chkIsActive.UseVisualStyleBackColor = true;

            lnkChangePassword.AutoSize = true;
            lnkChangePassword.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lnkChangePassword.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkChangePassword.LinkColor = Color.FromArgb(79, 70, 229);
            lnkChangePassword.Location = new Point(30, 135);
            lnkChangePassword.Name = "lnkChangePassword";
            lnkChangePassword.Size = new Size(116, 17);
            lnkChangePassword.TabIndex = 10;
            lnkChangePassword.TabStop = true;
            lnkChangePassword.Text = "Change Password";
            lnkChangePassword.Visible = false;
            lnkChangePassword.LinkClicked += lnkChangePassword_LinkClicked;

            pnlRequirements.BackColor = Color.FromArgb(248, 250, 252);
            pnlRequirements.BorderStyle = BorderStyle.FixedSingle;
            pnlRequirements.Controls.Add(lblRequirementsTitle);
            pnlRequirements.Controls.Add(lblReqLength);
            pnlRequirements.Controls.Add(lblReqUpper);
            pnlRequirements.Controls.Add(lblReqLower);
            pnlRequirements.Controls.Add(lblReqDigit);
            pnlRequirements.Controls.Add(lblReqSymbol);
            pnlRequirements.Controls.Add(lblReqMatch);
            pnlRequirements.Location = new Point(410, 88);
            pnlRequirements.Name = "pnlRequirements";
            pnlRequirements.Size = new Size(380, 180);
            pnlRequirements.TabIndex = 11;

            lblRequirementsTitle.AutoSize = true;
            lblRequirementsTitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblRequirementsTitle.ForeColor = Color.FromArgb(71, 85, 105);
            lblRequirementsTitle.Location = new Point(14, 10);
            lblRequirementsTitle.Name = "lblRequirementsTitle";
            lblRequirementsTitle.Size = new Size(134, 15);
            lblRequirementsTitle.TabIndex = 0;
            lblRequirementsTitle.Text = "Password Requirements:";

            lblReqLength.AutoSize = true;
            lblReqLength.Font = new Font("Segoe UI", 8.5F);
            lblReqLength.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqLength.Location = new Point(14, 34);
            lblReqLength.Name = "lblReqLength";
            lblReqLength.Size = new Size(133, 15);
            lblReqLength.TabIndex = 1;
            lblReqLength.Text = "✖ At least 8 characters";

            lblReqUpper.AutoSize = true;
            lblReqUpper.Font = new Font("Segoe UI", 8.5F);
            lblReqUpper.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqUpper.Location = new Point(14, 56);
            lblReqUpper.Name = "lblReqUpper";
            lblReqUpper.Size = new Size(207, 15);
            lblReqUpper.TabIndex = 2;
            lblReqUpper.Text = "✖ At least one uppercase letter (A-Z)";

            lblReqLower.AutoSize = true;
            lblReqLower.Font = new Font("Segoe UI", 8.5F);
            lblReqLower.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqLower.Location = new Point(14, 78);
            lblReqLower.Name = "lblReqLower";
            lblReqLower.Size = new Size(205, 15);
            lblReqLower.TabIndex = 3;
            lblReqLower.Text = "✖ At least one lowercase letter (a-z)";

            lblReqDigit.AutoSize = true;
            lblReqDigit.Font = new Font("Segoe UI", 8.5F);
            lblReqDigit.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqDigit.Location = new Point(14, 100);
            lblReqDigit.Name = "lblReqDigit";
            lblReqDigit.Size = new Size(164, 15);
            lblReqDigit.TabIndex = 4;
            lblReqDigit.Text = "✖ At least one number (0-9)";

            lblReqSymbol.AutoSize = true;
            lblReqSymbol.Font = new Font("Segoe UI", 8.5F);
            lblReqSymbol.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqSymbol.Location = new Point(14, 122);
            lblReqSymbol.Name = "lblReqSymbol";
            lblReqSymbol.Size = new Size(211, 15);
            lblReqSymbol.TabIndex = 5;
            lblReqSymbol.Text = "✖ At least one special character (!@#$)";

            lblReqMatch.AutoSize = true;
            lblReqMatch.Font = new Font("Segoe UI", 8.5F);
            lblReqMatch.ForeColor = Color.FromArgb(239, 68, 68);
            lblReqMatch.Location = new Point(14, 144);
            lblReqMatch.Name = "lblReqMatch";
            lblReqMatch.Size = new Size(107, 15);
            lblReqMatch.TabIndex = 6;
            lblReqMatch.Text = "✖ Passwords match";

            btnPrev.BackColor = Color.White;
            btnPrev.Cursor = Cursors.Hand;
            btnPrev.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnPrev.FlatAppearance.BorderSize = 1;
            btnPrev.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnPrev.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnPrev.ForeColor = Color.FromArgb(71, 85, 105);
            btnPrev.Location = new Point(30, 355);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(100, 34);
            btnPrev.TabIndex = 12;
            btnPrev.Text = "< Previous";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;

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
            toolTip.SetToolTip(btnSave, "Commit and save user credentials");
            toolTip.SetToolTip(btnCancel, "Discard and close window");

            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;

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
            Name = "FrmSaveUser";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Save User";
            Load += FrmSaveUser_Load;
            tcWizard.ResumeLayout(false);
            tpPersonSelection.ResumeLayout(false);
            tpPersonSelection.PerformLayout();
            gbSearchFilter.ResumeLayout(false);
            gbSearchFilter.PerformLayout();
            tpLoginInfo.ResumeLayout(false);
            tpLoginInfo.PerformLayout();
            pnlRequirements.ResumeLayout(false);
            pnlRequirements.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }
    }
}