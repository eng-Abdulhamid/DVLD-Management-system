using DVLD.BLL.DTOs;
using DVLD.BLL.Services;
namespace DVLD.PL;

public partial class CtrlDriverCard : UserControl
{
    private int _driverId = -1;
    private readonly DriverService _driverService = new();

    public int DriverID => _driverId;
    public DriverReadDTO? SelectedDriverInfo { get; private set; }

    public CtrlDriverCard()
    {
        InitializeComponent();
        ResetCard();
    }

    public async Task LoadDriverInfoAsync(int driverId)
    {
        if (DesignMode)
        {
            return;
        }

        if (driverId <= 0)
        {
            ResetCard();
            SetErrorState();
            return;
        }

        var result = await _driverService.GetByIdAsync(driverId);
        if (result is { IsSuccess: true, Data: not null })
        {
            await LoadDriverInfoAsync(result.Data);
        }
        else
        {
            ResetCard();
            SetErrorState();
        }
    }

    public async Task LoadDriverInfoAsync(DriverReadDTO? driver)
    {
        if (DesignMode)
        {
            return;
        }

        if (driver == null)
        {
            ResetCard();
            SetErrorState();
            return;
        }

        _driverId = driver.DriverID;
        SelectedDriverInfo = driver;

        await ctrlPersonCard.LoadPersonInfoAsync(driver.PersonID);
        PopulateDriverDetails(driver);
    }

    private void PopulateDriverDetails(DriverReadDTO driver)
    {
        lblDriverID.Text = driver.DriverID.ToString();
        lblCreatedByUserID.Text = driver.CreatedByUserID.ToString();
        lblCreatedDate.Text = driver.CreatedDate.ToString("dd MMM yyyy");

        lblDriverID.ForeColor = Color.FromArgb(15, 23, 42);
        gbDriverInfo.Text = "Driver Information (Active)";
    }

    private void SetErrorState()
    {
        lblDriverID.Text = "Not Found";
        lblDriverID.ForeColor = Color.FromArgb(239, 68, 68);
        gbDriverInfo.Text = "Driver Information (Invalid)";
    }

    public void ResetCard()
    {
        _driverId = -1;
        SelectedDriverInfo = null;

        ctrlPersonCard.ResetCard();

        lblDriverID.Text = "[????]";
        lblCreatedByUserID.Text = "[????]";
        lblCreatedDate.Text = "[????]";

        lblDriverID.ForeColor = Color.FromArgb(15, 23, 42);
        gbDriverInfo.Text = "Driver Information";
    }
}