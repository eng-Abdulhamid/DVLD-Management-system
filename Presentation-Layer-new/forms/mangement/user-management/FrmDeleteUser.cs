using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
namespace DVLD.PL
{
    public partial class FrmDeleteUser : Form
    {
        private readonly int _userId;
        private UserService? _userService;
        private UserService UserServiceInstance => _userService ??= new UserService();

        public event Action? DeletedSuccessfully;

        public FrmDeleteUser() : this(-1)
        {
        }

        public FrmDeleteUser(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private async void frmDeleteUser_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (!ValidateUserId())
            {
                return;
            }

            await LoadUserCardDataAsync();
        }

        private bool ValidateUserId()
        {
            if (_userId <= 0)
            {
                Close();
                return false;
            }

            return true;
        }

        private async Task LoadUserCardDataAsync()
        {
            await UserCard.LoadUserInfoAsync(_userId);
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            await PerformDeleteAsync();
        }

        private async Task PerformDeleteAsync()
        {
            SetActionButtonsState(false);

            OperationResult<bool> result = await UserServiceInstance.DeleteAsync(_userId);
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
                ? "Failed to delete the user record."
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