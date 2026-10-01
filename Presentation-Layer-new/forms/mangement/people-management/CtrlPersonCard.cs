using DVLD.BLL.DTOs;
using DVLD.BLL.OperationResults;
using DVLD.BLL.Services;
using DVLD.PL.Properties;

namespace DVLD.PL;

public partial class CtrlPersonCard : UserControl
{
    private int _personId = -1;
    private readonly PersonService _personService = new();

    public int PersonID => _personId;
    public PersonReadDTO? SelectedPersonInfo { get; private set; }

    public CtrlPersonCard()
    {
        InitializeComponent();
        ResetCard();
    }

    public async Task LoadPersonInfoAsync(int personId)
    {
        if (personId <= 0)
        {
            ResetCard();
            return;
        }

        SetLoadingState();
        OperationResult<PersonReadDTO> result = await _personService.GetByIdAsync(personId);
        HandleLoadResult(result);
    }

    public async Task LoadPersonInfoByNationalNoAsync(string nationalNo)
    {
        if (string.IsNullOrWhiteSpace(nationalNo))
        {
            ResetCard();
            return;
        }

        SetLoadingState();
        OperationResult<PersonReadDTO> result = await _personService.GetByNationalNoAsync(nationalNo);
        HandleLoadResult(result);
    }

    public void ResetCard()
    {
        _personId = -1;
        SelectedPersonInfo = null;

        lblPersonID.Text = "[????]";
        lblNationalNo.Text = "[????]";
        lblFullName.Text = "No Person Selected";
        lblGender.Text = "[????]";
        lblEmail.Text = "[????]";
        lblPhone.Text = "[????]";
        lblDateOfBirth.Text = "[????]";
        lblCountry.Text = "[????]";
        lblAddress.Text = "[????]";

        pbPersonImage.Image = Resources.User;
    }

    private void SetLoadingState()
    {
        lblFullName.Text = "Loading details...";
    }

    private void HandleLoadResult(OperationResult<PersonReadDTO> result)
    {
        if (result is { IsSuccess: true, Data: not null })
        {
            _personId = result.Data.PersonID;
            SelectedPersonInfo = result.Data;
            FillCard(result.Data);
        }
        else
        {
            ResetCard();
        }
    }

    private void FillCard(PersonReadDTO person)
    {
        lblPersonID.Text = person.PersonID.ToString();
        lblNationalNo.Text = person.NationalNo;
        lblFullName.Text = person.FullName;
        lblGender.Text = person.Gendor.ToString();
        lblEmail.Text = string.IsNullOrWhiteSpace(person.Email) ? "Not Provided" : person.Email;
        lblPhone.Text = person.Phone;
        lblDateOfBirth.Text = $"{person.DateOfBirth:dd MMM yyyy} ({person.Age} years)";
        lblCountry.Text = person.CountryName;
        lblAddress.Text = person.Address;

        LoadPersonImage(person.ImagePath);
    }

    private void LoadPersonImage(string? imagePath)
    {
        if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
        {
            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            pbPersonImage.Image = new Bitmap(stream);
        }
        else
        {
            pbPersonImage.Image = Resources.User;
        }
    }
}