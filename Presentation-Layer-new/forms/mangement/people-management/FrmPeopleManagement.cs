using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;

namespace DVLD.PL
{
    public partial class FrmPeopleManagement : Form
    {
        public enum enMode
        {
            ManagePeople = 0,
            SelectPerson = 1
        }

        public event Action<int>? OnPersonSelected;

        private readonly enMode _mode;

        public int SelectedPersonID { get; private set; } = -1;

        public FrmPeopleManagement(enMode mode = enMode.ManagePeople)
        {
            _mode = mode;
            InitializeComponent();
            ConfigureModeSettings();
            UpdateActionButtonsState(false);
            CenterEmptyStateOverlay();
        }

        private void ConfigureModeSettings()
        {
            bool isSelectionMode = _mode == enMode.SelectPerson;

            btnEditPerson.Visible = !isSelectionMode;
            btnDeletePerson.Visible = !isSelectionMode;
            btnSelect.Visible = isSelectionMode;

            tsmiSelect.Visible = isSelectionMode;
            tsmiSeparator1.Visible = isSelectionMode;
            tsmiEdit.Visible = !isSelectionMode;
            tsmiDelete.Visible = !isSelectionMode;

            PeopleSearch.PageSize = 1000;
        }

        private void UpdateActionButtonsState(bool hasSelection)
        {
            btnEditPerson.Enabled = hasSelection;
            btnDeletePerson.Enabled = hasSelection;
            btnViewDetails.Enabled = hasSelection;
            btnSelect.Enabled = hasSelection;

            tsmiDetails.Enabled = hasSelection;
            tsmiEdit.Enabled = hasSelection;
            tsmiDelete.Enabled = hasSelection;
            tsmiSelect.Enabled = hasSelection;
        }

        private async void frmPeopleManagement_Load(object? sender, EventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            await HandleRefreshAsync();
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

        private void PeopleSearch_OnSearchResultsReceived(object? sender, OperationResults<PersonReadDTO> results)
        {
            PopulateGrid(results);
        }

        private void PopulateGrid(OperationResults<PersonReadDTO> results)
        {
            dgvPeople.Rows.Clear();

            if (!results.IsSuccess || results.DataList == null || results.DataList.Count == 0)
            {
                DisplayEmptyState();
                return;
            }

            DisplayDataState(results.DataList);
        }

        private void DisplayEmptyState()
        {
            CenterEmptyStateOverlay();
            pnlEmptyState.Visible = true;
            pnlEmptyState.BringToFront();
            UpdateActionButtonsState(false);
            lblRecordCount.Text = "Records: 0";
        }

        private void DisplayDataState(List<PersonReadDTO> people)
        {
            pnlEmptyState.Visible = false;

            foreach (var person in people)
            {
                dgvPeople.Rows.Add(CreatePersonRow(person));
            }

            dgvPeople.ClearSelection();
            UpdateActionButtonsState(false);
            lblRecordCount.Text = $"Records: {people.Count}";
        }

        private static object[] CreatePersonRow(PersonReadDTO person)
        {
            return new object[]
            {
                person.PersonID,
                person.NationalNo,
                person.FullName,
                person.DateOfBirth.ToString("dd MMM yyyy"),
                person.Gendor.ToString(),
                person.CountryName,
                person.Phone,
                string.IsNullOrWhiteSpace(person.Email) ? "-" : person.Email
            };
        }

        private void PeopleSearch_OnTotalCountReceived(int total)
        {
            lblRecordCount.Text = $"Records: {total}";
        }

        private void dgvPeople_SelectionChanged(object? sender, EventArgs e)
        {
            bool hasSelection = dgvPeople.SelectedRows.Count > 0;
            UpdateActionButtonsState(hasSelection);
        }

        private void dgvPeople_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
            {
                return;
            }

            var hit = dgvPeople.HitTest(e.X, e.Y);
            if (hit.RowIndex >= 0)
            {
                dgvPeople.ClearSelection();
                dgvPeople.Rows[hit.RowIndex].Selected = true;
                UpdateActionButtonsState(true);
            }
        }

        private async void dgvPeople_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (_mode == enMode.SelectPerson)
            {
                SelectCurrentPerson();
            }
            else
            {
                await OpenViewPersonCardDialogAsync();
            }
        }

        private void btnAddPerson_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewPersonDialogAsync();
        }

        private void tsmiAdd_Click(object? sender, EventArgs e)
        {
            _ = OpenAddNewPersonDialogAsync();
        }

        private async Task OpenAddNewPersonDialogAsync()
        {
            using var frm = new FrmSavePerson();
            frm.PersonSaved += async (id) => await HandleRefreshAsync();
            await frm.ShowDialogAsync();
        }

        private void btnEditPerson_Click(object? sender, EventArgs e)
        {
            _ = OpenUpdateSelectedPersonDialogAsync();
        }

        private void tsmiEdit_Click(object? sender, EventArgs e)
        {
            _ = OpenUpdateSelectedPersonDialogAsync();
        }

        private async Task OpenUpdateSelectedPersonDialogAsync()
        {
            if (_mode == enMode.SelectPerson)
            {
                return;
            }

            if (TryGetSelectedPersonId(out int id))
            {
                using var frm = new FrmSavePerson(id);
                frm.PersonSaved += async (savedId) => await HandleRefreshAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnDeletePerson_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedPersonDialogAsync();
        }

        private void tsmiDelete_Click(object? sender, EventArgs e)
        {
            _ = OpenDeleteSelectedPersonDialogAsync();
        }

        private async Task OpenDeleteSelectedPersonDialogAsync()
        {
            if (_mode == enMode.SelectPerson)
            {
                return;
            }

            if (TryGetSelectedPersonId(out int id))
            {
                using var frm = new FrmDeletePerson(id);
                frm.DeletedSuccessfully += async () => await HandleRefreshAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewPersonCardDialogAsync();
        }

        private void tsmiDetails_Click(object? sender, EventArgs e)
        {
            _ = OpenViewPersonCardDialogAsync();
        }

        private async Task OpenViewPersonCardDialogAsync()
        {
            if (TryGetSelectedPersonId(out int id))
            {
                using var frm = new FrmPersonCard(id);
                frm.PersonDeleted += async () => await HandleRefreshAsync();
                frm.PersonUpdated += async (savedId) => await HandleRefreshAsync();
                await frm.ShowDialogAsync();
            }
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _ = HandleRefreshAsync();
        }

        private void tsmiRefresh_Click(object? sender, EventArgs e)
        {
            _ = HandleRefreshAsync();
        }

        private async Task HandleRefreshAsync()
        {
            await PeopleSearch.PerformSearchAsync();
        }

        private void btnSelect_Click(object? sender, EventArgs e)
        {
            SelectCurrentPerson();
        }

        private void tsmiSelect_Click(object? sender, EventArgs e)
        {
            SelectCurrentPerson();
        }

        private void SelectCurrentPerson()
        {
            if (TryGetSelectedPersonId(out int id))
            {
                SelectedPersonID = id;
                OnPersonSelected?.Invoke(id);
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnClearSearch_Click(object? sender, EventArgs e)
        {
            _ = HandleClearSearchAsync();
        }

        private async Task HandleClearSearchAsync()
        {
            var searchControls = PeopleSearch.Controls.Find("txtSearch", true);
            if (searchControls.Length > 0)
            {
                searchControls[0].Text = string.Empty;
            }

            await PeopleSearch.PerformSearchAsync();
        }

        private bool TryGetSelectedPersonId(out int personId)
        {
            personId = -1;

            if (dgvPeople.SelectedRows.Count == 0)
            {
                return false;
            }

            var cellValue = dgvPeople.SelectedRows[0].Cells["colPersonID"].Value;
            if (cellValue != null && int.TryParse(cellValue.ToString(), out personId))
            {
                return true;
            }

            return false;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_mode == enMode.SelectPerson)
            {
                if (keyData == Keys.Enter && dgvPeople.SelectedRows.Count > 0)
                {
                    SelectCurrentPerson();
                    return true;
                }
            }
            else
            {
                if (keyData == (Keys.Control | Keys.E))
                {
                    _ = OpenUpdateSelectedPersonDialogAsync();
                    return true;
                }

                if (keyData == Keys.Delete || keyData == (Keys.Control | Keys.D))
                {
                    _ = OpenDeleteSelectedPersonDialogAsync();
                    return true;
                }
            }

            if (keyData == (Keys.Control | Keys.N))
            {
                _ = OpenAddNewPersonDialogAsync();
                return true;
            }

            if (keyData == Keys.F5 || keyData == (Keys.Control | Keys.R))
            {
                _ = HandleRefreshAsync();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}