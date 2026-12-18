using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmThongKe
    {
        private IContainer components = null;

        private TableLayoutPanel _rootDesign;
        private FlowLayoutPanel _filterDesign;
        private Label _lblTuDesign;
        private DateTimePicker _dtpTuDesign;
        private Label _lblDenDesign;
        private DateTimePicker _dtpDenDesign;
        private Button _btnXemDesign;
        private Button _btnHomNayDesign;
        private Button _btn7NgayDesign;
        private Button _btnThangNayDesign;
        private TableLayoutPanel _kpiRowDesign;
        private Panel _kpi1Design;
        private Label _kpi1LblDesign;
        private Panel _kpi2Design;
        private Label _kpi2LblDesign;
        private Panel _kpi3Design;
        private Label _kpi3LblDesign;
        private Panel _kpi4Design;
        private Label _kpi4LblDesign;
        private Panel _kpi5Design;
        private Label _kpi5LblDesign;
        private Panel _chartCardDesign;
        private Label _chartTitleDesign;
        private TableLayoutPanel _bottomRowDesign;
        private DataGridView _gridTopMonDesign;
        private DataGridView _gridThanhToanDesign;
        private Label _lblStatusDesign;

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
            _rootDesign = new TableLayoutPanel();
            _filterDesign = new FlowLayoutPanel();
            _lblTuDesign = new Label();
            _dtpTuDesign = new DateTimePicker();
            _lblDenDesign = new Label();
            _dtpDenDesign = new DateTimePicker();
            _btnXemDesign = new Button();
            _btnHomNayDesign = new Button();
            _btn7NgayDesign = new Button();
            _btnThangNayDesign = new Button();
            _kpiRowDesign = new TableLayoutPanel();
            _kpi1Design = new Panel();
            _kpi1LblDesign = new Label();
            _kpi2Design = new Panel();
            _kpi2LblDesign = new Label();
            _kpi3Design = new Panel();
            _kpi3LblDesign = new Label();
            _kpi4Design = new Panel();
            _kpi4LblDesign = new Label();
            _kpi5Design = new Panel();
            _kpi5LblDesign = new Label();
            _chartCardDesign = new Panel();
            _chartTitleDesign = new Label();
            _bottomRowDesign = new TableLayoutPanel();
            _gridTopMonDesign = new DataGridView();
            _gridThanhToanDesign = new DataGridView();
            _lblStatusDesign = new Label();

            _rootDesign.SuspendLayout();
            _filterDesign.SuspendLayout();
            _kpiRowDesign.SuspendLayout();
            _kpi1Design.SuspendLayout();
            _kpi2Design.SuspendLayout();
            _kpi3Design.SuspendLayout();
            _kpi4Design.SuspendLayout();
            _kpi5Design.SuspendLayout();
            _chartCardDesign.SuspendLayout();
            _bottomRowDesign.SuspendLayout();
            ((ISupportInitialize)_gridTopMonDesign).BeginInit();
            ((ISupportInitialize)_gridThanhToanDesign).BeginInit();
            SuspendLayout();

            // _rootDesign
            _rootDesign.BackColor = Color.FromArgb(247, 243, 236);
            _rootDesign.ColumnCount = 1;
            _rootDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootDesign.Controls.Add(_filterDesign, 0, 0);
            _rootDesign.Controls.Add(_kpiRowDesign, 0, 1);
            _rootDesign.Controls.Add(_chartCardDesign, 0, 2);
            _rootDesign.Controls.Add(_bottomRowDesign, 0, 3);
            _rootDesign.Controls.Add(_lblStatusDesign, 0, 4);
            _rootDesign.Dock = DockStyle.Fill;
            _rootDesign.Name = "_rootDesign";
            _rootDesign.Padding = new Padding(18);
            _rootDesign.RowCount = 5;
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _rootDesign.Size = new Size(1160, 680);

            // _filterDesign
            _filterDesign.AutoSize = true;
            _filterDesign.Controls.Add(_lblTuDesign);
            _filterDesign.Controls.Add(_dtpTuDesign);
            _filterDesign.Controls.Add(_lblDenDesign);
            _filterDesign.Controls.Add(_dtpDenDesign);
            _filterDesign.Controls.Add(_btnXemDesign);
            _filterDesign.Controls.Add(_btnHomNayDesign);
            _filterDesign.Controls.Add(_btn7NgayDesign);
            _filterDesign.Controls.Add(_btnThangNayDesign);
            _filterDesign.Dock = DockStyle.Fill;
            _filterDesign.Margin = new Padding(0, 0, 0, 10);

            _lblTuDesign.AutoSize = true;
            _lblTuDesign.ForeColor = Color.FromArgb(130, 116, 106);
            _lblTuDesign.Margin = new Padding(0, 8, 6, 0);
            _lblTuDesign.Text = "Từ ngày:";

            _dtpTuDesign.CustomFormat = "dd/MM/yyyy";
            _dtpTuDesign.Format = DateTimePickerFormat.Custom;
            _dtpTuDesign.Margin = new Padding(0, 4, 12, 4);
            _dtpTuDesign.Width = 120;

            _lblDenDesign.AutoSize = true;
            _lblDenDesign.ForeColor = Color.FromArgb(130, 116, 106);
            _lblDenDesign.Margin = new Padding(0, 8, 6, 0);
            _lblDenDesign.Text = "Đến ngày:";

            _dtpDenDesign.CustomFormat = "dd/MM/yyyy";
            _dtpDenDesign.Format = DateTimePickerFormat.Custom;
            _dtpDenDesign.Margin = new Padding(0, 4, 12, 4);
            _dtpDenDesign.Width = 120;

            _btnXemDesign.AutoSize = true;
            _btnXemDesign.BackColor = Color.FromArgb(198, 151, 79);
            _btnXemDesign.FlatStyle = FlatStyle.Flat;
            _btnXemDesign.FlatAppearance.BorderSize = 0;
            _btnXemDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnXemDesign.ForeColor = Color.White;
            _btnXemDesign.Margin = new Padding(0, 2, 8, 2);
            _btnXemDesign.MinimumSize = new Size(115, 34);
            _btnXemDesign.Text = "Xem thống kê";
            _btnXemDesign.UseVisualStyleBackColor = false;

            _btnHomNayDesign.AutoSize = true;
            _btnHomNayDesign.BackColor = Color.White;
            _btnHomNayDesign.FlatStyle = FlatStyle.Flat;
            _btnHomNayDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnHomNayDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnHomNayDesign.Margin = new Padding(0, 2, 8, 2);
            _btnHomNayDesign.MinimumSize = new Size(88, 34);
            _btnHomNayDesign.Text = "Hôm nay";
            _btnHomNayDesign.UseVisualStyleBackColor = false;

            _btn7NgayDesign.AutoSize = true;
            _btn7NgayDesign.BackColor = Color.White;
            _btn7NgayDesign.FlatStyle = FlatStyle.Flat;
            _btn7NgayDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btn7NgayDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btn7NgayDesign.Margin = new Padding(0, 2, 8, 2);
            _btn7NgayDesign.MinimumSize = new Size(76, 34);
            _btn7NgayDesign.Text = "7 ngày";
            _btn7NgayDesign.UseVisualStyleBackColor = false;

            _btnThangNayDesign.AutoSize = true;
            _btnThangNayDesign.BackColor = Color.White;
            _btnThangNayDesign.FlatStyle = FlatStyle.Flat;
            _btnThangNayDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnThangNayDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThangNayDesign.Margin = new Padding(0, 2, 8, 2);
            _btnThangNayDesign.MinimumSize = new Size(96, 34);
            _btnThangNayDesign.Text = "Tháng này";
            _btnThangNayDesign.UseVisualStyleBackColor = false;

            // _kpiRowDesign (5 KPI cards)
            _kpiRowDesign.ColumnCount = 5;
            _kpiRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _kpiRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _kpiRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _kpiRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _kpiRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _kpiRowDesign.Controls.Add(_kpi1Design, 0, 0);
            _kpiRowDesign.Controls.Add(_kpi2Design, 1, 0);
            _kpiRowDesign.Controls.Add(_kpi3Design, 2, 0);
            _kpiRowDesign.Controls.Add(_kpi4Design, 3, 0);
            _kpiRowDesign.Controls.Add(_kpi5Design, 4, 0);
            _kpiRowDesign.Dock = DockStyle.Fill;
            _kpiRowDesign.Margin = new Padding(0, 0, 0, 10);
            _kpiRowDesign.RowCount = 1;
            _kpiRowDesign.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _kpi1Design.BackColor = Color.White;
            _kpi1Design.Dock = DockStyle.Fill;
            _kpi1Design.Margin = new Padding(0, 0, 8, 0);
            _kpi1Design.Padding = new Padding(12);
            _kpi1LblDesign.Dock = DockStyle.Fill;
            _kpi1LblDesign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _kpi1LblDesign.Text = "DOANH THU\n0 đ";
            _kpi1Design.Controls.Add(_kpi1LblDesign);

            _kpi2Design.BackColor = Color.White;
            _kpi2Design.Dock = DockStyle.Fill;
            _kpi2Design.Margin = new Padding(0, 0, 8, 0);
            _kpi2Design.Padding = new Padding(12);
            _kpi2LblDesign.Dock = DockStyle.Fill;
            _kpi2LblDesign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _kpi2LblDesign.Text = "SỐ HÓA ĐƠN\n0";
            _kpi2Design.Controls.Add(_kpi2LblDesign);

            _kpi3Design.BackColor = Color.White;
            _kpi3Design.Dock = DockStyle.Fill;
            _kpi3Design.Margin = new Padding(0, 0, 8, 0);
            _kpi3Design.Padding = new Padding(12);
            _kpi3LblDesign.Dock = DockStyle.Fill;
            _kpi3LblDesign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _kpi3LblDesign.Text = "MÓN BÁN RA\n0";
            _kpi3Design.Controls.Add(_kpi3LblDesign);

            _kpi4Design.BackColor = Color.White;
            _kpi4Design.Dock = DockStyle.Fill;
            _kpi4Design.Margin = new Padding(0, 0, 8, 0);
            _kpi4Design.Padding = new Padding(12);
            _kpi4LblDesign.Dock = DockStyle.Fill;
            _kpi4LblDesign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _kpi4LblDesign.Text = "TRUNG BÌNH / ĐƠN\n0 đ";
            _kpi4Design.Controls.Add(_kpi4LblDesign);

            _kpi5Design.BackColor = Color.White;
            _kpi5Design.Dock = DockStyle.Fill;
            _kpi5Design.Margin = new Padding(0);
            _kpi5Design.Padding = new Padding(12);
            _kpi5LblDesign.Dock = DockStyle.Fill;
            _kpi5LblDesign.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            _kpi5LblDesign.Text = "THẺ ĐANG DÙNG\n0 / 20";
            _kpi5Design.Controls.Add(_kpi5LblDesign);

            // _chartCardDesign
            _chartCardDesign.BackColor = Color.White;
            _chartCardDesign.Controls.Add(_chartTitleDesign);
            _chartCardDesign.Dock = DockStyle.Fill;
            _chartCardDesign.Margin = new Padding(0, 0, 0, 10);
            _chartCardDesign.Padding = new Padding(12);

            _chartTitleDesign.Dock = DockStyle.Fill;
            _chartTitleDesign.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            _chartTitleDesign.ForeColor = Color.FromArgb(130, 116, 106);
            _chartTitleDesign.Text = "Biểu đồ doanh thu theo ngày (BarChart GDI+)";
            _chartTitleDesign.TextAlign = ContentAlignment.MiddleCenter;

            // _bottomRowDesign
            _bottomRowDesign.ColumnCount = 2;
            _bottomRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            _bottomRowDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            _bottomRowDesign.Controls.Add(_gridTopMonDesign, 0, 0);
            _bottomRowDesign.Controls.Add(_gridThanhToanDesign, 1, 0);
            _bottomRowDesign.Dock = DockStyle.Fill;
            _bottomRowDesign.Margin = new Padding(0);
            _bottomRowDesign.RowCount = 1;
            _bottomRowDesign.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            _gridTopMonDesign.AllowUserToAddRows = false;
            _gridTopMonDesign.BackgroundColor = Color.White;
            _gridTopMonDesign.Dock = DockStyle.Fill;
            _gridTopMonDesign.Margin = new Padding(0, 0, 10, 0);
            _gridTopMonDesign.ReadOnly = true;
            _gridTopMonDesign.RowHeadersVisible = false;

            _gridThanhToanDesign.AllowUserToAddRows = false;
            _gridThanhToanDesign.BackgroundColor = Color.White;
            _gridThanhToanDesign.Dock = DockStyle.Fill;
            _gridThanhToanDesign.Margin = new Padding(0);
            _gridThanhToanDesign.ReadOnly = true;
            _gridThanhToanDesign.RowHeadersVisible = false;

            // _lblStatusDesign
            _lblStatusDesign.AutoSize = true;
            _lblStatusDesign.Font = new Font("Segoe UI", 9.5F);
            _lblStatusDesign.ForeColor = Color.FromArgb(130, 116, 106);
            _lblStatusDesign.Margin = new Padding(0, 8, 0, 0);
            _lblStatusDesign.Text = "Thống kê doanh thu theo khoảng ngày";

            // frmThongKe
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1160, 680);
            Controls.Add(_rootDesign);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmThongKe";
            Text = "Thống kê";

            _rootDesign.ResumeLayout(false);
            _rootDesign.PerformLayout();
            _filterDesign.ResumeLayout(false);
            _filterDesign.PerformLayout();
            _kpiRowDesign.ResumeLayout(false);
            _kpi1Design.ResumeLayout(false);
            _kpi2Design.ResumeLayout(false);
            _kpi3Design.ResumeLayout(false);
            _kpi4Design.ResumeLayout(false);
            _kpi5Design.ResumeLayout(false);
            _chartCardDesign.ResumeLayout(false);
            _bottomRowDesign.ResumeLayout(false);
            ((ISupportInitialize)_gridTopMonDesign).EndInit();
            ((ISupportInitialize)_gridThanhToanDesign).EndInit();
            ResumeLayout(false);
        }
    }
}
