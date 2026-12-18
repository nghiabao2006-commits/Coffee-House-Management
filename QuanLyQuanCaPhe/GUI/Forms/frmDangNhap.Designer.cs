using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmDangNhap
    {
        private IContainer components = null;

        private TableLayoutPanel _root;
        private Panel _panelTraiDesign;
        private Label _lblLampPreview;
        private Panel _panelPhai;
        private Panel _card;
        private Label _lblTitle;
        private Label _lblSub;
        private Label _lblUser;
        private TextBox _txtTenDangNhap;
        private Label _lblPass;
        private TextBox _txtMatKhau;
        private CheckBox _chkHienMatKhau;
        private Button _btnDangNhap;
        private Label _lblTrangThai;
        private Panel _divider;
        private Label _lblDemoTitle;
        private Label _lblDemo;
        private Button _btnCauHinh;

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
            _root = new TableLayoutPanel();
            _panelTraiDesign = new Panel();
            _lblLampPreview = new Label();
            _panelPhai = new Panel();
            _card = new Panel();
            _lblTitle = new Label();
            _lblSub = new Label();
            _lblUser = new Label();
            _txtTenDangNhap = new TextBox();
            _lblPass = new Label();
            _txtMatKhau = new TextBox();
            _chkHienMatKhau = new CheckBox();
            _btnDangNhap = new Button();
            _lblTrangThai = new Label();
            _divider = new Panel();
            _lblDemoTitle = new Label();
            _lblDemo = new Label();
            _btnCauHinh = new Button();

            _root.SuspendLayout();
            _panelTraiDesign.SuspendLayout();
            _panelPhai.SuspendLayout();
            _card.SuspendLayout();
            SuspendLayout();

            // _root
            _root.ColumnCount = 2;
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
            _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
            _root.Controls.Add(_panelTraiDesign, 0, 0);
            _root.Controls.Add(_panelPhai, 1, 0);
            _root.Dock = DockStyle.Fill;
            _root.Location = new Point(0, 0);
            _root.Margin = new Padding(0);
            _root.Name = "_root";
            _root.RowCount = 1;
            _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _root.Size = new Size(1180, 720);
            _root.TabIndex = 0;

            // _panelTraiDesign
            _panelTraiDesign.BackColor = Color.FromArgb(51, 36, 29);
            _panelTraiDesign.Controls.Add(_lblLampPreview);
            _panelTraiDesign.Dock = DockStyle.Fill;
            _panelTraiDesign.Location = new Point(0, 0);
            _panelTraiDesign.Margin = new Padding(0);
            _panelTraiDesign.Name = "_panelTraiDesign";
            _panelTraiDesign.Size = new Size(660, 720);
            _panelTraiDesign.TabIndex = 0;

            // _lblLampPreview
            _lblLampPreview.Dock = DockStyle.Fill;
            _lblLampPreview.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            _lblLampPreview.ForeColor = Color.FromArgb(255, 197, 110);
            _lblLampPreview.Location = new Point(0, 0);
            _lblLampPreview.Name = "_lblLampPreview";
            _lblLampPreview.Size = new Size(660, 720);
            _lblLampPreview.TabIndex = 0;
            _lblLampPreview.Text = "COFFEE T1\n(Khung đèn tương tác LampRoom)";
            _lblLampPreview.TextAlign = ContentAlignment.MiddleCenter;

            // _panelPhai
            _panelPhai.BackColor = Color.FromArgb(251, 248, 243);
            _panelPhai.Controls.Add(_card);
            _panelPhai.Dock = DockStyle.Fill;
            _panelPhai.Location = new Point(660, 0);
            _panelPhai.Margin = new Padding(0);
            _panelPhai.Name = "_panelPhai";
            _panelPhai.Size = new Size(520, 720);
            _panelPhai.TabIndex = 1;

            // _card
            _card.BackColor = Color.White;
            _card.Controls.Add(_lblTitle);
            _card.Controls.Add(_lblSub);
            _card.Controls.Add(_lblUser);
            _card.Controls.Add(_txtTenDangNhap);
            _card.Controls.Add(_lblPass);
            _card.Controls.Add(_txtMatKhau);
            _card.Controls.Add(_chkHienMatKhau);
            _card.Controls.Add(_btnDangNhap);
            _card.Controls.Add(_lblTrangThai);
            _card.Controls.Add(_divider);
            _card.Controls.Add(_lblDemoTitle);
            _card.Controls.Add(_lblDemo);
            _card.Controls.Add(_btnCauHinh);
            _card.Location = new Point(65, 84);
            _card.Name = "_card";
            _card.Size = new Size(390, 552);
            _card.TabIndex = 0;

            // _lblTitle
            _lblTitle.AutoSize = true;
            _lblTitle.BackColor = Color.Transparent;
            _lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            _lblTitle.ForeColor = Color.FromArgb(56, 43, 36);
            _lblTitle.Location = new Point(34, 28);
            _lblTitle.Name = "_lblTitle";
            _lblTitle.Size = new Size(165, 41);
            _lblTitle.TabIndex = 0;
            _lblTitle.Text = "Đăng nhập";

            // _lblSub
            _lblSub.AutoSize = true;
            _lblSub.BackColor = Color.Transparent;
            _lblSub.Font = new Font("Segoe UI", 9.5F);
            _lblSub.ForeColor = Color.FromArgb(130, 116, 106);
            _lblSub.Location = new Point(34, 72);
            _lblSub.Name = "_lblSub";
            _lblSub.Size = new Size(216, 17);
            _lblSub.TabIndex = 1;
            _lblSub.Text = "Chào mừng bạn đến với Coffee T1";

            // _lblUser
            _lblUser.AutoSize = true;
            _lblUser.BackColor = Color.Transparent;
            _lblUser.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblUser.ForeColor = Color.FromArgb(56, 43, 36);
            _lblUser.Location = new Point(34, 112);
            _lblUser.Name = "_lblUser";
            _lblUser.Size = new Size(106, 17);
            _lblUser.TabIndex = 2;
            _lblUser.Text = "Tên đăng nhập";

            // _txtTenDangNhap
            _txtTenDangNhap.BorderStyle = BorderStyle.FixedSingle;
            _txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            _txtTenDangNhap.ForeColor = Color.FromArgb(56, 43, 36);
            _txtTenDangNhap.Location = new Point(34, 134);
            _txtTenDangNhap.MaxLength = 50;
            _txtTenDangNhap.Name = "_txtTenDangNhap";
            _txtTenDangNhap.Size = new Size(322, 25);
            _txtTenDangNhap.TabIndex = 0;

            // _lblPass
            _lblPass.AutoSize = true;
            _lblPass.BackColor = Color.Transparent;
            _lblPass.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _lblPass.ForeColor = Color.FromArgb(56, 43, 36);
            _lblPass.Location = new Point(34, 180);
            _lblPass.Name = "_lblPass";
            _lblPass.Size = new Size(69, 17);
            _lblPass.TabIndex = 3;
            _lblPass.Text = "Mật khẩu";

            // _txtMatKhau
            _txtMatKhau.BorderStyle = BorderStyle.FixedSingle;
            _txtMatKhau.Font = new Font("Segoe UI", 10F);
            _txtMatKhau.ForeColor = Color.FromArgb(56, 43, 36);
            _txtMatKhau.Location = new Point(34, 202);
            _txtMatKhau.MaxLength = 100;
            _txtMatKhau.Name = "_txtMatKhau";
            _txtMatKhau.Size = new Size(322, 25);
            _txtMatKhau.TabIndex = 1;
            _txtMatKhau.UseSystemPasswordChar = true;

            // _chkHienMatKhau
            _chkHienMatKhau.BackColor = Color.Transparent;
            _chkHienMatKhau.Font = new Font("Segoe UI", 9.5F);
            _chkHienMatKhau.ForeColor = Color.FromArgb(130, 116, 106);
            _chkHienMatKhau.Location = new Point(34, 242);
            _chkHienMatKhau.Name = "_chkHienMatKhau";
            _chkHienMatKhau.Size = new Size(150, 24);
            _chkHienMatKhau.TabIndex = 4;
            _chkHienMatKhau.Text = "Hiện mật khẩu";
            _chkHienMatKhau.UseVisualStyleBackColor = false;

            // _btnDangNhap
            _btnDangNhap.BackColor = Color.FromArgb(198, 151, 79);
            _btnDangNhap.Cursor = Cursors.Hand;
            _btnDangNhap.Enabled = false;
            _btnDangNhap.FlatAppearance.BorderSize = 0;
            _btnDangNhap.FlatStyle = FlatStyle.Flat;
            _btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnDangNhap.ForeColor = Color.White;
            _btnDangNhap.Location = new Point(34, 276);
            _btnDangNhap.Name = "_btnDangNhap";
            _btnDangNhap.Size = new Size(322, 44);
            _btnDangNhap.TabIndex = 2;
            _btnDangNhap.Text = "ĐĂNG NHẬP";
            _btnDangNhap.UseVisualStyleBackColor = false;

            // _lblTrangThai
            _lblTrangThai.BackColor = Color.Transparent;
            _lblTrangThai.Font = new Font("Segoe UI", 9F);
            _lblTrangThai.ForeColor = Color.FromArgb(130, 116, 106);
            _lblTrangThai.Location = new Point(34, 332);
            _lblTrangThai.Name = "_lblTrangThai";
            _lblTrangThai.Size = new Size(322, 44);
            _lblTrangThai.TabIndex = 5;
            _lblTrangThai.Text = "Đang chuẩn bị cơ sở dữ liệu...";

            // _divider
            _divider.BackColor = Color.FromArgb(232, 224, 214);
            _divider.Location = new Point(34, 388);
            _divider.Name = "_divider";
            _divider.Size = new Size(322, 1);
            _divider.TabIndex = 6;

            // _lblDemoTitle
            _lblDemoTitle.AutoSize = true;
            _lblDemoTitle.BackColor = Color.Transparent;
            _lblDemoTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            _lblDemoTitle.ForeColor = Color.FromArgb(130, 116, 106);
            _lblDemoTitle.Location = new Point(34, 400);
            _lblDemoTitle.Name = "_lblDemoTitle";
            _lblDemoTitle.Size = new Size(112, 15);
            _lblDemoTitle.TabIndex = 7;
            _lblDemoTitle.Text = "TÀI KHOẢN DEMO";

            // _lblDemo
            _lblDemo.AutoSize = true;
            _lblDemo.BackColor = Color.Transparent;
            _lblDemo.Font = new Font("Segoe UI", 9F);
            _lblDemo.ForeColor = Color.FromArgb(56, 43, 36);
            _lblDemo.Location = new Point(34, 420);
            _lblDemo.Name = "_lblDemo";
            _lblDemo.Size = new Size(200, 45);
            _lblDemo.TabIndex = 8;
            _lblDemo.Text = "Quản lý:    admin / 123456\nNhân viên: nhanvien / 123456\nNhân viên 2: nhanvien2 / 123456";

            // _btnCauHinh
            _btnCauHinh.BackColor = Color.White;
            _btnCauHinh.Cursor = Cursors.Hand;
            _btnCauHinh.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnCauHinh.FlatAppearance.BorderSize = 1;
            _btnCauHinh.FlatStyle = FlatStyle.Flat;
            _btnCauHinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnCauHinh.ForeColor = Color.FromArgb(56, 43, 36);
            _btnCauHinh.Location = new Point(34, 492);
            _btnCauHinh.Name = "_btnCauHinh";
            _btnCauHinh.Size = new Size(322, 34);
            _btnCauHinh.TabIndex = 9;
            _btnCauHinh.Text = "Cấu hình kết nối SQL Server";
            _btnCauHinh.UseVisualStyleBackColor = false;

            // frmDangNhap
            AcceptButton = _btnDangNhap;
            BackColor = Color.FromArgb(12, 9, 8);
            ClientSize = new Size(1180, 720);
            Controls.Add(_root);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1000, 650);
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập – Quản lý quán cà phê T1";

            _root.ResumeLayout(false);
            _panelTraiDesign.ResumeLayout(false);
            _panelPhai.ResumeLayout(false);
            _card.ResumeLayout(false);
            _card.PerformLayout();
            ResumeLayout(false);
        }
    }
}
