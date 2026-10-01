using System.Drawing;
using System.Windows.Forms;
namespace DVLD.PL
{
    partial class FrmDriverCard
    {
        private System.ComponentModel.IContainer components = null;
        private CtrlDriverCard DriverCard;
        private Button btnEdit;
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
            DriverCard = new CtrlDriverCard();
            btnEdit = new Button();
            toolTip = new ToolTip(components);
            SuspendLayout();
            // 
            // DriverCard
            // 
            DriverCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            DriverCard.BackColor = Color.White;
            DriverCard.Location = new Point(16, 16);
            DriverCard.MinimumSize = new Size(780, 350);
            DriverCard.Name = "DriverCard";
            DriverCard.Size = new Size(848, 350);
            DriverCard.TabIndex = 0;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.BackColor = Color.White;
            btnEdit.BackgroundImage = Properties.Resources.edit_person;
            btnEdit.BackgroundImageLayout = ImageLayout.Zoom;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnEdit.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(818, 26);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(38, 38);
            btnEdit.TabIndex = 1;
            toolTip.SetToolTip(btnEdit, "Edit Person Details");
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // toolTip
            // 
            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            // 
            // FrmDriverCard
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 387);
            Controls.Add(btnEdit);
            Controls.Add(DriverCard);
            MinimizeBox = false;
            MinimumSize = new Size(896, 426);
            Name = "FrmDriverCard";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Driver Details";
            Load += FrmDriverCard_Load;
            ResumeLayout(false);
        }
    }
}