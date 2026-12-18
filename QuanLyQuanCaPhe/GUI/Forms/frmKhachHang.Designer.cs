using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmKhachHang
    {
        private IContainer components = null;

        private TableLayoutPanel _boCuc;
        private TableLayoutPanel _bangCongCu;
        private FlowLayoutPanel _cumTrai;
        private Panel _khungTim;
        private TextBox _tim;
        private Button _nutTim;
        private Button _nutTaiLai;
        private Button _nutThem;
        private Button _nutSua;
        private Button _nutLichSu;
        private FlowLayoutPanel _cumPhai;
        private Button _nutChon;
        private Button _nutDong;
        private Button _nutXoa;
        private Panel _theBang;
        private DataGridView _bang;
        private Panel _chanTrang;
        private Label _thongKe;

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
            _boCuc = new TableLayoutPanel();
            _bangCongCu = new TableLayoutPanel();
            _cumTrai = new FlowLayoutPanel();
            _khungTim = new Panel();
            _tim = new TextBox();
            _nutTim = new Button();
            _nutTaiLai = new Button();
            _nutThem = new Button();
            _nutSua = new Button();
            _nutLichSu = new Button();
            _cumPhai = new FlowLayoutPanel();
            _nutChon = new Button();
            _nutDong = new Button();
            _nutXoa = new Button();
            _theBang = new Panel();
            _bang = new DataGridView();
            _chanTrang = new Panel();
            _thongKe = new Label();
            _boCuc.SuspendLayout();
            _bangCongCu.SuspendLayout();
            _cumTrai.SuspendLayout();
            _khungTim.SuspendLayout();
            _cumPhai.SuspendLayout();
            _theBang.SuspendLayout();
            ((ISupportInitialize)_bang).BeginInit();
            _chanTrang.SuspendLayout();
            SuspendLayout();
            // 
            // _boCuc
            // 
            _boCuc.BackColor = Color.FromArgb(239, 241, 231);
            _boCuc.ColumnCount = 1;
            _boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _boCuc.Controls.Add(_bangCongCu, 0, 0);
            _boCuc.Controls.Add(_theBang, 0, 1);
            _boCuc.Controls.Add(_chanTrang, 0, 2);
            _boCuc.Dock = DockStyle.Fill;
            _boCuc.Location = new Point(0, 0);
            _boCuc.Name = "_boCuc";
            _boCuc.Padding = new Padding(10);
            _boCuc.RowCount = 3;
            _boCuc.RowStyles.Add(new RowStyle());
            _boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _boCuc.RowStyles.Add(new RowStyle());
            _boCuc.Size = new Size(900, 540);
            _boCuc.TabIndex = 0;
            // 
            // _bangCongCu
            // 
            _bangCongCu.AutoSize = true;
            _bangCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _bangCongCu.BackColor = Color.FromArgb(255, 254, 249);
            _bangCongCu.ColumnCount = 2;
            _bangCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _bangCongCu.ColumnStyles.Add(new ColumnStyle());
            _bangCongCu.Controls.Add(_cumTrai, 0, 0);
            _bangCongCu.Controls.Add(_cumPhai, 1, 0);
            _bangCongCu.Dock = DockStyle.Fill;
            _bangCongCu.Location = new Point(10, 10);
            _bangCongCu.Margin = new Padding(0, 0, 0, 8);
            _bangCongCu.Name = "_bangCongCu";
            _bangCongCu.Padding = new Padding(10, 8, 10, 6);
            _bangCongCu.RowCount = 1;
            _bangCongCu.RowStyles.Add(new RowStyle());
            _bangCongCu.Size = new Size(880, 182);
            _bangCongCu.TabIndex = 0;
            // 
            // _cumTrai
            // 
            _cumTrai.AutoSize = true;
            _cumTrai.Controls.Add(_khungTim);
            _cumTrai.Controls.Add(_nutTim);
            _cumTrai.Controls.Add(_nutTaiLai);
            _cumTrai.Controls.Add(_nutThem);
            _cumTrai.Controls.Add(_nutSua);
            _cumTrai.Controls.Add(_nutLichSu);
            _cumTrai.Dock = DockStyle.Fill;
            _cumTrai.Location = new Point(10, 8);
            _cumTrai.Margin = new Padding(0);
            _cumTrai.Name = "_cumTrai";
            _cumTrai.Size = new Size(493, 168);
            _cumTrai.TabIndex = 0;
            // 
            // _khungTim
            // 
            _khungTim.BackColor = Color.FromArgb(244, 246, 238);
            _khungTim.Controls.Add(_tim);
            _khungTim.Location = new Point(0, 0);
            _khungTim.Margin = new Padding(0, 0, 8, 4);
            _khungTim.Name = "_khungTim";
            _khungTim.Padding = new Padding(10, 7, 10, 5);
            _khungTim.Size = new Size(285, 38);
            _khungTim.TabIndex = 0;
            // 
            // _tim
            // 
            _tim.BackColor = Color.FromArgb(244, 246, 238);
            _tim.BorderStyle = BorderStyle.None;
            _tim.Dock = DockStyle.Fill;
            _tim.Font = new Font("Segoe UI", 10.5F);
            _tim.ForeColor = Color.FromArgb(31, 74, 56);
            _tim.Location = new Point(10, 7);
            _tim.MaxLength = 100;
            _tim.Name = "_tim";
            _tim.PlaceholderText = "Tìm theo tên hoặc số điện thoại…";
            _tim.Size = new Size(265, 19);
            _tim.TabIndex = 0;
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
            _nutTim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutTim.ForeColor = Color.White;
            _nutTim.Location = new Point(293, 0);
            _nutTim.Margin = new Padding(0, 0, 8, 4);
            _nutTim.MinimumSize = new Size(0, 38);
            _nutTim.Name = "_nutTim";
            _nutTim.Padding = new Padding(12, 0, 12, 0);
            _nutTim.Size = new Size(113, 38);
            _nutTim.TabIndex = 1;
            _nutTim.Text = "Tìm khách";
            _nutTim.UseVisualStyleBackColor = false;
            // 
            // _nutTaiLai
            // 
            _nutTaiLai.AutoSize = true;
            _nutTaiLai.BackColor = Color.FromArgb(233, 239, 226);
            _nutTaiLai.Cursor = Cursors.Hand;
            _nutTaiLai.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutTaiLai.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutTaiLai.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutTaiLai.FlatStyle = FlatStyle.Flat;
            _nutTaiLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutTaiLai.ForeColor = Color.FromArgb(31, 74, 56);
            _nutTaiLai.Location = new Point(0, 42);
            _nutTaiLai.Margin = new Padding(0, 0, 8, 4);
            _nutTaiLai.MinimumSize = new Size(0, 38);
            _nutTaiLai.Name = "_nutTaiLai";
            _nutTaiLai.Padding = new Padding(12, 0, 12, 0);
            _nutTaiLai.Size = new Size(86, 38);
            _nutTaiLai.TabIndex = 2;
            _nutTaiLai.Text = "Tải lại";
            _nutTaiLai.UseVisualStyleBackColor = false;
            // 
            // _nutThem
            // 
            _nutThem.AutoSize = true;
            _nutThem.BackColor = Color.FromArgb(31, 74, 56);
            _nutThem.Cursor = Cursors.Hand;
            _nutThem.FlatAppearance.BorderColor = Color.FromArgb(31, 74, 56);
            _nutThem.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            _nutThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 94, 71);
            _nutThem.FlatStyle = FlatStyle.Flat;
            _nutThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutThem.ForeColor = Color.White;
            _nutThem.Location = new Point(94, 42);
            _nutThem.Margin = new Padding(0, 0, 8, 4);
            _nutThem.MinimumSize = new Size(0, 38);
            _nutThem.Name = "_nutThem";
            _nutThem.Padding = new Padding(12, 0, 12, 0);
            _nutThem.Size = new Size(139, 38);
            _nutThem.TabIndex = 3;
            _nutThem.Text = "+ Thêm khách";
            _nutThem.UseVisualStyleBackColor = false;
            // 
            // _nutSua
            // 
            _nutSua.AutoSize = true;
            _nutSua.BackColor = Color.FromArgb(233, 239, 226);
            _nutSua.Cursor = Cursors.Hand;
            _nutSua.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutSua.FlatStyle = FlatStyle.Flat;
            _nutSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutSua.ForeColor = Color.FromArgb(31, 74, 56);
            _nutSua.Location = new Point(241, 42);
            _nutSua.Margin = new Padding(0, 0, 8, 4);
            _nutSua.MinimumSize = new Size(0, 38);
            _nutSua.Name = "_nutSua";
            _nutSua.Padding = new Padding(12, 0, 12, 0);
            _nutSua.Size = new Size(110, 38);
            _nutSua.TabIndex = 4;
            _nutSua.Text = "Sửa hồ sơ";
            _nutSua.UseVisualStyleBackColor = false;
            // 
            // _nutLichSu
            // 
            _nutLichSu.AutoSize = true;
            _nutLichSu.BackColor = Color.FromArgb(233, 239, 226);
            _nutLichSu.Cursor = Cursors.Hand;
            _nutLichSu.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutLichSu.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutLichSu.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutLichSu.FlatStyle = FlatStyle.Flat;
            _nutLichSu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutLichSu.ForeColor = Color.FromArgb(31, 74, 56);
            _nutLichSu.Location = new Point(359, 42);
            _nutLichSu.Margin = new Padding(0, 0, 8, 4);
            _nutLichSu.MinimumSize = new Size(0, 38);
            _nutLichSu.Name = "_nutLichSu";
            _nutLichSu.Padding = new Padding(12, 0, 12, 0);
            _nutLichSu.Size = new Size(123, 38);
            _nutLichSu.TabIndex = 5;
            _nutLichSu.Text = "Lịch sử mua";
            _nutLichSu.UseVisualStyleBackColor = false;
            // 
            // _cumPhai
            // 
            _cumPhai.AutoSize = true;
            _cumPhai.Controls.Add(_nutChon);
            _cumPhai.Controls.Add(_nutDong);
            _cumPhai.Controls.Add(_nutXoa);
            _cumPhai.Location = new Point(503, 8);
            _cumPhai.Margin = new Padding(0);
            _cumPhai.Name = "_cumPhai";
            _cumPhai.Size = new Size(367, 42);
            _cumPhai.TabIndex = 1;
            _cumPhai.WrapContents = false;
            // 
            // _nutChon
            // 
            _nutChon.AutoSize = true;
            _nutChon.BackColor = Color.FromArgb(248, 201, 92);
            _nutChon.Cursor = Cursors.Hand;
            _nutChon.FlatAppearance.BorderColor = Color.FromArgb(217, 166, 54);
            _nutChon.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
            _nutChon.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 214, 118);
            _nutChon.FlatStyle = FlatStyle.Flat;
            _nutChon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutChon.ForeColor = Color.FromArgb(31, 74, 56);
            _nutChon.Location = new Point(0, 0);
            _nutChon.Margin = new Padding(0, 0, 8, 4);
            _nutChon.MinimumSize = new Size(0, 38);
            _nutChon.Name = "_nutChon";
            _nutChon.Padding = new Padding(12, 0, 12, 0);
            _nutChon.Size = new Size(150, 38);
            _nutChon.TabIndex = 0;
            _nutChon.Text = "Chọn khách này";
            _nutChon.UseVisualStyleBackColor = false;
            _nutChon.Visible = false;
            // 
            // _nutDong
            // 
            _nutDong.AutoSize = true;
            _nutDong.BackColor = Color.FromArgb(233, 239, 226);
            _nutDong.Cursor = Cursors.Hand;
            _nutDong.DialogResult = DialogResult.Cancel;
            _nutDong.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutDong.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutDong.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutDong.FlatStyle = FlatStyle.Flat;
            _nutDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutDong.ForeColor = Color.FromArgb(31, 74, 56);
            _nutDong.Location = new Point(164, 0);
            _nutDong.Margin = new Padding(6, 0, 0, 4);
            _nutDong.MinimumSize = new Size(0, 38);
            _nutDong.Name = "_nutDong";
            _nutDong.Padding = new Padding(12, 0, 12, 0);
            _nutDong.Size = new Size(81, 38);
            _nutDong.TabIndex = 1;
            _nutDong.Text = "Đóng";
            _nutDong.UseVisualStyleBackColor = false;
            _nutDong.Visible = false;
            // 
            // _nutXoa
            // 
            _nutXoa.AutoSize = true;
            _nutXoa.BackColor = Color.FromArgb(252, 238, 235);
            _nutXoa.Cursor = Cursors.Hand;
            _nutXoa.FlatAppearance.BorderColor = Color.FromArgb(232, 195, 188);
            _nutXoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 206, 199);
            _nutXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 223, 218);
            _nutXoa.FlatStyle = FlatStyle.Flat;
            _nutXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutXoa.ForeColor = Color.FromArgb(166, 48, 38);
            _nutXoa.Location = new Point(245, 0);
            _nutXoa.Margin = new Padding(0, 0, 8, 4);
            _nutXoa.MinimumSize = new Size(0, 38);
            _nutXoa.Name = "_nutXoa";
            _nutXoa.Padding = new Padding(12, 0, 12, 0);
            _nutXoa.Size = new Size(114, 38);
            _nutXoa.TabIndex = 2;
            _nutXoa.Text = "Xóa khách";
            _nutXoa.UseVisualStyleBackColor = false;
            // 
            // _theBang
            // 
            _theBang.BackColor = Color.FromArgb(255, 254, 249);
            _theBang.Controls.Add(_bang);
            _theBang.Dock = DockStyle.Fill;
            _theBang.Location = new Point(10, 200);
            _theBang.Margin = new Padding(0, 0, 0, 8);
            _theBang.Name = "_theBang";
            _theBang.Padding = new Padding(1);
            _theBang.Size = new Size(880, 295);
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
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 239, 226);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _bang.ColumnHeadersHeight = 40;
            _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(255, 254, 249);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 74, 56);
            dataGridViewCellStyle3.Padding = new Padding(8, 2, 8, 2);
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
            _bang.RowTemplate.Height = 38;
            _bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _bang.Size = new Size(878, 293);
            _bang.TabIndex = 0;
            // 
            // _chanTrang
            // 
            _chanTrang.AutoSize = true;
            _chanTrang.Controls.Add(_thongKe);
            _chanTrang.Dock = DockStyle.Fill;
            _chanTrang.Location = new Point(13, 506);
            _chanTrang.Name = "_chanTrang";
            _chanTrang.Padding = new Padding(4, 2, 4, 2);
            _chanTrang.Size = new Size(874, 21);
            _chanTrang.TabIndex = 2;
            // 
            // _thongKe
            // 
            _thongKe.AutoSize = true;
            _thongKe.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _thongKe.ForeColor = Color.FromArgb(92, 112, 101);
            _thongKe.Location = new Point(4, 2);
            _thongKe.Name = "_thongKe";
            _thongKe.Size = new Size(211, 17);
            _thongKe.TabIndex = 0;
            _thongKe.Text = "Hiển thị danh sách khách hàng…";
            // 
            // frmKhachHang
            // 
            BackColor = Color.FromArgb(239, 241, 231);
            ClientSize = new Size(900, 540);
            Controls.Add(_boCuc);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(31, 74, 56);
            MinimumSize = new Size(680, 400);
            Name = "frmKhachHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Khách hàng";
            _boCuc.ResumeLayout(false);
            _boCuc.PerformLayout();
            _bangCongCu.ResumeLayout(false);
            _bangCongCu.PerformLayout();
            _cumTrai.ResumeLayout(false);
            _cumTrai.PerformLayout();
            _khungTim.ResumeLayout(false);
            _khungTim.PerformLayout();
            _cumPhai.ResumeLayout(false);
            _cumPhai.PerformLayout();
            _theBang.ResumeLayout(false);
            ((ISupportInitialize)_bang).EndInit();
            _chanTrang.ResumeLayout(false);
            _chanTrang.PerformLayout();
            ResumeLayout(false);
        }
    }
}
