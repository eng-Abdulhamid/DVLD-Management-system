using DVLD.BLL.DTOs;
using DVLD.BLL.Services;

namespace DVLD.PL
{
    public partial class FrmUsersManagement : Form
    {
        private readonly UserService _userService = new();
        private List<UserReadDTO> _allUsers = new();
        private List<UserReadDTO> _filteredUsers = new();

        public FrmUsersManagement()
        {
            InitializeComponent();
            UpdateActionButtonsState(false);
            CenterEmptyStateOverlay();
        }

        private async void FrmUsersManagement_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            await LoadUsersDataAsync();
        }

        private async Task LoadUsersDataAsync()
        {
            var result = await _userService.GetAllAsync();
            if (result.IsSuccess && result.DataList != null)
            {
                _allUsers = result.DataList;
            }
            else
            {
                _allUsers.Clear();
            }

            ApplyFilter(UsersSearch.FilterColumn, UsersSearch.SearchText, UsersSearch.IsActiveStatus);
        }

        private void UsersSearch_OnFilterChanged(string filterColumn, string searchText, bool? isActive)
        {
            ApplyFilter(filterColumn, searchText, isActive);
        }

        private void ApplyFilter(string filterColumn, string searchText, bool? isActive)
        {
            IEnumerable<UserReadDTO> query = _allUsers;

            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(filterColumn) && !string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.ToLower();
                query = filterColumn switch
                {
                    "UserID" => query.Where(u => u.UserID.ToString().Contains(search)),
                    "PersonID" => query.Where(u => u.PersonID.ToString().Contains(search)),
                    "UserName" => query.Where(u => u.UserName.ToLower().Contains(search)),
                    _ => query
                };
            }

            _filteredUsers = query.ToList();
            PopulateGrid();
        }

        private void PopulateGrid()
        {
            dgvUsers.Rows.Clear();

            if (_filteredUsers.Count == 0)
            {
                DisplayEmptyState();
                return;
            }

            DisplayDataState();
        }

        private void DisplayEmptyState()
        {
            CenterEmptyStateOverlay();
            pnlEmptyState.Visible = true;
            pnlEmptyState.BringToFront();
            UpdateActionButtonsState(false);
            lblRecordCount.Text = "Records: 0";
        }

        private void DisplayDataState()
        {
            pnlEmptyState.Visible = false;

            foreach (var user in _filteredUsers)
            {
                dgvUsers.Rows.Add(CreateUserRow(user));
            }

            dgvUsers.ClearSelection();
            UpdateActionButtonsState(false);
            lblRecordCount.Text = $"Records: {_filteredUsers.Count}";
        }

        private static object[] CreateUserRow(UserReadDTO user)
        {
            return new object[]
            {
                user.UserID,
                user.PersonID,
                user.UserName,
                user.IsActive ? "Yes" : "No"
            };
        }

        private void UpdateActionButtonsState(bool hasSelection)
        {
            btnEditUser.Enabled = hasSelection;
            btnDeleteUser.Enabled = hasSelection;
            btnViewDetails.Enabled = hasSelection;

            tsmiDetails.Enabled = hasSelection;
            tsmiEdit.Enabled = hasSelection;
            tsmiDelete.Enabled = hasSelection;
        }

        private void pnlMain_Resize(object? sender, EventArgs e)
        {
            CenterEmptyStateOverlay();
        }

        private void CenterEmptyStateOverlay()
        {
            if (pnlEmptyState == null || pnlMain == null || pnlTopBar == null)
            {
                return;
            }

            int topOffset = pnlTopBar.Bottom;
            int visibleHeight = pnlMain.ClientSize.Height - topOffset;
            int visibleWidth = pnlMain.ClientSize.Width;

            int x = Math.Max(0, (visibleWidth - pnlEmptyState.Width) / 2);
            int y = Math.Max(topOffset, topOffset + (visibleHeight - pnlEmptyState.Height) / 2);

            pnlEmptyState.Location = new Point(x, y);
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = dgvUsers.SelectedRows.Count > 0;
            UpdateActionButtonsState(hasSelection);
        }

        private void dgvUsers_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            var hit = dgvUsers.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0)
            {
                dgvUsers.ClearSelection();
                dgvUsers.Rows[hit.RowIndex].Selected = true;
                UpdateActionButtonsState(true);
            }
        }

        private async void dgvUsers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            await OpenViewUserCardDialogAsync();
        }

        private void btnAddUser_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewUserDialogAsync();
        }

        private void tsmiAdd_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewUserDialogAsync();
        }

        private async Task OpenAddNewUserDialogAsync()
        {
            using var frm = new FrmSaveUser();
            frm.UserSaved += async (id) => await LoadUsersDataAsync();
            await frm.ShowDialogAsync();
        }

        private void btnEditUser_Click(object? sender, EventArgs e)
        {
            _ = OpenUpdateSelectedUserDialogAsync();
        }

        private void tsmiEdit_Click(object? sender, EventArgs e)
        {
            _ = OpenUpdateSelectedUserDialogAsync();
        }

        private async Task OpenUpdateSelectedUserDialogAsync()
        {
            if (TryGetSelectedUserId(out int id))
            {
                using var frm = new FrmSaveUser(id);
                frm.UserSaved += async (savedId) => await LoadUsersDataAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnDeleteUser_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedUserDialogAsync();
        }

        private void tsmiDelete_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedUserDialogAsync();
        }

        private async Task OpenDeleteSelectedUserDialogAsync()
        {
            if (TryGetSelectedUserId(out int id))
            {
                using var frm = new FrmDeleteUser(id);
                frm.DeletedSuccessfully += async () => await LoadUsersDataAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewUserCardDialogAsync();
        }

        private void tsmiDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewUserCardDialogAsync();
        }

        private async Task OpenViewUserCardDialogAsync()
        {
            if (TryGetSelectedUserId(out int id))
            {
                using var frm = new FrmUserCard(id);
                await frm.ShowDialogAsync();
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _ = LoadUsersDataAsync();
        }

        private void tsmiRefresh_Click(object? sender, EventArgs e)
        {
            _ = LoadUsersDataAsync();
        }

        private void btnClearSearch_Click(object? sender, EventArgs e)
        {
            UsersSearch.ClearFilter();
        }

        private bool TryGetSelectedUserId(out int userId)
        {
            userId = -1;

            if (dgvUsers.SelectedRows.Count == 0)
            {
                return false;
            }

            var cellValue = dgvUsers.SelectedRows[0].Cells["colUserID"].Value;
            if (cellValue != null && int.TryParse(cellValue.ToString(), out userId))
            {
                return true;
            }

            return false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N))
            {
                _ = OpenAddNewUserDialogAsync();
                return true;
            }

            if (keyData == (Keys.Control | Keys.E))
            {
                _ = OpenUpdateSelectedUserDialogAsync();
                return true;
            }

            if (keyData == Keys.Delete || keyData == (Keys.Control | Keys.D))
            {
                _ = OpenDeleteSelectedUserDialogAsync();
                return true;
            }

            if (keyData == Keys.F5 || keyData == (Keys.Control | Keys.R))
            {
                _ = LoadUsersDataAsync();
                return true;
            }

            if (keyData == (Keys.Control | Keys.F))
            {
                UsersSearch.FocusSearchBox();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}