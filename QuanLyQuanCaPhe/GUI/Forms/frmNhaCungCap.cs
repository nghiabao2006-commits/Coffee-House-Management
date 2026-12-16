using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;
using System.Linq;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmNhaCungCap : Form
    {
        // Chỉ cho nhập chữ số 0-9 (chặn cả khi gõ lẫn khi dán)
        private static void ChiNhapSo(TextBox txt, int maxLength)
        {
            txt.MaxLength = maxLength;

            txt.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !(e.KeyChar >= '0' && e.KeyChar <= '9'))
                    e.Handled = true;
            };

            txt.TextChanged += (s, e) =>
            {
                string sach = new string(txt.Text.Where(c => c >= '0' && c <= '9').ToArray());
                if (sach != txt.Text)
                {
                    int vt = txt.SelectionStart;
                    txt.Text = sach;
                    txt.SelectionStart = Math.Min(vt, txt.Text.Length);
                }
            };
        }
        private readonly NhaCungCapBUS _bus = new NhaCungCapBUS();

        // ---- Thanh công cụ ----
        private readonly TextBox _txtTimKiem = Theme.CreateTextBox();
        private readonly Button _btnThem = Theme.CreateButton("Thêm", true);
        private readonly Button _btnSua = Theme.CreateButton("Sửa", false);
        private readonly Button _btnXoa = Theme.CreateButton("Xóa", false);
        private readonly Button _btnLamMoi = Theme.CreateButton("Làm mới", false);

        // ---- Vùng nhập liệu ----
        private readonly TextBox _txtTen = Theme.CreateTextBox();
        private readonly TextBox _txtSdt = Theme.CreateTextBox();
        private readonly TextBox _txtDiaChi = Theme.CreateTextBox();
        private readonly TextBox _txtGhiChu = Theme.CreateTextBox();
        private readonly ComboBox _cboTrangThai = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

        // ---- Lưới dữ liệu ----
        private readonly DataGridView _grid = new DataGridView();

        // ---- Trạng thái ----
        private int _maNCCDangChon = 0;
        private bool _dangLoad = false;

        // ==========================================================
        //  Constructor
        // ==========================================================
        public frmNhaCungCap()
        {
            Text = "Quản lý nhà cung cấp";
            Width = 1100;
            Height = 720;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);

            BuildUI();
            LoadData();
        }

        // ==========================================================
        //  Dựng giao diện
        // ==========================================================
        private void BuildUI()
        {
            // ---------- Thanh công cụ (Top) ----------
            var pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                Padding = new Padding(15)
            };

            var lblSearch = Theme.CreateLabel("Tìm kiếm:", 10, Color.Black);
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(15, 27);
            pnlToolbar.Controls.Add(lblSearch);

            _txtTimKiem.Location = new Point(105, 23);
            _txtTimKiem.Width = 320;
            _txtTimKiem.TextChanged += (s, e) => LoadData();
            pnlToolbar.Controls.Add(_txtTimKiem);

            const int btnY = 19, btnW = 100, btnH = 36;
            _btnThem.SetBounds(470, btnY, btnW, btnH);
            _btnSua.SetBounds(580, btnY, btnW, btnH);
            _btnXoa.SetBounds(690, btnY, btnW, btnH);
            _btnLamMoi.SetBounds(800, btnY, btnW, btnH);

            _btnThem.Click += (s, e) => ThemNhaCungCap();
            _btnSua.Click += (s, e) => SuaNhaCungCap();
            _btnXoa.Click += (s, e) => XoaNhaCungCap();
            _btnLamMoi.Click += (s, e) => LamMoi();

            pnlToolbar.Controls.AddRange(new Control[] { _btnThem, _btnSua, _btnXoa, _btnLamMoi });

            // ---------- Vùng nhập liệu (Top) ----------
            var pnlInput = new Panel
            {
                Dock = DockStyle.Top,
                Height = 175,
                Padding = new Padding(15),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            AddLabeledInput(pnlInput, "Tên NCC:", _txtTen, 15, 15, 400);
            AddLabeledInput(pnlInput, "Số ĐT:", _txtSdt, 540, 15, 250);
            AddLabeledInput(pnlInput, "Địa chỉ:", _txtDiaChi, 15, 55, 400);
            AddLabeledInput(pnlInput, "Trạng thái:", _cboTrangThai, 540, 55, 250);
            AddLabeledInput(pnlInput, "Ghi chú:", _txtGhiChu, 15, 95, 775);
            ChiNhapSo(_txtSdt, 11);

            _cboTrangThai.Items.AddRange(new object[] { "Đang hợp tác", "Ngừng hợp tác" });
            _cboTrangThai.SelectedIndex = 0;

            // ---------- Lưới dữ liệu (Fill) ----------
            Theme.StyleGrid(_grid);
            _grid.Dock = DockStyle.Fill;
            _grid.ReadOnly = true;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.SelectionChanged += (s, e) => ChonDong();

            // Thứ tự add: Fill trước, Top sau (theo chiều ngược lại khi dock)
            Controls.Add(_grid);
            Controls.Add(pnlInput);
            Controls.Add(pnlToolbar);
        }

        private void AddLabeledInput(Panel parent, string labelText, Control input,
                                     int x, int y, int width)
        {
            var lbl = Theme.CreateLabel(labelText, 10, Color.Black);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y + 6);
            parent.Controls.Add(lbl);

            input.Location = new Point(x + 95, y);
            input.Width = width;
            parent.Controls.Add(input);
        }

        // ==========================================================
        //  Nạp dữ liệu lên lưới
        // ==========================================================
        private void LoadData()
        {
            _dangLoad = true;
            try
            {
                DataTable dt = _bus.Search(_txtTimKiem.Text.Trim());
                _grid.DataSource = dt;
                ConfigureGrid();
                _grid.ClearSelection();
                if (_grid.Rows.Count > 0)
                    _grid.CurrentCell = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangLoad = false;
            }
        }

        private void ConfigureGrid()
        {
            if (_grid.Columns.Count == 0) return;

            if (_grid.Columns.Contains("MaNCC"))
                _grid.Columns["MaNCC"].Visible = false;

            void Set(string col, string header, int weight)
            {
                if (!_grid.Columns.Contains(col)) return;
                _grid.Columns[col].HeaderText = header;
                _grid.Columns[col].FillWeight = weight;
            }

            Set("TenNCC", "Tên nhà cung cấp", 25);
            Set("DienThoai", "Số điện thoại", 15);
            Set("DiaChi", "Địa chỉ", 25);
            Set("GhiChu", "Ghi chú", 15);
            Set("TrangThai", "Trạng thái", 10);
            Set("NgayTao", "Ngày tạo", 10);

            if (_grid.Columns.Contains("NgayTao"))
                _grid.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        // ==========================================================
        //  Sự kiện chọn dòng → đẩy dữ liệu lên TextBox
        // ==========================================================
        private void ChonDong()
        {
            if (_dangLoad) return;
            if (_grid.CurrentRow == null) return;

            var row = _grid.CurrentRow;

            _maNCCDangChon = GetInt(row, "MaNCC");
            _txtTen.Text = GetString(row, "TenNCC");
            _txtSdt.Text = GetString(row, "DienThoai");
            _txtDiaChi.Text = GetString(row, "DiaChi");
            _txtGhiChu.Text = GetString(row, "GhiChu");

            string tt = GetString(row, "TrangThai");
            int idx = _cboTrangThai.Items.IndexOf(tt);
            _cboTrangThai.SelectedIndex = idx >= 0 ? idx : 0;
        }

        // ==========================================================
        //  Nút THÊM
        // ==========================================================
        private void ThemNhaCungCap()
        {
            var dto = ThuThapDuLieu();
            var (ok, msg) = _bus.Insert(dto);

            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                            MessageBoxButtons.OK,
                            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                LoadData();
                LamMoi();
            }
        }

        // ==========================================================
        //  Nút SỬA
        // ==========================================================
        private void SuaNhaCungCap()
        {
            if (_maNCCDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dto = ThuThapDuLieu();
            dto.MaNCC = _maNCCDangChon;

            var (ok, msg) = _bus.Update(dto);
            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                            MessageBoxButtons.OK,
                            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                int ma = _maNCCDangChon;
                LoadData();
                SelectRowByMaNCC(ma);
            }
        }

        // ==========================================================
        //  Nút XÓA
        // ==========================================================
        private void XoaNhaCungCap()
        {
            if (_maNCCDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa.",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa nhà cung cấp \"{_txtTen.Text}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var (ok, msg) = _bus.Xoa(_maNCCDangChon);
            MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo",
                            MessageBoxButtons.OK,
                            ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                LoadData();
                LamMoi();
            }
        }

        // ==========================================================
        //  Nút LÀM MỚI — xóa input & nạp lại lưới
        // ==========================================================
        private void LamMoi()
        {
            _dangLoad = true;
            try
            {
                _maNCCDangChon = 0;
                _txtTen.Clear();
                _txtSdt.Clear();
                _txtDiaChi.Clear();
                _txtGhiChu.Clear();
                _cboTrangThai.SelectedIndex = 0;

                if (!string.IsNullOrEmpty(_txtTimKiem.Text))
                    _txtTimKiem.Clear();   // sẽ tự trigger LoadData
                else
                    LoadData();
            }
            finally
            {
                _dangLoad = false;
            }

            _txtTen.Focus();
        }

        // ==========================================================
        //  Helper
        // ==========================================================
        private NhaCungCapDTO ThuThapDuLieu() => new NhaCungCapDTO
        {
            TenNCC = _txtTen.Text.Trim(),
            DienThoai = string.IsNullOrWhiteSpace(_txtSdt.Text) ? null : _txtSdt.Text.Trim(),
            DiaChi = string.IsNullOrWhiteSpace(_txtDiaChi.Text) ? null : _txtDiaChi.Text.Trim(),
            GhiChu = string.IsNullOrWhiteSpace(_txtGhiChu.Text) ? null : _txtGhiChu.Text.Trim(),
            TrangThai = _cboTrangThai.SelectedItem?.ToString() ?? "Đang hợp tác"
        };

        private void SelectRowByMaNCC(int maNCC)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Cells["MaNCC"].Value != null &&
                    Convert.ToInt32(row.Cells["MaNCC"].Value) == maNCC)
                {
                    row.Selected = true;

                    // Tìm ô đầu tiên đang hiển thị để đặt con trỏ (tránh lỗi ô bị ẩn)
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Visible)
                        {
                            _grid.CurrentCell = cell;
                            break;
                        }
                    }
                    return;
                }
            }
        }
        private static string GetString(DataGridViewRow row, string col) =>
            row.Cells[col].Value == null || row.Cells[col].Value == DBNull.Value
                ? string.Empty
                : row.Cells[col].Value.ToString()!;

        private static int GetInt(DataGridViewRow row, string col) =>
            row.Cells[col].Value == null || row.Cells[col].Value == DBNull.Value
                ? 0
                : Convert.ToInt32(row.Cells[col].Value);
    }
}