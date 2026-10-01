using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
using DVLD.PL.AppConfigration;
using DVLD.PL.Global;
using DVLD.PL.Properties;
using DVLD.PL.Theme;
using DVLD.PL.UsersManagement;
using Timer = System.Windows.Forms.Timer;

namespace DVLD.PL.Login;

public partial class frmLoginForm : BaseForm
{

    public frmLoginForm()
    {
        InitializeComponent();
        ConfigureForm();
        InitializeUI();
    }
    private const int MaxFailedAttempts = 3;
    private const int BaseLockoutSeconds = 30;
    private const int MaxLockoutSeconds = 300;

    private readonly UserService _userService = new();
    private Timer? _lockoutTimer;
    private ToolTip? _toolTips;

    private int _failedAttempts = 0;
    private int _lockoutSecondsRemaining = 0;

    protected override bool RequiresAuthentication => false;

    private void ConfigureForm()
    {
        AllowMaximize = false;
        AllowResize = false;
        SetContextTitle("Login");
        btnLogin.ButtonType = CustomizeControls.enButtonType.Primary;
        ApplyTheme();
    }

    private void InitializeUI()
    {
        Icon = Resources.iconLoginIn;
        RegisterEvents();
        UIUtility.SetupPasswordVisibility(txtPassword);
        SetupToolTips();
        SetupLockoutTimer();
    }

    private void RegisterEvents()
    {
        EnableWindowDragging(this);
        EnableWindowDragging(pnlRightCanvas);
        EnableWindowDragging(lblTitle);

        txtUserName.KeyDown += TextBox_KeyDown;
        txtPassword.KeyDown += TextBox_KeyDown;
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

        _toolTips.SetToolTip(txtUserName, "Enter your registered username");
        _toolTips.SetToolTip(txtPassword, "Enter your password");
        _toolTips.SetToolTip(btnLogin, "Securely sign in to the system");
        _toolTips.SetToolTip(chkRememberMe, "Remember credentials securely on this device");
        _toolTips.SetToolTip(lnkForgotPassword, "Reset your account password");
        _toolTips.SetToolTip(lnkSignUp, "Register a new profile");
    }

    private void SetupLockoutTimer()
    {
        _lockoutTimer = new Timer { Interval = 1000 };
        _lockoutTimer.Tick += LockoutTimer_Tick;
    }

    private void LoginScreen_Load(object sender, EventArgs e)
    {
        LoadRememberedCredentials();
        UpdateLoginButtonState();
    }

    private void LoadRememberedCredentials()
    {
        string rememberedUserName = HandleConfigurationFile.GetValueByKey("RememberedUserName");
        string rememberedPassword = HandleConfigurationFile.GetSecureValue("RememberedPassword");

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
        btnLogin.IsLoading = isLoading;
        btnLogin.Enabled = !isLoading;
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
            AppSession.CurrentUser = userResult.Data;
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
        if (chkRememberMe.Checked)
        {
            HandleConfigurationFile.SetKeyAndValue("RememberedUserName", txtUserName.Text.Trim());
            HandleConfigurationFile.SetSecureValue("RememberedPassword", txtPassword.Text);
        }
        else
        {
            HandleConfigurationFile.DeleteKey("RememberedUserName");
            HandleConfigurationFile.DeleteKey("RememberedPassword");
        }
    }

    private void OpenMainDashboard()
    {
        Hide();
        using var mainScreen = new frmMainForm();
        mainScreen.ShowDialog();
        Close();
    }

    private void HandleFailedLogin()
    {
        ShakeInputs();
        ProcessFailedAttempt(MaxFailedAttempts);
    }

    private void ShakeInputs()
    {
        txtPassword.Shake();
        txtUserName.Shake();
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
        lblAttemptMessage.Text = $"Invalid credentials. Attempts left: {attemptsLeft}";
        txtUserName.Focus();
    }

    private void LockoutUser()
    {
        SetInputsEnabled(false);

        lblAttemptMessage.Visible = true;
        lblAttemptsCounter.Visible = true;

        lblAttemptMessage.Text = "Too many failed attempts. System locked.";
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

    private void txtUserName_TextChanged(object sender, EventArgs e) => UpdateLoginButtonState();

    private void txtPassword_TextChanged(object sender, EventArgs e) => UpdateLoginButtonState();

    private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        OpenForgotPasswordDialog();
    }

    private void OpenForgotPasswordDialog()
    {
        using var resetPasswordScreen = new frmForgetPassword(txtUserName.Text.Trim());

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
        using var addNewUser = new frmSaveUser();

        addNewUser.UserSaved += async (userId) =>
        {
            await LoadNewUserDataAsync(userId);
        };

        addNewUser.ShowDialog();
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