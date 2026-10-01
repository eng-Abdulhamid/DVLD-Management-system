using System.ComponentModel;

namespace DVLD.PL;

partial class FrmSetNewPassword
{
    private IContainer? components = null;
    private Label lblTitle;
    private Label lblSubtitle;
    private Label lblErrorMessage;
    private Label lblUserName;
    private TextBox txtUserName;
    private Button btnVerify;
    private Label lblCurrentPassword;
    private TextBox txtCurrentPassword;
    private Label lblNewPassword;
    private TextBox txtNewPassword;
    private Label lblConfirmPassword;
    private TextBox txtConfirmPassword;
    private Panel pnlRequirements;
    private Label lblRequirementsTitle;
    private Label lblReqLength;
    private Label lblReqUpper;
    private Label lblReqLower;
    private Label lblReqDigit;
    private Label lblReqSymbol;
    private Label lblReqMatch;
    private CheckBox chkShowPassword;
    private Button btnSave;
    private Button btnCancel;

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
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblErrorMessage = new Label();
        lblUserName = new Label();
        txtUserName = new TextBox();
        btnVerify = new Button();
        lblCurrentPassword = new Label();
        txtCurrentPassword = new TextBox();
        lblNewPassword = new Label();
        txtNewPassword = new TextBox();
        lblConfirmPassword = new Label();
        txtConfirmPassword = new TextBox();
        pnlRequirements = new Panel();
        lblRequirementsTitle = new Label();
        lblReqLength = new Label();
        lblReqUpper = new Label();
        lblReqLower = new Label();
        lblReqDigit = new Label();
        lblReqSymbol = new Label();
        lblReqMatch = new Label();
        chkShowPassword = new CheckBox();
        btnSave = new Button();
        btnCancel = new Button();
        pnlRequirements.SuspendLayout();
        SuspendLayout();

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
        lblTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblTitle.Location = new Point(28, 20);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(207, 30);
        lblTitle.Text = "Set New Password";

        // lblSubtitle
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblSubtitle.Location = new Point(30, 52);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(262, 15);
        lblSubtitle.Text = "Verify your account and create a secure password";

        // lblErrorMessage
        lblErrorMessage.AutoSize = true;
        lblErrorMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblErrorMessage.ForeColor = Color.FromArgb(220, 38, 38);
        lblErrorMessage.Location = new Point(30, 74);
        lblErrorMessage.Name = "lblErrorMessage";
        lblErrorMessage.Size = new Size(0, 15);
        lblErrorMessage.Visible = false;

        // lblUserName
        lblUserName.AutoSize = true;
        lblUserName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblUserName.ForeColor = Color.FromArgb(51, 65, 85);
        lblUserName.Location = new Point(30, 94);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(67, 17);
        lblUserName.Text = "Username";

        // txtUserName
        txtUserName.BorderStyle = BorderStyle.FixedSingle;
        txtUserName.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        txtUserName.Location = new Point(30, 115);
        txtUserName.MaxLength = 50;
        txtUserName.Name = "txtUserName";
        txtUserName.Size = new Size(260, 25);

        // btnVerify
        btnVerify.BackColor = Color.FromArgb(79, 70, 229);
        btnVerify.Cursor = Cursors.Hand;
        btnVerify.FlatAppearance.BorderSize = 0;
        btnVerify.FlatStyle = FlatStyle.Flat;
        btnVerify.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        btnVerify.ForeColor = Color.White;
        btnVerify.Location = new Point(298, 114);
        btnVerify.Name = "btnVerify";
        btnVerify.Size = new Size(92, 27);
        btnVerify.Text = "Verify";
        btnVerify.UseVisualStyleBackColor = false;

        // lblCurrentPassword
        lblCurrentPassword.AutoSize = true;
        lblCurrentPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblCurrentPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblCurrentPassword.Location = new Point(30, 150);
        lblCurrentPassword.Name = "lblCurrentPassword";
        lblCurrentPassword.Size = new Size(111, 17);
        lblCurrentPassword.Text = "Current Password";

        // txtCurrentPassword
        txtCurrentPassword.BorderStyle = BorderStyle.FixedSingle;
        txtCurrentPassword.Enabled = false;
        txtCurrentPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        txtCurrentPassword.Location = new Point(30, 171);
        txtCurrentPassword.MaxLength = 50;
        txtCurrentPassword.Name = "txtCurrentPassword";
        txtCurrentPassword.Size = new Size(360, 25);
        txtCurrentPassword.UseSystemPasswordChar = true;

        // lblNewPassword
        lblNewPassword.AutoSize = true;
        lblNewPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblNewPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblNewPassword.Location = new Point(30, 206);
        lblNewPassword.Name = "lblNewPassword";
        lblNewPassword.Size = new Size(94, 17);
        lblNewPassword.Text = "New Password";

        // txtNewPassword
        txtNewPassword.BorderStyle = BorderStyle.FixedSingle;
        txtNewPassword.Enabled = false;
        txtNewPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        txtNewPassword.Location = new Point(30, 227);
        txtNewPassword.MaxLength = 50;
        txtNewPassword.Name = "txtNewPassword";
        txtNewPassword.Size = new Size(360, 25);
        txtNewPassword.UseSystemPasswordChar = true;

        // lblConfirmPassword
        lblConfirmPassword.AutoSize = true;
        lblConfirmPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblConfirmPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblConfirmPassword.Location = new Point(30, 262);
        lblConfirmPassword.Name = "lblConfirmPassword";
        lblConfirmPassword.Size = new Size(144, 17);
        lblConfirmPassword.Text = "Confirm New Password";

        // txtConfirmPassword
        txtConfirmPassword.BorderStyle = BorderStyle.FixedSingle;
        txtConfirmPassword.Enabled = false;
        txtConfirmPassword.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        txtConfirmPassword.Location = new Point(30, 283);
        txtConfirmPassword.MaxLength = 50;
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.Size = new Size(360, 25);
        txtConfirmPassword.UseSystemPasswordChar = true;

        // pnlRequirements
        pnlRequirements.BackColor = Color.FromArgb(248, 250, 252);
        pnlRequirements.BorderStyle = BorderStyle.FixedSingle;
        pnlRequirements.Controls.Add(lblRequirementsTitle);
        pnlRequirements.Controls.Add(lblReqLength);
        pnlRequirements.Controls.Add(lblReqUpper);
        pnlRequirements.Controls.Add(lblReqLower);
        pnlRequirements.Controls.Add(lblReqDigit);
        pnlRequirements.Controls.Add(lblReqSymbol);
        pnlRequirements.Controls.Add(lblReqMatch);
        pnlRequirements.Location = new Point(30, 318);
        pnlRequirements.Name = "pnlRequirements";
        pnlRequirements.Size = new Size(360, 155);
        pnlRequirements.Visible = false;

        // lblRequirementsTitle
        lblRequirementsTitle.AutoSize = true;
        lblRequirementsTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblRequirementsTitle.ForeColor = Color.FromArgb(71, 85, 105);
        lblRequirementsTitle.Location = new Point(12, 8);
        lblRequirementsTitle.Name = "lblRequirementsTitle";
        lblRequirementsTitle.Size = new Size(134, 15);
        lblRequirementsTitle.Text = "Password Requirements:";

        // lblReqLength
        lblReqLength.AutoSize = true;
        lblReqLength.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqLength.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqLength.Location = new Point(12, 28);
        lblReqLength.Name = "lblReqLength";
        lblReqLength.Size = new Size(133, 15);
        lblReqLength.Text = "✖ At least 8 characters";

        // lblReqUpper
        lblReqUpper.AutoSize = true;
        lblReqUpper.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqUpper.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqUpper.Location = new Point(12, 48);
        lblReqUpper.Name = "lblReqUpper";
        lblReqUpper.Size = new Size(207, 15);
        lblReqUpper.Text = "✖ At least one uppercase letter (A-Z)";

        // lblReqLower
        lblReqLower.AutoSize = true;
        lblReqLower.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqLower.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqLower.Location = new Point(12, 68);
        lblReqLower.Name = "lblReqLower";
        lblReqLower.Size = new Size(205, 15);
        lblReqLower.Text = "✖ At least one lowercase letter (a-z)";

        // lblReqDigit
        lblReqDigit.AutoSize = true;
        lblReqDigit.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqDigit.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqDigit.Location = new Point(12, 88);
        lblReqDigit.Name = "lblReqDigit";
        lblReqDigit.Size = new Size(164, 15);
        lblReqDigit.Text = "✖ At least one number (0-9)";

        // lblReqSymbol
        lblReqSymbol.AutoSize = true;
        lblReqSymbol.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqSymbol.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqSymbol.Location = new Point(12, 108);
        lblReqSymbol.Name = "lblReqSymbol";
        lblReqSymbol.Size = new Size(211, 15);
        lblReqSymbol.Text = "✖ At least one special character (!@#$)";

        // lblReqMatch
        lblReqMatch.AutoSize = true;
        lblReqMatch.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblReqMatch.ForeColor = Color.FromArgb(239, 68, 68);
        lblReqMatch.Location = new Point(12, 128);
        lblReqMatch.Name = "lblReqMatch";
        lblReqMatch.Size = new Size(107, 15);
        lblReqMatch.Text = "✖ Passwords match";

        // chkShowPassword
        chkShowPassword.AutoSize = true;
        chkShowPassword.Cursor = Cursors.Hand;
        chkShowPassword.Enabled = false;
        chkShowPassword.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
        chkShowPassword.Location = new Point(30, 483);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(113, 19);
        chkShowPassword.Text = "Show Passwords";
        chkShowPassword.UseVisualStyleBackColor = true;

        // btnSave
        btnSave.BackColor = Color.FromArgb(79, 70, 229);
        btnSave.Cursor = Cursors.Hand;
        btnSave.Enabled = false;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(184, 515);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(126, 36);
        btnSave.Text = "Update Password";
        btnSave.UseVisualStyleBackColor = false;

        // btnCancel
        btnCancel.BackColor = Color.FromArgb(241, 245, 249);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancel.Location = new Point(318, 515);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(72, 36);
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = false;

        // frmSetNewPassword
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(420, 570);
        Controls.Add(lblTitle);
        Controls.Add(lblSubtitle);
        Controls.Add(lblErrorMessage);
        Controls.Add(lblUserName);
        Controls.Add(txtUserName);
        Controls.Add(btnVerify);
        Controls.Add(lblCurrentPassword);
        Controls.Add(txtCurrentPassword);
        Controls.Add(lblNewPassword);
        Controls.Add(txtNewPassword);
        Controls.Add(lblConfirmPassword);
        Controls.Add(txtConfirmPassword);
        Controls.Add(pnlRequirements);
        Controls.Add(chkShowPassword);
        Controls.Add(btnSave);
        Controls.Add(btnCancel);
        Name = "frmSetNewPassword";
        pnlRequirements.ResumeLayout(false);
        pnlRequirements.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}