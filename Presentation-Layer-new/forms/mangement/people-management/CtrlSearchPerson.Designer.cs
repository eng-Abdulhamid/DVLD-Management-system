using System.Drawing;
using System.Windows.Forms;

namespace DVLD.PL
{
    partial class CtrlPeopleSearch
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel tableLayoutPanelMain;
        private Label labelLetters;
        private Label labelFilterBy;
        private Label labelGender;
        private ComboBox cbSearchByLetter;
        private ComboBox cbFilterBy;
        private ComboBox cbByGender;
        private TextBox txtSearch;
        private System.Windows.Forms.Timer searchTimer;

        partial void DisposeLogic(bool disposing);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeLogic(disposing);

                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            searchTimer = new System.Windows.Forms.Timer(components);
            tableLayoutPanelMain = new TableLayoutPanel();
            txtSearch = new TextBox();
            labelLetters = new Label();
            cbSearchByLetter = new ComboBox();
            labelFilterBy = new Label();
            cbFilterBy = new ComboBox();
            labelGender = new Label();
            cbByGender = new ComboBox();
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
            tableLayoutPanelMain.ColumnCount = 4;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tableLayoutPanelMain.Controls.Add(txtSearch, 0, 0);
            tableLayoutPanelMain.Controls.Add(labelLetters, 1, 0);
            tableLayoutPanelMain.Controls.Add(cbSearchByLetter, 1, 1);
            tableLayoutPanelMain.Controls.Add(labelFilterBy, 2, 0);
            tableLayoutPanelMain.Controls.Add(cbFilterBy, 2, 1);
            tableLayoutPanelMain.Controls.Add(labelGender, 3, 0);
            tableLayoutPanelMain.Controls.Add(cbByGender, 3, 1);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(0, 0);
            tableLayoutPanelMain.Margin = new Padding(0);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.Padding = new Padding(8, 5, 8, 5);
            tableLayoutPanelMain.RowCount = 2;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanelMain.Size = new Size(715, 77);
            tableLayoutPanelMain.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Cursor = Cursors.IBeam;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.FromArgb(15, 23, 42);
            txtSearch.Location = new Point(12, 26);
            txtSearch.Margin = new Padding(4, 0, 10, 0);
            txtSearch.MaxLength = 50;
            txtSearch.Name = "txtSearch";
            tableLayoutPanelMain.SetRowSpan(txtSearch, 2);
            txtSearch.Size = new Size(330, 25);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // labelLetters
            // 
            labelLetters.Dock = DockStyle.Fill;
            labelLetters.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            labelLetters.ForeColor = Color.FromArgb(71, 85, 105);
            labelLetters.Location = new Point(354, 5);
            labelLetters.Margin = new Padding(2, 0, 2, 0);
            labelLetters.Name = "labelLetters";
            labelLetters.Size = new Size(81, 25);
            labelLetters.TabIndex = 1;
            labelLetters.Text = "Letters:";
            labelLetters.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbSearchByLetter
            // 
            cbSearchByLetter.Dock = DockStyle.Fill;
            cbSearchByLetter.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSearchByLetter.FlatStyle = FlatStyle.Flat;
            cbSearchByLetter.Font = new Font("Segoe UI", 9.75F);
            cbSearchByLetter.FormattingEnabled = true;
            cbSearchByLetter.Location = new Point(354, 33);
            cbSearchByLetter.Margin = new Padding(2, 3, 4, 3);
            cbSearchByLetter.Name = "cbSearchByLetter";
            cbSearchByLetter.Size = new Size(79, 25);
            cbSearchByLetter.TabIndex = 2;
            cbSearchByLetter.SelectedIndexChanged += cbSearchByLetter_SelectedIndexChanged;
            // 
            // labelFilterBy
            // 
            labelFilterBy.Dock = DockStyle.Fill;
            labelFilterBy.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            labelFilterBy.ForeColor = Color.FromArgb(71, 85, 105);
            labelFilterBy.Location = new Point(441, 5);
            labelFilterBy.Margin = new Padding(4, 0, 2, 0);
            labelFilterBy.Name = "labelFilterBy";
            labelFilterBy.Size = new Size(154, 25);
            labelFilterBy.TabIndex = 3;
            labelFilterBy.Text = "Filter by:";
            labelFilterBy.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbFilterBy
            // 
            cbFilterBy.Dock = DockStyle.Fill;
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FlatStyle = FlatStyle.Flat;
            cbFilterBy.Font = new Font("Segoe UI", 9.75F);
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(441, 33);
            cbFilterBy.Margin = new Padding(4, 3, 4, 3);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(152, 25);
            cbFilterBy.TabIndex = 4;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            // 
            // labelGender
            // 
            labelGender.Dock = DockStyle.Fill;
            labelGender.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            labelGender.ForeColor = Color.FromArgb(71, 85, 105);
            labelGender.Location = new Point(601, 5);
            labelGender.Margin = new Padding(4, 0, 2, 0);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(104, 25);
            labelGender.TabIndex = 5;
            labelGender.Text = "Gender:";
            labelGender.TextAlign = ContentAlignment.BottomLeft;
            // 
            // cbByGender
            // 
            cbByGender.Dock = DockStyle.Fill;
            cbByGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cbByGender.FlatStyle = FlatStyle.Flat;
            cbByGender.Font = new Font("Segoe UI", 9.75F);
            cbByGender.FormattingEnabled = true;
            cbByGender.Location = new Point(601, 33);
            cbByGender.Margin = new Padding(4, 3, 2, 3);
            cbByGender.Name = "cbByGender";
            cbByGender.Size = new Size(104, 25);
            cbByGender.TabIndex = 6;
            cbByGender.SelectedIndexChanged += cbByGender_SelectedIndexChanged;
            // 
            // CtrlPeopleSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(tableLayoutPanelMain);
            Margin = new Padding(0);
            MinimumSize = new Size(620, 77);
            Name = "CtrlPeopleSearch";
            Size = new Size(715, 77);
            Load += ctrlPeopleSearch_Load;
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanelMain.PerformLayout();
            ResumeLayout(false);
        }
    }
}