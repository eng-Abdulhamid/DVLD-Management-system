using System;
using System.Drawing;
using System.IO;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BLL.DTOs;
using DVLD.BLL.Enums;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;

namespace DVLD.PL
{
    public partial class FrmSavePerson : Form
    {
        private enum Mode { AddNew = 0, UpdateExisting = 1 }

        private readonly Mode _mode;
        private readonly int _personId;
        private readonly PersonService _personService;
        private PersonReadDTO? _existingPerson;

        public event Action<int>? PersonSaved;

        public FrmSavePerson(int personId = -1)
        {
            InitializeComponent();

            _personId = personId;
            _mode = (_personId <= 0) ? Mode.AddNew : Mode.UpdateExisting;
            _personService = new PersonService();

            Text = _mode == Mode.AddNew ? "Add New Person" : "Edit Person";
            SetupToolTips();
            dtpBirthDate.MaxDate = DateTime.Today.AddYears(-18);
        }

        private void SetupToolTips()
        {
            toolTip.SetToolTip(txtNationalNo, "Unique national identification number");
            toolTip.SetToolTip(txtFirstName, "Enter primary name");
            toolTip.SetToolTip(txtPhone, "Contact phone number");
            toolTip.SetToolTip(txtEmail, "Personal or business email address");
            toolTip.SetToolTip(btnSave, "Save and commit changes");
            toolTip.SetToolTip(btnCancel, "Discard changes and exit");
        }

        private async void frmSavePerson_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            await PopulateInitialDropdownsAsync();

            if (_mode == Mode.AddNew)
            {
                PrepareAddNewMode();
            }
            else
            {
                await LoadPersonDataAsync();
            }
        }

        private async Task PopulateInitialDropdownsAsync()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.SelectedIndex = 0;

            await LoadCountriesAsync();
        }

        private async Task LoadCountriesAsync()
        {
            CountryService countryService = new CountryService();
            var results = await countryService.GetAllAsync();

            if (results.IsSuccess && results.DataList != null && results.DataList.Count > 0)
            {
                cmbCountry.DataSource = results.DataList;
                cmbCountry.DisplayMember = "CountryName";
                cmbCountry.ValueMember = "CountryID";
            }
            else
            {
                MessageBox.Show("There is a problem while loading the countries.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private void PrepareAddNewMode()
        {
            txtPersonID.Text = "Auto Assigned";
            dtpBirthDate.MaxDate = DateTime.Today.AddYears(-18);
            dtpBirthDate.Value = dtpBirthDate.MaxDate;

            if (cmbCountry.Items.Count > 0)
            {
                cmbCountry.Text = "Jordan";
            }
        }

        private async Task LoadPersonDataAsync()
        {
            OperationResult<PersonReadDTO> result = await _personService.GetByIdAsync(_personId);

            if (!result.IsSuccess || result.Data == null)
            {
                MessageBox.Show("Failed to load person data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            _existingPerson = result.Data;
            BindPersonDataToControls(_existingPerson);
        }

        private void BindPersonDataToControls(PersonReadDTO person)
        {
            txtPersonID.Text = person.PersonID.ToString();
            txtNationalNo.Text = person.NationalNo;
            txtFirstName.Text = person.FirstName;
            txtSecondName.Text = person.SecondName;
            txtThirdName.Text = person.ThirdName;
            txtLastName.Text = person.LastName;
            txtPhone.Text = person.Phone;
            txtEmail.Text = person.Email;
            txtAddress.Text = person.Address;
            dtpBirthDate.Value = person.DateOfBirth;
            cmbGender.SelectedItem = person.Gendor.ToString();

            if (!string.IsNullOrEmpty(person.CountryName))
            {
                cmbCountry.Text = person.CountryName;
            }

            LoadProfileImageSafely(person.ImagePath);
        }

        private void LoadProfileImageSafely(string? imagePath)
        {
            ClearProfileImage();

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                return;
            }

            using var fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            if (fileStream.Length == 0)
            {
                return;
            }

            using var sourceImage = Image.FromStream(fileStream);
            pbPersonPhoto.Image = new Bitmap(sourceImage);
            pbPersonPhoto.Tag = imagePath;
        }

        private void ClearProfileImage()
        {
            if (pbPersonPhoto.Image != null && pbPersonPhoto.Tag is string currentPath && !string.IsNullOrEmpty(currentPath))
            {
                pbPersonPhoto.Image.Dispose();
            }

            pbPersonPhoto.Image = Properties.Resources.User;
            pbPersonPhoto.Tag = string.Empty;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            await PerformSaveAsync();
        }

        private async Task PerformSaveAsync()
        {
            if (!ValidateFormInputs())
            {
                return;
            }

            if (!IsThereAnyUpdate())
            {
                Close();
                return;
            }

            SetActionButtonsState(false);

            Gendor selectedGender = (cmbGender.Text == "Female") ? Gendor.Female : Gendor.Male;
            string photoPath = pbPersonPhoto.Tag?.ToString() ?? string.Empty;

            if (_mode == Mode.AddNew)
            {
                await PerformAddPersonAsync(selectedGender, photoPath);
            }
            else
            {
                await PerformUpdatePersonAsync(selectedGender, photoPath);
            }
        }

        private bool ValidateFormInputs()
        {
            bool isValid = true;
            errorProvider.Clear();

            if (string.IsNullOrWhiteSpace(txtNationalNo.Text))
            {
                errorProvider.SetError(txtNationalNo, "National number is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider.SetError(txtFirstName, "First name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                errorProvider.SetError(txtSecondName, "Second name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider.SetError(txtLastName, "Last name is required.");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider.SetError(txtPhone, "Phone number is required.");
                isValid = false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                try
                {
                    var addr = new MailAddress(txtEmail.Text.Trim());
                    if (addr.Address != txtEmail.Text.Trim())
                    {
                        errorProvider.SetError(txtEmail, "Please enter a valid email address.");
                        isValid = false;
                    }
                }
                catch
                {
                    errorProvider.SetError(txtEmail, "Please enter a valid email address.");
                    isValid = false;
                }
            }

            if (cmbCountry.SelectedValue == null)
            {
                errorProvider.SetError(cmbCountry, "Please select a country.");
                isValid = false;
            }

            return isValid;
        }

        private bool IsThereAnyUpdate()
        {
            if (_mode == Mode.AddNew || _existingPerson == null)
            {
                return true;
            }

            string currentPhotoPath = pbPersonPhoto.Tag?.ToString() ?? string.Empty;
            string existingPhotoPath = _existingPerson.ImagePath ?? string.Empty;

            return !(txtAddress.Text.Trim() == _existingPerson.Address &&
                     txtPhone.Text.Trim() == _existingPerson.Phone &&
                     txtEmail.Text.Trim() == _existingPerson.Email &&
                     txtFirstName.Text.Trim() == _existingPerson.FirstName &&
                     txtSecondName.Text.Trim() == _existingPerson.SecondName &&
                     txtThirdName.Text.Trim() == _existingPerson.ThirdName &&
                     txtLastName.Text.Trim() == _existingPerson.LastName &&
                     txtNationalNo.Text.Trim() == _existingPerson.NationalNo &&
                     dtpBirthDate.Value.Date == _existingPerson.DateOfBirth.Date &&
                     cmbGender.Text == _existingPerson.Gendor.ToString() &&
                     cmbCountry.Text == _existingPerson.CountryName &&
                     currentPhotoPath == existingPhotoPath);
        }

        private async Task PerformAddPersonAsync(Gendor selectedGender, string photoPath)
        {
            int countryId = Convert.ToInt32(cmbCountry.SelectedValue);

            PersonAddDTO addDto = new PersonAddDTO(
                txtNationalNo.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtSecondName.Text.Trim(),
                txtThirdName.Text.Trim(),
                txtLastName.Text.Trim(),
                dtpBirthDate.Value,
                selectedGender,
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim(),
                txtEmail.Text.Trim(),
                countryId,
                photoPath);

            OperationResult<int> result = await _personService.AddAsync(addDto);

            if (result.IsSuccess && result.Data > 0)
            {
                PersonSaved?.Invoke(result.Data);
                Close();
            }
            else
            {
                SetActionButtonsState(true);
                string message = string.IsNullOrWhiteSpace(result.Message) ? "Failed to add person." : result.Message;
                MessageBox.Show(message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task PerformUpdatePersonAsync(Gendor selectedGender, string photoPath)
        {
            int countryId = Convert.ToInt32(cmbCountry.SelectedValue);

            PersonUpdateDTO updateDto = new PersonUpdateDTO
            {
                PersonID = _personId,
                NationalNo = txtNationalNo.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                SecondName = txtSecondName.Text.Trim(),
                ThirdName = txtThirdName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                DateOfBirth = dtpBirthDate.Value,
                Gendor = selectedGender,
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                NationalityCountryID = countryId,
                ImagePath = photoPath
            };

            OperationResult<bool> result = await _personService.UpdateAsync(updateDto);

            if (result.IsSuccess)
            {
                PersonSaved?.Invoke(_personId);
                Close();
            }
            else
            {
                SetActionButtonsState(true);
                string message = string.IsNullOrWhiteSpace(result.Message) ? "Failed to update person." : result.Message;
                MessageBox.Show(message, "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetActionButtonsState(bool isEnabled)
        {
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
            Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
        }

        private void lnkUploadPhoto_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            SelectProfileImage();
        }

        private void SelectProfileImage()
        {
            using OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Select Person Photo"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadProfileImageSafely(dialog.FileName);
            }
        }

        private void lnkRemovePhoto_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            RemoveProfileImage();
        }

        private void RemoveProfileImage()
        {
            ClearProfileImage();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}