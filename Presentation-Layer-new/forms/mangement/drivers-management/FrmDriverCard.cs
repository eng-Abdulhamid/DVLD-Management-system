using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.PL
{
    public partial class FrmDriverCard : Form
    {
        private readonly int _driverId;

        public FrmDriverCard() : this(-1)
        {
        }

        public FrmDriverCard(int driverId)
        {
            InitializeComponent();
            _driverId = driverId;
            btnEdit.BringToFront();
        }

        private async void FrmDriverCard_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (_driverId <= 0)
            {
                Close();
                return;
            }

            await LoadDriverDataAsync();
        }

        private async Task LoadDriverDataAsync()
        {
            btnEdit.Enabled = false;

            await DriverCard.LoadDriverInfoAsync(_driverId);

            if (DriverCard.SelectedDriverInfo == null)
            {
                Close();
                return;
            }

            btnEdit.Enabled = true;
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            await OpenEditPersonDialogAsync();
        }

        private async Task OpenEditPersonDialogAsync()
        {
            var driver = DriverCard.SelectedDriverInfo;
            if (driver == null || driver.PersonID <= 0)
            {
                return;
            }

            using var frm = new FrmSavePerson(driver.PersonID);
            frm.PersonSaved += async (_) =>
            {
                await LoadDriverDataAsync();
            };
            await frm.ShowDialogAsync();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}