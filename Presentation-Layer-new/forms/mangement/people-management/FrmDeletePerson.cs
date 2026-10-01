using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;

namespace DVLD.PL
{
    public partial class FrmDeletePerson : Form
    {
        private readonly int _personId;
        private PersonService? _personService;
        private PersonService PersonServiceInstance => _personService ??= new PersonService();
        public event Action? DeletedSuccessfully;
        public FrmDeletePerson() : this(-1)
        {
        }

        public FrmDeletePerson(int personId)
        {
            InitializeComponent();
            _personId = personId;
        }
        private async void frmDeletePerson_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (!ValidatePersonId())
            {
                return;
            }

            await LoadPersonCardDataAsync();
        }
        private bool ValidatePersonId()
        {
            if (_personId <= 0)
            {
                Close();
                return false;
            }

            return true;
        }

        private async Task LoadPersonCardDataAsync()
        {
            await PersonCard.LoadPersonInfoAsync(_personId);
        }
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            await PerformDeleteAsync();
        }

        private async Task PerformDeleteAsync()
        {
            SetActionButtonsState(isEnabled: false);

            OperationResult<bool> result = await PersonServiceInstance.DeleteAsync(_personId);
            HandleDeleteResult(result);

            SetActionButtonsState(isEnabled: true);
        }

        private void HandleDeleteResult(OperationResult<bool> result)
        {
            if (result.IsSuccess)
            {
                OnDeleteSuccess();
            }
            else
            {
                OnDeleteFailure(result.Message);
            }
        }

        private void OnDeleteSuccess()
        {
            DeletedSuccessfully?.Invoke();
            Close();
        }

        private void OnDeleteFailure(string? errorMessage)
        {
            string message = string.IsNullOrWhiteSpace(errorMessage)
                ? "Failed to delete the person record."
                : errorMessage;

            MessageBox.Show(message, "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void SetActionButtonsState(bool isEnabled)
        {
            btnDelete.Enabled = isEnabled;
            btnCancel.Enabled = isEnabled;
        }
        private void btnCancel_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}