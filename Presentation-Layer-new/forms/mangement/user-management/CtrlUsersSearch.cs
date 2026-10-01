using System.ComponentModel;
namespace DVLD.PL
{
    [DefaultEvent("OnFilterChanged")]
    public partial class CtrlUsersSearch : UserControl
    {
        private static readonly object[] FilterColumnsList =
        {
            "User ID", "Person ID", "Username"
        };

        private static readonly object[] StatusOptionsList =
        {
            "All", "Active", "Inactive"
        };

        private bool _isInitializing = true;

        [Category("Filter Events")]
        public event Action<string, string, bool?>? OnFilterChanged;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilterColumn => GetDbColumnName(cbFilterBy.Text);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText => txtSearch.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool? IsActiveStatus => cbIsActive.Text switch
        {
            "Active" => true,
            "Inactive" => false,
            _ => null
        };

        public CtrlUsersSearch()
        {
            InitializeComponent();

            if (DesignMode)
            {
                return;
            }

            InitializeControlsData();
            _isInitializing = false;
        }

        private void InitializeControlsData()
        {
            cbFilterBy.Items.AddRange(FilterColumnsList);
            cbFilterBy.SelectedIndex = 2;

            cbIsActive.Items.AddRange(StatusOptionsList);
            cbIsActive.SelectedIndex = 0;

            ConfigureInputConstraints(cbFilterBy.Text);
        }

        private void ConfigureInputConstraints(string selectedFilter)
        {
            bool isNumeric = selectedFilter is "User ID" or "Person ID";
            txtSearch.MaxLength = isNumeric ? 10 : 30;
        }

        private string GetDbColumnName(string displayFilter)
        {
            return displayFilter switch
            {
                "User ID" => "UserID",
                "Person ID" => "PersonID",
                "Username" => "UserName",
                _ => "UserName"
            };
        }

        public void FocusSearchBox()
        {
            if (txtSearch.CanFocus)
            {
                txtSearch.Focus();
            }
            else
            {
                cbFilterBy.Focus();
            }
        }

        public void ClearFilter()
        {
            _isInitializing = true;
            cbFilterBy.SelectedIndex = 2;
            cbIsActive.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            ConfigureInputConstraints(cbFilterBy.Text);
            _isInitializing = false;

            TriggerFilterChanged();
        }

        private void TriggerFilterChanged()
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            OnFilterChanged?.Invoke(FilterColumn, SearchText, IsActiveStatus);
        }

        private void searchTimer_Tick(object? sender, EventArgs e)
        {
            searchTimer.Stop();
            TriggerFilterChanged();
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            txtSearch.Text = string.Empty;
            ConfigureInputConstraints(cbFilterBy.Text);
            searchTimer.Stop();
            TriggerFilterChanged();
        }

        private void cbIsActive_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            TriggerFilterChanged();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            searchTimer.Stop();
            searchTimer.Start();
        }

        private void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (DesignMode)
            {
                return;
            }

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                searchTimer.Stop();
                TriggerFilterChanged();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                searchTimer.Stop();
                txtSearch.Text = string.Empty;
            }
        }

        private void txtSearch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text is "User ID" or "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
    }
}