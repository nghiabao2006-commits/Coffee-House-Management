using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmThucDon
    {
        private IContainer components = null;

        private TabControl _tabsDesign;
        private TabPage _tabMonDesign;
        private Panel _pnlInputMonDesign;
        private Label _lblTenMonDesign;
        private TextBox _txtTenMonDesign;
        private Label _lblLoaiMonDesign;
        private ComboBox _cboLoaiMonDesign;
        private Label _lblGiaDesign;
        private TextBox _txtGiaDesign;
        private Label _lblGiaNhapDesign;
        private TextBox _txtGiaNhapDesign;
        private Label _lblTonKhoDesign;
        private TextBox _txtTonKhoDesign;
        private CheckBox _chkConBanDesign;
        private Button _btnThemMonDesign;
        private Button _btnSuaMonDesign;
        private Button _btnXoaMonDesign;
        private Button _btnLamMoiMonDesign;
        private DataGridView _gridMonDesign;
        private TabPage _tabLoaiDesign;
        private DataGridView _gridLoaiDesign;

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
            _tabMonDesign = new TabPage();
            _pnlInputMonDesign = new Panel();
            _lblTenMonDesign = new Label();
            _txtTenMonDesign = new TextBox();
            _lblLoaiMonDesign = new Label();
            _cboLoaiMonDesign = new ComboBox();
            _lblGiaDesign = new Label();
            _txtGiaDesign = new TextBox();
            _lblGiaNhapDesign = new Label();
            _txtGiaNhapDesign = new TextBox();
            _lblTonKhoDesign = new Label();
            _txtTonKhoDesign = new TextBox();
            _chkConBanDesign = new CheckBox();
            _btnThemMonDesign = new Button();
            _btnSuaMonDesign = new Button();
            _btnXoaMonDesign = new Button();
            _btnLamMoiMonDesign = new Button();
            _gridMonDesign = new DataGridView();
            _tabLoaiDesign = new TabPage();
            _gridLoaiDesign = new DataGridView();

            _tabsDesign.SuspendLayout();
            _tabMonDesign.SuspendLayout();
            _pnlInputMonDesign.SuspendLayout();
            ((ISupportInitialize)_gridMonDesign).BeginInit();
            _tabLoaiDesign.SuspendLayout();
            ((ISupportInitialize)_gridLoaiDesign).BeginInit();
            SuspendLayout();

            // _tabsDesign
            _tabsDesign.Controls.Add(_tabMonDesign);
            _tabsDesign.Controls.Add(_tabLoaiDesign);
            _tabsDesign.Dock = DockStyle.Fill;
            _tabsDesign.Font = new Font("Segoe UI", 10F);
            _tabsDesign.Location = new Point(0, 0);
            _tabsDesign.Name = "_tabsDesign";
            _tabsDesign.SelectedIndex = 0;
            _tabsDesign.Size = new Size(1224, 741);
            _tabsDesign.TabIndex = 0;

            // _tabMonDesign
            _tabMonDesign.BackColor = Color.FromArgb(247, 243, 236);
            _tabMonDesign.Controls.Add(_gridMonDesign);
            _tabMonDesign.Controls.Add(_pnlInputMonDesign);
            _tabMonDesign.Location = new Point(4, 26);
            _tabMonDesign.Name = "_tabMonDesign";
            _tabMonDesign.Size = new Size(1216, 711);
            _tabMonDesign.TabIndex = 0;
            _tabMonDesign.Text = "Món";

            // _pnlInputMonDesign
            _pnlInputMonDesign.BackColor = Color.FromArgb(245, 245, 245);
            _pnlInputMonDesign.Controls.Add(_lblTenMonDesign);
            _pnlInputMonDesign.Controls.Add(_txtTenMonDesign);
            _pnlInputMonDesign.Controls.Add(_lblLoaiMonDesign);
            _pnlInputMonDesign.Controls.Add(_cboLoaiMonDesign);
            _pnlInputMonDesign.Controls.Add(_lblGiaDesign);
            _pnlInputMonDesign.Controls.Add(_txtGiaDesign);
            _pnlInputMonDesign.Controls.Add(_lblGiaNhapDesign);
            _pnlInputMonDesign.Controls.Add(_txtGiaNhapDesign);
            _pnlInputMonDesign.Controls.Add(_lblTonKhoDesign);
            _pnlInputMonDesign.Controls.Add(_txtTonKhoDesign);
            _pnlInputMonDesign.Controls.Add(_chkConBanDesign);
            _pnlInputMonDesign.Controls.Add(_btnThemMonDesign);
            _pnlInputMonDesign.Controls.Add(_btnSuaMonDesign);
            _pnlInputMonDesign.Controls.Add(_btnXoaMonDesign);
            _pnlInputMonDesign.Controls.Add(_btnLamMoiMonDesign);
            _pnlInputMonDesign.Dock = DockStyle.Top;
            _pnlInputMonDesign.Location = new Point(0, 0);
            _pnlInputMonDesign.Name = "_pnlInputMonDesign";
            _pnlInputMonDesign.Padding = new Padding(15);
            _pnlInputMonDesign.Size = new Size(1216, 190);
            _pnlInputMonDesign.TabIndex = 0;

            _lblTenMonDesign.AutoSize = true;
            _lblTenMonDesign.Location = new Point(15, 20);
            _lblTenMonDesign.Text = "Tên món:";
            _txtTenMonDesign.Location = new Point(95, 17);
            _txtTenMonDesign.Size = new Size(190, 25);

            _lblLoaiMonDesign.AutoSize = true;
            _lblLoaiMonDesign.Location = new Point(305, 20);
            _lblLoaiMonDesign.Text = "Loại món:";
            _cboLoaiMonDesign.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboLoaiMonDesign.Location = new Point(385, 17);
            _cboLoaiMonDesign.Size = new Size(140, 25);

            _lblGiaDesign.AutoSize = true;
            _lblGiaDesign.Location = new Point(545, 20);
            _lblGiaDesign.Text = "Giá bán:";
            _txtGiaDesign.Location = new Point(615, 17);
            _txtGiaDesign.Size = new Size(110, 25);

            _lblGiaNhapDesign.AutoSize = true;
            _lblGiaNhapDesign.Location = new Point(15, 65);
            _lblGiaNhapDesign.Text = "Giá nhập:";
            _txtGiaNhapDesign.Location = new Point(95, 62);
            _txtGiaNhapDesign.Size = new Size(130, 25);

            _lblTonKhoDesign.AutoSize = true;
            _lblTonKhoDesign.Location = new Point(250, 65);
            _lblTonKhoDesign.Text = "Tồn kho:";
            _txtTonKhoDesign.Location = new Point(320, 62);
            _txtTonKhoDesign.Size = new Size(100, 25);

            _chkConBanDesign.AutoSize = true;
            _chkConBanDesign.Checked = true;
            _chkConBanDesign.Location = new Point(450, 64);
            _chkConBanDesign.Text = "Còn bán";

            _btnThemMonDesign.BackColor = Color.FromArgb(198, 151, 79);
            _btnThemMonDesign.FlatStyle = FlatStyle.Flat;
            _btnThemMonDesign.FlatAppearance.BorderSize = 0;
            _btnThemMonDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThemMonDesign.ForeColor = Color.White;
            _btnThemMonDesign.Location = new Point(15, 120);
            _btnThemMonDesign.Size = new Size(95, 36);
            _btnThemMonDesign.Text = "Thêm";
            _btnThemMonDesign.UseVisualStyleBackColor = false;

            _btnSuaMonDesign.BackColor = Color.White;
            _btnSuaMonDesign.FlatStyle = FlatStyle.Flat;
            _btnSuaMonDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnSuaMonDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSuaMonDesign.Location = new Point(120, 120);
            _btnSuaMonDesign.Size = new Size(95, 36);
            _btnSuaMonDesign.Text = "Sửa";
            _btnSuaMonDesign.UseVisualStyleBackColor = false;

            _btnXoaMonDesign.BackColor = Color.White;
            _btnXoaMonDesign.FlatStyle = FlatStyle.Flat;
            _btnXoaMonDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnXoaMonDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnXoaMonDesign.Location = new Point(225, 120);
            _btnXoaMonDesign.Size = new Size(95, 36);
            _btnXoaMonDesign.Text = "Xóa";
            _btnXoaMonDesign.UseVisualStyleBackColor = false;

            _btnLamMoiMonDesign.BackColor = Color.White;
            _btnLamMoiMonDesign.FlatStyle = FlatStyle.Flat;
            _btnLamMoiMonDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnLamMoiMonDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnLamMoiMonDesign.Location = new Point(330, 120);
            _btnLamMoiMonDesign.Size = new Size(105, 36);
            _btnLamMoiMonDesign.Text = "Làm mới";
            _btnLamMoiMonDesign.UseVisualStyleBackColor = false;

            // _gridMonDesign
            _gridMonDesign.AllowUserToAddRows = false;
            _gridMonDesign.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridMonDesign.BackgroundColor = Color.White;
            _gridMonDesign.Dock = DockStyle.Fill;
            _gridMonDesign.Location = new Point(0, 190);
            _gridMonDesign.Name = "_gridMonDesign";
            _gridMonDesign.ReadOnly = true;
            _gridMonDesign.RowHeadersVisible = false;
            _gridMonDesign.Size = new Size(1216, 521);
            _gridMonDesign.TabIndex = 1;

            // _tabLoaiDesign
            _tabLoaiDesign.BackColor = Color.FromArgb(247, 243, 236);
            _tabLoaiDesign.Controls.Add(_gridLoaiDesign);
            _tabLoaiDesign.Location = new Point(4, 26);
            _tabLoaiDesign.Name = "_tabLoaiDesign";
            _tabLoaiDesign.Size = new Size(1216, 711);
            _tabLoaiDesign.TabIndex = 1;
            _tabLoaiDesign.Text = "Loại món";

            _gridLoaiDesign.AllowUserToAddRows = false;
            _gridLoaiDesign.BackgroundColor = Color.White;
            _gridLoaiDesign.Dock = DockStyle.Fill;
            _gridLoaiDesign.Name = "_gridLoaiDesign";
            _gridLoaiDesign.ReadOnly = true;
            _gridLoaiDesign.RowHeadersVisible = false;

            // frmThucDon
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1224, 741);
            Controls.Add(_tabsDesign);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 560);
            Name = "frmThucDon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thực đơn";

            _tabsDesign.ResumeLayout(false);
            _tabMonDesign.ResumeLayout(false);
            _pnlInputMonDesign.ResumeLayout(false);
            _pnlInputMonDesign.PerformLayout();
            ((ISupportInitialize)_gridMonDesign).EndInit();
            _tabLoaiDesign.ResumeLayout(false);
            ((ISupportInitialize)_gridLoaiDesign).EndInit();
            ResumeLayout(false);
        }
    }
}
