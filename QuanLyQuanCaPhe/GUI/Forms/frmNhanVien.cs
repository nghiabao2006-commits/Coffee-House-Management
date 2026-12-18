using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;
using QuanLyQuanCaPhe.GUI.Controls;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public partial class frmNhanVien : Form
    {
        private readonly NhanVienBUS _bus = new NhanVienBUS();
        private readonly UiGrid _grid = new UiGrid();
        private readonly TextBox _txtTim = Theme.CreateTextBox();
        private readonly Label _lblStatus = Theme.CreateLabel(string.Empty, 9.5f, Theme.Muted);

        public frmNhanVien()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                return;
            }

            Controls.Clear();
            Text = "Nhân viên";
            Dock = DockStyle.Fill;
            BackColor = Theme.Background;
            Font = Theme.Font(10f);
            DoubleBuffered = true;

            BuildUi();
            Load += (_, _) => RunSafe(LoadData);
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(18),
                BackColor = Theme.Background
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var toolbar = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            _txtTim.Width = 260;
            _txtTim.Margin = new Padding(0, 4, 8, 4);
            _txtTim.PlaceholderText = "Tìm theo tên, tên đăng nhập, điện thoại...";

            Button btnTim = MakeButton("Tìm", false);
            Button btnTai = MakeButton("Tải lại", false);
            Button btnThem = MakeButton("Thêm", true);
            Button btnSua = MakeButton("Sửa", false);
            Button btnDoiMatKhau = MakeButton("Đổi mật khẩu", false);
            Button btnXoa = Theme.CreateDangerButton("Xóa");
            btnXoa.AutoSize = true;
            btnXoa.Height = 36;
            btnXoa.Margin = new Padding(0, 4, 8, 4);

            btnTim.Click += (_, _) => RunSafe(LoadData);
            btnTai.Click += (_, _) => RunSafe(LoadData);
            btnThem.Click += (_, _) => RunSafe(() => OpenEditor(null));
            btnSua.Click += (_, _) => RunSafe(EditSelected);
            btnDoiMatKhau.Click += (_, _) => RunSafe(OpenResetPassword);
            btnXoa.Click += (_, _) => RunSafe(DeleteSelected);

            toolbar.Controls.Add(_txtTim);
            toolbar.Controls.Add(btnTim);
            toolbar.Controls.Add(btnTai);
            toolbar.Controls.Add(btnThem);
            toolbar.Controls.Add(btnSua);
            toolbar.Controls.Add(btnDoiMatKhau);
            toolbar.Controls.Add(btnXoa);

            var card = Theme.CreateCard();
            card.Dock = DockStyle.Fill;
            card.Padding = new Padding(1);
            card.Margin = Padding.Empty;

            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.MultiSelect = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.RowHeadersVisible = false;
            _grid.AutoGenerateColumns = true;
            Theme.StyleGrid(_grid);

            _grid.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    RunSafe(EditSelected);
                }
            };

            card.Controls.Add(_grid);

            _lblStatus.Dock = DockStyle.Fill;
            _lblStatus.AutoSize = false;
            _lblStatus.Height = 28;
            _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            _lblStatus.Padding = new Padding(4, 0, 0, 0);

            root.Controls.Add(toolbar, 0, 0);
            root.Controls.Add(card, 0, 1);
            root.Controls.Add(_lblStatus, 0, 2);

            Controls.Add(root);
        }

        private static Button MakeButton(string text, bool primary)
        {
            Button button = Theme.CreateButton(text, primary);
            button.AutoSize = true;
            button.Height = 36;
            button.Margin = new Padding(0, 4, 8, 4);
            return button;
        }

        private void LoadData()
        {
            if (!RequireManager())
            {
                return;
            }

            DataTable table = _bus.TimKiem(_txtTim.Text, Session.IsQuanLy);
            _grid.DataSource = table;

            HideColumn("MaNV");
            HideColumn("MaVaiTro");

            SetColumn("TenNV", "Họ và tên", 24f, 140);
            SetColumn("TenDangNhap", "Tên đăng nhập", 16f, 110);
            SetColumn("TenVaiTro", "Vai trò", 13f, 95);
            SetColumn("DienThoai", "Điện thoại", 14f, 105);
            SetColumn("DiaChi", "Địa chỉ", 20f, 130);
            SetColumn("NgayVaoLam", "Ngày vào làm", 15f, 130, "dd/MM/yyyy");
            SetColumn("TrangThai", "Trạng thái", 13f, 100);

            _lblStatus.Text = table.Rows.Count == 0
                ? "Không tìm thấy nhân viên nào."
                : $"Hiển thị {table.Rows.Count} nhân viên · Nhấp đúp dòng để chỉnh sửa.";
        }

        private void EditSelected()
        {
            DataRowView row = SelectedRow();
            if (row == null)
            {
                _lblStatus.Text = "Chọn một nhân viên để sửa.";
                return;
            }

            OpenEditor(row);
        }

        private void OpenEditor(DataRowView row)
        {
            if (!RequireManager())
            {
                return;
            }

            bool isNew = row == null;
            int maNV = isNew ? 0 : Convert.ToInt32(row["MaNV"]);
            bool laChinhMinh = !isNew && maNV == Session.MaNV;

            using var dialog = new Form
            {
                Text = isNew ? "Thêm nhân viên" : "Cập nhật nhân viên",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(520, 0),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Theme.Card,
                Font = Theme.Font(10f)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(18)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            int rowIndex = 0;

            TextBox txtTen = AddTextField(
                layout,
                "Họ và tên (*)",
                isNew ? string.Empty : GetText(row, "TenNV"),
                100,
                ref rowIndex);

            TextBox txtUser = AddTextField(
                layout,
                "Tên đăng nhập (*)",
                isNew ? string.Empty : GetText(row, "TenDangNhap"),
                50,
                ref rowIndex);

            TextBox txtPassword = AddTextField(
                layout,
                isNew ? "Mật khẩu (*)" : "Mật khẩu mới",
                string.Empty,
                64,
                ref rowIndex);
            txtPassword.UseSystemPasswordChar = true;
            if (!isNew)
            {
                txtPassword.PlaceholderText = "Để trống nếu không đổi mật khẩu";
            }

            var cboVaiTro = Theme.CreateComboBox();
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.DataSource = _bus.LayDanhSachVaiTro(Session.IsQuanLy);
            cboVaiTro.DisplayMember = "TenVaiTro";
            cboVaiTro.ValueMember = "MaVaiTro";

            if (!isNew && row["MaVaiTro"] != DBNull.Value)
            {
                cboVaiTro.SelectedValue = Convert.ToInt32(row["MaVaiTro"]);
            }
            else if (cboVaiTro.Items.Count > 0)
            {
                cboVaiTro.SelectedIndex = 0;
            }

            cboVaiTro.Enabled = !laChinhMinh;
            AddControlRow(layout, "Vai trò (*)", cboVaiTro, ref rowIndex);

            TextBox txtDienThoai = AddTextField(
                layout,
                "Điện thoại",
                isNew ? string.Empty : GetText(row, "DienThoai"),
                15,
                ref rowIndex);

            TextBox txtDiaChi = AddTextField(
                layout,
                "Địa chỉ",
                isNew ? string.Empty : GetText(row, "DiaChi"),
                200,
                ref rowIndex);

            var dtpNgayVaoLam = Theme.CreateDatePicker();
            dtpNgayVaoLam.ShowCheckBox = true;

            if (!isNew && row["NgayVaoLam"] != DBNull.Value)
            {
                dtpNgayVaoLam.Value = Convert.ToDateTime(row["NgayVaoLam"]);
                dtpNgayVaoLam.Checked = true;
            }
            else
            {
                dtpNgayVaoLam.Checked = false;
            }

            AddControlRow(layout, "Ngày vào làm", dtpNgayVaoLam, ref rowIndex);

            var cboTrangThai = Theme.CreateComboBox();
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Items.AddRange(new object[] { "Đang làm", "Nghỉ việc" });
            cboTrangThai.SelectedItem = isNew
                ? "Đang làm"
                : GetText(row, "TrangThai");

            if (cboTrangThai.SelectedIndex < 0)
            {
                cboTrangThai.SelectedIndex = 0;
            }

            cboTrangThai.Enabled = !laChinhMinh;
            AddControlRow(layout, "Trạng thái", cboTrangThai, ref rowIndex);

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 10, 0, 0)
            };

            Button btnLuu = Theme.CreateButton("Lưu", true);
            btnLuu.Width = 110;
            btnLuu.Margin = new Padding(8, 0, 0, 0);

            Button btnHuy = Theme.CreateButton("Hủy", false);
            btnHuy.Width = 85;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Margin = Padding.Empty;

            footer.Controls.Add(btnLuu);

            footer.Controls.Add(btnHuy);

            layout.Controls.Add(footer, 0, rowIndex);
            layout.SetColumnSpan(footer, 2);

            btnLuu.Click += (_, _) => RunSafe(() =>
            {
                if (cboVaiTro.SelectedValue is not int maVaiTro)
                {
                    throw new InvalidOperationException("Vui lòng chọn vai trò.");
                }

                var dto = new NhanVienDTO
                {
                    MaNV = maNV,
                    TenNV = txtTen.Text,
                    TenDangNhap = txtUser.Text,
                    MaVaiTro = maVaiTro,
                    DienThoai = txtDienThoai.Text,
                    DiaChi = txtDiaChi.Text,
                    NgayVaoLam = dtpNgayVaoLam.Checked
                        ? dtpNgayVaoLam.Value.Date
                        : (DateTime?)null,
                    TrangThai = Convert.ToString(cboTrangThai.SelectedItem)
                };

                if (isNew)
                {
                    _bus.Them(dto, txtPassword.Text, Session.IsQuanLy);
                }
                else
                {
                    _bus.CapNhat(dto, txtPassword.Text, Session.MaNV, Session.IsQuanLy);
                    // Nếu đang sửa chính tài khoản đang đăng nhập
                    if (maNV == Session.MaNV)
                    {
                        Session.TenNV = dto.TenNV.Trim();
                        Session.TenDangNhap = dto.TenDangNhap.Trim();

                        if (Parent?.FindForm() is frmMain main)
                        {
                            main.RefreshSessionInfo();
                        }
                    }
                }

                dialog.DialogResult = DialogResult.OK;
            });

            dialog.Controls.Add(layout);
            dialog.AcceptButton = btnLuu;
            dialog.CancelButton = btnHuy;

            if (dialog.ShowDialog(OwnerWindow()) == DialogResult.OK)
            {
                LoadData();
            }
        }

        private void OpenResetPassword()
        {
            if (!RequireManager())
            {
                return;
            }

            DataRowView row = SelectedRow();
            if (row == null)
            {
                _lblStatus.Text = "Chọn một nhân viên để đổi mật khẩu.";
                return;
            }

            int maNV = Convert.ToInt32(row["MaNV"]);
            string tenDangNhap = GetText(row, "TenDangNhap");

            using var dialog = new Form
            {
                Text = $"Đổi mật khẩu · {tenDangNhap}",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(440, 0),
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Theme.Card,
                Font = Theme.Font(10f)
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                Padding = new Padding(18)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150f));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            int rowIndex = 0;

            TextBox txtMoi = AddTextField(
                layout,
                "Mật khẩu mới (*)",
                string.Empty,
                64,
                ref rowIndex);
            txtMoi.UseSystemPasswordChar = true;

            TextBox txtNhapLai = AddTextField(
                layout,
                "Nhập lại mật khẩu (*)",
                string.Empty,
                64,
                ref rowIndex);
            txtNhapLai.UseSystemPasswordChar = true;

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 10, 0, 0)
            };

            Button btnLuu = Theme.CreateButton("Cập nhật", true);
            btnLuu.Width = 120;
            btnLuu.Margin = new Padding(8, 0, 0, 0);

            Button btnHuy = Theme.CreateButton("Hủy", false);
            btnHuy.Width = 85;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Margin = Padding.Empty;

            footer.Controls.Add(btnLuu);
            footer.Controls.Add(btnHuy);

            layout.Controls.Add(footer, 0, rowIndex);
            layout.SetColumnSpan(footer, 2);

            btnLuu.Click += (_, _) => RunSafe(() =>
            {
                if (txtMoi.Text != txtNhapLai.Text)
                {
                    throw new InvalidOperationException("Mật khẩu nhập lại không khớp.");
                }

                _bus.DoiMatKhau(maNV, txtMoi.Text, Session.IsQuanLy);
                dialog.DialogResult = DialogResult.OK;
            });

            dialog.Controls.Add(layout);
            dialog.AcceptButton = btnLuu;
            dialog.CancelButton = btnHuy;

            if (dialog.ShowDialog(OwnerWindow()) == DialogResult.OK)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    "Đã cập nhật mật khẩu thành công.",
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void DeleteSelected()
        {
            if (!RequireManager())
            {
                return;
            }

            DataRowView row = SelectedRow();
            if (row == null)
            {
                _lblStatus.Text = "Chọn một nhân viên để xóa.";
                return;
            }

            int maNV = Convert.ToInt32(row["MaNV"]);
            string tenNV = GetText(row, "TenNV");

            if (MessageBox.Show(
                    OwnerWindow(),
                    $"Xóa hồ sơ nhân viên \"{tenNV}\"?",
                    Text,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            _bus.Xoa(maNV, Session.MaNV, Session.IsQuanLy);
            LoadData();
        }

        private DataRowView SelectedRow()
        {
            return _grid.CurrentRow?.DataBoundItem as DataRowView;
        }

        private bool RequireManager()
        {
            if (Session.IsQuanLy)
            {
                return true;
            }

            MessageBox.Show(
                OwnerWindow(),
                "Chỉ quản lý được phép thực hiện thao tác này.",
                Text,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return false;
        }

        private IWin32Window OwnerWindow()
        {
            if (TopLevel)
            {
                return this;
            }

            return Parent?.FindForm() ?? (IWin32Window)this;
        }

        private void RunSafe(Action action)
        {
            try
            {
                action();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    ex.Message,
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    OwnerWindow(),
                    "SQL Server chưa xử lý được yêu cầu. Vui lòng thử lại.",
                    Text,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void HideColumn(string name)
        {
            if (_grid.Columns[name] != null)
            {
                _grid.Columns[name].Visible = false;
            }
        }

        private void SetColumn(
            string name,
            string header,
            float fillWeight,
            int minimumWidth,
            string format = null)
        {
            DataGridViewColumn column = _grid.Columns[name];
            if (column == null)
            {
                return;
            }

            column.HeaderText = header;
            column.FillWeight = fillWeight;
            column.MinimumWidth = minimumWidth;

            if (name == "NgayVaoLam")
            {
                column.MinimumWidth = 130;
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                column.HeaderCell.Style.WrapMode = DataGridViewTriState.False;
            }

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }
        }

        private static TextBox AddTextField(
            TableLayoutPanel layout,
            string label,
            string value,
            int maxLength,
            ref int row)
        {
            layout.Controls.Add(Theme.CreateFieldLabel(label), 0, row);

            TextBox box = Theme.CreateTextBox();
            box.Text = value ?? string.Empty;
            box.MaxLength = maxLength;
            box.Dock = DockStyle.Fill;
            box.Margin = new Padding(0, 4, 0, 8);
            layout.Controls.Add(box, 1, row);

            row++;
            return box;
        }

        private static void AddControlRow(
            TableLayoutPanel layout,
            string label,
            Control control,
            ref int row)
        {
            layout.Controls.Add(Theme.CreateFieldLabel(label), 0, row);

            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(0, 4, 0, 8);
            layout.Controls.Add(control, 1, row);

            row++;
        }

        private static string GetText(DataRowView row, string column)
        {
            if (row == null || row[column] == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToString(row[column]);
        }
    }
}
