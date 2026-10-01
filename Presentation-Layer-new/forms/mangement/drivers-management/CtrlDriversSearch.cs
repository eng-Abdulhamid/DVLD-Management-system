using System.ComponentModel;
namespace DVLD.PL
{
    [DefaultEvent("OnFilterChanged")]
    public partial class CtrlDriversSearch : UserControl
    {
        private static readonly object[] EnglishLettersList =
        {
            "All", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"
        };

        private static readonly object[] FilterColumnsList =
        {
            "Driver ID", "Person ID", "National No.", "Full Name"
        };

        private bool _isInitializing = true;

        [Category("Filter Events")]
        public event Action<string, string, string>? OnFilterChanged;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilterColumn => GetDbColumnName(cbFilterBy.Text);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchText => txtSearch.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Letter => cbSearchByLetter.Text == "All" ? string.Empty : cbSearchByLetter.Text;

        public CtrlDriversSearch()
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
            cbSearchByLetter.Items.AddRange(EnglishLettersList);
            cbSearchByLetter.SelectedIndex = 0;

            cbFilterBy.Items.AddRange(FilterColumnsList);
            cbFilterBy.SelectedIndex = 3;

            UpdatePlaceholder();
            ConfigureInputConstraints(cbFilterBy.Text);
        }

        private void UpdatePlaceholder()
        {
            if (cbFilterBy.SelectedIndex >= 0)
            {
                txtSearch.PlaceholderText = $"Search by {cbFilterBy.Text.ToLower()}...";
            }
        }

        private void ConfigureInputConstraints(string selectedFilter)
        {
            bool isNumeric = selectedFilter is "Driver ID" or "Person ID";
            txtSearch.MaxLength = isNumeric ? 10 : 50;
        }

        private string GetDbColumnName(string displayFilter)
        {
            return displayFilter switch
            {
                "Driver ID" => "DriverID",
                "Person ID" => "PersonID",
                "National No." => "NationalNo",
                "Full Name" => "FullName",
                _ => "FullName"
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

            cbFilterBy.SelectedIndex = 3;
            cbSearchByLetter.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            UpdatePlaceholder();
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

            OnFilterChanged?.Invoke(FilterColumn, SearchText, Letter);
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
            UpdatePlaceholder();
            ConfigureInputConstraints(cbFilterBy.Text);
            searchTimer.Stop();
            TriggerFilterChanged();
        }

        private void cbSearchByLetter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            if (cbSearchByLetter.Text != "All")
            {
                txtSearch.Text = string.Empty;
            }

            TriggerFilterChanged();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (_isInitializing || DesignMode)
            {
                return;
            }

            if (cbSearchByLetter.SelectedIndex != 0 && !string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                _isInitializing = true;
                cbSearchByLetter.SelectedIndex = 0;
                _isInitializing = false;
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
            if (cbFilterBy.Text is "Driver ID" or "Person ID")
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
        }
    }
}