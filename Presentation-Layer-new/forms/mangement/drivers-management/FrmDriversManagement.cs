using DVLD.BLL.DTOs;
using DVLD.BLL.Services;
namespace DVLD.PL
{
    public partial class FrmDriversManagement : Form
    {
        private readonly DriverService _driverService = new();
        private List<DriverReadDTO> _allDrivers = new();
        private List<DriverReadDTO> _filteredDrivers = new();

        public FrmDriversManagement()
        {
            InitializeComponent();
            UpdateActionButtonsState(false);
            CenterEmptyStateOverlay();
        }

        private async void FrmDriversManagement_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            await LoadDriversDataAsync();
        }

        private async Task LoadDriversDataAsync()
        {
            var result = await _driverService.GetAllAsync();
            if (result.IsSuccess && result.DataList != null)
            {
                _allDrivers = result.DataList;
            }
            else
            {
                _allDrivers.Clear();
            }

            ApplyFilter(DriversSearch.FilterColumn, DriversSearch.SearchText, DriversSearch.Letter);
        }

        private void DriversSearch_OnFilterChanged(string filterColumn, string searchText, string letter)
        {
            ApplyFilter(filterColumn, searchText, letter);
        }

        private void ApplyFilter(string filterColumn, string searchText, string letter)
        {
            IEnumerable<DriverReadDTO> query = _allDrivers;

            if (!string.IsNullOrEmpty(letter))
            {
                query = query.Where(d => d.GetType().GetProperty("FullName")?.GetValue(d)?.ToString()?.StartsWith(letter, StringComparison.OrdinalIgnoreCase) == true);
            }

            if (!string.IsNullOrWhiteSpace(filterColumn) && !string.IsNullOrWhiteSpace(searchText))
            {
                string search = searchText.ToLower();
                query = filterColumn switch
                {
                    "DriverID" => query.Where(d => d.DriverID.ToString().Contains(search)),
                    "PersonID" => query.Where(d => d.PersonID.ToString().Contains(search)),
                    "NationalNo" => query.Where(d => d.GetType().GetProperty("NationalNo")?.GetValue(d)?.ToString()?.ToLower().Contains(search) == true),
                    "FullName" => query.Where(d => d.GetType().GetProperty("FullName")?.GetValue(d)?.ToString()?.ToLower().Contains(search) == true),
                    _ => query
                };
            }

            _filteredDrivers = query.ToList();
            PopulateGrid();
        }

        private void PopulateGrid()
        {
            dgvDrivers.Rows.Clear();

            if (_filteredDrivers.Count == 0)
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

            foreach (var driver in _filteredDrivers)
            {
                dgvDrivers.Rows.Add(CreateDriverRow(driver));
            }

            dgvDrivers.ClearSelection();
            UpdateActionButtonsState(false);
            lblRecordCount.Text = $"Records: {_filteredDrivers.Count}";
        }

        private static object[] CreateDriverRow(DriverReadDTO driver)
        {
            return new object[]
            {
                driver.DriverID,
                driver.PersonID,
                driver.CreatedByUserID,
                driver.CreatedDate.ToString("dd MMM yyyy")
            };
        }

        private void UpdateActionButtonsState(bool hasSelection)
        {
            btnEditPerson.Enabled = hasSelection;
            btnDeleteDriver.Enabled = hasSelection;
            btnViewDetails.Enabled = hasSelection;

            tsmiDetails.Enabled = hasSelection;
            tsmiEditPerson.Enabled = hasSelection;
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

        private void dgvDrivers_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = dgvDrivers.SelectedRows.Count > 0;
            UpdateActionButtonsState(hasSelection);
        }

        private void dgvDrivers_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            var hit = dgvDrivers.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0)
            {
                dgvDrivers.ClearSelection();
                dgvDrivers.Rows[hit.RowIndex].Selected = true;
                UpdateActionButtonsState(true);
            }
        }

        private async void dgvDrivers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            await OpenViewDriverCardDialogAsync();
        }

        private void btnAddDriver_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewDriverDialogAsync();
        }

        private void tsmiAdd_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewDriverDialogAsync();
        }

        private async Task OpenAddNewDriverDialogAsync()
        {
            using var frm = new FrmSaveDriver();
            frm.DriverSaved += async (_) => await LoadDriversDataAsync();
            await frm.ShowDialogAsync();
        }

        private void btnEditPerson_Click(object? sender, EventArgs e)
        {
            _ = OpenEditPersonDialogAsync();
        }

        private void tsmiEditPerson_Click(object? sender, EventArgs e)
        {
            _ = OpenEditPersonDialogAsync();
        }

        private async Task OpenEditPersonDialogAsync()
        {
            if (TryGetSelectedPersonId(out int personId))
            {
                using var frm = new FrmSavePerson(personId);
                frm.PersonSaved += async (_) => await LoadDriversDataAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnDeleteDriver_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedDriverDialogAsync();
        }

        private void tsmiDelete_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedDriverDialogAsync();
        }

        private async Task OpenDeleteSelectedDriverDialogAsync()
        {
            if (TryGetSelectedDriverId(out int driverId))
            {
                using var frm = new FrmDeleteDriver(driverId);
                frm.DeletedSuccessfully += async () => await LoadDriversDataAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewDriverCardDialogAsync();
        }

        private void tsmiDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewDriverCardDialogAsync();
        }

        private async Task OpenViewDriverCardDialogAsync()
        {
            if (TryGetSelectedDriverId(out int driverId))
            {
                using var frm = new FrmDriverCard(driverId);
                await frm.ShowDialogAsync();
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _ = LoadDriversDataAsync();
        }

        private void tsmiRefresh_Click(object? sender, EventArgs e)
        {
            _ = LoadDriversDataAsync();
        }

        private void btnClearSearch_Click(object? sender, EventArgs e)
        {
            DriversSearch.ClearFilter();
        }

        private bool TryGetSelectedDriverId(out int driverId)
        {
            driverId = -1;

            if (dgvDrivers.SelectedRows.Count == 0)
            {
                return false;
            }

            var cellValue = dgvDrivers.SelectedRows[0].Cells["colDriverID"].Value;
            if (cellValue != null && int.TryParse(cellValue.ToString(), out driverId))
            {
                return true;
            }

            return false;
        }

        private bool TryGetSelectedPersonId(out int personId)
        {
            personId = -1;

            if (dgvDrivers.SelectedRows.Count == 0)
            {
                return false;
            }

            var cellValue = dgvDrivers.SelectedRows[0].Cells["colPersonID"].Value;
            if (cellValue != null && int.TryParse(cellValue.ToString(), out personId))
            {
                return true;
            }

            return false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.N))
            {
                _ = OpenAddNewDriverDialogAsync();
                return true;
            }

            if (keyData == (Keys.Control | Keys.E))
            {
                _ = OpenEditPersonDialogAsync();
                return true;
            }

            if (keyData == Keys.Delete || keyData == (Keys.Control | Keys.D))
            {
                _ = OpenDeleteSelectedDriverDialogAsync();
                return true;
            }

            if (keyData == Keys.F5 || keyData == (Keys.Control | Keys.R))
            {
                _ = LoadDriversDataAsync();
                return true;
            }

            if (keyData == (Keys.Control | Keys.F))
            {
                DriversSearch.FocusSearchBox();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}