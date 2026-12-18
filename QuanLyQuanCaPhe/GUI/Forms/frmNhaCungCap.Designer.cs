using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmNhaCungCap
    {
        private IContainer components = null;

        private Panel _pnlToolbarDesign;
        private Label _lblSearchDesign;
        private TextBox _txtSearchDesign;
        private Button _btnThemDesign;
        private Button _btnSuaDesign;
        private Button _btnXoaDesign;
        private Button _btnLamMoiDesign;
        private Panel _pnlInputDesign;
        private Label _lblTenDesign;
        private TextBox _txtTenDesign;
        private Label _lblSdtDesign;
        private TextBox _txtSdtDesign;
        private Label _lblTrangThaiDesign;
        private ComboBox _cboTrangThaiDesign;
        private Label _lblDiaChiDesign;
        private TextBox _txtDiaChiDesign;
        private Label _lblGhiChuDesign;
        private TextBox _txtGhiChuDesign;
        private DataGridView _gridDesign;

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
            _pnlToolbarDesign = new Panel();
            _lblSearchDesign = new Label();
            _txtSearchDesign = new TextBox();
            _btnThemDesign = new Button();
            _btnSuaDesign = new Button();
            _btnXoaDesign = new Button();
            _btnLamMoiDesign = new Button();
            _pnlInputDesign = new Panel();
            _lblTenDesign = new Label();
            _txtTenDesign = new TextBox();
            _lblSdtDesign = new Label();
            _txtSdtDesign = new TextBox();
            _lblTrangThaiDesign = new Label();
            _cboTrangThaiDesign = new ComboBox();
            _lblDiaChiDesign = new Label();
            _txtDiaChiDesign = new TextBox();
            _lblGhiChuDesign = new Label();
            _txtGhiChuDesign = new TextBox();
            _gridDesign = new DataGridView();

            _pnlToolbarDesign.SuspendLayout();
            _pnlInputDesign.SuspendLayout();
            ((ISupportInitialize)_gridDesign).BeginInit();
            SuspendLayout();

            // _pnlToolbarDesign
            _pnlToolbarDesign.BackColor = Color.FromArgb(247, 243, 236);
            _pnlToolbarDesign.Controls.Add(_lblSearchDesign);
            _pnlToolbarDesign.Controls.Add(_txtSearchDesign);
            _pnlToolbarDesign.Controls.Add(_btnThemDesign);
            _pnlToolbarDesign.Controls.Add(_btnSuaDesign);
            _pnlToolbarDesign.Controls.Add(_btnXoaDesign);
            _pnlToolbarDesign.Controls.Add(_btnLamMoiDesign);
            _pnlToolbarDesign.Dock = DockStyle.Top;
            _pnlToolbarDesign.Location = new Point(0, 0);
            _pnlToolbarDesign.Name = "_pnlToolbarDesign";
            _pnlToolbarDesign.Padding = new Padding(15);
            _pnlToolbarDesign.Size = new Size(1084, 70);
            _pnlToolbarDesign.TabIndex = 0;

            _lblSearchDesign.AutoSize = true;
            _lblSearchDesign.Font = new Font("Segoe UI", 10F);
            _lblSearchDesign.Location = new Point(15, 25);
            _lblSearchDesign.Name = "_lblSearchDesign";
            _lblSearchDesign.Text = "Tìm kiếm:";

            _txtSearchDesign.Font = new Font("Segoe UI", 10F);
            _txtSearchDesign.Location = new Point(92, 22);
            _txtSearchDesign.Name = "_txtSearchDesign";
            _txtSearchDesign.PlaceholderText = "Tên nhà cung cấp, SĐT, địa chỉ...";
            _txtSearchDesign.Size = new Size(300, 25);

            _btnThemDesign.BackColor = Color.FromArgb(198, 151, 79);
            _btnThemDesign.FlatStyle = FlatStyle.Flat;
            _btnThemDesign.FlatAppearance.BorderSize = 0;
            _btnThemDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnThemDesign.ForeColor = Color.White;
            _btnThemDesign.Location = new Point(415, 17);
            _btnThemDesign.Name = "_btnThemDesign";
            _btnThemDesign.Size = new Size(95, 36);
            _btnThemDesign.Text = "Thêm";
            _btnThemDesign.UseVisualStyleBackColor = false;

            _btnSuaDesign.BackColor = Color.White;
            _btnSuaDesign.FlatStyle = FlatStyle.Flat;
            _btnSuaDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnSuaDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnSuaDesign.Location = new Point(520, 17);
            _btnSuaDesign.Name = "_btnSuaDesign";
            _btnSuaDesign.Size = new Size(95, 36);
            _btnSuaDesign.Text = "Sửa";
            _btnSuaDesign.UseVisualStyleBackColor = false;

            _btnXoaDesign.BackColor = Color.White;
            _btnXoaDesign.FlatStyle = FlatStyle.Flat;
            _btnXoaDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnXoaDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnXoaDesign.Location = new Point(625, 17);
            _btnXoaDesign.Name = "_btnXoaDesign";
            _btnXoaDesign.Size = new Size(95, 36);
            _btnXoaDesign.Text = "Xóa";
            _btnXoaDesign.UseVisualStyleBackColor = false;

            _btnLamMoiDesign.BackColor = Color.White;
            _btnLamMoiDesign.FlatStyle = FlatStyle.Flat;
            _btnLamMoiDesign.FlatAppearance.BorderColor = Color.FromArgb(232, 224, 214);
            _btnLamMoiDesign.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _btnLamMoiDesign.Location = new Point(730, 17);
            _btnLamMoiDesign.Name = "_btnLamMoiDesign";
            _btnLamMoiDesign.Size = new Size(105, 36);
            _btnLamMoiDesign.Text = "Làm mới";
            _btnLamMoiDesign.UseVisualStyleBackColor = false;

            // _pnlInputDesign
            _pnlInputDesign.BackColor = Color.White;
            _pnlInputDesign.Controls.Add(_lblTenDesign);
            _pnlInputDesign.Controls.Add(_txtTenDesign);
            _pnlInputDesign.Controls.Add(_lblSdtDesign);
            _pnlInputDesign.Controls.Add(_txtSdtDesign);
            _pnlInputDesign.Controls.Add(_lblTrangThaiDesign);
            _pnlInputDesign.Controls.Add(_cboTrangThaiDesign);
            _pnlInputDesign.Controls.Add(_lblDiaChiDesign);
            _pnlInputDesign.Controls.Add(_txtDiaChiDesign);
            _pnlInputDesign.Controls.Add(_lblGhiChuDesign);
            _pnlInputDesign.Controls.Add(_txtGhiChuDesign);
            _pnlInputDesign.Dock = DockStyle.Top;
            _pnlInputDesign.Location = new Point(0, 70);
            _pnlInputDesign.Name = "_pnlInputDesign";
            _pnlInputDesign.Size = new Size(1084, 120);
            _pnlInputDesign.TabIndex = 1;

            _lblTenDesign.AutoSize = true;
            _lblTenDesign.Location = new Point(20, 20);
            _lblTenDesign.Text = "Tên NCC:";
            _txtTenDesign.Location = new Point(100, 17);
            _txtTenDesign.Size = new Size(240, 25);

            _lblSdtDesign.AutoSize = true;
            _lblSdtDesign.Location = new Point(365, 20);
            _lblSdtDesign.Text = "Điện thoại:";
            _txtSdtDesign.Location = new Point(450, 17);
            _txtSdtDesign.Size = new Size(180, 25);

            _lblTrangThaiDesign.AutoSize = true;
            _lblTrangThaiDesign.Location = new Point(655, 20);
            _lblTrangThaiDesign.Text = "Trạng thái:";
            _cboTrangThaiDesign.DropDownStyle = ComboBoxStyle.DropDownList;
            _cboTrangThaiDesign.Items.AddRange(new object[] { "Đang hợp tác", "Ngưng hợp tác" });
            _cboTrangThaiDesign.Location = new Point(740, 17);
            _cboTrangThaiDesign.Size = new Size(180, 25);

            _lblDiaChiDesign.AutoSize = true;
            _lblDiaChiDesign.Location = new Point(20, 68);
            _lblDiaChiDesign.Text = "Địa chỉ:";
            _txtDiaChiDesign.Location = new Point(100, 65);
            _txtDiaChiDesign.Size = new Size(420, 25);

            _lblGhiChuDesign.AutoSize = true;
            _lblGhiChuDesign.Location = new Point(545, 68);
            _lblGhiChuDesign.Text = "Ghi chú:";
            _txtGhiChuDesign.Location = new Point(615, 65);
            _txtGhiChuDesign.Size = new Size(305, 25);

            // _gridDesign
            _gridDesign.AllowUserToAddRows = false;
            _gridDesign.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridDesign.BackgroundColor = Color.White;
            _gridDesign.Dock = DockStyle.Fill;
            _gridDesign.Location = new Point(0, 190);
            _gridDesign.Name = "_gridDesign";
            _gridDesign.ReadOnly = true;
            _gridDesign.RowHeadersVisible = false;
            _gridDesign.Size = new Size(1084, 491);
            _gridDesign.TabIndex = 2;

            // frmNhaCungCap
            BackColor = Color.FromArgb(247, 243, 236);
            ClientSize = new Size(1084, 681);
            Controls.Add(_gridDesign);
            Controls.Add(_pnlInputDesign);
            Controls.Add(_pnlToolbarDesign);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(720, 540);
            Name = "frmNhaCungCap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý nhà cung cấp";

            _pnlToolbarDesign.ResumeLayout(false);
            _pnlToolbarDesign.PerformLayout();
            _pnlInputDesign.ResumeLayout(false);
            _pnlInputDesign.PerformLayout();
            ((ISupportInitialize)_gridDesign).EndInit();
            ResumeLayout(false);
        }
    }
}
