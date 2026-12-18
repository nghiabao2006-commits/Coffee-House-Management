using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmNhanVien
    {
        private IContainer components = null;

        private TableLayoutPanel _rootDesign;
        private FlowLayoutPanel _toolbarDesign;
        private TextBox _txtTimDesign;
        private Button _btnTimDesign;
        private Button _btnTaiDesign;
        private Button _btnThemDesign;
        private Button _btnSuaDesign;
        private Button _btnDoiMatKhauDesign;
        private Button _btnXoaDesign;
        private Panel _cardDesign;
        private DataGridView _gridDesign;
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
            _toolbarDesign = new FlowLayoutPanel();
            _txtTimDesign = new TextBox();
            _btnTimDesign = new Button();
            _btnTaiDesign = new Button();
            _btnThemDesign = new Button();
            _btnSuaDesign = new Button();
            _btnDoiMatKhauDesign = new Button();
            _btnXoaDesign = new Button();
            _cardDesign = new Panel();
            _gridDesign = new DataGridView();
            _lblStatusDesign = new Label();

            _rootDesign.SuspendLayout();
            _toolbarDesign.SuspendLayout();
            _cardDesign.SuspendLayout();
            ((ISupportInitialize)_gridDesign).BeginInit();
            SuspendLayout();

            // _rootDesign
            _rootDesign.BackColor = Color.FromArgb(247, 243, 236);
            _rootDesign.ColumnCount = 1;
            _rootDesign.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _rootDesign.Controls.Add(_toolbarDesign, 0, 0);
            _rootDesign.Controls.Add(_cardDesign, 0, 1);
            _rootDesign.Controls.Add(_lblStatusDesign, 0, 2);
            _rootDesign.Dock = DockStyle.Fill;
            _rootDesign.Location = new Point(0, 0);
            _rootDesign.Name = "_rootDesign";
            _rootDesign.Padding = new Padding(18);
            _rootDesign.RowCount = 3;
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _rootDesign.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _rootDesign.Size = new Size(1060, 620);
            _rootDesign.TabIndex = 0;

            // _toolbarDesign
            _toolbarDesign.AutoSize = true;
            _toolbarDesign.Controls.Add(_txtTimDesign);
            _toolbarDesign.Controls.Add(_btnTimDesign);
            _toolbarDesign.Controls.Add(_btnTaiDesign);
            _toolbarDesign.Controls.Add(_btnThemDesign);
            _toolbarDesign.Controls.Add(_btnSuaDesign);
            _toolbarDesign.Controls.Add(_btnDoiMatKhauDesign);
            _toolbarDesign.Controls.Add(_btnXoaDesign);
            _toolbarDesign.Dock = DockStyle.Fill;
            _toolbarDesign.Margin = new Padding(0, 0, 0, 10);
            _toolbarDesign.Name = "_toolbarDesign";

            _txtTimDesign.Font = new Font("Segoe UI", 10F);
            _txtTimDesign.Margin = new Padding(0, 6, 8, 4);
            _txtTimDesign.PlaceholderText = "Tìm theo tên, tên đăng nhập, điện thoại...";
            _txtTimDesign.Size = new Size(260, 25);

            _btnTimDesign.AutoSize = true;
            _btnTimDesign.BackColor = Color.White;
            _btnTimDesign.FlatStyle = FlatStyle.Flat;
            _btnTimDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnTimDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnTimDesign.Margin = new Padding(0, 4, 8, 4);
            _btnTimDesign.MinimumSize = new Size(76, 36);
            _btnTimDesign.Text = "Tìm";
            _btnTimDesign.UseVisualStyleBackColor = false;

            _btnTaiDesign.AutoSize = true;
            _btnTaiDesign.BackColor = Color.White;
            _btnTaiDesign.FlatStyle = FlatStyle.Flat;
            _btnTaiDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnTaiDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnTaiDesign.Margin = new Padding(0, 4, 8, 4);
            _btnTaiDesign.MinimumSize = new Size(86, 36);
            _btnTaiDesign.Text = "Tải lại";
            _btnTaiDesign.UseVisualStyleBackColor = false;

            _btnThemDesign.AutoSize = true;
            _btnThemDesign.BackColor = Color.FromArgb(198, 151, 79);
            _btnThemDesign.FlatStyle = FlatStyle.Flat;
            _btnThemDesign.FlatAppearance.BorderSize = 0;
            _btnThemDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThemDesign.ForeColor = Color.White;
            _btnThemDesign.Margin = new Padding(0, 4, 8, 4);
            _btnThemDesign.MinimumSize = new Size(86, 36);
            _btnThemDesign.Text = "Thêm";
            _btnThemDesign.UseVisualStyleBackColor = false;

            _btnSuaDesign.AutoSize = true;
            _btnSuaDesign.BackColor = Color.White;
            _btnSuaDesign.FlatStyle = FlatStyle.Flat;
            _btnSuaDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnSuaDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSuaDesign.Margin = new Padding(0, 4, 8, 4);
            _btnSuaDesign.MinimumSize = new Size(76, 36);
            _btnSuaDesign.Text = "Sửa";
            _btnSuaDesign.UseVisualStyleBackColor = false;

            _btnDoiMatKhauDesign.AutoSize = true;
            _btnDoiMatKhauDesign.BackColor = Color.White;
            _btnDoiMatKhauDesign.FlatStyle = FlatStyle.Flat;
            _btnDoiMatKhauDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnDoiMatKhauDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnDoiMatKhauDesign.Margin = new Padding(0, 4, 8, 4);
            _btnDoiMatKhauDesign.MinimumSize = new Size(126, 36);
            _btnDoiMatKhauDesign.Text = "Đổi mật khẩu";
            _btnDoiMatKhauDesign.UseVisualStyleBackColor = false;

            _btnXoaDesign.AutoSize = true;
            _btnXoaDesign.BackColor = Color.FromArgb(250, 235, 233);
            _btnXoaDesign.FlatStyle = FlatStyle.Flat;
            _btnXoaDesign.FlatAppearance.BorderColor = Color.FromArgb(196, 82, 74);
            _btnXoaDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnXoaDesign.ForeColor = Color.FromArgb(196, 82, 74);
            _btnXoaDesign.Margin = new Padding(0, 4, 8, 4);
            _btnXoaDesign.MinimumSize = new Size(76, 36);
            _btnXoaDesign.Text = "Xóa";
            _btnXoaDesign.UseVisualStyleBackColor = false;

            // _cardDesign
            _cardDesign.BackColor = Color.White;
            _cardDesign.Controls.Add(_gridDesign);
            _cardDesign.Dock = DockStyle.Fill;
            _cardDesign.Margin = new Padding(0);
            _cardDesign.Name = "_cardDesign";
            _cardDesign.Padding = new Padding(1);

            _gridDesign.AllowUserToAddRows = false;
            _gridDesign.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridDesign.BackgroundColor = Color.White;
            _gridDesign.BorderStyle = BorderStyle.None;
            _gridDesign.Dock = DockStyle.Fill;
            _gridDesign.Name = "_gridDesign";
            _gridDesign.ReadOnly = true;
            _gridDesign.RowHeadersVisible = false;

            // _lblStatusDesign
            _lblStatusDesign.AutoSize = true;
            _lblStatusDesign.Font = new Font("Segoe UI", 9.5F);
            _lblStatusDesign.ForeColor = Color.FromArgb(130, 116, 106);
            _lblStatusDesign.Margin = new Padding(0, 8, 0, 0);
            _lblStatusDesign.Name = "_lblStatusDesign";
            _lblStatusDesign.Text = "Danh sách nhân viên";

            // frmNhanVien
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1060, 620);
            Controls.Add(_rootDesign);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            Name = "frmNhanVien";
            Text = "Nhân viên";

            _rootDesign.ResumeLayout(false);
            _rootDesign.PerformLayout();
            _toolbarDesign.ResumeLayout(false);
            _toolbarDesign.PerformLayout();
            _cardDesign.ResumeLayout(false);
            ((ISupportInitialize)_gridDesign).EndInit();
            ResumeLayout(false);
        }
    }
}
