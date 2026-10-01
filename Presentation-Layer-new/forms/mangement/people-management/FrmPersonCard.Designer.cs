using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmPersonCard
    {
        private System.ComponentModel.IContainer components = null;
        private CtrlPersonCard PersonCard;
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
            PersonCard = new CtrlPersonCard();
            btnEdit = new Button();
            toolTip = new ToolTip(components);
            SuspendLayout();

            PersonCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PersonCard.BackColor = Color.White;
            PersonCard.Location = new Point(16, 16);
            PersonCard.Name = "PersonCard";
            PersonCard.Size = new Size(848, 298);
            PersonCard.TabIndex = 0;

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
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            toolTip.SetToolTip(btnEdit, "Edit person details");

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 330);
            Controls.Add(btnEdit);
            Controls.Add(PersonCard);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            MinimumSize = new Size(880, 350);
            Name = "FrmPersonCard";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Person Details";
            Load += frmPersonCard_Load;
            ResumeLayout(false);
        }
    }
}