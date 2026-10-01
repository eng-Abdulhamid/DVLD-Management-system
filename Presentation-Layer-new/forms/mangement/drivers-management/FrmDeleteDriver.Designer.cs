using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmDeleteDriver
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWarning;
        private CtrlDriverCard DriverCard;
        private Button btnDelete;
        private Button btnCancel;
        private ToolTip toolTip;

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
            lblWarning = new Label();
            DriverCard = new CtrlDriverCard();
            btnDelete = new Button();
            btnCancel = new Button();
            toolTip = new ToolTip(components);
            SuspendLayout();

            lblWarning.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblWarning.AutoSize = true;
            lblWarning.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblWarning.ForeColor = Color.FromArgb(220, 38, 38);
            lblWarning.Location = new Point(20, 16);
            lblWarning.Name = "lblWarning";
            lblWarning.Size = new Size(470, 19);
            lblWarning.TabIndex = 0;
            lblWarning.Text = "Warning: Are you sure you want to permanently delete this driver record?";

            DriverCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DriverCard.BackColor = Color.White;
            DriverCard.Location = new Point(20, 48);
            DriverCard.MinimumSize = new Size(780, 350);
            DriverCard.Name = "DriverCard";
            DriverCard.Size = new Size(780, 350);
            DriverCard.TabIndex = 1;

            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(220, 38, 38);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            btnDelete.FlatAppearance.BorderSize = 1;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
            btnDelete.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Image = Properties.Resources.bin;
            btnDelete.ImageAlign = ContentAlignment.MiddleLeft;
            btnDelete.Location = new Point(530, 412);
            btnDelete.Name = "btnDelete";
            btnDelete.Padding = new Padding(10, 0, 10, 0);
            btnDelete.Size = new Size(140, 38);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete Record";
            btnDelete.TextAlign = ContentAlignment.MiddleRight;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;

            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancel.Location = new Point(680, 412);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 38);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 350;
            toolTip.ReshowDelay = 100;
            toolTip.SetToolTip(btnDelete, "Permanently delete this driver record");
            toolTip.SetToolTip(btnCancel, "Cancel and close this window");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(820, 465);
            Controls.Add(btnCancel);
            Controls.Add(btnDelete);
            Controls.Add(DriverCard);
            Controls.Add(lblWarning);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(820, 465);
            Name = "FrmDeleteDriver";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Delete Driver";
            Load += FrmDeleteDriver_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}