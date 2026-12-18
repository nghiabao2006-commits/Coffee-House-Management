using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmQuanLyThe
    {
        private IContainer components = null;

        private TabControl _tabsDesign;
        private TabPage _tabTheDesign;
        private Panel _pnlInputTheDesign;
        private Label _lblSoTheDesign;
        private TextBox _txtSoTheDesign;
        private Label _lblGhiChuTheDesign;
        private TextBox _txtGhiChuTheDesign;
        private Label _lblTrangThaiTheDesign;
        private ComboBox _cboTrangThaiTheDesign;
        private Button _btnThemTheDesign;
        private Button _btnSuaTheDesign;
        private Button _btnXoaTheDesign;
        private Button _btnGanTheDesign;
        private Button _btnThuHoiDesign;
        private DataGridView _gridTheDesign;
        private TabPage _tabBanDesign;
        private DataGridView _gridBanDesign;
        private TabPage _tabKhuVucDesign;
        private DataGridView _gridKhuVucDesign;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            _tabsDesign = new TabControl();
            _tabTheDesign = new TabPage();
            _pnlInputTheDesign = new Panel();
            _lblSoTheDesign = new Label();
            _txtSoTheDesign = new TextBox();
            _lblGhiChuTheDesign = new Label();
            _txtGhiChuTheDesign = new TextBox();
            _lblTrangThaiTheDesign = new Label();
            _cboTrangThaiTheDesign = new ComboBox();
            _btnThemTheDesign = new Button();
            _btnSuaTheDesign = new Button();
            _btnXoaTheDesign = new Button();
            _btnGanTheDesign = new Button();
            _btnThuHoiDesign = new Button();
            _gridTheDesign = new DataGridView();
            _tabBanDesign = new TabPage();
            _gridBanDesign = new DataGridView();
            _tabKhuVucDesign = new TabPage();
            _gridKhuVucDesign = new DataGridView();

            _tabsDesign.SuspendLayout();
            _tabTheDesign.SuspendLayout();
            _pnlInputTheDesign.SuspendLayout();
            ((ISupportInitialize)_gridTheDesign).BeginInit();
            _tabBanDesign.SuspendLayout();
            ((ISupportInitialize)_gridBanDesign).BeginInit();
            _tabKhuVucDesign.SuspendLayout();
            ((ISupportInitialize)_gridKhuVucDesign).BeginInit();
            SuspendLayout();

            // _tabsDesign
            _tabsDesign.Controls.Add(_tabTheDesign);
            _tabsDesign.Controls.Add(_tabBanDesign);
            _tabsDesign.Controls.Add(_tabKhuVucDesign);
            _tabsDesign.Dock = DockStyle.Fill;
            _tabsDesign.Font = new Font("Segoe UI", 11F);
            _tabsDesign.Location = new Point(0, 0);
            _tabsDesign.Name = "_tabsDesign";
            _tabsDesign.SelectedIndex = 0;
            _tabsDesign.Size = new Size(1080, 660);
            _tabsDesign.TabIndex = 0;

            // _tabTheDesign
            _tabTheDesign.BackColor = Color.FromArgb(247, 243, 236);
            _tabTheDesign.Controls.Add(_gridTheDesign);
            _tabTheDesign.Controls.Add(_pnlInputTheDesign);
            _tabTheDesign.Location = new Point(4, 29);
            _tabTheDesign.Name = "_tabTheDesign";
            _tabTheDesign.Padding = new Padding(8);
            _tabTheDesign.Size = new Size(1072, 627);
            _tabTheDesign.TabIndex = 0;
            _tabTheDesign.Text = "Thẻ số";

            // _pnlInputTheDesign
            _pnlInputTheDesign.BackColor = Color.White;
            _pnlInputTheDesign.Controls.Add(_lblSoTheDesign);
            _pnlInputTheDesign.Controls.Add(_txtSoTheDesign);
            _pnlInputTheDesign.Controls.Add(_lblGhiChuTheDesign);
            _pnlInputTheDesign.Controls.Add(_txtGhiChuTheDesign);
            _pnlInputTheDesign.Controls.Add(_lblTrangThaiTheDesign);
            _pnlInputTheDesign.Controls.Add(_cboTrangThaiTheDesign);
            _pnlInputTheDesign.Controls.Add(_btnThemTheDesign);
            _pnlInputTheDesign.Controls.Add(_btnSuaTheDesign);
            _pnlInputTheDesign.Controls.Add(_btnXoaTheDesign);
            _pnlInputTheDesign.Controls.Add(_btnGanTheDesign);
            _pnlInputTheDesign.Controls.Add(_btnThuHoiDesign);
            _pnlInputTheDesign.Dock = DockStyle.Top;
            _pnlInputTheDesign.Location = new Point(8, 8);
            _pnlInputTheDesign.Name = "_pnlInputTheDesign";
            _pnlInputTheDesign.Size = new Size(1056, 120);
            _pnlInputTheDesign.TabIndex = 0;

            _lblSoTheDesign.AutoSize = true;
            _lblSoTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblSoTheDesign.Location = new Point(20, 4);
            _lblSoTheDesign.Text = "Số thẻ:";
            _txtSoTheDesign.Font = new Font("Segoe UI", 10F);
            _txtSoTheDesign.Location = new Point(20, 26);
            _txtSoTheDesign.Size = new Size(120, 25);

            _lblGhiChuTheDesign.AutoSize = true;
            _lblGhiChuTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblGhiChuTheDesign.Location = new Point(160, 4);
            _lblGhiChuTheDesign.Text = "Ghi chú:";
            _txtGhiChuTheDesign.Font = new Font("Segoe UI", 10F);
            _txtGhiChuTheDesign.Location = new Point(160, 26);
            _txtGhiChuTheDesign.Size = new Size(250, 25);

            _lblTrangThaiTheDesign.AutoSize = true;
            _lblTrangThaiTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblTrangThaiTheDesign.Location = new Point(430, 4);
            _lblTrangThaiTheDesign.Text = "Trạng thái:";
            _cboTrangThaiTheDesign.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboTrangThaiTheDesign.Font = new Font("Segoe UI", 10F);
            _cboTrangThaiTheDesign.Items.AddRange(new object[] { "Ở quầy", "Đang sử dụng", "Hỏng / Mất" });
            _cboTrangThaiTheDesign.Location = new Point(430, 26);
            _cboTrangThaiTheDesign.Size = new Size(160, 25);

            _btnThemTheDesign.BackColor = Color.FromArgb(198, 151, 79);
            _btnThemTheDesign.FlatStyle = FlatStyle.Flat;
            _btnThemTheDesign.FlatAppearance.BorderSize = 0;
            _btnThemTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThemTheDesign.ForeColor = Color.White;
            _btnThemTheDesign.Location = new Point(20, 68);
            _btnThemTheDesign.Size = new Size(95, 36);
            _btnThemTheDesign.Text = "Thêm thẻ";
            _btnThemTheDesign.UseVisualStyleBackColor = false;

            _btnSuaTheDesign.BackColor = Color.White;
            _btnSuaTheDesign.FlatStyle = FlatStyle.Flat;
            _btnSuaTheDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnSuaTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSuaTheDesign.Location = new Point(125, 68);
            _btnSuaTheDesign.Size = new Size(90, 36);
            _btnSuaTheDesign.Text = "Sửa";
            _btnSuaTheDesign.UseVisualStyleBackColor = false;

            _btnXoaTheDesign.BackColor = Color.White;
            _btnXoaTheDesign.FlatStyle = FlatStyle.Flat;
            _btnXoaTheDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnXoaTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnXoaTheDesign.Location = new Point(225, 68);
            _btnXoaTheDesign.Size = new Size(90, 36);
            _btnXoaTheDesign.Text = "Xóa";
            _btnXoaTheDesign.UseVisualStyleBackColor = false;

            _btnGanTheDesign.BackColor = Color.FromArgb(63, 143, 99);
            _btnGanTheDesign.FlatStyle = FlatStyle.Flat;
            _btnGanTheDesign.FlatAppearance.BorderSize = 0;
            _btnGanTheDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnGanTheDesign.ForeColor = Color.White;
            _btnGanTheDesign.Location = new Point(345, 68);
            _btnGanTheDesign.Size = new Size(140, 36);
            _btnGanTheDesign.Text = "Gán thẻ cho bàn";
            _btnGanTheDesign.UseVisualStyleBackColor = false;

            _btnThuHoiDesign.BackColor = Color.FromArgb(250, 235, 233);
            _btnThuHoiDesign.FlatStyle = FlatStyle.Flat;
            _btnThuHoiDesign.FlatAppearance.BorderColor = Color.FromArgb(196, 82, 74);
            _btnThuHoiDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThuHoiDesign.ForeColor = Color.FromArgb(196, 82, 74);
            _btnThuHoiDesign.Location = new Point(495, 68);
            _btnThuHoiDesign.Size = new Size(120, 36);
            _btnThuHoiDesign.Text = "Thu hồi thẻ";
            _btnThuHoiDesign.UseVisualStyleBackColor = false;

            // _gridTheDesign
            _gridTheDesign.AllowUserToAddRows = false;
            _gridTheDesign.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridTheDesign.BackgroundColor = Color.White;
            _gridTheDesign.Dock = DockStyle.Fill;
            _gridTheDesign.Location = new Point(8, 128);
            _gridTheDesign.Name = "_gridTheDesign";
            _gridTheDesign.ReadOnly = true;
            _gridTheDesign.RowHeadersVisible = false;
            _gridTheDesign.Size = new Size(1056, 491);
            _gridTheDesign.TabIndex = 1;

            // _tabBanDesign
            _tabBanDesign.BackColor = Color.FromArgb(247, 243, 236);
            _tabBanDesign.Controls.Add(_gridBanDesign);
            _tabBanDesign.Location = new Point(4, 29);
            _tabBanDesign.Name = "_tabBanDesign";
            _tabBanDesign.Padding = new Padding(8);
            _tabBanDesign.Size = new Size(1072, 627);
            _tabBanDesign.TabIndex = 1;
            _tabBanDesign.Text = "Bàn";

            _gridBanDesign.AllowUserToAddRows = false;
            _gridBanDesign.BackgroundColor = Color.White;
            _gridBanDesign.Dock = DockStyle.Fill;
            _gridBanDesign.Name = "_gridBanDesign";
            _gridBanDesign.ReadOnly = true;
            _gridBanDesign.RowHeadersVisible = false;

            // _tabKhuVucDesign
            _tabKhuVucDesign.BackColor = Color.FromArgb(247, 243, 236);
            _tabKhuVucDesign.Controls.Add(_gridKhuVucDesign);
            _tabKhuVucDesign.Location = new Point(4, 29);
            _tabKhuVucDesign.Name = "_tabKhuVucDesign";
            _tabKhuVucDesign.Padding = new Padding(8);
            _tabKhuVucDesign.Size = new Size(1072, 627);
            _tabKhuVucDesign.TabIndex = 2;
            _tabKhuVucDesign.Text = "Khu vực";

            _gridKhuVucDesign.AllowUserToAddRows = false;
            _gridKhuVucDesign.BackgroundColor = Color.White;
            _gridKhuVucDesign.Dock = DockStyle.Fill;
            _gridKhuVucDesign.Name = "_gridKhuVucDesign";
            _gridKhuVucDesign.ReadOnly = true;
            _gridKhuVucDesign.RowHeadersVisible = false;

            // frmQuanLyThe
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1080, 660);
            Controls.Add(_tabsDesign);
            Font = new Font("Segoe UI", 10F);
            Name = "frmQuanLyThe";
            Text = "Quản lý Thẻ số, Bàn & Khu vực";

            _tabsDesign.ResumeLayout(false);
            _tabTheDesign.ResumeLayout(false);
            _pnlInputTheDesign.ResumeLayout(false);
            _pnlInputTheDesign.PerformLayout();
            ((ISupportInitialize)_gridTheDesign).EndInit();
            _tabBanDesign.ResumeLayout(false);
            ((ISupportInitialize)_gridBanDesign).EndInit();
            _tabKhuVucDesign.ResumeLayout(false);
            ((ISupportInitialize)_gridKhuVucDesign).EndInit();
            ResumeLayout(false);
        }
    }
}
