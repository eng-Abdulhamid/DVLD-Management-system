using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class FrmUserCard
    {
        private System.ComponentModel.IContainer components = null;
        private CtrlUserCard UserCard;
        private Button btnEdit;
        private Button btnClose;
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
            UserCard = new CtrlUserCard();
            btnEdit = new Button();
            btnClose = new Button();
            toolTip = new ToolTip(components);
            SuspendLayout();

            UserCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            UserCard.BackColor = Color.White;
            UserCard.Location = new Point(16, 16);
            UserCard.MinimumSize = new Size(780, 350);
            UserCard.Name = "UserCard";
            UserCard.Size = new Size(848, 350);
            UserCard.TabIndex = 0;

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

            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(71, 85, 105);
            btnClose.Location = new Point(744, 380);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(120, 38);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;

            toolTip.AutoPopDelay = 5000;
            toolTip.InitialDelay = 300;
            toolTip.ReshowDelay = 100;
            toolTip.SetToolTip(btnEdit, "Edit User Details");
            toolTip.SetToolTip(btnClose, "Close this window");

            AcceptButton = btnClose;
            CancelButton = btnClose;

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 434);
            Controls.Add(btnEdit);
            Controls.Add(btnClose);
            Controls.Add(UserCard);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;
            MinimumSize = new Size(880, 460);
            Name = "FrmUserCard";
            StartPosition = FormStartPosition.CenterParent;
            Text = "User Details";
            Load += FrmUserCard_Load;
            ResumeLayout(false);
        }
    }
}