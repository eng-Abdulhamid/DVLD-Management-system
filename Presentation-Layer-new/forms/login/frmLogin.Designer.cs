using System.ComponentModel;

namespace DVLD.PL;

partial class FrmLogin
{
    private IContainer? components = null;
    private Label lblHeaderTitle;
    private Label lblHeaderSubtitle;
    private Label lblAttemptMessage;
    private Label lblAttemptsCounter;
    private Label lblUserName;
    private TextBox txtUserName;
    private Label lblPassword;
    private TextBox txtPassword;
    private CheckBox chkShowPassword;
    private CheckBox chkRememberMe;
    private LinkLabel lnkForgotPassword;
    private Button btnLogin;
    private Label lblSignUpPrompt;
    private LinkLabel lnkSignUp;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_lockoutTimer is not null)
            {
                _lockoutTimer.Stop();
                _lockoutTimer.Tick -= LockoutTimer_Tick;
                _lockoutTimer.Dispose();
                _lockoutTimer = null;
            }

            _toolTips?.Dispose();
            _toolTips = null;
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblHeaderTitle = new Label();
        lblHeaderSubtitle = new Label();
        lblAttemptMessage = new Label();
        lblAttemptsCounter = new Label();
        lblUserName = new Label();
        txtUserName = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        chkShowPassword = new CheckBox();
        chkRememberMe = new CheckBox();
        lnkForgotPassword = new LinkLabel();
        btnLogin = new Button();
        lblSignUpPrompt = new Label();
        lnkSignUp = new LinkLabel();
        SuspendLayout();
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblHeaderTitle.ForeColor = Color.FromArgb(15, 23, 42);
        lblHeaderTitle.Location = new Point(36, 32);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new Size(94, 32);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "Sign In";
        // 
        // lblHeaderSubtitle
        // 
        lblHeaderSubtitle.AutoSize = true;
        lblHeaderSubtitle.Font = new Font("Segoe UI", 9.5F);
        lblHeaderSubtitle.ForeColor = Color.FromArgb(100, 116, 139);
        lblHeaderSubtitle.Location = new Point(38, 68);
        lblHeaderSubtitle.Name = "lblHeaderSubtitle";
        lblHeaderSubtitle.Size = new Size(204, 17);
        lblHeaderSubtitle.TabIndex = 1;
        lblHeaderSubtitle.Text = "Enter your credentials to continue";
        // 
        // lblAttemptMessage
        // 
        lblAttemptMessage.AutoSize = true;
        lblAttemptMessage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblAttemptMessage.ForeColor = Color.FromArgb(220, 38, 38);
        lblAttemptMessage.Location = new Point(38, 96);
        lblAttemptMessage.Name = "lblAttemptMessage";
        lblAttemptMessage.Size = new Size(0, 15);
        lblAttemptMessage.TabIndex = 2;
        lblAttemptMessage.Visible = false;
        // 
        // lblAttemptsCounter
        // 
        lblAttemptsCounter.AutoSize = true;
        lblAttemptsCounter.Font = new Font("Segoe UI", 9F);
        lblAttemptsCounter.ForeColor = Color.FromArgb(100, 116, 139);
        lblAttemptsCounter.Location = new Point(38, 114);
        lblAttemptsCounter.Name = "lblAttemptsCounter";
        lblAttemptsCounter.Size = new Size(0, 15);
        lblAttemptsCounter.TabIndex = 3;
        lblAttemptsCounter.Visible = false;
        // 
        // lblUserName
        // 
        lblUserName.AutoSize = true;
        lblUserName.Font = new Font("Segoe UI", 9.5F);
        lblUserName.ForeColor = Color.FromArgb(51, 65, 85);
        lblUserName.Location = new Point(38, 135);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(67, 17);
        lblUserName.TabIndex = 4;
        lblUserName.Text = "Username";
        // 
        // txtUserName
        // 
        txtUserName.BorderStyle = BorderStyle.FixedSingle;
        txtUserName.Font = new Font("Segoe UI", 10F);
        txtUserName.Location = new Point(38, 156);
        txtUserName.MaxLength = 50;
        txtUserName.Name = "txtUserName";
        txtUserName.Size = new Size(328, 25);
        txtUserName.TabIndex = 5;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 9.5F);
        lblPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblPassword.Location = new Point(38, 195);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(64, 17);
        lblPassword.TabIndex = 6;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.Location = new Point(38, 216);
        txtPassword.MaxLength = 50;
        txtPassword.Name = "txtPassword";
        txtPassword.Size = new Size(328, 25);
        txtPassword.TabIndex = 7;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // chkShowPassword
        // 
        chkShowPassword.AutoSize = true;
        chkShowPassword.Cursor = Cursors.Hand;
        chkShowPassword.Font = new Font("Segoe UI", 9F);
        chkShowPassword.ForeColor = Color.FromArgb(71, 85, 105);
        chkShowPassword.Location = new Point(38, 248);
        chkShowPassword.Name = "chkShowPassword";
        chkShowPassword.Size = new Size(108, 19);
        chkShowPassword.TabIndex = 8;
        chkShowPassword.Text = "Show password";
        chkShowPassword.UseVisualStyleBackColor = true;
        // 
        // chkRememberMe
        // 
        chkRememberMe.AutoSize = true;
        chkRememberMe.Cursor = Cursors.Hand;
        chkRememberMe.Font = new Font("Segoe UI", 9F);
        chkRememberMe.ForeColor = Color.FromArgb(71, 85, 105);
        chkRememberMe.Location = new Point(38, 276);
        chkRememberMe.Name = "chkRememberMe";
        chkRememberMe.Size = new Size(104, 19);
        chkRememberMe.TabIndex = 9;
        chkRememberMe.Text = "Remember me";
        chkRememberMe.UseVisualStyleBackColor = true;
        // 
        // lnkForgotPassword
        // 
        lnkForgotPassword.ActiveLinkColor = Color.FromArgb(67, 56, 202);
        lnkForgotPassword.AutoSize = true;
        lnkForgotPassword.Cursor = Cursors.Hand;
        lnkForgotPassword.Font = new Font("Segoe UI", 9F);
        lnkForgotPassword.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkForgotPassword.LinkColor = Color.FromArgb(79, 70, 229);
        lnkForgotPassword.Location = new Point(264, 277);
        lnkForgotPassword.Name = "lnkForgotPassword";
        lnkForgotPassword.Size = new Size(100, 15);
        lnkForgotPassword.TabIndex = 10;
        lnkForgotPassword.TabStop = true;
        lnkForgotPassword.Text = "Forgot password?";
        lnkForgotPassword.LinkClicked += lnkForgotPassword_LinkClicked;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(79, 70, 229);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.Enabled = false;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(38, 314);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(328, 38);
        btnLogin.TabIndex = 11;
        btnLogin.Text = "Sign In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // lblSignUpPrompt
        // 
        lblSignUpPrompt.AutoSize = true;
        lblSignUpPrompt.Font = new Font("Segoe UI", 9F);
        lblSignUpPrompt.ForeColor = Color.FromArgb(100, 116, 139);
        lblSignUpPrompt.Location = new Point(102, 368);
        lblSignUpPrompt.Name = "lblSignUpPrompt";
        lblSignUpPrompt.Size = new Size(131, 15);
        lblSignUpPrompt.TabIndex = 12;
        lblSignUpPrompt.Text = "Don't have an account?";
        // 
        // lnkSignUp
        // 
        lnkSignUp.ActiveLinkColor = Color.FromArgb(67, 56, 202);
        lnkSignUp.AutoSize = true;
        lnkSignUp.Cursor = Cursors.Hand;
        lnkSignUp.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lnkSignUp.LinkBehavior = LinkBehavior.NeverUnderline;
        lnkSignUp.LinkColor = Color.FromArgb(79, 70, 229);
        lnkSignUp.Location = new Point(238, 368);
        lnkSignUp.Name = "lnkSignUp";
        lnkSignUp.Size = new Size(48, 15);
        lnkSignUp.TabIndex = 13;
        lnkSignUp.TabStop = true;
        lnkSignUp.Text = "Sign up";
        lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
        // 
        // frmLogin
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(404, 425);
        Controls.Add(lblHeaderTitle);
        Controls.Add(lblHeaderSubtitle);
        Controls.Add(lblAttemptMessage);
        Controls.Add(lblAttemptsCounter);
        Controls.Add(lblUserName);
        Controls.Add(txtUserName);
        Controls.Add(lblPassword);
        Controls.Add(txtPassword);
        Controls.Add(chkShowPassword);
        Controls.Add(chkRememberMe);
        Controls.Add(lnkForgotPassword);
        Controls.Add(btnLogin);
        Controls.Add(lblSignUpPrompt);
        Controls.Add(lnkSignUp);
        Name = "frmLogin";
        Load += frmLogin_Load;
        ResumeLayout(false);
        PerformLayout();
    }
}