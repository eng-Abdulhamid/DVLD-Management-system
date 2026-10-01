using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
using Timer = System.Windows.Forms.Timer;

namespace DVLD.PL;

public partial class FrmLogin : Form
{
    private const int MaxFailedAttempts = 5;
    private const int BaseLockoutSeconds = 30;
    private const int MaxLockoutSeconds = 300;

    private readonly UserService _userService = new();
    private Timer? _lockoutTimer;
    private ToolTip? _toolTips;

    private int _failedAttempts = 0;
    private int _lockoutSecondsRemaining = 0;

    public FrmLogin()
    {
        InitializeComponent();
        ConfigureForm();
        InitializeUI();
    }

    private void ConfigureForm()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Login";
    }

    private void InitializeUI()
    {
        RegisterEvents();
        SetupToolTips();
        SetupLockoutTimer();
    }

    private void RegisterEvents()
    {
        txtUserName.KeyDown += TextBox_KeyDown;
        txtPassword.KeyDown += TextBox_KeyDown;
        txtUserName.TextChanged += (_, _) => UpdateLoginButtonState();
        txtPassword.TextChanged += (_, _) => UpdateLoginButtonState();
        chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;
    }

    private void SetupToolTips()
    {
        _toolTips = new ToolTip
        {
            InitialDelay = 400,
            ReshowDelay = 100,
            UseAnimation = true,
            UseFading = true
        };

        _toolTips.SetToolTip(txtUserName, "Enter your username");
        _toolTips.SetToolTip(txtPassword, "Enter your password");
        _toolTips.SetToolTip(chkShowPassword, "Show or hide password characters");
        _toolTips.SetToolTip(btnLogin, "Sign in to the application");
        _toolTips.SetToolTip(chkRememberMe, "Save your username and password on this computer");
        _toolTips.SetToolTip(lnkForgotPassword, "Click to reset your password");
        _toolTips.SetToolTip(lnkSignUp, "Create a new user account");
    }

    private void SetupLockoutTimer()
    {
        _lockoutTimer = new Timer { Interval = 1000 };
        _lockoutTimer.Tick += LockoutTimer_Tick;
    }

    private void frmLogin_Load(object sender, EventArgs e)
    {
        LoadRememberedCredentials();
        UpdateLoginButtonState();
    }

    private void LoadRememberedCredentials()
    {
        string rememberedUserName = "y";
        string rememberedPassword = "1234@Aa@1234";

        if (string.IsNullOrEmpty(rememberedUserName) || string.IsNullOrEmpty(rememberedPassword))
        {
            return;
        }

        txtUserName.Text = rememberedUserName;
        txtPassword.Text = rememberedPassword;
        chkRememberMe.Checked = true;
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        await ExecuteLoginFlowAsync();
    }

    private async Task ExecuteLoginFlowAsync()
    {
        SetLoadingState(true);

        string userName = txtUserName.Text.Trim();
        string password = txtPassword.Text;

        await AuthenticateAndRouteUserAsync(userName, password);

        SetLoadingState(false);
        UpdateLoginButtonState();
    }

    private void SetLoadingState(bool isLoading)
    {
        btnLogin.Enabled = !isLoading;
        btnLogin.Text = isLoading ? "Signing In..." : "Sign In";
        UseWaitCursor = isLoading;
    }

    private async Task AuthenticateAndRouteUserAsync(string userName, string password)
    {
        OperationResult<bool> authResult = await _userService.AuthenticateUserAsync(userName, password);

        if (authResult.IsSuccess)
        {
            await HandleSuccessfulLoginAsync(userName);
        }
        else
        {
            HandleFailedLogin();
        }
    }

    private async Task HandleSuccessfulLoginAsync(string userName)
    {
        _failedAttempts = 0;
        OperationResult<UserReadDTO?> userResult = await _userService.GetByUserNameAsync(userName);

        if (userResult is { IsSuccess: true, Data: not null })
        {
            ResetAttemptFeedback();
            SaveOrClearCredentials();
            OpenMainDashboard();
        }
    }

    private void ResetAttemptFeedback()
    {
        lblAttemptMessage.Visible = false;
        lblAttemptsCounter.Visible = false;
    }

    private void SaveOrClearCredentials()
    {
    }

    private void OpenMainDashboard()
    {
        DialogResult = DialogResult.OK;
        this.Close();
    }

    private void HandleFailedLogin()
    {
        ProcessFailedAttempt(MaxFailedAttempts);
    }

    private void ProcessFailedAttempt(int maxAttempts)
    {
        _failedAttempts++;

        if (_failedAttempts >= maxAttempts)
        {
            _lockoutSecondsRemaining = Math.Min(BaseLockoutSeconds * (_failedAttempts - 2), MaxLockoutSeconds);
            LockoutUser();
        }
        else
        {
            ShowRemainingAttempts(maxAttempts - _failedAttempts);
        }
    }

    private void ShowRemainingAttempts(int attemptsLeft)
    {
        lblAttemptMessage.Visible = true;
        lblAttemptsCounter.Visible = false;
        lblAttemptMessage.Text = $"Invalid username or password. Remaining attempts: {attemptsLeft}";
        txtUserName.Focus();
    }

    private void LockoutUser()
    {
        SetInputsEnabled(false);

        lblAttemptMessage.Visible = true;
        lblAttemptsCounter.Visible = true;

        lblAttemptMessage.Text = "Too many attempts. System locked.";
        lblAttemptsCounter.Text = $"Please wait {_lockoutSecondsRemaining} seconds...";

        _lockoutTimer?.Start();
    }

    private void LockoutTimer_Tick(object? sender, EventArgs e)
    {
        _lockoutSecondsRemaining--;

        if (_lockoutSecondsRemaining <= 0)
        {
            UnlockUser();
        }
        else
        {
            lblAttemptsCounter.Text = $"Please wait {_lockoutSecondsRemaining} seconds...";
        }
    }

    private void UnlockUser()
    {
        _lockoutTimer?.Stop();

        ResetAttemptFeedback();
        SetInputsEnabled(true);
        UpdateLoginButtonState();
    }

    private void SetInputsEnabled(bool isEnabled)
    {
        btnLogin.Enabled = isEnabled;
        txtUserName.Enabled = isEnabled;
        txtPassword.Enabled = isEnabled;
        chkShowPassword.Enabled = isEnabled;
    }

    private void UpdateLoginButtonState()
    {
        if (_lockoutSecondsRemaining > 0)
        {
            return;
        }

        bool hasUserName = txtUserName.Text.Trim().Length > 0;
        bool hasPassword = txtPassword.Text.Length > 0;

        btnLogin.Enabled = hasUserName && hasPassword;
    }

    private void TextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;

        if (btnLogin.Enabled)
        {
            btnLogin_Click(btnLogin, EventArgs.Empty);
        }
    }

    private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
    }

    private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        OpenForgotPasswordDialog();
    }

    private void OpenForgotPasswordDialog()
    {
        using var resetPasswordScreen = new FrmSetNewPassword(txtUserName.Text.Trim());

        resetPasswordScreen.OnPasswordChange = (username, newPassword) =>
        {
            txtUserName.Text = username;
            txtPassword.Text = newPassword;
        };

        resetPasswordScreen.ShowDialog();
    }

    private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        OpenSignUpDialog();
    }

    private void OpenSignUpDialog()
    {
    }

    private async Task LoadNewUserDataAsync(int userId)
    {
        var userResult = await _userService.GetByIdAsync(userId);

        if (userResult is { IsSuccess: true, Data: not null })
        {
            txtUserName.Text = userResult.Data.UserName;
            txtPassword.Text = string.Empty;
            txtPassword.Focus();
        }
    }
}