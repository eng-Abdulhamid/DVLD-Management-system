using DVLD.BLL.DTOs;
using DVLD.BLL.Services;
namespace DVLD.PL
{
    public partial class FrmSaveDriver : Form
    {
        private int _selectedPersonId = -1;
        private readonly DriverService _driverService = new();

        public event Action<int>? DriverSaved;

        public FrmSaveDriver()
        {
            InitializeComponent();
        }

        private void FrmSaveDriver_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            tcWizard.SelectedTab = tpPersonSelection;
            btnSave.Enabled = false;
            lnkEditPerson.Visible = false;

            lblCreatedDateValue.Text = DateTime.Now.ToString("dd MMM yyyy - hh:mm tt");
            //lblCreatedByValue.Text = AppSession.CurrentUser?.UserName ?? "System";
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
            EvaluatePersonSelection();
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
                await LoadPersonInfoAsync(personId);
            };
            selectPersonForm.ShowDialog(this);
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
            await ctrlPersonCard.LoadPersonInfoAsync(personId);
            EvaluatePersonSelection();
        }

        private void EvaluatePersonSelection()
        {
            if (ctrlPersonCard.PersonID > 0)
            {
                _selectedPersonId = ctrlPersonCard.PersonID;
                lnkEditPerson.Visible = true;
                btnNext.Enabled = true;
            }
            else
            {
                _selectedPersonId = -1;
                lnkEditPerson.Visible = false;
                btnNext.Enabled = false;
            }
        }

        private void btnNext_Click(object? sender, EventArgs e)
        {
            if (_selectedPersonId <= 0)
            {
                return;
            }

            lblConfirmPersonName.Text = ctrlPersonCard.SelectedPersonInfo?.FullName ?? "[Unknown]";
            lblPersonIdValue.Text = _selectedPersonId.ToString();

            tcWizard.SelectedTab = tpDriverConfirmation;
            btnSave.Enabled = true;
        }

        private void btnBack_Click(object? sender, EventArgs e)
        {
            tcWizard.SelectedTab = tpPersonSelection;
            btnSave.Enabled = false;
        }

        private async void btnSave_Click(object? sender, EventArgs e)
        {
            await PerformSaveAsync();
        }

        private async Task PerformSaveAsync()
        {
            if (_selectedPersonId <= 0)
            {
                tcWizard.SelectedTab = tpPersonSelection;
                return;
            }

            SetActionButtonsState(false);

            //int currentUserId = AppSession.CurrentUser?.UserID > 0 ? AppSession.CurrentUser.UserID : 1;
            var dto = new DriverAddDTO(_selectedPersonId, 1, DateTime.Now);

            var result = await _driverService.AddAsync(dto);

            if (result.IsSuccess)
            {
                DriverSaved?.Invoke(result.Data);
                Close();
            }
            else
            {
                SetActionButtonsState(true);
                string message = string.IsNullOrWhiteSpace(result.Message) ? "Failed to save driver." : result.Message;
                MessageBox.Show(message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SetActionButtonsState(bool isEnabled)
        {
            btnSave.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
            btnBack.Enabled = isEnabled;
            Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}