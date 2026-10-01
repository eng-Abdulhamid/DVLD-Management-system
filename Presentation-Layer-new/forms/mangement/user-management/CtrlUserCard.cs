using DVLD.BLL.DTOs;
using DVLD.BLL.Services;
using System.ComponentModel;
using System.Diagnostics;

namespace DVLD.PL;

public partial class CtrlUserCard : UserControl
{
    private int _userId = -1;
    private readonly UserService _userService = new();

    public int UserID => _userId;
    public UserReadDTO? SelectedUserInfo { get; private set; }

    public CtrlUserCard()
    {
        InitializeComponent();
        ResetCard();
    }
    //private static bool CheckIsDesignMode()
    //{
    //    if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
    //        return true;

    //    try
    //    {
    //        using var process = Process.GetCurrentProcess();
    //        string processName = process.ProcessName;

    //        return processName.Contains("devenv", StringComparison.OrdinalIgnoreCase) ||
    //               processName.Contains("DesignToolsServer", StringComparison.OrdinalIgnoreCase);
    //    }
    //    catch
    //    {
    //        return false;
    //    }
    //}

    public async Task LoadUserInfoAsync(int userId)
    {
        
        if (DesignMode)
        {
            return;
        }

        if (userId <= 0)
        {
            ResetCard();
            return;
        }

        var result = await _userService.GetByIdAsync(userId);
        if (result is { IsSuccess: true, Data: not null })
        {
            await LoadUserInfoAsync(result.Data);
        }
        else
        {
            ResetCard();
        }
    }

    public async Task LoadUserInfoAsync(UserReadDTO? user)
    {
        if (DesignMode)
        {
            return;
        }

        if (user == null)
        {
            ResetCard();
            return;
        }

        _userId = user.UserID;
        SelectedUserInfo = user;

        await ctrlPersonCard.LoadPersonInfoAsync(user.PersonID);
        PopulateUserDetails(user);
    }

    public void ResetCard()
    {
        _userId = -1;
        SelectedUserInfo = null;

        ctrlPersonCard.ResetCard();

        lblUserID.Text = "[????]";
        lblUserName.Text = "[????]";
        lblIsActive.Text = "[????]";
    }

    private void PopulateUserDetails(UserReadDTO user)
    {
        lblUserID.Text = user.UserID.ToString();
        lblUserName.Text = user.UserName;
        lblIsActive.Text = user.IsActive ? "Yes" : "No";
    }
}