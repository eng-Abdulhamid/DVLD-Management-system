using DVLD.BLL.DTOs;
using DVLD.BLL.Services;
namespace DVLD.PL
{
    public partial class FrmSaveUser : Form
    {
        private enum Mode { AddNew = 0, UpdateExisting = 1 }

        private static readonly Color ColorFailed = Color.FromArgb(239, 68, 68);
        private static readonly Color ColorPassed = Color.FromArgb(16, 185, 129);
        private readonly Mode _mode;
        private readonly int _userId;
        private readonly UserService _userService;
        private int _selectedPersonId = -1;
        private bool _isPasswordValid;

        public event Action<int>? UserSaved;

        public FrmSaveUser(int userId = -1)
        {
            InitializeComponent();

            _userId = userId;
            _mode = (_userId <= 0) ? Mode.AddNew : Mode.UpdateExisting;
            _userService = new UserService();

            Text = _mode == Mode.AddNew ? "Add New User" : "Edit User";
        }

        private async void FrmSaveUser_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (_mode == Mode.AddNew)
            {
                PrepareAddNewMode();
            }
            else
            {
                await PrepareUpdateModeAsync();
            }
        }

        private void PrepareAddNewMode()
        {
            tcWizard.SelectedTab = tpPersonSelection;
            btnNext.Enabled = false;
            btnSave.Enabled = false;
            lnkEditPerson.Visible = false;

            lblTitlePassword.Visible = true;
            txtPassword.Visible = true;
            lblTitleConfirmPassword.Visible = true;
            txtConfirmPassword.Visible = true;
            chkShowPassword.Visible = true;
            pnlRequirements.Visible = true;
            lnkChangePassword.Visible = false;

            ValidatePasswordRequirementsLive();
        }

        private async Task PrepareUpdateModeAsync()
        {
            tcWizard.SelectedTab = tpLoginInfo;
            btnNext.Visible = false;
            btnSave.Enabled = true;
            btnSave.Text = "Update";

            lblTitlePassword.Visible = false;
            txtPassword.Visible = false;
            lblTitleConfirmPassword.Visible = false;
            txtConfirmPassword.Visible = false;
            chkShowPassword.Visible = false;
            pnlRequirements.Visible = false;
            lnkChangePassword.Visible = true;

            await LoadUserDataAsync();
        }

        private async Task LoadUserDataAsync()
        {
            var result = await _userService.GetByIdAsync(_userId);
            if (!result.IsSuccess || result.Data == null)
            {
                MessageBox.Show("User record not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            var user = result.Data;
            _selectedPersonId = user.PersonID;

            lblUserID.Text = user.UserID.ToString();
            txtUserName.Text = user.UserName;
            chkIsActive.Checked = user.IsActive;

            await ctrlPersonCard.LoadPersonInfoAsync(_selectedPersonId);
            lnkEditPerson.Visible = true;
        }

        private async void btnSearchPerson_Click(object? sender, EventArgs e)
        {
            await SearchPersonByNationalNoAsync();
        }

        private async void txtSearchNationalNo_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await SearchPersonByNationalNoAsync();
            }
        }

        private async Task SearchPersonByNationalNoAsync()
        {
            string nationalNo = txtSearchNationalNo.Text.Trim();
            if (string.IsNullOrWhiteSpace(nationalNo))
            {
                return;
            }

            await ctrlPersonCard.LoadPersonInfoByNationalNoAsync(nationalNo);

            if (ctrlPersonCard.PersonID <= 0)
            {
                SetSelectedPerson(-1);
                MessageBox.Show("No person found with this national number.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_mode == Mode.AddNew && await _userService.IsPersonLinkedToUserAsync(ctrlPersonCard.PersonID))
            {
                MessageBox.Show("This person is already linked to another user account.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctrlPersonCard.ResetCard();
                SetSelectedPerson(-1);
                return;
            }

            SetSelectedPerson(ctrlPersonCard.PersonID);
        }

        private void btnSelectPerson_Click(object? sender, EventArgs e)
        {
            SelectPersonFromList();
        }

        private void SelectPersonFromList()
        {
            using var selectPersonForm = new FrmPeopleManagement(FrmPeopleManagement.enMode.SelectPerson);
            selectPersonForm.OnPersonSelected += async (personId) =>
            {
                if (_mode == Mode.AddNew && await _userService.IsPersonLinkedToUserAsync(personId))
                {
                    MessageBox.Show("This person is already linked to another user account.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                await LoadPersonInfoAsync(personId);
            };
            selectPersonForm.ShowDialog();
        }

        private async void btnAddNewPerson_Click(object? sender, EventArgs e)
        {
            await AddNewPersonAsync();
        }

        private async Task AddNewPersonAsync()
        {
            using var frm = new FrmSavePerson();
            frm.PersonSaved += async (personId) =>
            {
                await LoadPersonInfoAsync(personId);
            };
            await frm.ShowDialogAsync();
        }

        private async void lnkEditPerson_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            await EditSelectedPersonAsync();
        }

        private async Task EditSelectedPersonAsync()
        {
            if (_selectedPersonId <= 0)
            {
                return;
            }

            using var frm = new FrmSavePerson(_selectedPersonId);
            frm.PersonSaved += async (personId) =>
            {
                await ctrlPersonCard.LoadPersonInfoAsync(personId);
            };
            await frm.ShowDialogAsync();
        }

        private async Task LoadPersonInfoAsync(int personId)
        {
            SetSelectedPerson(personId);
            await ctrlPersonCard.LoadPersonInfoAsync(personId);
        }

        private void SetSelectedPerson(int personId)
        {
            _selectedPersonId = personId;
            bool hasValidPerson = _selectedPersonId > 0;

            btnNext.Enabled = hasValidPerson;
            lnkEditPerson.Visible = hasValidPerson;

            UpdateSaveButtonState();
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_selectedPersonId <= 0)
            {
                return;
            }

            tcWizard.SelectedTab = tpLoginInfo;
        }

        private void btnPrev_Click(object? sender, EventArgs e)
        {
            tcWizard.SelectedTab = tpPersonSelection;
        }

        private void txtUserName_TextChanged(object? sender, EventArgs e)
        {
            errorProvider.SetError(txtUserName, string.Empty);
            UpdateSaveButtonState();
        }

        private void txtPassword_TextChanged(object? sender, EventArgs e)
        {
            ValidatePasswordRequirementsLive();
        }

        private void txtConfirmPassword_TextChanged(object? sender, EventArgs e)
        {
            ValidatePasswordRequirementsLive();
        }

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            char displayChar = chkShowPassword.Checked ? '\0' : '•';
            txtPassword.PasswordChar = displayChar;
            txtConfirmPassword.PasswordChar = displayChar;
        }

        private void ValidatePasswordRequirementsLive()
        {
            if (_mode != Mode.AddNew)
            {
                return;
            }

            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            bool hasMinLength = password.Length >= 8;
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSymbol = password.Any(ch => !char.IsLetterOrDigit(ch));
            bool isMatching = !string.IsNullOrEmpty(password) && password == confirmPassword;

            UpdateRequirementStatus(lblReqLength, hasMinLength, "At least 8 characters");
            UpdateRequirementStatus(lblReqUpper, hasUpper, "At least one uppercase letter (A-Z)");
            UpdateRequirementStatus(lblReqLower, hasLower, "At least one lowercase letter (a-z)");
            UpdateRequirementStatus(lblReqDigit, hasDigit, "At least one number (0-9)");
            UpdateRequirementStatus(lblReqSymbol, hasSymbol, "At least one special character (!@#$)");
            UpdateRequirementStatus(lblReqMatch, isMatching, "Passwords match");

            _isPasswordValid = hasMinLength && hasUpper && hasLower && hasDigit && hasSymbol && isMatching;
            UpdateSaveButtonState();
        }

        private static void UpdateRequirementStatus(Label label, bool isSatisfied, string requirementText)
        {
            label.Text = isSatisfied ? $"✔ {requirementText}" : $"✖ {requirementText}";
            label.ForeColor = isSatisfied ? ColorPassed : ColorFailed;
        }

        private void UpdateSaveButtonState()
        {
            if (_mode == Mode.AddNew)
            {
                btnSave.Enabled = _selectedPersonId > 0 &&
                                  !string.IsNullOrWhiteSpace(txtUserName.Text) &&
                                  _isPasswordValid;
            }
            else
            {
                btnSave.Enabled = _selectedPersonId > 0 &&
                                  !string.IsNullOrWhiteSpace(txtUserName.Text);
            }
        }

        private void lnkChangePassword_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            ChangeUserPassword();
        }

        private void ChangeUserPassword()
        {
            using var frm = new FrmSetNewPassword(txtUserName.Text.Trim());
            frm.ShowDialog();
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            await PerformSaveAsync();
        }

        private async Task PerformSaveAsync()
        {
            if (!ValidateInputs())
            {
                return;
            }

            SetActionButtonsState(false);

            if (_mode == Mode.AddNew)
            {
                await PerformAddUserAsync();
            }
            else
            {
                await PerformUpdateUserAsync();
            }
        }

        private bool ValidateInputs()
        {
            bool isValid = true;
            errorProvider.Clear();

            if (_selectedPersonId <= 0)
            {
                MessageBox.Show("Please select a person first.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tcWizard.SelectedTab = tpPersonSelection;
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                errorProvider.SetError(txtUserName, "Username is required.");
                isValid = false;
            }

            if (_mode == Mode.AddNew && !_isPasswordValid)
            {
                errorProvider.SetError(txtPassword, "Password does not meet all security requirements.");
                isValid = false;
            }

            return isValid;
        }

        private async Task PerformAddUserAsync()
        {
            var dto = new UserAddDTO(_selectedPersonId, txtUserName.Text.Trim(), txtPassword.Text, chkIsActive.Checked);
            var result = await _userService.AddAsync(dto);

            if (result.IsSuccess)
            {
                UserSaved?.Invoke(result.Data);
                Close();
            }
            else
            {
                SetActionButtonsState(true);
                string message = string.IsNullOrWhiteSpace(result.Message) ? "Failed to save user." : result.Message;
                MessageBox.Show(message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task PerformUpdateUserAsync()
        {
            var updatedDto = new UserUpdateDTO(_userId, _selectedPersonId, txtUserName.Text.Trim(), chkIsActive.Checked);
            var result = await _userService.UpdateAsync(updatedDto);

            if (result.IsSuccess)
            {
                //if (AppSession.CurrentUser?.UserID == _userId)
                //{
                //    AppSession.CurrentUser = new UserReadDTO
                //    {
                //        UserID = updatedDto.UserID,
                //        PersonID = updatedDto.PersonID,
                //        IsActive = updatedDto.IsActive,
                //        UserName = updatedDto.UserName
                //    };
                //}

                UserSaved?.Invoke(_userId);
                Close();
            }
            else
            {
                SetActionButtonsState(true);
                string message = string.IsNullOrWhiteSpace(result.Message) ? "Failed to update user." : result.Message;
                MessageBox.Show(message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetActionButtonsState(bool isEnabled)
        {
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
            Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}