using System.ComponentModel;

namespace DVLD.PL;

partial class FrmMain
{
    private IContainer? components = null;
    private MenuStrip msMenu;
    private ToolStripMenuItem peopleManagementToolStripMenuItem;
    private ToolStripMenuItem usersManagementToolStripMenuItem;
    private ToolStripMenuItem driversManagementToolStripMenuItem;
    private ToolStripMenuItem settingsToolStripMenuItem;
    private ToolStripMenuItem currentUserProfileToolStripMenuItem;
    private ToolStripSeparator separatorSettings;
    private ToolStripMenuItem logOutToolStripMenuItem;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        msMenu = new MenuStrip();
        settingsToolStripMenuItem = new ToolStripMenuItem();
        currentUserProfileToolStripMenuItem = new ToolStripMenuItem();
        separatorSettings = new ToolStripSeparator();
        logOutToolStripMenuItem = new ToolStripMenuItem();
        peopleManagementToolStripMenuItem = new ToolStripMenuItem();
        usersManagementToolStripMenuItem = new ToolStripMenuItem();
        driversManagementToolStripMenuItem = new ToolStripMenuItem();
        pictureBox1 = new PictureBox();
        msMenu.SuspendLayout();
        ((ISupportInitialize)pictureBox1).BeginInit();
        SuspendLayout();
        // 
        // msMenu
        // 
        msMenu.AllowDrop = true;
        msMenu.AutoSize = false;
        msMenu.BackColor = Color.White;
        msMenu.Dock = DockStyle.Left;
        msMenu.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        msMenu.GripMargin = new Padding(2);
        msMenu.ImageScalingSize = new Size(20, 20);
        msMenu.Items.AddRange(new ToolStripItem[] { peopleManagementToolStripMenuItem, usersManagementToolStripMenuItem, driversManagementToolStripMenuItem, settingsToolStripMenuItem });
        msMenu.LayoutStyle = ToolStripLayoutStyle.Table;
        msMenu.Location = new Point(0, 0);
        msMenu.Name = "msMenu";
        msMenu.Padding = new Padding(10);
        msMenu.RenderMode = ToolStripRenderMode.Professional;
        msMenu.ShowItemToolTips = true;
        msMenu.Size = new Size(182, 549);
        msMenu.TabIndex = 0;
        msMenu.TabStop = true;
        msMenu.Text = "msMenu";
        // 
        // settingsToolStripMenuItem
        // 
        settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { currentUserProfileToolStripMenuItem, separatorSettings, logOutToolStripMenuItem });
        settingsToolStripMenuItem.ForeColor = Color.FromArgb(15, 23, 42);
        settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
        settingsToolStripMenuItem.Padding = new Padding(6, 2, 6, 2);
        settingsToolStripMenuItem.Size = new Size(82, 29);
        settingsToolStripMenuItem.Text = "Settings";
        // 
        // currentUserProfileToolStripMenuItem
        // 
        currentUserProfileToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        currentUserProfileToolStripMenuItem.ForeColor = Color.FromArgb(15, 23, 42);
        currentUserProfileToolStripMenuItem.Name = "currentUserProfileToolStripMenuItem";
        currentUserProfileToolStripMenuItem.Size = new Size(207, 24);
        currentUserProfileToolStripMenuItem.Text = "Current User Profile";
        currentUserProfileToolStripMenuItem.Click += CurrentUserProfile_Click;
        // 
        // separatorSettings
        // 
        separatorSettings.Name = "separatorSettings";
        separatorSettings.Size = new Size(204, 6);
        // 
        // logOutToolStripMenuItem
        // 
        logOutToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        logOutToolStripMenuItem.ForeColor = Color.FromArgb(220, 38, 38);
        logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
        logOutToolStripMenuItem.Size = new Size(207, 24);
        logOutToolStripMenuItem.Text = "Log out";
        logOutToolStripMenuItem.Click += LogOut_Click;
        // 
        // peopleManagementToolStripMenuItem
        // 
        peopleManagementToolStripMenuItem.ForeColor = Color.FromArgb(15, 23, 42);
        peopleManagementToolStripMenuItem.Name = "peopleManagementToolStripMenuItem";
        peopleManagementToolStripMenuItem.Padding = new Padding(6, 2, 6, 2);
        peopleManagementToolStripMenuItem.Size = new Size(168, 29);
        peopleManagementToolStripMenuItem.Text = "People Management";
        peopleManagementToolStripMenuItem.Click += PeopleManagement_Click;
        // 
        // usersManagementToolStripMenuItem
        // 
        usersManagementToolStripMenuItem.ForeColor = Color.FromArgb(15, 23, 42);
        usersManagementToolStripMenuItem.Name = "usersManagementToolStripMenuItem";
        usersManagementToolStripMenuItem.Padding = new Padding(6, 2, 6, 2);
        usersManagementToolStripMenuItem.Size = new Size(161, 29);
        usersManagementToolStripMenuItem.Text = "Users Management";
        usersManagementToolStripMenuItem.Click += UsersManagement_Click;
        // 
        // driversManagementToolStripMenuItem
        // 
        driversManagementToolStripMenuItem.ForeColor = Color.FromArgb(15, 23, 42);
        driversManagementToolStripMenuItem.Name = "driversManagementToolStripMenuItem";
        driversManagementToolStripMenuItem.Padding = new Padding(6, 2, 6, 2);
        driversManagementToolStripMenuItem.Size = new Size(172, 29);
        driversManagementToolStripMenuItem.Text = "Drivers Management";
        driversManagementToolStripMenuItem.Click += DriversManagement_Click;
        // 
        // pictureBox1
        // 
        pictureBox1.Dock = DockStyle.Fill;
        pictureBox1.Image = Properties.Resources._1_P3mIrI0zCx1EZQ1yhif5eQ;
        pictureBox1.Location = new Point(182, 0);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(826, 549);
        pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox1.TabIndex = 1;
        pictureBox1.TabStop = false;
        // 
        // FrmMainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1008, 549);
        Controls.Add(pictureBox1);
        Controls.Add(msMenu);
        MainMenuStrip = msMenu;
        MinimumSize = new Size(1024, 588);
        Name = "FrmMainForm";
        Text = "Management System";
        msMenu.ResumeLayout(false);
        msMenu.PerformLayout();
        ((ISupportInitialize)pictureBox1).EndInit();
        ResumeLayout(false);
    }

    private PictureBox pictureBox1;
}