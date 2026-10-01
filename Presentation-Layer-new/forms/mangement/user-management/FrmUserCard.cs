using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.PL
{
    public partial class FrmUserCard : Form
    {
        private readonly int _userId;

        public FrmUserCard() : this(-1)
        {
        }

        public FrmUserCard(int userId)
        {
            InitializeComponent();
            _userId = userId;
            btnEdit.BringToFront();
        }

        private async void FrmUserCard_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (_userId <= 0)
            {
                Close();
                return;
            }

            await LoadUserDataAsync();
        }

        private async Task LoadUserDataAsync()
        {
            btnEdit.Enabled = false;

            await UserCard.LoadUserInfoAsync(_userId);

            if (UserCard.SelectedUserInfo == null)
            {
                Close();
                return;
            }

            btnEdit.Enabled = true;
        }

        private async void btnEdit_Click(object? sender, EventArgs e)
        {
            await OpenEditUserDialogAsync();
        }

        private async Task OpenEditUserDialogAsync()
        {
            var user = UserCard.SelectedUserInfo;
            if (user == null || user.UserID <= 0)
            {
                return;
            }

            using var frm = new FrmSaveUser(user.UserID);
            frm.UserSaved += async (_) =>
            {
                await LoadUserDataAsync();
            };
            await frm.ShowDialogAsync();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}