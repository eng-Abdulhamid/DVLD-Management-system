using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.PL
{
    public partial class CtrlPeopleSearch : UserControl
    {
        private static readonly object[] EnglishLettersList =
        {
            "All", "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"
        };

        private static readonly object[] GenderTypesList =
        {
            "Both", "Male", "Female"
        };

        private static readonly object[] PersonColumnsList =
        {
            "Person ID", "National no.", "First name", "Second name",
            "Third name", "Last name", "Year of birth", "Nationality", "Phone", "Email"
        };
        private PersonService? _personService;
        private PersonService PersonServiceInstance => _personService ??= new PersonService();

        private CancellationTokenSource? _searchCts;
        private byte? _selectedGender;
        private bool _isInitializing = true;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PageNumber { get; set; } = 1;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PageSize { get; set; } = 25;

        public event Action<string>? SearchTextChanged;
        public event EventHandler<OperationResults<PersonReadDTO>>? OnSearchResultsReceived;
        public event Action<int>? OnTotalCountReceived;
        public CtrlPeopleSearch()
        {
            InitializeComponent();

            InitializeControlsData();
            _isInitializing = false;
        }
        public async Task PerformSearchAsync()
        {
            _searchCts?.Cancel();
            _searchCts?.Dispose();
            _searchCts = new CancellationTokenSource();
            var cancellationToken = _searchCts.Token;

            try
            {
                var searchParams = GetCurrentSearchParameters();

                await UpdateTotalRecordsCountAsync(searchParams, cancellationToken);
                await FetchAndBroadcastSearchResultsAsync(searchParams, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                // Discard stale operations gracefully
            }
        }
        private (string FilterColumn, string SearchValue, string Letter, byte? Gender) GetCurrentSearchParameters()
        {
            string filterColumn = GetFilterColumnName();
            string searchValue = txtSearch.Text.Trim();
            string letter = cbSearchByLetter.Text == "All" ? string.Empty : cbSearchByLetter.Text;

            return (filterColumn, searchValue, letter, _selectedGender);
        }
        private string GetFilterColumnName()
        {
            return cbFilterBy.Text switch
            {
                "Person ID" => "PersonID",
                "National no." => "NationalNo",
                "First name" => "FirstName",
                "Second name" => "SecondName",
                "Third name" => "ThirdName",
                "Last name" => "LastName",
                "Year of birth" => "DateOfBirth",
                "Nationality" => "CountryName",
                "Phone" => "Phone",
                "Email" => "Email",
                _ => "FirstName"
            };
        }
        private async Task UpdateTotalRecordsCountAsync(
            (string Column, string Value, string Letter, byte? Gender) p,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int totalCount = await PersonServiceInstance.GetSearchCountAsync(
                p.Column, p.Value, p.Letter, p.Gender);

            cancellationToken.ThrowIfCancellationRequested();

            OnTotalCountReceived?.Invoke(totalCount);
        }
        private async Task FetchAndBroadcastSearchResultsAsync(
            (string Column, string Value, string Letter, byte? Gender) p,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var results = await PersonServiceInstance.SearchPeoplePagedAsync(
                p.Column, p.Value, p.Letter, p.Gender, PageNumber, PageSize);

            cancellationToken.ThrowIfCancellationRequested();

            OnSearchResultsReceived?.Invoke(this, results);
        }
        private async Task ResetPaginationAndSearchAsync(bool clearSearchText = false)
        {
            PageNumber = 1;

            if (clearSearchText)
            {
                txtSearch.Text = string.Empty;
            }

            searchTimer.Stop();
            await PerformSearchAsync();
        }

        private void UpdatePlaceholder()
        {
            if (cbFilterBy.SelectedIndex >= 0)
            {
                txtSearch.PlaceholderText = $"Search by {cbFilterBy.Text.ToLower()}...";
            }
        }
        private void ctrlPeopleSearch_Load(object? sender, EventArgs e)
        {
            UpdatePlaceholder();
        }

        private async void searchTimer_Tick(object? sender, EventArgs e)
        {
            searchTimer.Stop();
            await PerformSearchAsync();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchTextChanged?.Invoke(txtSearch.Text);

            if (_isInitializing)
            {
                return;
            }

            PageNumber = 1;

            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                searchTimer.Stop();
                _ = PerformSearchAsync();
                return;
            }

            if (cbSearchByLetter.SelectedIndex != 0)
            {
                _isInitializing = true;
                cbSearchByLetter.SelectedIndex = 0;
                _isInitializing = false;
            }

            searchTimer.Stop();
            searchTimer.Start();
        }

        private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ResetPaginationAndSearchAsync(clearSearchText: false);
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                await ResetPaginationAndSearchAsync(clearSearchText: true);
            }
        }

        private async void cbSearchByLetter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            bool shouldClearText = cbSearchByLetter.Text != "All";
            await ResetPaginationAndSearchAsync(clearSearchText: shouldClearText);
        }

        private async void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            UpdatePlaceholder();
            await ResetPaginationAndSearchAsync(clearSearchText: true);
        }

        private async void cbByGender_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isInitializing)
            {
                return;
            }

            byte? newGender = cbByGender.Text switch
            {
                "Male" => 0,
                "Female" => 1,
                _ => null
            };

            if (_selectedGender == newGender)
            {
                return;
            }

            _selectedGender = newGender;
            await ResetPaginationAndSearchAsync(clearSearchText: false);
        }
        private void InitializeControlsData()
        {
            cbSearchByLetter.Items.AddRange(EnglishLettersList);
            cbSearchByLetter.SelectedIndex = 0;

            cbByGender.Items.AddRange(GenderTypesList);
            cbByGender.SelectedIndex = 0;

            cbFilterBy.Items.AddRange(PersonColumnsList);
            cbFilterBy.SelectedIndex = 2;

            UpdatePlaceholder();
        }
        partial void DisposeLogic(bool disposing)
        {
            if (disposing)
            {
                _searchCts?.Cancel();
                _searchCts?.Dispose();
                _searchCts = null;
            }
        }
    }
}