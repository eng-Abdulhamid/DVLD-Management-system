using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL;

partial class CtrlUserCard
{
    private IContainer? components = null;
    private CtrlPersonCard ctrlPersonCard;
    private GroupBox gbLoginInfo;
    private TableLayoutPanel tlpLoginDetails;
    private Label lblTitleUserID;
    private Label lblUserID;
    private Label lblTitleUserName;
    private Label lblUserName;
    private Label lblTitleIsActive;
    private Label lblIsActive;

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
        ctrlPersonCard = new CtrlPersonCard();
        gbLoginInfo = new GroupBox();
        tlpLoginDetails = new TableLayoutPanel();
        lblTitleUserID = new Label();
        lblUserID = new Label();
        lblTitleUserName = new Label();
        lblUserName = new Label();
        lblTitleIsActive = new Label();
        lblIsActive = new Label();
        gbLoginInfo.SuspendLayout();
        tlpLoginDetails.SuspendLayout();
        SuspendLayout();

        ctrlPersonCard.BackColor = Color.White;
        ctrlPersonCard.Dock = DockStyle.Fill;
        ctrlPersonCard.Location = new Point(0, 0);
        ctrlPersonCard.MinimumSize = new Size(780, 270);
        ctrlPersonCard.Name = "ctrlPersonCard";
        ctrlPersonCard.Size = new Size(780, 272);
        ctrlPersonCard.TabIndex = 0;

        gbLoginInfo.BackColor = Color.White;
        gbLoginInfo.Controls.Add(tlpLoginDetails);
        gbLoginInfo.Dock = DockStyle.Bottom;
        gbLoginInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        gbLoginInfo.ForeColor = Color.FromArgb(71, 85, 105);
        gbLoginInfo.Location = new Point(0, 272);
        gbLoginInfo.Name = "gbLoginInfo";
        gbLoginInfo.Padding = new Padding(8, 4, 8, 8);
        gbLoginInfo.Size = new Size(780, 78);
        gbLoginInfo.TabIndex = 1;
        gbLoginInfo.TabStop = false;
        gbLoginInfo.Text = "Login Information";

        tlpLoginDetails.ColumnCount = 6;
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
        tlpLoginDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        tlpLoginDetails.Controls.Add(lblTitleUserID, 0, 0);
        tlpLoginDetails.Controls.Add(lblUserID, 1, 0);
        tlpLoginDetails.Controls.Add(lblTitleUserName, 2, 0);
        tlpLoginDetails.Controls.Add(lblUserName, 3, 0);
        tlpLoginDetails.Controls.Add(lblTitleIsActive, 4, 0);
        tlpLoginDetails.Controls.Add(lblIsActive, 5, 0);
        tlpLoginDetails.Dock = DockStyle.Fill;
        tlpLoginDetails.Location = new Point(8, 22);
        tlpLoginDetails.Name = "tlpLoginDetails";
        tlpLoginDetails.RowCount = 1;
        tlpLoginDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpLoginDetails.Size = new Size(764, 48);
        tlpLoginDetails.TabIndex = 0;

        lblTitleUserID.Dock = DockStyle.Fill;
        lblTitleUserID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleUserID.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleUserID.Location = new Point(0, 0);
        lblTitleUserID.Name = "lblTitleUserID";
        lblTitleUserID.Size = new Size(70, 48);
        lblTitleUserID.TabIndex = 0;
        lblTitleUserID.Text = "User ID:";
        lblTitleUserID.TextAlign = ContentAlignment.MiddleLeft;

        lblUserID.AutoEllipsis = true;
        lblUserID.Dock = DockStyle.Fill;
        lblUserID.Font = new Font("Segoe UI", 9.5F);
        lblUserID.ForeColor = Color.FromArgb(15, 23, 42);
        lblUserID.Location = new Point(73, 0);
        lblUserID.Name = "lblUserID";
        lblUserID.Size = new Size(127, 48);
        lblUserID.TabIndex = 1;
        lblUserID.Text = "[????]";
        lblUserID.TextAlign = ContentAlignment.MiddleLeft;

        lblTitleUserName.Dock = DockStyle.Fill;
        lblTitleUserName.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleUserName.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleUserName.Location = new Point(206, 0);
        lblTitleUserName.Name = "lblTitleUserName";
        lblTitleUserName.Size = new Size(85, 48);
        lblTitleUserName.TabIndex = 2;
        lblTitleUserName.Text = "Username:";
        lblTitleUserName.TextAlign = ContentAlignment.MiddleLeft;

        lblUserName.AutoEllipsis = true;
        lblUserName.Dock = DockStyle.Fill;
        lblUserName.Font = new Font("Segoe UI", 9.5F);
        lblUserName.ForeColor = Color.FromArgb(15, 23, 42);
        lblUserName.Location = new Point(294, 0);
        lblUserName.Name = "lblUserName";
        lblUserName.Size = new Size(234, 48);
        lblUserName.TabIndex = 3;
        lblUserName.Text = "[????]";
        lblUserName.TextAlign = ContentAlignment.MiddleLeft;

        lblTitleIsActive.Dock = DockStyle.Fill;
        lblTitleIsActive.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleIsActive.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleIsActive.Location = new Point(534, 0);
        lblTitleIsActive.Name = "lblTitleIsActive";
        lblTitleIsActive.Size = new Size(75, 48);
        lblTitleIsActive.TabIndex = 4;
        lblTitleIsActive.Text = "Is Active:";
        lblTitleIsActive.TextAlign = ContentAlignment.MiddleLeft;

        lblIsActive.AutoEllipsis = true;
        lblIsActive.Dock = DockStyle.Fill;
        lblIsActive.Font = new Font("Segoe UI", 9.5F);
        lblIsActive.ForeColor = Color.FromArgb(15, 23, 42);
        lblIsActive.Location = new Point(612, 0);
        lblIsActive.Name = "lblIsActive";
        lblIsActive.Size = new Size(149, 48);
        lblIsActive.TabIndex = 5;
        lblIsActive.Text = "[????]";
        lblIsActive.TextAlign = ContentAlignment.MiddleLeft;

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(ctrlPersonCard);
        Controls.Add(gbLoginInfo);
        MinimumSize = new Size(780, 350);
        Name = "CtrlUserCard";
        Size = new Size(780, 350);
        gbLoginInfo.ResumeLayout(false);
        tlpLoginDetails.ResumeLayout(false);
        ResumeLayout(false);
    }
}