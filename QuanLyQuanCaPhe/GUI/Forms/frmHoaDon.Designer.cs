using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmHoaDon
    {
        private IContainer components = null;

        private TableLayoutPanel _layout;
        private FlowLayoutPanel _thanhCongCu;
        private Panel _khungTim;
        private TextBox _oMaHoaDon;
        private ComboBox _tinhTrang;
        private Label _nhanTu;
        private DateTimePicker _tu;
        private Label _nhanDen;
        private DateTimePicker _den;
        private Button _nutTim;
        private Button _nutTatCa;
        private Panel _vachNgan;
        private Button _nutXemChiTiet;
        private Button _nutMoLaiBanHang;
        private Button _nutInDon;
        private Button _nutHuy;
        private Panel _theBang;
        private DataGridView _bang;
        private TableLayoutPanel _chanTrang;
        private Label _trangThai;
        private Label _kpiTongThu;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            _layout = new TableLayoutPanel();
            _thanhCongCu = new FlowLayoutPanel();
            _khungTim = new Panel();
            _oMaHoaDon = new TextBox();
            _tinhTrang = new ComboBox();
            _nhanTu = new Label();
            _tu = new DateTimePicker();
            _nhanDen = new Label();
            _den = new DateTimePicker();
            _nutTim = new Button();
            _nutTatCa = new Button();
            _vachNgan = new Panel();
            _nutXemChiTiet = new Button();
            _nutMoLaiBanHang = new Button();
            _nutInDon = new Button();
            _nutHuy = new Button();
            _theBang = new Panel();
            _bang = new DataGridView();
            _chanTrang = new TableLayoutPanel();
            _trangThai = new Label();
            _kpiTongThu = new Label();
            _layout.SuspendLayout();
            _thanhCongCu.SuspendLayout();
            _khungTim.SuspendLayout();
            _theBang.SuspendLayout();
            ((ISupportInitialize)_bang).BeginInit();
            _chanTrang.SuspendLayout();
            SuspendLayout();
            // 
            // _layout
            // 
            _layout.BackColor = Color.FromArgb(239, 241, 231);
            _layout.ColumnCount = 1;
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _layout.Controls.Add(_thanhCongCu, 0, 0);
            _layout.Controls.Add(_theBang, 0, 1);
            _layout.Controls.Add(_chanTrang, 0, 2);
            _layout.Dock = DockStyle.Fill;
            _layout.Location = new Point(0, 0);
            _layout.Name = "_layout";
            _layout.Padding = new Padding(10);
            _layout.RowCount = 3;
            _layout.RowStyles.Add(new RowStyle());
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _layout.RowStyles.Add(new RowStyle());
            _layout.Size = new Size(1180, 620);
            _layout.TabIndex = 0;
            // 
            // _thanhCongCu
            // 
            _thanhCongCu.AutoSize = true;
            _thanhCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _thanhCongCu.BackColor = Color.FromArgb(255, 254, 249);
            _thanhCongCu.Controls.Add(_khungTim);
            _thanhCongCu.Controls.Add(_tinhTrang);
            _thanhCongCu.Controls.Add(_nhanTu);
            _thanhCongCu.Controls.Add(_tu);
            _thanhCongCu.Controls.Add(_nhanDen);
            _thanhCongCu.Controls.Add(_den);
            _thanhCongCu.Controls.Add(_nutTim);
            _thanhCongCu.Controls.Add(_nutTatCa);
            _thanhCongCu.Controls.Add(_vachNgan);
            _thanhCongCu.Controls.Add(_nutXemChiTiet);
            _thanhCongCu.Controls.Add(_nutMoLaiBanHang);
            _thanhCongCu.Controls.Add(_nutInDon);
            _thanhCongCu.Controls.Add(_nutHuy);
            _thanhCongCu.Dock = DockStyle.Fill;
            _thanhCongCu.Location = new Point(10, 10);
            _thanhCongCu.Margin = new Padding(0, 0, 0, 8);
            _thanhCongCu.Name = "_thanhCongCu";
            _thanhCongCu.Padding = new Padding(10, 7, 10, 5);
            _thanhCongCu.Size = new Size(1160, 84);
            _thanhCongCu.TabIndex = 0;
            // 
            // _khungTim
            // 
            _khungTim.BackColor = Color.FromArgb(244, 246, 238);
            _khungTim.Controls.Add(_oMaHoaDon);
            _khungTim.Location = new Point(10, 7);
            _khungTim.Margin = new Padding(0, 0, 6, 2);
            _khungTim.Name = "_khungTim";
            _khungTim.Padding = new Padding(8, 6, 8, 4);
            _khungTim.Size = new Size(195, 34);
            _khungTim.TabIndex = 0;
            // 
            // _oMaHoaDon
            // 
            _oMaHoaDon.BackColor = Color.FromArgb(244, 246, 238);
            _oMaHoaDon.BorderStyle = BorderStyle.None;
            _oMaHoaDon.Dock = DockStyle.Fill;
            _oMaHoaDon.Font = new Font("Segoe UI", 10F);
            _oMaHoaDon.ForeColor = Color.FromArgb(31, 74, 56);
            _oMaHoaDon.Location = new Point(8, 6);
            _oMaHoaDon.MaxLength = 100;
            _oMaHoaDon.Name = "_oMaHoaDon";
            _oMaHoaDon.PlaceholderText = "Mã HĐ, thẻ, bàn, khách…";
            _oMaHoaDon.Size = new Size(179, 18);
            _oMaHoaDon.TabIndex = 0;
            // 
            // _tinhTrang
            // 
            _tinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            _tinhTrang.Font = new Font("Segoe UI", 9.75F);
            _tinhTrang.FormattingEnabled = true;
            _tinhTrang.Items.AddRange(new object[] { "Mọi trạng thái", "Chưa thanh toán", "Đã thanh toán", "Đã hủy" });
            _tinhTrang.Location = new Point(211, 11);
            _tinhTrang.Margin = new Padding(0, 4, 8, 2);
            _tinhTrang.Name = "_tinhTrang";
            _tinhTrang.Size = new Size(138, 25);
            _tinhTrang.TabIndex = 1;
            // 
            // _nhanTu
            // 
            _nhanTu.AutoSize = true;
            _nhanTu.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _nhanTu.ForeColor = Color.FromArgb(92, 112, 101);
            _nhanTu.Location = new Point(357, 15);
            _nhanTu.Margin = new Padding(0, 8, 4, 2);
            _nhanTu.Name = "_nhanTu";
            _nhanTu.Size = new Size(29, 17);
            _nhanTu.TabIndex = 2;
            _nhanTu.Text = "Từ:";
            // 
            // _tu
            // 
            _tu.Checked = false;
            _tu.Font = new Font("Segoe UI", 9.75F);
            _tu.Format = DateTimePickerFormat.Short;
            _tu.Location = new Point(390, 12);
            _tu.Margin = new Padding(0, 5, 6, 2);
            _tu.Name = "_tu";
            _tu.ShowCheckBox = true;
            _tu.Size = new Size(114, 25);
            _tu.TabIndex = 3;
            // 
            // _nhanDen
            // 
            _nhanDen.AutoSize = true;
            _nhanDen.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _nhanDen.ForeColor = Color.FromArgb(92, 112, 101);
            _nhanDen.Location = new Point(510, 15);
            _nhanDen.Margin = new Padding(0, 8, 4, 2);
            _nhanDen.Name = "_nhanDen";
            _nhanDen.Size = new Size(37, 17);
            _nhanDen.TabIndex = 4;
            _nhanDen.Text = "Đến:";
            // 
            // _den
            // 
            _den.Checked = false;
            _den.Font = new Font("Segoe UI", 9.75F);
            _den.Format = DateTimePickerFormat.Short;
            _den.Location = new Point(551, 12);
            _den.Margin = new Padding(0, 5, 8, 2);
            _den.Name = "_den";
            _den.ShowCheckBox = true;
            _den.Size = new Size(114, 25);
            _den.TabIndex = 5;
            // 
            // _nutTim
            // 
            _nutTim.AutoSize = true;
            _nutTim.BackColor = Color.FromArgb(31, 74, 56);
            _nutTim.Cursor = Cursors.Hand;
            _nutTim.FlatAppearance.BorderColor = Color.FromArgb(31, 74, 56);
            _nutTim.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            _nutTim.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 94, 71);
            _nutTim.FlatStyle = FlatStyle.Flat;
            _nutTim.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutTim.ForeColor = Color.White;
            _nutTim.Location = new Point(673, 7);
            _nutTim.Margin = new Padding(0, 0, 6, 2);
            _nutTim.MinimumSize = new Size(0, 34);
            _nutTim.Name = "_nutTim";
            _nutTim.Padding = new Padding(10, 0, 10, 0);
            _nutTim.Size = new Size(61, 34);
            _nutTim.TabIndex = 6;
            _nutTim.Text = "Lọc";
            _nutTim.UseVisualStyleBackColor = false;
            // 
            // _nutTatCa
            // 
            _nutTatCa.AutoSize = true;
            _nutTatCa.BackColor = Color.FromArgb(233, 239, 226);
            _nutTatCa.Cursor = Cursors.Hand;
            _nutTatCa.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutTatCa.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutTatCa.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutTatCa.FlatStyle = FlatStyle.Flat;
            _nutTatCa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutTatCa.ForeColor = Color.FromArgb(31, 74, 56);
            _nutTatCa.Location = new Point(740, 7);
            _nutTatCa.Margin = new Padding(0, 0, 6, 2);
            _nutTatCa.MinimumSize = new Size(0, 34);
            _nutTatCa.Name = "_nutTatCa";
            _nutTatCa.Padding = new Padding(10, 0, 10, 0);
            _nutTatCa.Size = new Size(81, 34);
            _nutTatCa.TabIndex = 7;
            _nutTatCa.Text = "Đặt lại";
            _nutTatCa.UseVisualStyleBackColor = false;
            // 
            // _vachNgan
            // 
            _vachNgan.BackColor = Color.FromArgb(207, 218, 203);
            _vachNgan.Location = new Point(831, 12);
            _vachNgan.Margin = new Padding(4, 5, 8, 2);
            _vachNgan.Name = "_vachNgan";
            _vachNgan.Size = new Size(1, 24);
            _vachNgan.TabIndex = 8;
            // 
            // _nutXemChiTiet
            // 
            _nutXemChiTiet.AutoSize = true;
            _nutXemChiTiet.BackColor = Color.FromArgb(233, 239, 226);
            _nutXemChiTiet.Cursor = Cursors.Hand;
            _nutXemChiTiet.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutXemChiTiet.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutXemChiTiet.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutXemChiTiet.FlatStyle = FlatStyle.Flat;
            _nutXemChiTiet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutXemChiTiet.ForeColor = Color.FromArgb(31, 74, 56);
            _nutXemChiTiet.Location = new Point(840, 7);
            _nutXemChiTiet.Margin = new Padding(0, 0, 6, 2);
            _nutXemChiTiet.MinimumSize = new Size(0, 34);
            _nutXemChiTiet.Name = "_nutXemChiTiet";
            _nutXemChiTiet.Padding = new Padding(10, 0, 10, 0);
            _nutXemChiTiet.Size = new Size(85, 34);
            _nutXemChiTiet.TabIndex = 9;
            _nutXemChiTiet.Text = "Chi tiết";
            _nutXemChiTiet.UseVisualStyleBackColor = false;
            // 
            // _nutMoLaiBanHang
            // 
            _nutMoLaiBanHang.AutoSize = true;
            _nutMoLaiBanHang.BackColor = Color.FromArgb(31, 74, 56);
            _nutMoLaiBanHang.Cursor = Cursors.Hand;
            _nutMoLaiBanHang.FlatAppearance.BorderColor = Color.FromArgb(31, 74, 56);
            _nutMoLaiBanHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            _nutMoLaiBanHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 94, 71);
            _nutMoLaiBanHang.FlatStyle = FlatStyle.Flat;
            _nutMoLaiBanHang.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutMoLaiBanHang.ForeColor = Color.White;
            _nutMoLaiBanHang.Location = new Point(931, 7);
            _nutMoLaiBanHang.Margin = new Padding(0, 0, 6, 2);
            _nutMoLaiBanHang.MinimumSize = new Size(0, 34);
            _nutMoLaiBanHang.Name = "_nutMoLaiBanHang";
            _nutMoLaiBanHang.Padding = new Padding(10, 0, 10, 0);
            _nutMoLaiBanHang.Size = new Size(141, 34);
            _nutMoLaiBanHang.TabIndex = 10;
            _nutMoLaiBanHang.Text = "Mở lại bán hàng";
            _nutMoLaiBanHang.UseVisualStyleBackColor = false;
            // 
            // _nutInDon
            // 
            _nutInDon.AutoSize = true;
            _nutInDon.BackColor = Color.FromArgb(248, 201, 92);
            _nutInDon.Cursor = Cursors.Hand;
            _nutInDon.FlatAppearance.BorderColor = Color.FromArgb(217, 166, 54);
            _nutInDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
            _nutInDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 214, 118);
            _nutInDon.FlatStyle = FlatStyle.Flat;
            _nutInDon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutInDon.ForeColor = Color.FromArgb(31, 74, 56);
            _nutInDon.Location = new Point(10, 43);
            _nutInDon.Margin = new Padding(0, 0, 6, 2);
            _nutInDon.MinimumSize = new Size(0, 34);
            _nutInDon.Name = "_nutInDon";
            _nutInDon.Padding = new Padding(10, 0, 10, 0);
            _nutInDon.Size = new Size(111, 34);
            _nutInDon.TabIndex = 11;
            _nutInDon.Text = "Xem bản in";
            _nutInDon.UseVisualStyleBackColor = false;
            // 
            // _nutHuy
            // 
            _nutHuy.AutoSize = true;
            _nutHuy.BackColor = Color.FromArgb(252, 238, 235);
            _nutHuy.Cursor = Cursors.Hand;
            _nutHuy.FlatAppearance.BorderColor = Color.FromArgb(232, 195, 188);
            _nutHuy.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 206, 199);
            _nutHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 223, 218);
            _nutHuy.FlatStyle = FlatStyle.Flat;
            _nutHuy.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _nutHuy.ForeColor = Color.FromArgb(166, 48, 38);
            _nutHuy.Location = new Point(131, 43);
            _nutHuy.Margin = new Padding(4, 0, 0, 2);
            _nutHuy.MinimumSize = new Size(0, 34);
            _nutHuy.Name = "_nutHuy";
            _nutHuy.Padding = new Padding(10, 0, 10, 0);
            _nutHuy.Size = new Size(119, 34);
            _nutHuy.TabIndex = 12;
            _nutHuy.Text = "Hủy đơn chờ";
            _nutHuy.UseVisualStyleBackColor = false;
            // 
            // _theBang
            // 
            _theBang.BackColor = Color.FromArgb(255, 254, 249);
            _theBang.Controls.Add(_bang);
            _theBang.Dock = DockStyle.Fill;
            _theBang.Location = new Point(10, 102);
            _theBang.Margin = new Padding(0, 0, 0, 6);
            _theBang.Name = "_theBang";
            _theBang.Padding = new Padding(1);
            _theBang.Size = new Size(1160, 477);
            _theBang.TabIndex = 1;
            // 
            // _bang
            // 
            _bang.AllowUserToAddRows = false;
            _bang.AllowUserToDeleteRows = false;
            _bang.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 245);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(215, 233, 220);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _bang.BackgroundColor = Color.FromArgb(255, 254, 249);
            _bang.BorderStyle = BorderStyle.None;
            _bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(233, 239, 226);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 239, 226);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _bang.ColumnHeadersHeight = 38;
            _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(255, 254, 249);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle3.Padding = new Padding(6, 2, 6, 2);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(215, 233, 220);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _bang.DefaultCellStyle = dataGridViewCellStyle3;
            _bang.Dock = DockStyle.Fill;
            _bang.EnableHeadersVisualStyles = false;
            _bang.GridColor = Color.FromArgb(226, 232, 221);
            _bang.Location = new Point(1, 1);
            _bang.MultiSelect = false;
            _bang.Name = "_bang";
            _bang.ReadOnly = true;
            _bang.RowHeadersVisible = false;
            _bang.RowTemplate.Height = 36;
            _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _bang.Size = new Size(1158, 475);
            _bang.TabIndex = 0;
            // 
            // _chanTrang
            // 
            _chanTrang.AutoSize = true;
            _chanTrang.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _chanTrang.ColumnCount = 2;
            _chanTrang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _chanTrang.ColumnStyles.Add(new ColumnStyle());
            _chanTrang.Controls.Add(_trangThai, 0, 0);
            _chanTrang.Controls.Add(_kpiTongThu, 1, 0);
            _chanTrang.Dock = DockStyle.Fill;
            _chanTrang.Location = new Point(10, 585);
            _chanTrang.Margin = new Padding(0);
            _chanTrang.Name = "_chanTrang";
            _chanTrang.RowCount = 1;
            _chanTrang.RowStyles.Add(new RowStyle());
            _chanTrang.Size = new Size(1160, 25);
            _chanTrang.TabIndex = 2;
            // 
            // _trangThai
            // 
            _trangThai.Anchor = AnchorStyles.Left;
            _trangThai.AutoSize = true;
            _trangThai.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _trangThai.ForeColor = Color.FromArgb(31, 74, 56);
            _trangThai.Location = new Point(2, 5);
            _trangThai.Margin = new Padding(2, 3, 2, 0);
            _trangThai.Name = "_trangThai";
            _trangThai.Size = new Size(191, 17);
            _trangThai.TabIndex = 0;
            _trangThai.Text = "Hiển thị danh sách hóa đơn…";
            // 
            // _kpiTongThu
            // 
            _kpiTongThu.Anchor = AnchorStyles.Right;
            _kpiTongThu.AutoSize = true;
            _kpiTongThu.BackColor = Color.FromArgb(233, 239, 226);
            _kpiTongThu.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _kpiTongThu.ForeColor = Color.FromArgb(31, 74, 56);
            _kpiTongThu.Location = new Point(972, 0);
            _kpiTongThu.Margin = new Padding(0);
            _kpiTongThu.Name = "_kpiTongThu";
            _kpiTongThu.Padding = new Padding(10, 4, 10, 4);
            _kpiTongThu.Size = new Size(188, 25);
            _kpiTongThu.TabIndex = 1;
            _kpiTongThu.Text = "Tổng thu: 0 đ (0 hóa đơn)";
            // 
            // frmHoaDon
            // 
            BackColor = Color.FromArgb(239, 241, 231);
            ClientSize = new Size(1180, 620);
            Controls.Add(_layout);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(31, 74, 56);
            Name = "frmHoaDon";
            Text = "Hóa đơn";
            _layout.ResumeLayout(false);
            _layout.PerformLayout();
            _thanhCongCu.ResumeLayout(false);
            _thanhCongCu.PerformLayout();
            _khungTim.ResumeLayout(false);
            _khungTim.PerformLayout();
            _theBang.ResumeLayout(false);
            ((ISupportInitialize)_bang).EndInit();
            _chanTrang.ResumeLayout(false);
            _chanTrang.PerformLayout();
            ResumeLayout(false);
        }
    }
}
