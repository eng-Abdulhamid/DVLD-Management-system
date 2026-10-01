using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmSavePerson
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox gbPersonalInfo;
        private Label lblPersonID;
        private TextBox txtPersonID;
        private Label lblNationalNo;
        private TextBox txtNationalNo;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblSecondName;
        private TextBox txtSecondName;
        private Label lblThirdName;
        private TextBox txtThirdName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblGender;
        private ComboBox cmbGender;
        private Label lblDateOfBirth;
        private DateTimePicker dtpBirthDate;
        private PictureBox pbPersonPhoto;
        private LinkLabel lnkUploadPhoto;
        private LinkLabel lnkRemovePhoto;
        private GroupBox gbContactInfo;
        private Label lblCountry;
        private ComboBox cmbCountry;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnSave;
        private Button btnCancel;
        private ToolTip toolTip;
        private ErrorProvider errorProvider;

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
            components = new System.ComponentModel.Container();
            gbPersonalInfo = new GroupBox();
            lblPersonID = new Label();
            txtPersonID = new TextBox();
            lblNationalNo = new Label();
            txtNationalNo = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblSecondName = new Label();
            txtSecondName = new TextBox();
            lblThirdName = new Label();
            txtThirdName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblGender = new Label();
            cmbGender = new ComboBox();
            lblDateOfBirth = new Label();
            dtpBirthDate = new DateTimePicker();
            pbPersonPhoto = new PictureBox();
            lnkUploadPhoto = new LinkLabel();
            lnkRemovePhoto = new LinkLabel();
            gbContactInfo = new GroupBox();
            lblCountry = new Label();
            cmbCountry = new ComboBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            toolTip = new ToolTip(components);
            errorProvider = new ErrorProvider(components);
            gbPersonalInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonPhoto).BeginInit();
            gbContactInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            gbPersonalInfo.Controls.Add(lblPersonID);
            gbPersonalInfo.Controls.Add(txtPersonID);
            gbPersonalInfo.Controls.Add(lblNationalNo);
            gbPersonalInfo.Controls.Add(txtNationalNo);
            gbPersonalInfo.Controls.Add(lblFirstName);
            gbPersonalInfo.Controls.Add(txtFirstName);
            gbPersonalInfo.Controls.Add(lblSecondName);
            gbPersonalInfo.Controls.Add(txtSecondName);
            gbPersonalInfo.Controls.Add(lblThirdName);
            gbPersonalInfo.Controls.Add(txtThirdName);
            gbPersonalInfo.Controls.Add(lblLastName);
            gbPersonalInfo.Controls.Add(txtLastName);
            gbPersonalInfo.Controls.Add(lblGender);
            gbPersonalInfo.Controls.Add(cmbGender);
            gbPersonalInfo.Controls.Add(lblDateOfBirth);
            gbPersonalInfo.Controls.Add(dtpBirthDate);
            gbPersonalInfo.Controls.Add(pbPersonPhoto);
            gbPersonalInfo.Controls.Add(lnkUploadPhoto);
            gbPersonalInfo.Controls.Add(lnkRemovePhoto);
            gbPersonalInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            gbPersonalInfo.ForeColor = Color.FromArgb(71, 85, 105);
            gbPersonalInfo.Location = new Point(18, 16);
            gbPersonalInfo.Name = "gbPersonalInfo";
            gbPersonalInfo.Size = new Size(790, 278);
            gbPersonalInfo.TabIndex = 0;
            gbPersonalInfo.TabStop = false;
            gbPersonalInfo.Text = "Personal Information";

            lblPersonID.AutoSize = true;
            lblPersonID.Font = new Font("Segoe UI", 9F);
            lblPersonID.ForeColor = Color.FromArgb(71, 85, 105);
            lblPersonID.Location = new Point(20, 32);
            lblPersonID.Name = "lblPersonID";
            lblPersonID.Size = new Size(60, 15);
            lblPersonID.TabIndex = 0;
            lblPersonID.Text = "Person ID:";

            txtPersonID.BackColor = Color.FromArgb(248, 250, 252);
            txtPersonID.BorderStyle = BorderStyle.FixedSingle;
            txtPersonID.Font = new Font("Segoe UI", 9.5F);
            txtPersonID.ForeColor = Color.FromArgb(100, 116, 139);
            txtPersonID.Location = new Point(20, 54);
            txtPersonID.Name = "txtPersonID";
            txtPersonID.ReadOnly = true;
            txtPersonID.Size = new Size(180, 24);
            txtPersonID.TabIndex = 1;

            lblNationalNo.AutoSize = true;
            lblNationalNo.Font = new Font("Segoe UI", 9F);
            lblNationalNo.ForeColor = Color.FromArgb(71, 85, 105);
            lblNationalNo.Location = new Point(220, 32);
            lblNationalNo.Name = "lblNationalNo";
            lblNationalNo.Size = new Size(74, 15);
            lblNationalNo.TabIndex = 2;
            lblNationalNo.Text = "National No:";

            txtNationalNo.BorderStyle = BorderStyle.FixedSingle;
            txtNationalNo.Font = new Font("Segoe UI", 9.5F);
            txtNationalNo.Location = new Point(220, 54);
            txtNationalNo.MaxLength = 50;
            txtNationalNo.Name = "txtNationalNo";
            txtNationalNo.Size = new Size(180, 24);
            txtNationalNo.TabIndex = 3;

            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 9F);
            lblFirstName.ForeColor = Color.FromArgb(71, 85, 105);
            lblFirstName.Location = new Point(20, 100);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(67, 15);
            lblFirstName.TabIndex = 4;
            lblFirstName.Text = "First Name:";

            txtFirstName.BorderStyle = BorderStyle.FixedSingle;
            txtFirstName.Font = new Font("Segoe UI", 9.5F);
            txtFirstName.Location = new Point(20, 122);
            txtFirstName.MaxLength = 50;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(140, 24);
            txtFirstName.TabIndex = 5;

            lblSecondName.AutoSize = true;
            lblSecondName.Font = new Font("Segoe UI", 9F);
            lblSecondName.ForeColor = Color.FromArgb(71, 85, 105);
            lblSecondName.Location = new Point(175, 100);
            lblSecondName.Name = "lblSecondName";
            lblSecondName.Size = new Size(84, 15);
            lblSecondName.TabIndex = 6;
            lblSecondName.Text = "Second Name:";

            txtSecondName.BorderStyle = BorderStyle.FixedSingle;
            txtSecondName.Font = new Font("Segoe UI", 9.5F);
            txtSecondName.Location = new Point(175, 122);
            txtSecondName.MaxLength = 50;
            txtSecondName.Name = "txtSecondName";
            txtSecondName.Size = new Size(140, 24);
            txtSecondName.TabIndex = 7;

            lblThirdName.AutoSize = true;
            lblThirdName.Font = new Font("Segoe UI", 9F);
            lblThirdName.ForeColor = Color.FromArgb(71, 85, 105);
            lblThirdName.Location = new Point(330, 100);
            lblThirdName.Name = "lblThirdName";
            lblThirdName.Size = new Size(72, 15);
            lblThirdName.TabIndex = 8;
            lblThirdName.Text = "Third Name:";

            txtThirdName.BorderStyle = BorderStyle.FixedSingle;
            txtThirdName.Font = new Font("Segoe UI", 9.5F);
            txtThirdName.Location = new Point(330, 122);
            txtThirdName.MaxLength = 50;
            txtThirdName.Name = "txtThirdName";
            txtThirdName.Size = new Size(140, 24);
            txtThirdName.TabIndex = 9;

            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 9F);
            lblLastName.ForeColor = Color.FromArgb(71, 85, 105);
            lblLastName.Location = new Point(485, 100);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(66, 15);
            lblLastName.TabIndex = 10;
            lblLastName.Text = "Last Name:";

            txtLastName.BorderStyle = BorderStyle.FixedSingle;
            txtLastName.Font = new Font("Segoe UI", 9.5F);
            txtLastName.Location = new Point(485, 122);
            txtLastName.MaxLength = 50;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(140, 24);
            txtLastName.TabIndex = 11;

            lblGender.AutoSize = true;
            lblGender.Font = new Font("Segoe UI", 9F);
            lblGender.ForeColor = Color.FromArgb(71, 85, 105);
            lblGender.Location = new Point(20, 173);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(48, 15);
            lblGender.TabIndex = 12;
            lblGender.Text = "Gender:";

            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.FlatStyle = FlatStyle.Flat;
            cmbGender.Font = new Font("Segoe UI", 9.5F);
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(20, 196);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(180, 25);
            cmbGender.TabIndex = 13;

            lblDateOfBirth.AutoSize = true;
            lblDateOfBirth.Font = new Font("Segoe UI", 9F);
            lblDateOfBirth.ForeColor = Color.FromArgb(71, 85, 105);
            lblDateOfBirth.Location = new Point(220, 173);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(76, 15);
            lblDateOfBirth.TabIndex = 14;
            lblDateOfBirth.Text = "Date of Birth:";

            dtpBirthDate.Font = new Font("Segoe UI", 9.5F);
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(220, 196);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(180, 24);
            dtpBirthDate.TabIndex = 15;

            pbPersonPhoto.BackColor = Color.FromArgb(248, 250, 252);
            pbPersonPhoto.BorderStyle = BorderStyle.FixedSingle;
            pbPersonPhoto.Image = Properties.Resources.User;
            pbPersonPhoto.Location = new Point(650, 32);
            pbPersonPhoto.Name = "pbPersonPhoto";
            pbPersonPhoto.Size = new Size(122, 158);
            pbPersonPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPersonPhoto.TabIndex = 16;
            pbPersonPhoto.TabStop = false;

            lnkUploadPhoto.AutoSize = true;
            lnkUploadPhoto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lnkUploadPhoto.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkUploadPhoto.LinkColor = Color.FromArgb(79, 70, 229);
            lnkUploadPhoto.Location = new Point(648, 202);
            lnkUploadPhoto.Name = "lnkUploadPhoto";
            lnkUploadPhoto.Size = new Size(45, 15);
            lnkUploadPhoto.TabIndex = 17;
            lnkUploadPhoto.TabStop = true;
            lnkUploadPhoto.Text = "Upload";
            lnkUploadPhoto.LinkClicked += lnkUploadPhoto_LinkClicked;

            lnkRemovePhoto.AutoSize = true;
            lnkRemovePhoto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lnkRemovePhoto.LinkBehavior = LinkBehavior.NeverUnderline;
            lnkRemovePhoto.LinkColor = Color.FromArgb(220, 38, 38);
            lnkRemovePhoto.Location = new Point(718, 202);
            lnkRemovePhoto.Name = "lnkRemovePhoto";
            lnkRemovePhoto.Size = new Size(50, 15);
            lnkRemovePhoto.TabIndex = 18;
            lnkRemovePhoto.TabStop = true;
            lnkRemovePhoto.Text = "Remove";
            lnkRemovePhoto.LinkClicked += lnkRemovePhoto_LinkClicked;

            gbContactInfo.Controls.Add(lblCountry);
            gbContactInfo.Controls.Add(cmbCountry);
            gbContactInfo.Controls.Add(lblPhone);
            gbContactInfo.Controls.Add(txtPhone);
            gbContactInfo.Controls.Add(lblEmail);
            gbContactInfo.Controls.Add(txtEmail);
            gbContactInfo.Controls.Add(lblAddress);
            gbContactInfo.Controls.Add(txtAddress);
            gbContactInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            gbContactInfo.ForeColor = Color.FromArgb(71, 85, 105);
            gbContactInfo.Location = new Point(18, 306);
            gbContactInfo.Name = "gbContactInfo";
            gbContactInfo.Size = new Size(790, 232);
            gbContactInfo.TabIndex = 1;
            gbContactInfo.TabStop = false;
            gbContactInfo.Text = "Contact Information";

            lblCountry.AutoSize = true;
            lblCountry.Font = new Font("Segoe UI", 9F);
            lblCountry.ForeColor = Color.FromArgb(71, 85, 105);
            lblCountry.Location = new Point(20, 34);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(53, 15);
            lblCountry.TabIndex = 0;
            lblCountry.Text = "Country:";

            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FlatStyle = FlatStyle.Flat;
            cmbCountry.Font = new Font("Segoe UI", 9.5F);
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Location = new Point(20, 57);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(230, 25);
            cmbCountry.TabIndex = 1;

            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 9F);
            lblPhone.ForeColor = Color.FromArgb(71, 85, 105);
            lblPhone.Location = new Point(280, 34);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(44, 15);
            lblPhone.TabIndex = 2;
            lblPhone.Text = "Phone:";

            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.Font = new Font("Segoe UI", 9.5F);
            txtPhone.Location = new Point(280, 57);
            txtPhone.MaxLength = 20;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(230, 24);
            txtPhone.TabIndex = 3;

            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.ForeColor = Color.FromArgb(71, 85, 105);
            lblEmail.Location = new Point(20, 100);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(39, 15);
            lblEmail.TabIndex = 4;
            lblEmail.Text = "Email:";

            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F);
            txtEmail.Location = new Point(20, 122);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(490, 24);
            txtEmail.TabIndex = 5;

            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 9F);
            lblAddress.ForeColor = Color.FromArgb(71, 85, 105);
            lblAddress.Location = new Point(20, 163);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(52, 15);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Address:";

            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 9.5F);
            txtAddress.Location = new Point(20, 186);
            txtAddress.MaxLength = 500;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(750, 24);
            txtAddress.TabIndex = 7;

            btnSave.BackColor = Color.FromArgb(79, 70, 229);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(67, 56, 202);
            btnSave.FlatAppearance.MouseDownBackColor = Color.FromArgb(55, 48, 163);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(67, 56, 202);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(568, 558);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(115, 41);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(693, 558);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 41);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 400;
            toolTip.ReshowDelay = 100;

            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(826, 614);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(gbContactInfo);
            Controls.Add(gbPersonalInfo);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(826, 609);
            Name = "FrmSavePerson";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Save Person";
            Load += frmSavePerson_Load;
            gbPersonalInfo.ResumeLayout(false);
            gbPersonalInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbPersonPhoto).EndInit();
            gbContactInfo.ResumeLayout(false);
            gbContactInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }
    }
}