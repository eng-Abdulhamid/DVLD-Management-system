using System.ComponentModel;
using DVLD.PL.Global;
using DVLD.PL.Theme;

namespace DVLD.PL.Management;

public partial class ctrlPagination : UserControl
{
    private bool _isInitializing = true;
    private int _currentPage = 1;
    private int _totalRecords = 0;

    [Category("Pagination")]
    public event EventHandler? OnPageChanged;

    [Category("Pagination")]
    public event EventHandler? OnPageSizeChanged;

    [Category("Pagination")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int PageSize
    {
        get => int.TryParse(cmbPageSize.Text, out int size) ? size : 25;
        set
        {
            if (PageSize == value) return;
            cmbPageSize.Text = value.ToString();
        }
    }

    [Category("Pagination")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            int clampedValue = Math.Max(1, value);
            if (_currentPage == clampedValue) return;

            _currentPage = clampedValue;
            UpdateUI();
        }
    }

    [Category("Pagination")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TotalRecords
    {
        get => _totalRecords;
        set
        {
            int clampedValue = Math.Max(0, value);
            if (_totalRecords == clampedValue) return;

            _totalRecords = clampedValue;
            AdjustCurrentPageWithinBounds();
            UpdateUI();
        }
    }

    [Browsable(false)]
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalRecords / PageSize) : 0;

    public ctrlPagination()
    {
        InitializeComponent();

        if (UIUtility.IsDesignMode) return;

        InitializeComboBox();
        RegisterEvents();

        _isInitializing = false;
        UpdateUI();
    }

    private void InitializeComboBox()
    {
        cmbPageSize.Items.Clear();
        cmbPageSize.Items.AddRange(["10", "25", "50", "100"]);
        cmbPageSize.SelectedIndex = 1;
    }

    private void RegisterEvents()
    {
        btnNextPage.Click += BtnNextPage_Click;
        btnPrevPage.Click += BtnPrevPage_Click;
        cmbPageSize.SelectedIndexChanged += CmbPageSize_SelectedIndexChanged;
    }

    private void BtnNextPage_Click(object? sender, EventArgs e)
    {
        if (CurrentPage < TotalPages)
        {
            CurrentPage++;
            OnPageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void BtnPrevPage_Click(object? sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            OnPageChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void CmbPageSize_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_isInitializing) return;

        CurrentPage = 1;
        OnPageSizeChanged?.Invoke(this, EventArgs.Empty);
    }

    public void UpdateUI()
    {
        if (TotalRecords == 0)
        {
            RenderEmptyState();
            return;
        }

        RenderActiveState();
    }

    private void RenderEmptyState()
    {
        lblPaginationInfo.Text = "0-0 of 0";
        btnPrevPage.Enabled = false;
        btnNextPage.Enabled = false;
    }

    private void RenderActiveState()
    {
        int startRecord = ((CurrentPage - 1) * PageSize) + 1;
        int endRecord = Math.Min(CurrentPage * PageSize, TotalRecords);

        lblPaginationInfo.Text = $"{startRecord}-{endRecord} of {TotalRecords}";

        btnPrevPage.Enabled = CurrentPage > 1;
        btnNextPage.Enabled = CurrentPage < TotalPages;
    }

    private void AdjustCurrentPageWithinBounds()
    {
        if (TotalPages > 0 && _currentPage > TotalPages)
        {
            _currentPage = TotalPages;
        }
    }

    public void Reset()
    {
        _currentPage = 1;
        _totalRecords = 0;
        UpdateUI();
    }
}