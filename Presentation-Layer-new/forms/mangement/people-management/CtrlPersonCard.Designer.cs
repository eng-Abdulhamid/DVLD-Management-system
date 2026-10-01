using System.ComponentModel;

namespace DVLD.PL;

partial class CtrlPersonCard
{
    private IContainer? components = null;
    private GroupBox gbPersonInfo;
    private PictureBox pbPersonImage;
    private Label lblFullName;
    private TableLayoutPanel tlpDetails;
    private Label lblTitleID;
    private Label lblPersonID;
    private Label lblTitleNationalNo;
    private Label lblNationalNo;
    private Label lblTitleGender;
    private Label lblGender;
    private Label lblTitleDOB;
    private Label lblDateOfBirth;
    private Label lblTitlePhone;
    private Label lblPhone;
    private Label lblTitleEmail;
    private Label lblEmail;
    private Label lblTitleCountry;
    private Label lblCountry;
    private Label lblTitleAddress;
    private Label lblAddress;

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
        gbPersonInfo = new GroupBox();
        lblFullName = new Label();
        pbPersonImage = new PictureBox();
        tlpDetails = new TableLayoutPanel();
        lblTitleID = new Label();
        lblPersonID = new Label();
        lblTitleNationalNo = new Label();
        lblNationalNo = new Label();
        lblTitleGender = new Label();
        lblGender = new Label();
        lblTitleDOB = new Label();
        lblDateOfBirth = new Label();
        lblTitlePhone = new Label();
        lblPhone = new Label();
        lblTitleEmail = new Label();
        lblEmail = new Label();
        lblTitleCountry = new Label();
        lblCountry = new Label();
        lblTitleAddress = new Label();
        lblAddress = new Label();
        gbPersonInfo.SuspendLayout();
        ((ISupportInitialize)pbPersonImage).BeginInit();
        tlpDetails.SuspendLayout();
        SuspendLayout();
        // 
        // gbPersonInfo
        // 
        gbPersonInfo.Controls.Add(lblFullName);
        gbPersonInfo.Controls.Add(pbPersonImage);
        gbPersonInfo.Controls.Add(tlpDetails);
        gbPersonInfo.Dock = DockStyle.Fill;
        gbPersonInfo.Font = new Font("Segoe UI", 9.5F);
        gbPersonInfo.ForeColor = Color.FromArgb(71, 85, 105);
        gbPersonInfo.Location = new Point(0, 0);
        gbPersonInfo.Name = "gbPersonInfo";
        gbPersonInfo.Size = new Size(780, 272);
        gbPersonInfo.TabIndex = 0;
        gbPersonInfo.TabStop = false;
        gbPersonInfo.Text = "Person Information";
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblFullName.ForeColor = Color.FromArgb(15, 23, 42);
        lblFullName.Location = new Point(180, 27);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(176, 25);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "No Person Selected";
        // 
        // pbPersonImage
        // 
        pbPersonImage.BackColor = Color.FromArgb(248, 250, 252);
        pbPersonImage.BorderStyle = BorderStyle.FixedSingle;
        pbPersonImage.Location = new Point(16, 34);
        pbPersonImage.Name = "pbPersonImage";
        pbPersonImage.Size = new Size(150, 209);
        pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
        pbPersonImage.TabIndex = 1;
        pbPersonImage.TabStop = false;
        // 
        // tlpDetails
        // 
        tlpDetails.ColumnCount = 4;
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96F));
        tlpDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDetails.Controls.Add(lblTitleID, 0, 0);
        tlpDetails.Controls.Add(lblPersonID, 1, 0);
        tlpDetails.Controls.Add(lblTitleNationalNo, 2, 0);
        tlpDetails.Controls.Add(lblNationalNo, 3, 0);
        tlpDetails.Controls.Add(lblTitleGender, 0, 1);
        tlpDetails.Controls.Add(lblGender, 1, 1);
        tlpDetails.Controls.Add(lblTitleDOB, 2, 1);
        tlpDetails.Controls.Add(lblDateOfBirth, 3, 1);
        tlpDetails.Controls.Add(lblTitlePhone, 0, 2);
        tlpDetails.Controls.Add(lblPhone, 1, 2);
        tlpDetails.Controls.Add(lblTitleEmail, 2, 2);
        tlpDetails.Controls.Add(lblEmail, 3, 2);
        tlpDetails.Controls.Add(lblTitleCountry, 0, 3);
        tlpDetails.Controls.Add(lblCountry, 1, 3);
        tlpDetails.Controls.Add(lblTitleAddress, 2, 3);
        tlpDetails.Controls.Add(lblAddress, 3, 3);
        tlpDetails.Location = new Point(180, 66);
        tlpDetails.Name = "tlpDetails";
        tlpDetails.RowCount = 4;
        tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        tlpDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        tlpDetails.Size = new Size(597, 176);
        tlpDetails.TabIndex = 2;
        // 
        // lblTitleID
        // 
        lblTitleID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleID.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleID.Location = new Point(3, 0);
        lblTitleID.Name = "lblTitleID";
        lblTitleID.Size = new Size(74, 28);
        lblTitleID.TabIndex = 0;
        lblTitleID.Text = "Person ID:";
        // 
        // lblPersonID
        // 
        lblPersonID.Font = new Font("Segoe UI", 9.5F);
        lblPersonID.ForeColor = Color.FromArgb(15, 23, 42);
        lblPersonID.Location = new Point(83, 0);
        lblPersonID.Name = "lblPersonID";
        lblPersonID.Size = new Size(175, 28);
        lblPersonID.TabIndex = 1;
        lblPersonID.Text = "[????]";
        // 
        // lblTitleNationalNo
        // 
        lblTitleNationalNo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleNationalNo.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleNationalNo.Location = new Point(293, 0);
        lblTitleNationalNo.Name = "lblTitleNationalNo";
        lblTitleNationalNo.Size = new Size(90, 28);
        lblTitleNationalNo.TabIndex = 2;
        lblTitleNationalNo.Text = "National No:";
        // 
        // lblNationalNo
        // 
        lblNationalNo.Font = new Font("Segoe UI", 9.5F);
        lblNationalNo.ForeColor = Color.FromArgb(15, 23, 42);
        lblNationalNo.Location = new Point(389, 0);
        lblNationalNo.Name = "lblNationalNo";
        lblNationalNo.Size = new Size(175, 28);
        lblNationalNo.TabIndex = 3;
        lblNationalNo.Text = "[????]";
        // 
        // lblTitleGender
        // 
        lblTitleGender.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleGender.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleGender.Location = new Point(3, 44);
        lblTitleGender.Name = "lblTitleGender";
        lblTitleGender.Size = new Size(74, 28);
        lblTitleGender.TabIndex = 4;
        lblTitleGender.Text = "Gender:";
        // 
        // lblGender
        // 
        lblGender.Font = new Font("Segoe UI", 9.5F);
        lblGender.ForeColor = Color.FromArgb(15, 23, 42);
        lblGender.Location = new Point(83, 44);
        lblGender.Name = "lblGender";
        lblGender.Size = new Size(175, 28);
        lblGender.TabIndex = 5;
        lblGender.Text = "[????]";
        // 
        // lblTitleDOB
        // 
        lblTitleDOB.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleDOB.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleDOB.Location = new Point(293, 44);
        lblTitleDOB.Name = "lblTitleDOB";
        lblTitleDOB.Size = new Size(90, 28);
        lblTitleDOB.TabIndex = 6;
        lblTitleDOB.Text = "Date Of Birth:";
        // 
        // lblDateOfBirth
        // 
        lblDateOfBirth.Font = new Font("Segoe UI", 9.5F);
        lblDateOfBirth.ForeColor = Color.FromArgb(15, 23, 42);
        lblDateOfBirth.Location = new Point(389, 44);
        lblDateOfBirth.Name = "lblDateOfBirth";
        lblDateOfBirth.Size = new Size(175, 28);
        lblDateOfBirth.TabIndex = 7;
        lblDateOfBirth.Text = "[????]";
        // 
        // lblTitlePhone
        // 
        lblTitlePhone.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitlePhone.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitlePhone.Location = new Point(3, 88);
        lblTitlePhone.Name = "lblTitlePhone";
        lblTitlePhone.Size = new Size(74, 28);
        lblTitlePhone.TabIndex = 8;
        lblTitlePhone.Text = "Phone:";
        // 
        // lblPhone
        // 
        lblPhone.Font = new Font("Segoe UI", 9.5F);
        lblPhone.ForeColor = Color.FromArgb(15, 23, 42);
        lblPhone.Location = new Point(83, 88);
        lblPhone.Name = "lblPhone";
        lblPhone.Size = new Size(175, 28);
        lblPhone.TabIndex = 9;
        lblPhone.Text = "[????]";
        // 
        // lblTitleEmail
        // 
        lblTitleEmail.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleEmail.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleEmail.Location = new Point(293, 88);
        lblTitleEmail.Name = "lblTitleEmail";
        lblTitleEmail.Size = new Size(90, 28);
        lblTitleEmail.TabIndex = 10;
        lblTitleEmail.Text = "Email:";
        // 
        // lblEmail
        // 
        lblEmail.Font = new Font("Segoe UI", 9.5F);
        lblEmail.ForeColor = Color.FromArgb(15, 23, 42);
        lblEmail.Location = new Point(389, 88);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(175, 28);
        lblEmail.TabIndex = 11;
        lblEmail.Text = "[????]";
        // 
        // lblTitleCountry
        // 
        lblTitleCountry.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleCountry.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleCountry.Location = new Point(3, 132);
        lblTitleCountry.Name = "lblTitleCountry";
        lblTitleCountry.Size = new Size(74, 28);
        lblTitleCountry.TabIndex = 12;
        lblTitleCountry.Text = "Country:";
        // 
        // lblCountry
        // 
        lblCountry.Font = new Font("Segoe UI", 9.5F);
        lblCountry.ForeColor = Color.FromArgb(15, 23, 42);
        lblCountry.Location = new Point(83, 132);
        lblCountry.Name = "lblCountry";
        lblCountry.Size = new Size(175, 28);
        lblCountry.TabIndex = 13;
        lblCountry.Text = "[????]";
        // 
        // lblTitleAddress
        // 
        lblTitleAddress.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleAddress.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleAddress.Location = new Point(293, 132);
        lblTitleAddress.Name = "lblTitleAddress";
        lblTitleAddress.Size = new Size(90, 28);
        lblTitleAddress.TabIndex = 14;
        lblTitleAddress.Text = "Address:";
        // 
        // lblAddress
        // 
        lblAddress.Font = new Font("Segoe UI", 9.5F);
        lblAddress.ForeColor = Color.FromArgb(15, 23, 42);
        lblAddress.Location = new Point(389, 132);
        lblAddress.Name = "lblAddress";
        lblAddress.Size = new Size(175, 28);
        lblAddress.TabIndex = 15;
        lblAddress.Text = "[????]";
        // 
        // CtrlPersonCard
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(gbPersonInfo);
        Name = "CtrlPersonCard";
        Size = new Size(780, 272);
        gbPersonInfo.ResumeLayout(false);
        gbPersonInfo.PerformLayout();
        ((ISupportInitialize)pbPersonImage).EndInit();
        tlpDetails.ResumeLayout(false);
        ResumeLayout(false);
    }
}