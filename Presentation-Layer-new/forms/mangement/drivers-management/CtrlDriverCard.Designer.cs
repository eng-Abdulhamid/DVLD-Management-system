using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
namespace DVLD.PL;
partial class CtrlDriverCard
{
    private IContainer? components = null;
    private CtrlPersonCard ctrlPersonCard;
    private GroupBox gbDriverInfo;
    private TableLayoutPanel tlpDriverDetails;
    private Label lblTitleDriverID;
    private Label lblDriverID;
    private Label lblTitleCreatedByUserID;
    private Label lblCreatedByUserID;
    private Label lblTitleCreatedDate;
    private Label lblCreatedDate;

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
        gbDriverInfo = new GroupBox();
        tlpDriverDetails = new TableLayoutPanel();
        lblTitleDriverID = new Label();
        lblDriverID = new Label();
        lblTitleCreatedByUserID = new Label();
        lblCreatedByUserID = new Label();
        lblTitleCreatedDate = new Label();
        lblCreatedDate = new Label();
        gbDriverInfo.SuspendLayout();
        tlpDriverDetails.SuspendLayout();
        SuspendLayout();

        ctrlPersonCard.BackColor = Color.White;
        ctrlPersonCard.Dock = DockStyle.Fill;
        ctrlPersonCard.Location = new Point(0, 0);
        ctrlPersonCard.MinimumSize = new Size(780, 270);
        ctrlPersonCard.Name = "ctrlPersonCard";
        ctrlPersonCard.Size = new Size(780, 272);
        ctrlPersonCard.TabIndex = 0;

        gbDriverInfo.BackColor = Color.White;
        gbDriverInfo.Controls.Add(tlpDriverDetails);
        gbDriverInfo.Dock = DockStyle.Bottom;
        gbDriverInfo.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        gbDriverInfo.ForeColor = Color.FromArgb(71, 85, 105);
        gbDriverInfo.Location = new Point(0, 272);
        gbDriverInfo.Name = "gbDriverInfo";
        gbDriverInfo.Padding = new Padding(8, 4, 8, 8);
        gbDriverInfo.Size = new Size(780, 78);
        gbDriverInfo.TabIndex = 1;
        gbDriverInfo.TabStop = false;
        gbDriverInfo.Text = "Driver Information";

        tlpDriverDetails.ColumnCount = 6;
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 75F));
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        tlpDriverDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpDriverDetails.Controls.Add(lblTitleDriverID, 0, 0);
        tlpDriverDetails.Controls.Add(lblDriverID, 1, 0);
        tlpDriverDetails.Controls.Add(lblTitleCreatedByUserID, 2, 0);
        tlpDriverDetails.Controls.Add(lblCreatedByUserID, 3, 0);
        tlpDriverDetails.Controls.Add(lblTitleCreatedDate, 4, 0);
        tlpDriverDetails.Controls.Add(lblCreatedDate, 5, 0);
        tlpDriverDetails.Dock = DockStyle.Fill;
        tlpDriverDetails.Location = new Point(8, 22);
        tlpDriverDetails.Name = "tlpDriverDetails";
        tlpDriverDetails.RowCount = 1;
        tlpDriverDetails.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpDriverDetails.Size = new Size(764, 48);
        tlpDriverDetails.TabIndex = 0;

        lblTitleDriverID.Dock = DockStyle.Fill;
        lblTitleDriverID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleDriverID.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleDriverID.Location = new Point(0, 0);
        lblTitleDriverID.Name = "lblTitleDriverID";
        lblTitleDriverID.Size = new Size(75, 48);
        lblTitleDriverID.TabIndex = 0;
        lblTitleDriverID.Text = "Driver ID:";
        lblTitleDriverID.TextAlign = ContentAlignment.MiddleLeft;

        lblDriverID.AutoEllipsis = true;
        lblDriverID.Dock = DockStyle.Fill;
        lblDriverID.Font = new Font("Segoe UI", 9.5F);
        lblDriverID.ForeColor = Color.FromArgb(15, 23, 42);
        lblDriverID.Location = new Point(78, 0);
        lblDriverID.Name = "lblDriverID";
        lblDriverID.Size = new Size(118, 48);
        lblDriverID.TabIndex = 1;
        lblDriverID.Text = "[????]";
        lblDriverID.TextAlign = ContentAlignment.MiddleLeft;

        lblTitleCreatedByUserID.Dock = DockStyle.Fill;
        lblTitleCreatedByUserID.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleCreatedByUserID.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleCreatedByUserID.Location = new Point(202, 0);
        lblTitleCreatedByUserID.Name = "lblTitleCreatedByUserID";
        lblTitleCreatedByUserID.Size = new Size(90, 48);
        lblTitleCreatedByUserID.TabIndex = 2;
        lblTitleCreatedByUserID.Text = "Created By:";
        lblTitleCreatedByUserID.TextAlign = ContentAlignment.MiddleLeft;

        lblCreatedByUserID.AutoEllipsis = true;
        lblCreatedByUserID.Dock = DockStyle.Fill;
        lblCreatedByUserID.Font = new Font("Segoe UI", 9.5F);
        lblCreatedByUserID.ForeColor = Color.FromArgb(15, 23, 42);
        lblCreatedByUserID.Location = new Point(295, 0);
        lblCreatedByUserID.Name = "lblCreatedByUserID";
        lblCreatedByUserID.Size = new Size(118, 48);
        lblCreatedByUserID.TabIndex = 3;
        lblCreatedByUserID.Text = "[????]";
        lblCreatedByUserID.TextAlign = ContentAlignment.MiddleLeft;

        lblTitleCreatedDate.Dock = DockStyle.Fill;
        lblTitleCreatedDate.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        lblTitleCreatedDate.ForeColor = Color.FromArgb(100, 116, 139);
        lblTitleCreatedDate.Location = new Point(419, 0);
        lblTitleCreatedDate.Name = "lblTitleCreatedDate";
        lblTitleCreatedDate.Size = new Size(100, 48);
        lblTitleCreatedDate.TabIndex = 4;
        lblTitleCreatedDate.Text = "Created Date:";
        lblTitleCreatedDate.TextAlign = ContentAlignment.MiddleLeft;

        lblCreatedDate.AutoEllipsis = true;
        lblCreatedDate.Dock = DockStyle.Fill;
        lblCreatedDate.Font = new Font("Segoe UI", 9.5F);
        lblCreatedDate.ForeColor = Color.FromArgb(15, 23, 42);
        lblCreatedDate.Location = new Point(522, 0);
        lblCreatedDate.Name = "lblCreatedDate";
        lblCreatedDate.Size = new Size(242, 48);
        lblCreatedDate.TabIndex = 5;
        lblCreatedDate.Text = "[????]";
        lblCreatedDate.TextAlign = ContentAlignment.MiddleLeft;

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(ctrlPersonCard);
        Controls.Add(gbDriverInfo);
        MinimumSize = new Size(780, 350);
        Name = "CtrlDriverCard";
        Size = new Size(780, 350);
        gbDriverInfo.ResumeLayout(false);
        tlpDriverDetails.ResumeLayout(false);
        ResumeLayout(false);
    }
}