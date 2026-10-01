using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DVLD.PL
{
    partial class CtrlUsersSearch
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutPanelMain;
        private TextBox txtSearch;
        private Label lblFilterBy;
        private ComboBox cbFilterBy;
        private Label lblStatus;
        private ComboBox cbIsActive;
        private System.Windows.Forms.Timer searchTimer;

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
            searchTimer = new System.Windows.Forms.Timer(components);
            tableLayoutPanelMain = new TableLayoutPanel();
            txtSearch = new TextBox();
            lblFilterBy = new Label();
            cbFilterBy = new ComboBox();
            lblStatus = new Label();
            cbIsActive = new ComboBox();
            tableLayoutPanelMain.SuspendLayout();
            SuspendLayout();
            // 
            // searchTimer
            // 
            searchTimer.Interval = 300;
            searchTimer.Tick += searchTimer_Tick;
            // 
            // tableLayoutPanelMain
            // 
            tableLayoutPanelMain.BackColor = Color.Transparent;
            tableLayoutPanelMain.ColumnCount = 3;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tableLayoutPanelMain.Controls.Add(txtSearch, 0, 0);
            tableLayoutPanelMain.Controls.Add(lblFilterBy, 1, 0);
            tableLayoutPanelMain.Controls.Add(cbFilterBy, 1, 1);
            tableLayoutPanelMain.Controls.Add(lblStatus, 2, 0);
            tableLayoutPanelMain.Controls.Add(cbIsActive, 2, 1);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(0, 0);
            tableLayoutPanelMain.Margin = new Padding(0);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.Padding = new Padding(8, 4, 8, 4);
            tableLayoutPanelMain.RowCount = 2;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tableLayoutPanelMain.Size = new Size(715, 68);
            tableLayoutPanelMain.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(12, 21);
            txtSearch.Margin = new Padding(4, 0, 10, 0);
            txtSearch.MaxLength = 30;
            txtSearch.Name = "txtSearch";
            tableLayoutPanelMain.SetRowSpan(txtSearch, 2);
            txtSearch.Size = new Size(405, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // lblFilterBy
            // 
            lblFilterBy.Dock = DockStyle.Fill;
            lblFilterBy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblFilterBy.ForeColor = Color.FromArgb(71, 85, 105);
            lblFilterBy.Location = new Point(429, 4);
            lblFilterBy.Margin = new Padding(2, 0, 2, 0);
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.Size = new Size(156, 22);
            lblFilterBy.TabIndex = 1;
            lblFilterBy.Text = "Filter by:";
            lblFilterBy.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbFilterBy
            // 
            cbFilterBy.Dock = DockStyle.Fill;
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FlatStyle = FlatStyle.Flat;
            cbFilterBy.Font = new Font("Segoe UI", 9.75F);
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(429, 29);
            cbFilterBy.Margin = new Padding(2, 3, 4, 3);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(154, 25);
            cbFilterBy.TabIndex = 2;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // lblStatus
            // 
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Location = new Point(591, 4);
            lblStatus.Margin = new Padding(4, 0, 2, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(114, 22);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbIsActive
            // 
            cbIsActive.Dock = DockStyle.Fill;
            cbIsActive.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsActive.FlatStyle = FlatStyle.Flat;
            cbIsActive.Font = new Font("Segoe UI", 9.75F);
            cbIsActive.FormattingEnabled = true;
            cbIsActive.Location = new Point(591, 29);
            cbIsActive.Margin = new Padding(4, 3, 2, 3);
            cbIsActive.Name = "cbIsActive";
            cbIsActive.Size = new Size(114, 25);
            cbIsActive.TabIndex = 4;
            cbIsActive.SelectedIndexChanged += cbIsActive_SelectedIndexChanged;
            // 
            // CtrlUsersSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(tableLayoutPanelMain);
            Margin = new Padding(0);
            MinimumSize = new Size(620, 68);
            Name = "CtrlUsersSearch";
            Size = new Size(715, 68);
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelMain.PerformLayout();
            ResumeLayout(false);
        }
    }
}