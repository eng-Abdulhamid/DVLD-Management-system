using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;

namespace DVLD.PL
{
    public partial class FrmDeleteDriver : Form
    {
        private readonly int _driverId;
        private DriverService? _driverService;
        private DriverService DriverServiceInstance => _driverService ??= new DriverService();

        public event Action? DeletedSuccessfully;

        public FrmDeleteDriver() : this(-1)
        {
        }

        public FrmDeleteDriver(int driverId)
        {
            InitializeComponent();
            _driverId = driverId;
        }

        private async void FrmDeleteDriver_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (!ValidateDriverId())
            {
                return;
            }

            await LoadDriverCardDataAsync();
        }

        private bool ValidateDriverId()
        {
            if (_driverId <= 0)
            {
                Close();
                return false;
            }

            return true;
        }

        private async Task LoadDriverCardDataAsync()
        {
            SetActionButtonsState(false);

            await DriverCard.LoadDriverInfoAsync(_driverId);

            if (DriverCard.SelectedDriverInfo == null)
            {
                lblWarning.Text = "Driver not found or has already been deleted.";
                btnDelete.Enabled = false;
                btnCancel.Enabled = true;
                return;
            }

            SetActionButtonsState(true);
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this driver? This action cannot be undone.",
                                "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            await PerformDeleteAsync();
        }

        private async Task PerformDeleteAsync()
        {
            SetActionButtonsState(false);

            OperationResult<bool> result = await DriverServiceInstance.DeleteAsync(_driverId);
            HandleDeleteResult(result);

            SetActionButtonsState(true);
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
                ? "Failed to delete the driver record due to active constraints."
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