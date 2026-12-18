using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmBanHang
    {
        private IContainer components = null;

        private TableLayoutPanel _layout;
        private Panel _theThucDon;
        private TableLayoutPanel _khuThucDon;
        private TableLayoutPanel _dauThucDon;
        private Label _tieuDeThucDon;
        private Label _nhanDemMon;
        private Button _taiLaiMon;
        private Panel _khungTim;
        private Label _nhanKinhLup;
        private TextBox _oTimKiemDesign;
        private Button _xoaTim;
        private FlowLayoutPanel _danhSachMon;

        private Panel _theDonHang;
        private TableLayoutPanel _khuDonHang;
        private TableLayoutPanel _dauDon;
        private Label _tieuDeDon;
        private Label _nhanCheDoDon;
        private TableLayoutPanel _khuThongTinPhucVu;
        private Button _chonThe;
        private Button _luuDonBan;
        private Button _chonKhach;
        private Button _boKhach;
        private Panel _khungBangDon;
        private DataGridView _bangDon;
        private DataGridViewTextBoxColumn _cotMon;
        private DataGridViewTextBoxColumn _cotDonGia;
        private DataGridViewTextBoxColumn _cotSoLuong;
        private DataGridViewTextBoxColumn _cotThanhTien;
        private TableLayoutPanel _thanhChinhDon;
        private TableLayoutPanel _hangChinhMon;
        private Button _giamSoLuong;
        private Button _tangSoLuong;
        private Button _xoaMon;
        private TableLayoutPanel _hangTienIch;
        private Button _inTamTinh;
        private Button _nutGiamGia;
        private TableLayoutPanel _khungThanhTien;
        private TableLayoutPanel _bangThanhTien;
        private Label _chiTietGiamGia;
        private Label _tomTatTien;
        private Label _tongTien;
        private Button _thuTienMat;

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            _layout = new TableLayoutPanel();
            _theThucDon = new Panel();
            _khuThucDon = new TableLayoutPanel();
            _dauThucDon = new TableLayoutPanel();
            _tieuDeThucDon = new Label();
            _nhanDemMon = new Label();
            _taiLaiMon = new Button();
            _khungTim = new Panel();
            _oTimKiemDesign = new TextBox();
            _nhanKinhLup = new Label();
            _xoaTim = new Button();
            _danhSachMon = new FlowLayoutPanel();
            _theDonHang = new Panel();
            _khuDonHang = new TableLayoutPanel();
            _dauDon = new TableLayoutPanel();
            _tieuDeDon = new Label();
            _nhanCheDoDon = new Label();
            _khuThongTinPhucVu = new TableLayoutPanel();
            _chonThe = new Button();
            _luuDonBan = new Button();
            _chonKhach = new Button();
            _boKhach = new Button();
            _khungBangDon = new Panel();
            _bangDon = new DataGridView();
            _cotMon = new DataGridViewTextBoxColumn();
            _cotDonGia = new DataGridViewTextBoxColumn();
            _cotSoLuong = new DataGridViewTextBoxColumn();
            _cotThanhTien = new DataGridViewTextBoxColumn();
            _thanhChinhDon = new TableLayoutPanel();
            _hangChinhMon = new TableLayoutPanel();
            _giamSoLuong = new Button();
            _tangSoLuong = new Button();
            _xoaMon = new Button();
            _hangTienIch = new TableLayoutPanel();
            _inTamTinh = new Button();
            _nutGiamGia = new Button();
            _khungThanhTien = new TableLayoutPanel();
            _bangThanhTien = new TableLayoutPanel();
            _chiTietGiamGia = new Label();
            _tomTatTien = new Label();
            _tongTien = new Label();
            _thuTienMat = new Button();
            _layout.SuspendLayout();
            _theThucDon.SuspendLayout();
            _khuThucDon.SuspendLayout();
            _dauThucDon.SuspendLayout();
            _khungTim.SuspendLayout();
            _theDonHang.SuspendLayout();
            _khuDonHang.SuspendLayout();
            _dauDon.SuspendLayout();
            _khuThongTinPhucVu.SuspendLayout();
            _khungBangDon.SuspendLayout();
            ((ISupportInitialize)_bangDon).BeginInit();
            _thanhChinhDon.SuspendLayout();
            _hangChinhMon.SuspendLayout();
            _hangTienIch.SuspendLayout();
            _khungThanhTien.SuspendLayout();
            _bangThanhTien.SuspendLayout();
            SuspendLayout();
            // 
            // _layout
            // 
            _layout.BackColor = Color.FromArgb(239, 241, 231);
            _layout.ColumnCount = 2;
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            _layout.Controls.Add(_theThucDon, 0, 0);
            _layout.Controls.Add(_theDonHang, 1, 0);
            _layout.Dock = DockStyle.Fill;
            _layout.Location = new Point(0, 0);
            _layout.Name = "_layout";
            _layout.Padding = new Padding(8);
            _layout.RowCount = 1;
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _layout.Size = new Size(1180, 680);
            _layout.TabIndex = 0;
            // 
            // _theThucDon
            // 
            _theThucDon.BackColor = Color.FromArgb(255, 254, 249);
            _theThucDon.Controls.Add(_khuThucDon);
            _theThucDon.Dock = DockStyle.Fill;
            _theThucDon.Location = new Point(8, 8);
            _theThucDon.Margin = new Padding(0, 0, 10, 0);
            _theThucDon.Name = "_theThucDon";
            _theThucDon.Padding = new Padding(1);
            _theThucDon.Size = new Size(734, 664);
            _theThucDon.TabIndex = 0;
            // 
            // _khuThucDon
            // 
            _khuThucDon.BackColor = Color.FromArgb(255, 254, 249);
            _khuThucDon.ColumnCount = 1;
            _khuThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _khuThucDon.Controls.Add(_dauThucDon, 0, 0);
            _khuThucDon.Controls.Add(_khungTim, 0, 1);
            _khuThucDon.Controls.Add(_danhSachMon, 0, 2);
            _khuThucDon.Dock = DockStyle.Fill;
            _khuThucDon.Location = new Point(1, 1);
            _khuThucDon.Name = "_khuThucDon";
            _khuThucDon.Padding = new Padding(14);
            _khuThucDon.RowCount = 3;
            _khuThucDon.RowStyles.Add(new RowStyle());
            _khuThucDon.RowStyles.Add(new RowStyle());
            _khuThucDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _khuThucDon.Size = new Size(732, 662);
            _khuThucDon.TabIndex = 0;
            // 
            // _dauThucDon
            // 
            _dauThucDon.AutoSize = true;
            _dauThucDon.ColumnCount = 3;
            _dauThucDon.ColumnStyles.Add(new ColumnStyle());
            _dauThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _dauThucDon.ColumnStyles.Add(new ColumnStyle());
            _dauThucDon.Controls.Add(_tieuDeThucDon, 0, 0);
            _dauThucDon.Controls.Add(_nhanDemMon, 1, 0);
            _dauThucDon.Controls.Add(_taiLaiMon, 2, 0);
            _dauThucDon.Dock = DockStyle.Fill;
            _dauThucDon.Location = new Point(14, 14);
            _dauThucDon.Margin = new Padding(0, 0, 0, 10);
            _dauThucDon.Name = "_dauThucDon";
            _dauThucDon.RowCount = 1;
            _dauThucDon.RowStyles.Add(new RowStyle());
            _dauThucDon.Size = new Size(704, 38);
            _dauThucDon.TabIndex = 0;
            // 
            // _tieuDeThucDon
            // 
            _tieuDeThucDon.AutoSize = true;
            _tieuDeThucDon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _tieuDeThucDon.ForeColor = Color.FromArgb(31, 74, 56);
            _tieuDeThucDon.Location = new Point(0, 2);
            _tieuDeThucDon.Margin = new Padding(0, 2, 10, 0);
            _tieuDeThucDon.Name = "_tieuDeThucDon";
            _tieuDeThucDon.Size = new Size(112, 30);
            _tieuDeThucDon.TabIndex = 0;
            _tieuDeThucDon.Text = "Thực đơn";
            // 
            // _nhanDemMon
            // 
            _nhanDemMon.AutoSize = true;
            _nhanDemMon.BackColor = Color.FromArgb(233, 239, 226);
            _nhanDemMon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _nhanDemMon.ForeColor = Color.FromArgb(92, 112, 101);
            _nhanDemMon.Location = new Point(122, 4);
            _nhanDemMon.Margin = new Padding(0, 4, 8, 0);
            _nhanDemMon.Name = "_nhanDemMon";
            _nhanDemMon.Padding = new Padding(10, 5, 10, 5);
            _nhanDemMon.Size = new Size(69, 25);
            _nhanDemMon.TabIndex = 1;
            _nhanDemMon.Text = "21 món";
            // 
            // _taiLaiMon
            // 
            _taiLaiMon.AutoSize = true;
            _taiLaiMon.BackColor = Color.FromArgb(233, 239, 226);
            _taiLaiMon.Cursor = Cursors.Hand;
            _taiLaiMon.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _taiLaiMon.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _taiLaiMon.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _taiLaiMon.FlatStyle = FlatStyle.Flat;
            _taiLaiMon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _taiLaiMon.ForeColor = Color.FromArgb(31, 74, 56);
            _taiLaiMon.Location = new Point(589, 0);
            _taiLaiMon.Margin = new Padding(0);
            _taiLaiMon.MinimumSize = new Size(0, 38);
            _taiLaiMon.Name = "_taiLaiMon";
            _taiLaiMon.Padding = new Padding(10, 0, 10, 0);
            _taiLaiMon.Size = new Size(115, 38);
            _taiLaiMon.TabIndex = 2;
            _taiLaiMon.Text = "Tải lại món";
            _taiLaiMon.UseVisualStyleBackColor = false;
            // 
            // _khungTim
            // 
            _khungTim.BackColor = Color.FromArgb(244, 246, 238);
            _khungTim.Controls.Add(_oTimKiemDesign);
            _khungTim.Controls.Add(_nhanKinhLup);
            _khungTim.Controls.Add(_xoaTim);
            _khungTim.Dock = DockStyle.Fill;
            _khungTim.Location = new Point(14, 62);
            _khungTim.Margin = new Padding(0, 0, 0, 12);
            _khungTim.Name = "_khungTim";
            _khungTim.Padding = new Padding(12, 8, 8, 6);
            _khungTim.Size = new Size(704, 42);
            _khungTim.TabIndex = 1;
            // 
            // _oTimKiemDesign
            // 
            _oTimKiemDesign.BackColor = Color.FromArgb(244, 246, 238);
            _oTimKiemDesign.BorderStyle = BorderStyle.None;
            _oTimKiemDesign.Dock = DockStyle.Fill;
            _oTimKiemDesign.Font = new Font("Segoe UI", 10.5F);
            _oTimKiemDesign.ForeColor = Color.FromArgb(31, 74, 56);
            _oTimKiemDesign.Location = new Point(51, 8);
            _oTimKiemDesign.Name = "_oTimKiemDesign";
            _oTimKiemDesign.PlaceholderText = "Gõ tên món có dấu hoặc không dấu (ví dụ: bạc xỉu, trà đào)…";
            _oTimKiemDesign.Size = new Size(591, 19);
            _oTimKiemDesign.TabIndex = 1;
            // 
            // _nhanKinhLup
            // 
            _nhanKinhLup.AutoSize = true;
            _nhanKinhLup.Dock = DockStyle.Left;
            _nhanKinhLup.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _nhanKinhLup.ForeColor = Color.FromArgb(92, 112, 101);
            _nhanKinhLup.Location = new Point(12, 8);
            _nhanKinhLup.Name = "_nhanKinhLup";
            _nhanKinhLup.Padding = new Padding(0, 3, 8, 0);
            _nhanKinhLup.Size = new Size(39, 18);
            _nhanKinhLup.TabIndex = 0;
            _nhanKinhLup.Text = "Tìm:";
            // 
            // _xoaTim
            // 
            _xoaTim.BackColor = Color.FromArgb(233, 239, 226);
            _xoaTim.Cursor = Cursors.Hand;
            _xoaTim.Dock = DockStyle.Right;
            _xoaTim.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _xoaTim.FlatStyle = FlatStyle.Flat;
            _xoaTim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _xoaTim.ForeColor = Color.FromArgb(31, 74, 56);
            _xoaTim.Location = new Point(642, 8);
            _xoaTim.Margin = new Padding(0);
            _xoaTim.MinimumSize = new Size(50, 26);
            _xoaTim.Name = "_xoaTim";
            _xoaTim.Size = new Size(54, 28);
            _xoaTim.TabIndex = 2;
            _xoaTim.Text = "Xóa";
            _xoaTim.UseVisualStyleBackColor = false;
            _xoaTim.Visible = false;
            // 
            // _danhSachMon
            // 
            _danhSachMon.AutoScroll = true;
            _danhSachMon.BackColor = Color.FromArgb(255, 254, 249);
            _danhSachMon.Dock = DockStyle.Fill;
            _danhSachMon.Location = new Point(14, 116);
            _danhSachMon.Margin = new Padding(0);
            _danhSachMon.Name = "_danhSachMon";
            _danhSachMon.Padding = new Padding(0, 2, 0, 4);
            _danhSachMon.Size = new Size(704, 532);
            _danhSachMon.TabIndex = 2;
            // 
            // _theDonHang
            // 
            _theDonHang.BackColor = Color.FromArgb(255, 254, 249);
            _theDonHang.Controls.Add(_khuDonHang);
            _theDonHang.Dock = DockStyle.Fill;
            _theDonHang.Location = new Point(752, 8);
            _theDonHang.Margin = new Padding(0);
            _theDonHang.Name = "_theDonHang";
            _theDonHang.Padding = new Padding(1);
            _theDonHang.Size = new Size(420, 664);
            _theDonHang.TabIndex = 1;
            // 
            // _khuDonHang
            // 
            _khuDonHang.BackColor = Color.FromArgb(255, 254, 249);
            _khuDonHang.ColumnCount = 1;
            _khuDonHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _khuDonHang.Controls.Add(_dauDon, 0, 0);
            _khuDonHang.Controls.Add(_khuThongTinPhucVu, 0, 1);
            _khuDonHang.Controls.Add(_khungBangDon, 0, 2);
            _khuDonHang.Controls.Add(_thanhChinhDon, 0, 3);
            _khuDonHang.Controls.Add(_khungThanhTien, 0, 4);
            _khuDonHang.Controls.Add(_thuTienMat, 0, 5);
            _khuDonHang.Dock = DockStyle.Fill;
            _khuDonHang.Location = new Point(1, 1);
            _khuDonHang.Name = "_khuDonHang";
            _khuDonHang.Padding = new Padding(12, 10, 12, 10);
            _khuDonHang.RowCount = 6;
            _khuDonHang.RowStyles.Add(new RowStyle());
            _khuDonHang.RowStyles.Add(new RowStyle());
            _khuDonHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _khuDonHang.RowStyles.Add(new RowStyle());
            _khuDonHang.RowStyles.Add(new RowStyle());
            _khuDonHang.RowStyles.Add(new RowStyle());
            _khuDonHang.Size = new Size(418, 662);
            _khuDonHang.TabIndex = 0;
            // 
            // _dauDon
            // 
            _dauDon.AutoSize = true;
            _dauDon.ColumnCount = 2;
            _dauDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _dauDon.ColumnStyles.Add(new ColumnStyle());
            _dauDon.Controls.Add(_tieuDeDon, 0, 0);
            _dauDon.Controls.Add(_nhanCheDoDon, 1, 0);
            _dauDon.Dock = DockStyle.Fill;
            _dauDon.Location = new Point(12, 10);
            _dauDon.Margin = new Padding(0, 0, 0, 8);
            _dauDon.Name = "_dauDon";
            _dauDon.RowCount = 1;
            _dauDon.RowStyles.Add(new RowStyle());
            _dauDon.Size = new Size(394, 30);
            _dauDon.TabIndex = 0;
            // 
            // _tieuDeDon
            // 
            _tieuDeDon.AutoSize = true;
            _tieuDeDon.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            _tieuDeDon.ForeColor = Color.FromArgb(31, 74, 56);
            _tieuDeDon.Location = new Point(0, 0);
            _tieuDeDon.Margin = new Padding(0);
            _tieuDeDon.Name = "_tieuDeDon";
            _tieuDeDon.Size = new Size(155, 30);
            _tieuDeDon.TabIndex = 0;
            _tieuDeDon.Text = "Đơn đang mở";
            // 
            // _nhanCheDoDon
            // 
            _nhanCheDoDon.AutoSize = true;
            _nhanCheDoDon.BackColor = Color.FromArgb(233, 239, 226);
            _nhanCheDoDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _nhanCheDoDon.ForeColor = Color.FromArgb(31, 74, 56);
            _nhanCheDoDon.Location = new Point(266, 3);
            _nhanCheDoDon.Margin = new Padding(6, 3, 0, 0);
            _nhanCheDoDon.Name = "_nhanCheDoDon";
            _nhanCheDoDon.Padding = new Padding(10, 5, 10, 5);
            _nhanCheDoDon.Size = new Size(128, 25);
            _nhanCheDoDon.TabIndex = 1;
            _nhanCheDoDon.Text = "Tại quầy / Mang đi";
            // 
            // _khuThongTinPhucVu
            // 
            _khuThongTinPhucVu.AutoSize = true;
            _khuThongTinPhucVu.ColumnCount = 2;
            _khuThongTinPhucVu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _khuThongTinPhucVu.ColumnStyles.Add(new ColumnStyle());
            _khuThongTinPhucVu.Controls.Add(_chonThe, 0, 0);
            _khuThongTinPhucVu.Controls.Add(_luuDonBan, 1, 0);
            _khuThongTinPhucVu.Controls.Add(_chonKhach, 0, 1);
            _khuThongTinPhucVu.Controls.Add(_boKhach, 1, 1);
            _khuThongTinPhucVu.Dock = DockStyle.Fill;
            _khuThongTinPhucVu.Location = new Point(12, 48);
            _khuThongTinPhucVu.Margin = new Padding(0, 0, 0, 8);
            _khuThongTinPhucVu.Name = "_khuThongTinPhucVu";
            _khuThongTinPhucVu.RowCount = 2;
            _khuThongTinPhucVu.RowStyles.Add(new RowStyle());
            _khuThongTinPhucVu.RowStyles.Add(new RowStyle());
            _khuThongTinPhucVu.Size = new Size(394, 82);
            _khuThongTinPhucVu.TabIndex = 1;
            // 
            // _chonThe
            // 
            _chonThe.AutoEllipsis = true;
            _chonThe.BackColor = Color.FromArgb(233, 239, 226);
            _chonThe.Cursor = Cursors.Hand;
            _chonThe.Dock = DockStyle.Fill;
            _chonThe.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _chonThe.FlatStyle = FlatStyle.Flat;
            _chonThe.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _chonThe.ForeColor = Color.FromArgb(31, 74, 56);
            _chonThe.Location = new Point(0, 0);
            _chonThe.Margin = new Padding(0, 0, 6, 6);
            _chonThe.MinimumSize = new Size(0, 38);
            _chonThe.Name = "_chonThe";
            _chonThe.Padding = new Padding(10, 0, 10, 0);
            _chonThe.Size = new Size(265, 38);
            _chonThe.TabIndex = 0;
            _chonThe.Text = "Mang đi · Chọn thẻ / Đơn chờ";
            _chonThe.TextAlign = ContentAlignment.MiddleLeft;
            _chonThe.UseMnemonic = false;
            _chonThe.UseVisualStyleBackColor = false;
            // 
            // _luuDonBan
            // 
            _luuDonBan.AutoSize = true;
            _luuDonBan.BackColor = Color.FromArgb(31, 74, 56);
            _luuDonBan.Cursor = Cursors.Hand;
            _luuDonBan.FlatAppearance.BorderColor = Color.FromArgb(31, 74, 56);
            _luuDonBan.FlatStyle = FlatStyle.Flat;
            _luuDonBan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _luuDonBan.ForeColor = Color.White;
            _luuDonBan.Location = new Point(271, 0);
            _luuDonBan.Margin = new Padding(0, 0, 0, 6);
            _luuDonBan.MinimumSize = new Size(0, 38);
            _luuDonBan.Name = "_luuDonBan";
            _luuDonBan.Padding = new Padding(10, 0, 10, 0);
            _luuDonBan.Size = new Size(123, 38);
            _luuDonBan.TabIndex = 1;
            _luuDonBan.Text = "Lưu đơn chờ";
            _luuDonBan.UseMnemonic = false;
            _luuDonBan.UseVisualStyleBackColor = false;
            // 
            // _chonKhach
            // 
            _chonKhach.AutoEllipsis = true;
            _chonKhach.BackColor = Color.FromArgb(233, 239, 226);
            _chonKhach.Cursor = Cursors.Hand;
            _chonKhach.Dock = DockStyle.Fill;
            _chonKhach.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _chonKhach.FlatStyle = FlatStyle.Flat;
            _chonKhach.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _chonKhach.ForeColor = Color.FromArgb(31, 74, 56);
            _chonKhach.Location = new Point(0, 44);
            _chonKhach.Margin = new Padding(0, 0, 6, 0);
            _chonKhach.MinimumSize = new Size(0, 38);
            _chonKhach.Name = "_chonKhach";
            _chonKhach.Padding = new Padding(10, 0, 10, 0);
            _chonKhach.Size = new Size(265, 38);
            _chonKhach.TabIndex = 2;
            _chonKhach.Text = "Khách lẻ · Chọn khách";
            _chonKhach.TextAlign = ContentAlignment.MiddleLeft;
            _chonKhach.UseVisualStyleBackColor = false;
            // 
            // _boKhach
            // 
            _boKhach.AutoSize = true;
            _boKhach.BackColor = Color.FromArgb(233, 239, 226);
            _boKhach.Cursor = Cursors.Hand;
            _boKhach.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _boKhach.FlatStyle = FlatStyle.Flat;
            _boKhach.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _boKhach.ForeColor = Color.FromArgb(31, 74, 56);
            _boKhach.Location = new Point(271, 44);
            _boKhach.Margin = new Padding(0);
            _boKhach.MinimumSize = new Size(0, 38);
            _boKhach.Name = "_boKhach";
            _boKhach.Padding = new Padding(10, 0, 10, 0);
            _boKhach.Size = new Size(114, 38);
            _boKhach.TabIndex = 3;
            _boKhach.Text = "Khách lẻ";
            _boKhach.UseVisualStyleBackColor = false;
            // 
            // _khungBangDon
            // 
            _khungBangDon.BackColor = Color.FromArgb(255, 254, 249);
            _khungBangDon.Controls.Add(_bangDon);
            _khungBangDon.Dock = DockStyle.Fill;
            _khungBangDon.Location = new Point(12, 140);
            _khungBangDon.Margin = new Padding(0, 2, 0, 8);
            _khungBangDon.Name = "_khungBangDon";
            _khungBangDon.Padding = new Padding(1);
            _khungBangDon.Size = new Size(394, 284);
            _khungBangDon.TabIndex = 2;
            // 
            // _bangDon
            // 
            _bangDon.AllowUserToAddRows = false;
            _bangDon.AllowUserToDeleteRows = false;
            _bangDon.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(250, 251, 246);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(215, 233, 220);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bangDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _bangDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _bangDon.BackgroundColor = Color.FromArgb(255, 254, 249);
            _bangDon.BorderStyle = BorderStyle.None;
            _bangDon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _bangDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 239, 226);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 239, 226);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            _bangDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _bangDon.ColumnHeadersHeight = 34;
            _bangDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _bangDon.Columns.AddRange(new DataGridViewColumn[] { _cotMon, _cotDonGia, _cotSoLuong, _cotThanhTien });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(255, 254, 249);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle6.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(215, 233, 220);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            _bangDon.DefaultCellStyle = dataGridViewCellStyle6;
            _bangDon.Dock = DockStyle.Fill;
            _bangDon.EnableHeadersVisualStyles = false;
            _bangDon.GridColor = Color.FromArgb(226, 232, 221);
            _bangDon.Location = new Point(1, 1);
            _bangDon.MultiSelect = false;
            _bangDon.Name = "_bangDon";
            _bangDon.ReadOnly = true;
            _bangDon.RowHeadersVisible = false;
            _bangDon.RowTemplate.Height = 36;
            _bangDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _bangDon.Size = new Size(392, 282);
            _bangDon.TabIndex = 0;
            // 
            // _cotMon
            // 
            _cotMon.FillWeight = 46F;
            _cotMon.HeaderText = "Món";
            _cotMon.MinimumWidth = 92;
            _cotMon.Name = "_cotMon";
            _cotMon.ReadOnly = true;
            _cotMon.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // _cotDonGia
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            _cotDonGia.DefaultCellStyle = dataGridViewCellStyle3;
            _cotDonGia.FillWeight = 18F;
            _cotDonGia.HeaderText = "Đơn giá";
            _cotDonGia.MinimumWidth = 58;
            _cotDonGia.Name = "_cotDonGia";
            _cotDonGia.ReadOnly = true;
            _cotDonGia.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // _cotSoLuong
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _cotSoLuong.DefaultCellStyle = dataGridViewCellStyle4;
            _cotSoLuong.FillWeight = 11F;
            _cotSoLuong.HeaderText = "SL";
            _cotSoLuong.MinimumWidth = 36;
            _cotSoLuong.Name = "_cotSoLuong";
            _cotSoLuong.ReadOnly = true;
            _cotSoLuong.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // _cotThanhTien
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _cotThanhTien.DefaultCellStyle = dataGridViewCellStyle5;
            _cotThanhTien.FillWeight = 25F;
            _cotThanhTien.HeaderText = "Thành tiền";
            _cotThanhTien.MinimumWidth = 78;
            _cotThanhTien.Name = "_cotThanhTien";
            _cotThanhTien.ReadOnly = true;
            _cotThanhTien.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // _thanhChinhDon
            // 
            _thanhChinhDon.AutoSize = true;
            _thanhChinhDon.ColumnCount = 1;
            _thanhChinhDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _thanhChinhDon.Controls.Add(_hangChinhMon, 0, 0);
            _thanhChinhDon.Controls.Add(_hangTienIch, 0, 1);
            _thanhChinhDon.Dock = DockStyle.Fill;
            _thanhChinhDon.Location = new Point(12, 432);
            _thanhChinhDon.Margin = new Padding(0);
            _thanhChinhDon.Name = "_thanhChinhDon";
            _thanhChinhDon.RowCount = 2;
            _thanhChinhDon.RowStyles.Add(new RowStyle());
            _thanhChinhDon.RowStyles.Add(new RowStyle());
            _thanhChinhDon.Size = new Size(394, 82);
            _thanhChinhDon.TabIndex = 3;
            // 
            // _hangChinhMon
            // 
            _hangChinhMon.AutoSize = true;
            _hangChinhMon.ColumnCount = 3;
            _hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            _hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            _hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            _hangChinhMon.Controls.Add(_giamSoLuong, 0, 0);
            _hangChinhMon.Controls.Add(_tangSoLuong, 1, 0);
            _hangChinhMon.Controls.Add(_xoaMon, 2, 0);
            _hangChinhMon.Dock = DockStyle.Fill;
            _hangChinhMon.Location = new Point(0, 0);
            _hangChinhMon.Margin = new Padding(0, 0, 0, 6);
            _hangChinhMon.Name = "_hangChinhMon";
            _hangChinhMon.RowCount = 1;
            _hangChinhMon.RowStyles.Add(new RowStyle());
            _hangChinhMon.Size = new Size(394, 38);
            _hangChinhMon.TabIndex = 0;
            // 
            // _giamSoLuong
            // 
            _giamSoLuong.BackColor = Color.FromArgb(233, 239, 226);
            _giamSoLuong.Cursor = Cursors.Hand;
            _giamSoLuong.Dock = DockStyle.Fill;
            _giamSoLuong.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _giamSoLuong.FlatStyle = FlatStyle.Flat;
            _giamSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _giamSoLuong.ForeColor = Color.FromArgb(31, 74, 56);
            _giamSoLuong.Location = new Point(0, 0);
            _giamSoLuong.Margin = new Padding(0, 0, 6, 0);
            _giamSoLuong.MinimumSize = new Size(0, 38);
            _giamSoLuong.Name = "_giamSoLuong";
            _giamSoLuong.Size = new Size(120, 38);
            _giamSoLuong.TabIndex = 0;
            _giamSoLuong.Text = "− Giảm";
            _giamSoLuong.UseVisualStyleBackColor = false;
            // 
            // _tangSoLuong
            // 
            _tangSoLuong.BackColor = Color.FromArgb(233, 239, 226);
            _tangSoLuong.Cursor = Cursors.Hand;
            _tangSoLuong.Dock = DockStyle.Fill;
            _tangSoLuong.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _tangSoLuong.FlatStyle = FlatStyle.Flat;
            _tangSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _tangSoLuong.ForeColor = Color.FromArgb(31, 74, 56);
            _tangSoLuong.Location = new Point(126, 0);
            _tangSoLuong.Margin = new Padding(0, 0, 8, 0);
            _tangSoLuong.MinimumSize = new Size(0, 38);
            _tangSoLuong.Name = "_tangSoLuong";
            _tangSoLuong.Size = new Size(133, 38);
            _tangSoLuong.TabIndex = 1;
            _tangSoLuong.Text = "+ Tăng";
            _tangSoLuong.UseVisualStyleBackColor = false;
            // 
            // _xoaMon
            // 
            _xoaMon.BackColor = Color.FromArgb(252, 238, 235);
            _xoaMon.Cursor = Cursors.Hand;
            _xoaMon.Dock = DockStyle.Fill;
            _xoaMon.FlatAppearance.BorderColor = Color.FromArgb(232, 195, 188);
            _xoaMon.FlatStyle = FlatStyle.Flat;
            _xoaMon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _xoaMon.ForeColor = Color.FromArgb(166, 48, 38);
            _xoaMon.Location = new Point(267, 0);
            _xoaMon.Margin = new Padding(0);
            _xoaMon.MinimumSize = new Size(0, 38);
            _xoaMon.Name = "_xoaMon";
            _xoaMon.Size = new Size(127, 38);
            _xoaMon.TabIndex = 2;
            _xoaMon.Text = "Xóa món";
            _xoaMon.UseVisualStyleBackColor = false;
            // 
            // _hangTienIch
            // 
            _hangTienIch.AutoSize = true;
            _hangTienIch.ColumnCount = 2;
            _hangTienIch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _hangTienIch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _hangTienIch.Controls.Add(_inTamTinh, 0, 0);
            _hangTienIch.Controls.Add(_nutGiamGia, 1, 0);
            _hangTienIch.Dock = DockStyle.Fill;
            _hangTienIch.Location = new Point(0, 44);
            _hangTienIch.Margin = new Padding(0);
            _hangTienIch.Name = "_hangTienIch";
            _hangTienIch.RowCount = 1;
            _hangTienIch.RowStyles.Add(new RowStyle());
            _hangTienIch.Size = new Size(394, 38);
            _hangTienIch.TabIndex = 1;
            // 
            // _inTamTinh
            // 
            _inTamTinh.BackColor = Color.FromArgb(233, 239, 226);
            _inTamTinh.Cursor = Cursors.Hand;
            _inTamTinh.Dock = DockStyle.Fill;
            _inTamTinh.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _inTamTinh.FlatStyle = FlatStyle.Flat;
            _inTamTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _inTamTinh.ForeColor = Color.FromArgb(31, 74, 56);
            _inTamTinh.Location = new Point(0, 0);
            _inTamTinh.Margin = new Padding(0, 0, 6, 0);
            _inTamTinh.MinimumSize = new Size(0, 38);
            _inTamTinh.Name = "_inTamTinh";
            _inTamTinh.Size = new Size(191, 38);
            _inTamTinh.TabIndex = 0;
            _inTamTinh.Text = "Xem tạm tính";
            _inTamTinh.UseVisualStyleBackColor = false;
            // 
            // _nutGiamGia
            // 
            _nutGiamGia.BackColor = Color.FromArgb(233, 239, 226);
            _nutGiamGia.Cursor = Cursors.Hand;
            _nutGiamGia.Dock = DockStyle.Fill;
            _nutGiamGia.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutGiamGia.FlatStyle = FlatStyle.Flat;
            _nutGiamGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutGiamGia.ForeColor = Color.FromArgb(31, 74, 56);
            _nutGiamGia.Location = new Point(197, 0);
            _nutGiamGia.Margin = new Padding(0);
            _nutGiamGia.MinimumSize = new Size(0, 38);
            _nutGiamGia.Name = "_nutGiamGia";
            _nutGiamGia.Size = new Size(197, 38);
            _nutGiamGia.TabIndex = 1;
            _nutGiamGia.Text = "Giảm giá";
            _nutGiamGia.UseVisualStyleBackColor = false;
            // 
            // _khungThanhTien
            // 
            _khungThanhTien.AutoSize = true;
            _khungThanhTien.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _khungThanhTien.BackColor = Color.FromArgb(244, 246, 238);
            _khungThanhTien.ColumnCount = 1;
            _khungThanhTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _khungThanhTien.Controls.Add(_bangThanhTien, 0, 0);
            _khungThanhTien.Dock = DockStyle.Fill;
            _khungThanhTien.Location = new Point(12, 520);
            _khungThanhTien.Margin = new Padding(0, 6, 0, 0);
            _khungThanhTien.Name = "_khungThanhTien";
            _khungThanhTien.Padding = new Padding(10, 8, 10, 8);
            _khungThanhTien.RowCount = 1;
            _khungThanhTien.RowStyles.Add(new RowStyle());
            _khungThanhTien.Size = new Size(394, 76);
            _khungThanhTien.TabIndex = 4;
            // 
            // _bangThanhTien
            // 
            _bangThanhTien.AutoSize = true;
            _bangThanhTien.ColumnCount = 2;
            _bangThanhTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _bangThanhTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            _bangThanhTien.Controls.Add(_chiTietGiamGia, 0, 0);
            _bangThanhTien.Controls.Add(_tomTatTien, 0, 1);
            _bangThanhTien.Controls.Add(_tongTien, 1, 1);
            _bangThanhTien.Dock = DockStyle.Fill;
            _bangThanhTien.Location = new Point(13, 11);
            _bangThanhTien.Name = "_bangThanhTien";
            _bangThanhTien.RowCount = 2;
            _bangThanhTien.RowStyles.Add(new RowStyle());
            _bangThanhTien.RowStyles.Add(new RowStyle());
            _bangThanhTien.Size = new Size(368, 54);
            _bangThanhTien.TabIndex = 0;
            // 
            // _chiTietGiamGia
            // 
            _chiTietGiamGia.AutoSize = true;
            _bangThanhTien.SetColumnSpan(_chiTietGiamGia, 2);
            _chiTietGiamGia.Font = new Font("Segoe UI", 9F);
            _chiTietGiamGia.ForeColor = Color.FromArgb(92, 112, 101);
            _chiTietGiamGia.Location = new Point(0, 0);
            _chiTietGiamGia.Margin = new Padding(0, 0, 0, 2);
            _chiTietGiamGia.Name = "_chiTietGiamGia";
            _chiTietGiamGia.Size = new Size(0, 15);
            _chiTietGiamGia.TabIndex = 0;
            _chiTietGiamGia.Visible = false;
            // 
            // _tomTatTien
            // 
            _tomTatTien.Anchor = AnchorStyles.Left;
            _tomTatTien.AutoSize = true;
            _tomTatTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _tomTatTien.ForeColor = Color.FromArgb(31, 74, 56);
            _tomTatTien.Location = new Point(0, 26);
            _tomTatTien.Margin = new Padding(0);
            _tomTatTien.Name = "_tomTatTien";
            _tomTatTien.Size = new Size(174, 19);
            _tomTatTien.TabIndex = 1;
            _tomTatTien.Text = "Tổng thanh toán (0 món)";
            // 
            // _tongTien
            // 
            _tongTien.Anchor = AnchorStyles.Right;
            _tongTien.AutoSize = true;
            _tongTien.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            _tongTien.ForeColor = Color.FromArgb(31, 74, 56);
            _tongTien.Location = new Point(311, 17);
            _tongTien.Margin = new Padding(0);
            _tongTien.Name = "_tongTien";
            _tongTien.Size = new Size(57, 37);
            _tongTien.TabIndex = 2;
            _tongTien.Text = "0 đ";
            _tongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // _thuTienMat
            // 
            _thuTienMat.BackColor = Color.FromArgb(248, 201, 92);
            _thuTienMat.Cursor = Cursors.Hand;
            _thuTienMat.Dock = DockStyle.Fill;
            _thuTienMat.Enabled = false;
            _thuTienMat.FlatAppearance.BorderColor = Color.FromArgb(217, 166, 54);
            _thuTienMat.FlatStyle = FlatStyle.Flat;
            _thuTienMat.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            _thuTienMat.ForeColor = Color.FromArgb(31, 74, 56);
            _thuTienMat.Location = new Point(12, 604);
            _thuTienMat.Margin = new Padding(0, 8, 0, 0);
            _thuTienMat.Name = "_thuTienMat";
            _thuTienMat.Size = new Size(394, 48);
            _thuTienMat.TabIndex = 5;
            _thuTienMat.Text = "Thu tiền mặt";
            _thuTienMat.UseVisualStyleBackColor = false;
            // 
            // frmBanHang
            // 
            BackColor = Color.FromArgb(239, 241, 231);
            ClientSize = new Size(1180, 680);
            Controls.Add(_layout);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(31, 74, 56);
            Name = "frmBanHang";
            Text = "Bán hàng";
            _layout.ResumeLayout(false);
            _theThucDon.ResumeLayout(false);
            _khuThucDon.ResumeLayout(false);
            _khuThucDon.PerformLayout();
            _dauThucDon.ResumeLayout(false);
            _dauThucDon.PerformLayout();
            _khungTim.ResumeLayout(false);
            _khungTim.PerformLayout();
            _theDonHang.ResumeLayout(false);
            _khuDonHang.ResumeLayout(false);
            _khuDonHang.PerformLayout();
            _dauDon.ResumeLayout(false);
            _dauDon.PerformLayout();
            _khuThongTinPhucVu.ResumeLayout(false);
            _khuThongTinPhucVu.PerformLayout();
            _khungBangDon.ResumeLayout(false);
            ((ISupportInitialize)_bangDon).EndInit();
            _thanhChinhDon.ResumeLayout(false);
            _thanhChinhDon.PerformLayout();
            _hangChinhMon.ResumeLayout(false);
            _hangTienIch.ResumeLayout(false);
            _khungThanhTien.ResumeLayout(false);
            _khungThanhTien.PerformLayout();
            _bangThanhTien.ResumeLayout(false);
            _bangThanhTien.PerformLayout();
            ResumeLayout(false);
        }
    }
}
