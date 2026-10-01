namespace DVLD.PL;

public partial class FrmMain : Form
{
    public FrmMain()
    {
        InitializeComponent();
        ConfigureForm();
    }

    private void ConfigureForm()
    {
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Management System";
        MinimumSize = new Size(900, 550);
    }

    private void PeopleManagement_Click(object? sender, EventArgs e)
    {
        using(FrmPeopleManagement PeopleMangement = new())
        {
            PeopleMangement.ShowDialog();
        }
    }

    private void UsersManagement_Click(object? sender, EventArgs e)
    {
        using (FrmUsersManagement UsersManagment = new())
        {
            UsersManagment.ShowDialog();
        }
    }

    private void DriversManagement_Click(object? sender, EventArgs e)
    {
        using(FrmDriversManagement DriversManagment = new())
        {
            DriversManagment.ShowDialog();
        }
    }

    private void CurrentUserProfile_Click(object? sender, EventArgs e)
    {
        using (FrmUserCard CurrentUserProfile = new(-1))
        {
            CurrentUserProfile.ShowDialog();
        }
    }

    private void LogOut_Click(object? sender, EventArgs e)
    {
        Application.Restart();
    }
}