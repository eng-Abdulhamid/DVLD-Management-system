using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
namespace DVLD.PL
{
    partial class CtrlDriversSearch
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutPanelMain;
        private TextBox txtSearch;
        private Label lblLetters;
        private ComboBox cbSearchByLetter;
        private Label lblFilterBy;
        private ComboBox cbFilterBy;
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
            lblLetters = new Label();
            cbSearchByLetter = new ComboBox();
            lblFilterBy = new Label();
            cbFilterBy = new ComboBox();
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
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanelMain.Controls.Add(txtSearch, 0, 0);
            tableLayoutPanelMain.Controls.Add(lblLetters, 1, 0);
            tableLayoutPanelMain.Controls.Add(cbSearchByLetter, 1, 1);
            tableLayoutPanelMain.Controls.Add(lblFilterBy, 2, 0);
            tableLayoutPanelMain.Controls.Add(cbFilterBy, 2, 1);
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
            txtSearch.MaxLength = 50;
            txtSearch.Name = "txtSearch";
            tableLayoutPanelMain.SetRowSpan(txtSearch, 2);
            txtSearch.Size = new Size(440, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            txtSearch.KeyPress += txtSearch_KeyPress;
            // 
            // lblLetters
            // 
            lblLetters.Dock = DockStyle.Fill;
            lblLetters.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblLetters.ForeColor = Color.FromArgb(71, 85, 105);
            lblLetters.Location = new Point(464, 4);
            lblLetters.Margin = new Padding(2, 0, 2, 0);
            lblLetters.Name = "lblLetters";
            lblLetters.Size = new Size(81, 22);
            lblLetters.TabIndex = 1;
            lblLetters.Text = "Letters:";
            lblLetters.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbSearchByLetter
            // 
            cbSearchByLetter.Dock = DockStyle.Fill;
            cbSearchByLetter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSearchByLetter.FlatStyle = FlatStyle.Flat;
            cbSearchByLetter.Font = new Font("Segoe UI", 9.75F);
            cbSearchByLetter.FormattingEnabled = true;
            cbSearchByLetter.Location = new Point(464, 29);
            cbSearchByLetter.Margin = new Padding(2, 3, 4, 3);
            cbSearchByLetter.Name = "cbSearchByLetter";
            cbSearchByLetter.Size = new Size(79, 25);
            cbSearchByLetter.TabIndex = 2;
            cbSearchByLetter.SelectedIndexChanged += cbSearchByLetter_SelectedIndexChanged;
            // 
            // lblFilterBy
            // 
            lblFilterBy.Dock = DockStyle.Fill;
            lblFilterBy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblFilterBy.ForeColor = Color.FromArgb(71, 85, 105);
            lblFilterBy.Location = new Point(551, 4);
            lblFilterBy.Margin = new Padding(4, 0, 2, 0);
            lblFilterBy.Name = "lblFilterBy";
            lblFilterBy.Size = new Size(154, 22);
            lblFilterBy.TabIndex = 3;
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
            cbFilterBy.Location = new Point(551, 29);
            cbFilterBy.Margin = new Padding(4, 3, 2, 3);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(154, 25);
            cbFilterBy.TabIndex = 4;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // CtrlDriversSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(tableLayoutPanelMain);
            Margin = new Padding(0);
            MinimumSize = new Size(620, 68);
            Name = "CtrlDriversSearch";
            Size = new Size(715, 68);
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelMain.PerformLayout();
            ResumeLayout(false);
        }
    }
}