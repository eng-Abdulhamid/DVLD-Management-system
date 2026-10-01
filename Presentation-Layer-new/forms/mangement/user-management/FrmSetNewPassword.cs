using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
using System.ComponentModel;

namespace DVLD.PL;

public partial class FrmSetNewPassword : Form
{
    private readonly UserService _userService = new();
    private readonly string _initialUsername;
    private bool _isUserVerified;

    private static readonly Color ColorFailed = Color.FromArgb(239, 68, 68);
    private static readonly Color ColorPassed = Color.FromArgb(16, 185, 129);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action<string, string>? OnPasswordChange { get; set; }

    public FrmSetNewPassword(string userName = "")
    {
        InitializeComponent();
        _initialUsername = userName;
        ConfigureForm();
        RegisterEvents();
    }

    private void ConfigureForm()
    {
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Set New Password";
    }

    private void RegisterEvents()
    {
        Load += FrmSetNewPassword_Load;
        btnVerify.Click += async (_, _) => await HandleUserVerificationAsync();
        btnSave.Click += async (_, _) => await HandlePasswordChangeAsync();
        btnCancel.Click += (_, _) => Close();
        chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

        txtUserName.TextChanged += (_, _) => ClearError();
        txtCurrentPassword.TextChanged += (_, _) => OnPasswordInputsChanged();
        txtNewPassword.TextChanged += (_, _) => OnPasswordInputsChanged();
        txtConfirmPassword.TextChanged += (_, _) => OnPasswordInputsChanged();
    }

    private async void FrmSetNewPassword_Load(object? sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(_initialUsername))
        {
            txtUserName.Text = _initialUsername;
            await HandleUserVerificationAsync();
        }
    }

    private void OnPasswordInputsChanged()
    {
        ClearError();
        ValidatePasswordRequirementsLive();
    }

    private async Task HandleUserVerificationAsync()
    {
        string username = txtUserName.Text.Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            ShowError("Please enter a username.");
            return;
        }

        SetVerifyingState(true);
        OperationResult<UserReadDTO?> result = await _userService.GetByUserNameAsync(username);
        SetVerifyingState(false);

        if (result is { IsSuccess: true, Data: not null })
        {
            MarkUserAsVerified();
        }
        else
        {
            ShowError(result.Message ?? "No account found with this username.");
            txtUserName.Focus();
        }
    }

    private void SetVerifyingState(bool isVerifying)
    {
        btnVerify.Enabled = !isVerifying;
        btnVerify.Text = isVerifying ? "..." : "Verify";
        UseWaitCursor = isVerifying;
    }

    private void MarkUserAsVerified()
    {
        _isUserVerified = true;
        txtUserName.Enabled = false;
        btnVerify.Enabled = false;
        btnVerify.Text = "Verified";

        EnablePasswordFields(true);
        ClearError();
        ValidatePasswordRequirementsLive();
        txtCurrentPassword.Focus();
    }

    private void EnablePasswordFields(bool isEnabled)
    {
        txtCurrentPassword.Enabled = isEnabled;
        txtNewPassword.Enabled = isEnabled;
        txtConfirmPassword.Enabled = isEnabled;
        chkShowPassword.Enabled = isEnabled;
        pnlRequirements.Visible = isEnabled;
    }

    private void ValidatePasswordRequirementsLive()
    {
        if (!_isUserVerified)
        {
            btnSave.Enabled = false;
            return;
        }

        string newPassword = txtNewPassword.Text;
        string confirmPassword = txtConfirmPassword.Text;

        bool hasMinLength = newPassword.Length >= 8;
        bool hasUpper = newPassword.Any(char.IsUpper);
        bool hasLower = newPassword.Any(char.IsLower);
        bool hasDigit = newPassword.Any(char.IsDigit);
        bool hasSymbol = newPassword.Any(ch => !char.IsLetterOrDigit(ch));
        bool isMatching = !string.IsNullOrEmpty(newPassword) && newPassword == confirmPassword;
        bool hasCurrentPassword = !string.IsNullOrEmpty(txtCurrentPassword.Text);

        UpdateRequirementStatus(lblReqLength, hasMinLength, "At least 8 characters");
        UpdateRequirementStatus(lblReqUpper, hasUpper, "At least one uppercase letter (A-Z)");
        UpdateRequirementStatus(lblReqLower, hasLower, "At least one lowercase letter (a-z)");
        UpdateRequirementStatus(lblReqDigit, hasDigit, "At least one number (0-9)");
        UpdateRequirementStatus(lblReqSymbol, hasSymbol, "At least one special character (!@#$)");
        UpdateRequirementStatus(lblReqMatch, isMatching, "Passwords match");

        bool allRequirementsMet = hasMinLength &&
                                  hasUpper &&
                                  hasLower &&
                                  hasDigit &&
                                  hasSymbol &&
                                  isMatching &&
                                  hasCurrentPassword;

        btnSave.Enabled = allRequirementsMet;
    }

    private static void UpdateRequirementStatus(Label label, bool isSatisfied, string requirementText)
    {
        label.Text = isSatisfied ? $"✔ {requirementText}" : $"✖ {requirementText}";
        label.ForeColor = isSatisfied ? ColorPassed : ColorFailed;
    }

    private async Task HandlePasswordChangeAsync()
    {
        if (!_isUserVerified)
        {
            return;
        }

        SetSavingState(true);

        string username = txtUserName.Text.Trim();
        string currentPassword = txtCurrentPassword.Text;
        string newPassword = txtNewPassword.Text;

        OperationResult<bool> result = await _userService.ChangePasswordAsync(username, currentPassword, newPassword);

        SetSavingState(false);

        if (result.IsSuccess)
        {
            OnPasswordChange?.Invoke(username, newPassword);
            MessageBox.Show("Password updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        else
        {
            ShowError(result.Message ?? "Failed to update password.");
            txtCurrentPassword.Focus();
            txtCurrentPassword.SelectAll();
        }
    }

    private void SetSavingState(bool isSaving)
    {
        btnSave.Enabled = !isSaving;
        btnCancel.Enabled = !isSaving;
        btnSave.Text = isSaving ? "Saving..." : "Update Password";
        UseWaitCursor = isSaving;
    }

    private void ShowError(string message)
    {
        lblErrorMessage.Text = message;
        lblErrorMessage.Visible = true;
    }

    private void ClearError()
    {
        lblErrorMessage.Visible = false;
        lblErrorMessage.Text = string.Empty;
    }

    private void ChkShowPassword_CheckedChanged(object? sender, EventArgs e)
    {
        bool show = chkShowPassword.Checked;
        txtCurrentPassword.UseSystemPasswordChar = !show;
        txtNewPassword.UseSystemPasswordChar = !show;
        txtConfirmPassword.UseSystemPasswordChar = !show;
    }
}