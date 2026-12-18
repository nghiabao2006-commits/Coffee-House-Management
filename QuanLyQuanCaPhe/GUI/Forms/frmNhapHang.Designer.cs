using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmNhapHang
    {
        private IContainer components = null;

        private TableLayoutPanel _boCuc;
        private TableLayoutPanel _bangCongCu;
        private FlowLayoutPanel _cumTrai;
        private Button _nutMoi;
        private Button _nutXemSua;
        private Button _nutXacNhan;
        private Button _nutTaiLai;
        private FlowLayoutPanel _cumPhai;
        private Button _nutHuy;
        private Panel _theBang;
        private DataGridView _bang;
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle cellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altStyle = new DataGridViewCellStyle();

            _boCuc = new TableLayoutPanel();
            _bangCongCu = new TableLayoutPanel();
            _cumTrai = new FlowLayoutPanel();
            _nutMoi = new Button();
            _nutXemSua = new Button();
            _nutXacNhan = new Button();
            _nutTaiLai = new Button();
            _cumPhai = new FlowLayoutPanel();
            _nutHuy = new Button();
            _theBang = new Panel();
            _bang = new DataGridView();
            _thongKe = new Label();

            _boCuc.SuspendLayout();
            _bangCongCu.SuspendLayout();
            _cumTrai.SuspendLayout();
            _cumPhai.SuspendLayout();
            _theBang.SuspendLayout();
            ((ISupportInitialize)_bang).BeginInit();
            SuspendLayout();

            // _boCuc
            _boCuc.BackColor = Color.FromArgb(239, 241, 231);
            _boCuc.ColumnCount = 1;
            _boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _boCuc.Controls.Add(_bangCongCu, 0, 0);
            _boCuc.Controls.Add(_theBang, 0, 1);
            _boCuc.Controls.Add(_thongKe, 0, 2);
            _boCuc.Dock = DockStyle.Fill;
            _boCuc.Location = new Point(0, 0);
            _boCuc.Name = "_boCuc";
            _boCuc.Padding = new Padding(10);
            _boCuc.RowCount = 3;
            _boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _boCuc.Size = new Size(960, 560);
            _boCuc.TabIndex = 0;

            // _bangCongCu
            _bangCongCu.AutoSize = true;
            _bangCongCu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _bangCongCu.BackColor = Color.FromArgb(255, 254, 249);
            _bangCongCu.ColumnCount = 2;
            _bangCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _bangCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            _bangCongCu.Controls.Add(_cumTrai, 0, 0);
            _bangCongCu.Controls.Add(_cumPhai, 1, 0);
            _bangCongCu.Dock = DockStyle.Fill;
            _bangCongCu.Location = new Point(10, 10);
            _bangCongCu.Margin = new Padding(0, 0, 0, 8);
            _bangCongCu.Name = "_bangCongCu";
            _bangCongCu.Padding = new Padding(10, 8, 10, 6);
            _bangCongCu.RowCount = 1;
            _bangCongCu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _bangCongCu.Size = new Size(940, 56);
            _bangCongCu.TabIndex = 0;

            // _cumTrai
            _cumTrai.AutoSize = true;
            _cumTrai.Controls.Add(_nutMoi);
            _cumTrai.Controls.Add(_nutXemSua);
            _cumTrai.Controls.Add(_nutXacNhan);
            _cumTrai.Controls.Add(_nutTaiLai);
            _cumTrai.Dock = DockStyle.Fill;
            _cumTrai.Location = new Point(10, 8);
            _cumTrai.Margin = new Padding(0);
            _cumTrai.Name = "_cumTrai";
            _cumTrai.Size = new Size(786, 42);
            _cumTrai.TabIndex = 0;

            // _nutMoi
            _nutMoi.AutoSize = true;
            _nutMoi.BackColor = Color.FromArgb(31, 74, 56);
            _nutMoi.Cursor = Cursors.Hand;
            _nutMoi.FlatAppearance.BorderColor = Color.FromArgb(31, 74, 56);
            _nutMoi.FlatAppearance.BorderSize = 1;
            _nutMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            _nutMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 94, 71);
            _nutMoi.FlatStyle = FlatStyle.Flat;
            _nutMoi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutMoi.ForeColor = Color.White;
            _nutMoi.Location = new Point(0, 0);
            _nutMoi.Margin = new Padding(0, 0, 8, 4);
            _nutMoi.MinimumSize = new Size(0, 38);
            _nutMoi.Name = "_nutMoi";
            _nutMoi.Padding = new Padding(12, 0, 12, 0);
            _nutMoi.Size = new Size(156, 38);
            _nutMoi.TabIndex = 0;
            _nutMoi.Text = "+ Phiếu nhập mới";
            _nutMoi.UseVisualStyleBackColor = false;

            // _nutXemSua
            _nutXemSua.AutoSize = true;
            _nutXemSua.BackColor = Color.FromArgb(233, 239, 226);
            _nutXemSua.Cursor = Cursors.Hand;
            _nutXemSua.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutXemSua.FlatAppearance.BorderSize = 1;
            _nutXemSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutXemSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutXemSua.FlatStyle = FlatStyle.Flat;
            _nutXemSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutXemSua.ForeColor = Color.FromArgb(31, 74, 56);
            _nutXemSua.Location = new Point(164, 0);
            _nutXemSua.Margin = new Padding(0, 0, 8, 4);
            _nutXemSua.MinimumSize = new Size(0, 38);
            _nutXemSua.Name = "_nutXemSua";
            _nutXemSua.Padding = new Padding(12, 0, 12, 0);
            _nutXemSua.Size = new Size(140, 38);
            _nutXemSua.TabIndex = 1;
            _nutXemSua.Text = "Xem / Sửa phiếu";
            _nutXemSua.UseVisualStyleBackColor = false;

            // _nutXacNhan
            _nutXacNhan.AutoSize = true;
            _nutXacNhan.BackColor = Color.FromArgb(248, 201, 92);
            _nutXacNhan.Cursor = Cursors.Hand;
            _nutXacNhan.FlatAppearance.BorderColor = Color.FromArgb(217, 166, 54);
            _nutXacNhan.FlatAppearance.BorderSize = 1;
            _nutXacNhan.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
            _nutXacNhan.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 214, 118);
            _nutXacNhan.FlatStyle = FlatStyle.Flat;
            _nutXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutXacNhan.ForeColor = Color.FromArgb(31, 74, 56);
            _nutXacNhan.Location = new Point(312, 0);
            _nutXacNhan.Margin = new Padding(0, 0, 8, 4);
            _nutXacNhan.MinimumSize = new Size(0, 38);
            _nutXacNhan.Name = "_nutXacNhan";
            _nutXacNhan.Padding = new Padding(12, 0, 12, 0);
            _nutXacNhan.Size = new Size(162, 38);
            _nutXacNhan.TabIndex = 2;
            _nutXacNhan.Text = "Xác nhận nhập kho";
            _nutXacNhan.UseVisualStyleBackColor = false;

            // _nutTaiLai
            _nutTaiLai.AutoSize = true;
            _nutTaiLai.BackColor = Color.FromArgb(233, 239, 226);
            _nutTaiLai.Cursor = Cursors.Hand;
            _nutTaiLai.FlatAppearance.BorderColor = Color.FromArgb(207, 218, 203);
            _nutTaiLai.FlatAppearance.BorderSize = 1;
            _nutTaiLai.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 233, 220);
            _nutTaiLai.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 230, 211);
            _nutTaiLai.FlatStyle = FlatStyle.Flat;
            _nutTaiLai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutTaiLai.ForeColor = Color.FromArgb(31, 74, 56);
            _nutTaiLai.Location = new Point(482, 0);
            _nutTaiLai.Margin = new Padding(0, 0, 8, 4);
            _nutTaiLai.MinimumSize = new Size(0, 38);
            _nutTaiLai.Name = "_nutTaiLai";
            _nutTaiLai.Padding = new Padding(12, 0, 12, 0);
            _nutTaiLai.Size = new Size(86, 38);
            _nutTaiLai.TabIndex = 3;
            _nutTaiLai.Text = "Tải lại";
            _nutTaiLai.UseVisualStyleBackColor = false;

            // _cumPhai
            _cumPhai.AutoSize = true;
            _cumPhai.Controls.Add(_nutHuy);
            _cumPhai.Location = new Point(796, 8);
            _cumPhai.Margin = new Padding(0);
            _cumPhai.Name = "_cumPhai";
            _cumPhai.Size = new Size(134, 42);
            _cumPhai.TabIndex = 1;
            _cumPhai.WrapContents = false;

            // _nutHuy
            _nutHuy.AutoSize = true;
            _nutHuy.BackColor = Color.FromArgb(252, 238, 235);
            _nutHuy.Cursor = Cursors.Hand;
            _nutHuy.FlatAppearance.BorderColor = Color.FromArgb(232, 195, 188);
            _nutHuy.FlatAppearance.BorderSize = 1;
            _nutHuy.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 206, 199);
            _nutHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 223, 218);
            _nutHuy.FlatStyle = FlatStyle.Flat;
            _nutHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _nutHuy.ForeColor = Color.FromArgb(166, 48, 38);
            _nutHuy.Location = new Point(0, 0);
            _nutHuy.Margin = new Padding(0, 0, 8, 4);
            _nutHuy.MinimumSize = new Size(0, 38);
            _nutHuy.Name = "_nutHuy";
            _nutHuy.Padding = new Padding(12, 0, 12, 0);
            _nutHuy.Size = new Size(126, 38);
            _nutHuy.TabIndex = 0;
            _nutHuy.Text = "Hủy phiếu chờ";
            _nutHuy.UseVisualStyleBackColor = false;

            // _theBang
            _theBang.BackColor = Color.FromArgb(255, 254, 249);
            _theBang.Controls.Add(_bang);
            _theBang.Dock = DockStyle.Fill;
            _theBang.Location = new Point(10, 74);
            _theBang.Margin = new Padding(0, 0, 0, 8);
            _theBang.Name = "_theBang";
            _theBang.Padding = new Padding(1);
            _theBang.Size = new Size(940, 451);
            _theBang.TabIndex = 1;

            // _bang
            _bang.AllowUserToAddRows = false;
            _bang.AllowUserToDeleteRows = false;
            _bang.AllowUserToResizeRows = false;
            altStyle.BackColor = Color.FromArgb(249, 250, 245);
            altStyle.ForeColor = Color.FromArgb(31, 74, 56);
            altStyle.SelectionBackColor = Color.FromArgb(215, 233, 220);
            altStyle.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.AlternatingRowsDefaultCellStyle = altStyle;
            _bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _bang.BackgroundColor = Color.FromArgb(255, 254, 249);
            _bang.BorderStyle = BorderStyle.None;
            _bang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _bang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            headerStyle.BackColor = Color.FromArgb(233, 239, 226);
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(31, 74, 56);
            headerStyle.Padding = new Padding(8, 0, 8, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(233, 239, 226);
            headerStyle.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.ColumnHeadersDefaultCellStyle = headerStyle;
            _bang.ColumnHeadersHeight = 40;
            _bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.BackColor = Color.FromArgb(255, 254, 249);
            cellStyle.Font = new Font("Segoe UI", 10F);
            cellStyle.ForeColor = Color.FromArgb(31, 74, 56);
            cellStyle.Padding = new Padding(8, 2, 8, 2);
            cellStyle.SelectionBackColor = Color.FromArgb(215, 233, 220);
            cellStyle.SelectionForeColor = Color.FromArgb(31, 74, 56);
            _bang.DefaultCellStyle = cellStyle;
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
            _bang.Size = new Size(938, 449);
            _bang.TabIndex = 0;

            // _thongKe
            _thongKe.AutoSize = true;
            _thongKe.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
            _thongKe.ForeColor = Color.FromArgb(92, 112, 101);
            _thongKe.Location = new Point(13, 533);
            _thongKe.Name = "_thongKe";
            _thongKe.Size = new Size(215, 17);
            _thongKe.TabIndex = 2;
            _thongKe.Text = "Hiển thị danh sách phiếu nhập kho…";

            // frmNhapHang
            BackColor = Color.FromArgb(239, 241, 231);
            ClientSize = new Size(960, 560);
            Controls.Add(_boCuc);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(31, 74, 56);
            Name = "frmNhapHang";
            Text = "Nhập hàng";

            _boCuc.ResumeLayout(false);
            _boCuc.PerformLayout();
            _bangCongCu.ResumeLayout(false);
            _bangCongCu.PerformLayout();
            _cumTrai.ResumeLayout(false);
            _cumTrai.PerformLayout();
            _cumPhai.ResumeLayout(false);
            _cumPhai.PerformLayout();
            _theBang.ResumeLayout(false);
            ((ISupportInitialize)_bang).EndInit();
            ResumeLayout(false);
        }
    }
}
