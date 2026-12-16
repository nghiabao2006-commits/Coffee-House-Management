using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmThucDon : Form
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
        // ---------- BUS ----------
        private readonly MonBUS _monBUS = new MonBUS();
        private readonly LoaiMonBUS _loaiMonBUS = new LoaiMonBUS();

        private readonly TabControl _tabs = new TabControl { Dock = DockStyle.Fill };

        // ============================================================
        //  TAB 1 — MÓN
        // ============================================================
        private readonly TextBox _txtGiaNhap = Theme.CreateTextBox();
        private readonly TextBox _txtTonKho = Theme.CreateTextBox();
        private readonly TextBox _txtMoTaMon = Theme.CreateTextBox();
        private readonly DataGridView _gridMon = new DataGridView();
        private readonly TextBox _txtTimKiemMon = Theme.CreateTextBox();
        private readonly TextBox _txtTenMon = Theme.CreateTextBox();
        private readonly TextBox _txtGia = Theme.CreateTextBox();
        private readonly TextBox _txtDvt = Theme.CreateTextBox();
        private readonly ComboBox _cboLoaiMon = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox _chkConBan = new CheckBox { Text = "Còn bán", Checked = true };

        private readonly Button _btnThemMon = Theme.CreateButton("Thêm", true);
        private readonly Button _btnSuaMon = Theme.CreateButton("Sửa", false);
        private readonly Button _btnXoaMon = Theme.CreateButton("Xóa", false);
        private readonly Button _btnLamMoiMon = Theme.CreateButton("Làm mới", false);

        private int _maMonDangChon = 0;
        private bool _dangLoadMon = false;

        // ============================================================
        //  TAB 2 — LOẠI MÓN
        // ============================================================
        private readonly DataGridView _gridLoai = new DataGridView();
        private readonly TextBox _txtTenLoai = Theme.CreateTextBox();
        private readonly TextBox _txtMoTa = Theme.CreateTextBox();
        private readonly Button _btnThemLoai = Theme.CreateButton("Thêm", true);
        private readonly Button _btnSuaLoai = Theme.CreateButton("Sửa", false);
        private readonly Button _btnXoaLoai = Theme.CreateButton("Xóa", false);
        private readonly Button _btnLamMoiLoai = Theme.CreateButton("Làm mới", false);

        private int _maLoaiDangChon = 0;
        private bool _dangLoadLoai = false;

        // ============================================================
        //  Constructor
        // ============================================================
        public frmThucDon()
        {
            Text = "Quản lý thực đơn";
            Width = 1240;
            Height = 780;
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1050, 660);

            _tabs.TabPages.Add(BuildTabMon());
            _tabs.TabPages.Add(BuildTabLoaiMon());
            Controls.Add(_tabs);

            LoadAll();
        }

        // ============================================================
        //  BUILD TAB MÓN
        // ============================================================
        private TabPage BuildTabMon()
        {
            var page = new TabPage("Món");

            // ---- Toolbar tìm kiếm ----
            // ---- Vùng nhập liệu ----
            var pnlInput = new Panel
            {
                Dock = DockStyle.Top,
                Height = 190, // Tăng chiều cao để chứa thêm 1 hàng nhập liệu
                Padding = new Padding(15),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            AddLabeledInput(pnlInput, "Tên món:", _txtTenMon, 15, 15, 300);
            AddLabeledInput(pnlInput, "Loại món:", _cboLoaiMon, 430, 15, 220);
            AddLabeledInput(pnlInput, "Giá (VNĐ):", _txtGia, 770, 15, 180);

            AddLabeledInput(pnlInput, "Đơn vị tính:", _txtDvt, 15, 55, 300);
            AddLabeledInput(pnlInput, "Giá nhập:", _txtGiaNhap, 430, 55, 220);
            AddLabeledInput(pnlInput, "Tồn kho:", _txtTonKho, 770, 55, 180);
            ChiNhapSo(_txtGia, 9);
            ChiNhapSo(_txtGiaNhap, 9);
            ChiNhapSo(_txtTonKho, 6);

            AddLabeledInput(pnlInput, "Mô tả:", _txtMoTaMon, 15, 95, 635);

            _chkConBan.AutoSize = true;
            _chkConBan.Location = new Point(770, 98); // Dời xuống ngang hàng Mô tả
            pnlInput.Controls.Add(_chkConBan);

            // Dời các nút bấm xuống dưới cùng
            int x = 15, y = 135, h = 36;
            _btnThemMon.SetBounds(x, y, 100, h); x += 108;
            _btnSuaMon.SetBounds(x, y, 100, h); x += 108;
            _btnXoaMon.SetBounds(x, y, 100, h); x += 108;
            _btnLamMoiMon.SetBounds(x, y, 100, h);

            _btnThemMon.Click += (s, e) => ThemMon();
            _btnSuaMon.Click += (s, e) => SuaMon();
            _btnXoaMon.Click += (s, e) => XoaMon();
            _btnLamMoiMon.Click += (s, e) => LamMoiMon();

            pnlInput.Controls.AddRange(new Control[]
                { _btnThemMon, _btnSuaMon, _btnXoaMon, _btnLamMoiMon });
            //var pnlToolbar = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(15) };
            //var lblSearch = Theme.CreateLabel("Tìm kiếm:", 10, Color.Black);
            //lblSearch.AutoSize = true; lblSearch.Location = new Point(15, 17);
            //_txtTimKiemMon.SetBounds(105, 13, 400, 28);
            //_txtTimKiemMon.TextChanged += (s, e) => LoadGridMon();
            //pnlToolbar.Controls.AddRange(new Control[] { lblSearch, _txtTimKiemMon });

            //// ---- Vùng nhập liệu ----
            //var pnlInput = new Panel
            //{
            //    Dock = DockStyle.Top,
            //    Height = 150,
            //    Padding = new Padding(15),
            //    BackColor = Color.FromArgb(245, 245, 245)
            //};

            //AddLabeledInput(pnlInput, "Tên món:", _txtTenMon, 15, 15, 300);
            //AddLabeledInput(pnlInput, "Loại món:", _cboLoaiMon, 430, 15, 220);
            //AddLabeledInput(pnlInput, "Giá (VNĐ):", _txtGia, 770, 15, 180);
            //AddLabeledInput(pnlInput, "Đơn vị tính:", _txtDvt, 15, 55, 300);

            //_chkConBan.AutoSize = true;
            //_chkConBan.Location = new Point(430, 58);
            //pnlInput.Controls.Add(_chkConBan);

            //int x = 15, y = 95, h = 36;
            //_btnThemMon.SetBounds(x, y, 100, h); x += 108;
            //_btnSuaMon.SetBounds(x, y, 100, h); x += 108;
            //_btnXoaMon.SetBounds(x, y, 100, h); x += 108;
            //_btnLamMoiMon.SetBounds(x, y, 100, h);

            //_btnThemMon.Click += (s, e) => ThemMon();
            //_btnSuaMon.Click += (s, e) => SuaMon();
            //_btnXoaMon.Click += (s, e) => XoaMon();
            //_btnLamMoiMon.Click += (s, e) => LamMoiMon();

            //pnlInput.Controls.AddRange(new Control[]
            //    { _btnThemMon, _btnSuaMon, _btnXoaMon, _btnLamMoiMon });

            // ---- Grid ----
            Theme.StyleGrid(_gridMon);
            _gridMon.Dock = DockStyle.Fill;
            _gridMon.ReadOnly = true;
            _gridMon.AllowUserToAddRows = false;
            _gridMon.AllowUserToDeleteRows = false;
            _gridMon.AllowUserToResizeRows = false;
            _gridMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridMon.MultiSelect = false;
            _gridMon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridMon.SelectionChanged += (s, e) => ChonDongMon();

            // ---- Thanh tìm kiếm (nằm giữa vùng nhập liệu và bảng) ----
            var pnlTimKiem = new Panel { Dock = DockStyle.Top, Height = 50 };

            var lblTim = Theme.CreateLabel("Tìm kiếm:", 10, Color.Black);
            lblTim.AutoSize = true;
            lblTim.Location = new Point(15, 16);

            _txtTimKiemMon.SetBounds(105, 12, 400, 28);
            _txtTimKiemMon.PlaceholderText = "Nhập tên món hoặc loại món...";
            _txtTimKiemMon.TextChanged += (s, e) => LoadGridMon();

            pnlTimKiem.Controls.AddRange(new Control[] { lblTim, _txtTimKiemMon });

            page.Controls.Add(_gridMon);      // Fill: add trước
            page.Controls.Add(pnlTimKiem);    // Top thứ hai (ngay trên bảng)
            page.Controls.Add(pnlInput);      // Top đầu tiên (trên cùng)
            return page;
        }

        // ============================================================
        //  BUILD TAB LOẠI MÓN
        // ============================================================
        private TabPage BuildTabLoaiMon()
        {
            var page = new TabPage("Loại món");

            var pnlInput = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                Padding = new Padding(15),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            AddLabeledInput(pnlInput, "Tên loại:", _txtTenLoai, 15, 15, 300);
            AddLabeledInput(pnlInput, "Mô tả:", _txtMoTa, 15, 55, 720);

            int x = 15, y = 95, h = 36;
            _btnThemLoai.SetBounds(x, y, 100, h); x += 108;
            _btnSuaLoai.SetBounds(x, y, 100, h); x += 108;
            _btnXoaLoai.SetBounds(x, y, 100, h); x += 108;
            _btnLamMoiLoai.SetBounds(x, y, 100, h);

            _btnThemLoai.Click += (s, e) => ThemLoai();
            _btnSuaLoai.Click += (s, e) => SuaLoai();
            _btnXoaLoai.Click += (s, e) => XoaLoai();
            _btnLamMoiLoai.Click += (s, e) => LamMoiLoai();

            pnlInput.Controls.AddRange(new Control[]
                { _btnThemLoai, _btnSuaLoai, _btnXoaLoai, _btnLamMoiLoai });

            Theme.StyleGrid(_gridLoai);
            _gridLoai.Dock = DockStyle.Fill;
            _gridLoai.ReadOnly = true;
            _gridLoai.AllowUserToAddRows = false;
            _gridLoai.AllowUserToDeleteRows = false;
            _gridLoai.AllowUserToResizeRows = false;
            _gridLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _gridLoai.MultiSelect = false;
            _gridLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _gridLoai.SelectionChanged += (s, e) => ChonDongLoai();

            page.Controls.Add(_gridLoai);
            page.Controls.Add(pnlInput);
            return page;
        }

        // ============================================================
        //  Helper UI
        // ============================================================
        private void AddLabeledInput(Panel parent, string text, Control input,
                                     int x, int y, int width)
        {
            var lbl = Theme.CreateLabel(text, 10, Color.Black);
            lbl.AutoSize = true;
            lbl.Location = new Point(x, y + 6);
            parent.Controls.Add(lbl);

            input.Location = new Point(x + 95, y);
            input.Width = width;
            parent.Controls.Add(input);
        }

        // ============================================================
        //  LOAD DỮ LIỆU
        // ============================================================
        private void LoadAll()
        {
            LoadComboLoai();
            LoadGridMon();
            LoadGridLoai();
        }

        private static string EscLike(string s)
        {
            s = s.Replace("'", "''");
            var sb = new System.Text.StringBuilder();
            foreach (char c in s)
            {
                if (c == '%' || c == '*' || c == '[' || c == ']') sb.Append('[').Append(c).Append(']');
                else sb.Append(c);
            }
            return sb.ToString();
        }

        private void LoadGridMon()
        {
            _dangLoadMon = true;
            try
            {
                // Lấy toàn bộ món, rồi lọc theo tên món HOẶC loại món
                DataView view = _monBUS.Search("").DefaultView;
                string kw = _txtTimKiemMon.Text.Trim();
                view.RowFilter = string.IsNullOrEmpty(kw)
                    ? ""
                    : $"TenMon LIKE '%{EscLike(kw)}%' OR TenLoai LIKE '%{EscLike(kw)}%'";
                _gridMon.DataSource = view;

                HideCol(_gridMon, "MaMon", "MaLoai", "HinhAnh");

                SetCol(_gridMon, "TenMon", "Tên món", 22);
                SetCol(_gridMon, "TenLoai", "Loại món", 17);
                SetCol(_gridMon, "Gia", "Giá bán", 10);
                SetCol(_gridMon, "GiaNhap", "Giá nhập", 10);   // THÊM MỚI
                SetCol(_gridMon, "TonKho", "Tồn kho", 9);
                SetCol(_gridMon, "SoLuongTon", "Tồn kho", 9);
                SetCol(_gridMon, "DonViTinh", "ĐVT", 8);
                SetCol(_gridMon, "TrangThai", "Còn bán", 9);
                SetCol(_gridMon, "MoTa", "Mô tả", 30);   // THÊM MỚI

                // Format tiền cho cả giá bán và giá nhập
                foreach (var c in new[] { "Gia", "GiaNhap" })
                {
                    if (_gridMon.Columns.Contains(c))
                    {
                        _gridMon.Columns[c]!.DefaultCellStyle.Format = "N0";
                        _gridMon.Columns[c]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
                //HideCol(_gridMon, "MaMon", "MaLoai", "HinhAnh");
                //SetCol(_gridMon, "TenMon", "Tên món", 25);
                //SetCol(_gridMon, "TenLoai", "Loại món", 18);
                //SetCol(_gridMon, "Gia", "Giá", 15);
                //SetCol(_gridMon, "DonViTinh", "ĐVT", 10);
                //SetCol(_gridMon, "TonKho", "Tồn kho", 10);
                //SetCol(_gridMon, "SoLuongTon", "Tồn kho", 10);
                //SetCol(_gridMon, "TrangThai", "Còn bán", 10);

                if (_gridMon.Columns.Contains("Gia"))
                    _gridMon.Columns["Gia"]!.DefaultCellStyle.Format = "N0";

                _gridMon.ClearSelection();
                _gridMon.CurrentCell = null;
            }
            finally { _dangLoadMon = false; }
        }

        private void LoadGridLoai()
        {
            _dangLoadLoai = true;
            try
            {
                _gridLoai.DataSource = _loaiMonBUS.GetAll();

                HideCol(_gridLoai, "MaLoai");
                SetCol(_gridLoai, "TenLoai", "Tên loại", 35);
                SetCol(_gridLoai, "MoTa", "Mô tả", 65);

                _gridLoai.ClearSelection();
                _gridLoai.CurrentCell = null;
            }
            finally { _dangLoadLoai = false; }
        }

        private void LoadComboLoai()
        {
            var dt = _loaiMonBUS.GetAll();
            _cboLoaiMon.DataSource = dt;
            _cboLoaiMon.DisplayMember = "TenLoai";
            _cboLoaiMon.ValueMember = "MaLoai";
            if (_cboLoaiMon.Items.Count > 0) _cboLoaiMon.SelectedIndex = 0;
        }

        private static void HideCol(DataGridView grid, params string[] cols)
        {
            foreach (var c in cols)
                if (grid.Columns.Contains(c)) grid.Columns[c]!.Visible = false;
        }

        private static void SetCol(DataGridView grid, string col, string header, int weight)
        {
            if (!grid.Columns.Contains(col)) return;
            grid.Columns[col]!.HeaderText = header;
            grid.Columns[col]!.FillWeight = weight;
        }

        // ============================================================
        //  CHỌN DÒNG
        // ============================================================

        private void ChonDongMon()
        {
            if (_dangLoadMon || _gridMon.CurrentRow == null) return;
            var r = _gridMon.CurrentRow;

            _maMonDangChon = GetInt(r, "MaMon");
            _txtTenMon.Text = GetString(r, "TenMon");
            _txtGia.Text = r.Cells["Gia"].Value == null || r.Cells["Gia"].Value == DBNull.Value
                                    ? "" : Convert.ToDecimal(r.Cells["Gia"].Value).ToString("0");
            _txtDvt.Text = GetString(r, "DonViTinh");

            // --- THÊM 3 DÒNG NÀY ---
            _txtGiaNhap.Text = r.Cells["GiaNhap"].Value == null || r.Cells["GiaNhap"].Value == DBNull.Value
                                    ? "" : Convert.ToDecimal(r.Cells["GiaNhap"].Value).ToString("0");
            _txtTonKho.Text = GetString(r, "SoLuongTon");
            _txtMoTaMon.Text = GetString(r, "MoTa");

            int maLoai = GetInt(r, "MaLoai");
            if (_cboLoaiMon.Items.Count > 0 && maLoai > 0)
                _cboLoaiMon.SelectedValue = maLoai;

            if (r.Cells["TrangThai"].Value != null && r.Cells["TrangThai"].Value != DBNull.Value)
                _chkConBan.Checked = Convert.ToBoolean(r.Cells["TrangThai"].EditedFormattedValue); // Đã sửa lỗi CheckBox
        }
        //private void ChonDongMon()
        //{
        //    if (_dangLoadMon || _gridMon.CurrentRow == null) return;
        //    var r = _gridMon.CurrentRow;

        //    _maMonDangChon = GetInt(r, "MaMon");
        //    _txtTenMon.Text = GetString(r, "TenMon");
        //    _txtGia.Text = r.Cells["Gia"].Value == null || r.Cells["Gia"].Value == DBNull.Value
        //                            ? "" : Convert.ToDecimal(r.Cells["Gia"].Value).ToString("0");
        //    _txtDvt.Text = GetString(r, "DonViTinh");

        //    int maLoai = GetInt(r, "MaLoai");
        //    if (_cboLoaiMon.Items.Count > 0 && maLoai > 0)
        //        _cboLoaiMon.SelectedValue = maLoai;

        //    if (r.Cells["TrangThai"].Value != null && r.Cells["TrangThai"].Value != DBNull.Value)
        //        _chkConBan.Checked = Convert.ToBoolean(r.Cells["TrangThai"].EditedFormattedValue);
        //}

        private void ChonDongLoai()
        {
            if (_dangLoadLoai || _gridLoai.CurrentRow == null) return;
            var r = _gridLoai.CurrentRow;

            _maLoaiDangChon = GetInt(r, "MaLoai");
            _txtTenLoai.Text = GetString(r, "TenLoai");
            _txtMoTa.Text = GetString(r, "MoTa");
        }

        // ============================================================
        //  CRUD MÓN
        // ============================================================
        private void ThemMon()
        {
            if (!ThuThapMon(out MonDTO? dto)) return;

            var (ok, msg) = _monBUS.Insert(dto!);
            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) { LoadGridMon(); LamMoiMon(); }
        }

        private void SuaMon()
        {
            if (_maMonDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn món cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!ThuThapMon(out MonDTO? dto)) return;

            dto!.MaMon = _maMonDangChon;
            var (ok, msg) = _monBUS.Update(dto);
            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                int ma = _maMonDangChon;
                LoadGridMon();
                SelectRowByMa(_gridMon, "MaMon", ma);
            }
        }

        private void XoaMon()
        {
            if (_maMonDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cf = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa món \"{_txtTenMon.Text}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cf != DialogResult.Yes) return;

            var (ok, msg) = _monBUS.Xoa(_maMonDangChon);
            MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) { LoadGridMon(); LamMoiMon(); }
        }

        private void LamMoiMon()
        {
            _dangLoadMon = true;
            try
            {
                _maMonDangChon = 0;
                _txtTenMon.Clear();
                _txtGia.Clear();
                _txtDvt.Clear();

                // --- THÊM 3 DÒNG NÀY ---
                _txtGiaNhap.Clear();
                _txtTonKho.Clear();
                _txtMoTaMon.Clear();

                if (_cboLoaiMon.Items.Count > 0) _cboLoaiMon.SelectedIndex = 0;
                _chkConBan.Checked = true;
                _gridMon.ClearSelection();
                _gridMon.CurrentCell = null;
            }
            finally { _dangLoadMon = false; }
            _txtTimKiemMon.Clear();
            _txtTenMon.Focus();
        }
        //private void LamMoiMon()
        //{
        //    _dangLoadMon = true;
        //    try
        //    {
        //        _maMonDangChon = 0;
        //        _txtTenMon.Clear();
        //        _txtGia.Clear();
        //        _txtDvt.Clear();
        //        if (_cboLoaiMon.Items.Count > 0) _cboLoaiMon.SelectedIndex = 0;
        //        _chkConBan.Checked = true;
        //        _gridMon.ClearSelection();
        //        _gridMon.CurrentCell = null;
        //    }
        //    finally { _dangLoadMon = false; }
        //    _txtTenMon.Focus();
        //}

        private bool ThuThapMon(out MonDTO? dto)
        {
            dto = null;

            if (_cboLoaiMon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại món.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(_txtGia.Text.Trim(), out decimal gia) || gia < 0)
            {
                MessageBox.Show("Giá phải là số không âm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Parse thêm Giá nhập và Tồn kho
            decimal.TryParse(_txtGiaNhap.Text.Trim(), out decimal giaNhap);
            int.TryParse(_txtTonKho.Text.Trim(), out int tonKho);

            if (giaNhap < 0 || tonKho < 0)
            {
                MessageBox.Show("Giá nhập và Tồn kho không được là số âm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            dto = new MonDTO
            {
                TenMon = _txtTenMon.Text.Trim(),
                MaLoai = Convert.ToInt32(_cboLoaiMon.SelectedValue),
                Gia = gia,
                GiaNhap = giaNhap,       // Gán giá trị mới
                SoLuongTon = tonKho,     // Gán giá trị mới
                MoTa = _txtMoTaMon.Text.Trim(), // Gán giá trị mới
                DonViTinh = _txtDvt.Text.Trim(),
                TrangThai = _chkConBan.Checked
            };
            return true;
        }

        //private bool ThuThapMon(out MonDTO? dto)
        //{
        //    dto = null;

        //    if (_cboLoaiMon.SelectedValue == null)
        //    {
        //        MessageBox.Show("Vui lòng chọn loại món.", "Thông báo",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return false;
        //    }

        //    if (!decimal.TryParse(_txtGia.Text.Trim(), out decimal gia) || gia < 0)
        //    {
        //        MessageBox.Show("Giá phải là số không âm.", "Thông báo",
        //            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return false;
        //    }

        //    dto = new MonDTO
        //    {
        //        TenMon = _txtTenMon.Text.Trim(),
        //        MaLoai = Convert.ToInt32(_cboLoaiMon.SelectedValue),
        //        Gia = gia,
        //        DonViTinh = _txtDvt.Text.Trim(),
        //        TrangThai = _chkConBan.Checked
        //    };
        //    return true;
        //}

        // ============================================================
        //  CRUD LOẠI MÓN
        // ============================================================
        private void ThemLoai()
        {
            var dto = new LoaiMonDTO { TenLoai = _txtTenLoai.Text.Trim() };
            var (ok, msg) = _loaiMonBUS.Insert(dto);
            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) { LoadGridLoai(); LoadComboLoai(); LamMoiLoai(); }
        }

        private void SuaLoai()
        {
            if (_maLoaiDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại món cần sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dto = new LoaiMonDTO
            {
                MaLoai = _maLoaiDangChon,
                TenLoai = _txtTenLoai.Text.Trim()
            };
            // Nếu DTO đã có MoTa: dto.MoTa = _txtMoTa.Text.Trim();

            var (ok, msg) = _loaiMonBUS.Update(dto);
            MessageBox.Show(msg, ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                int ma = _maLoaiDangChon;
                LoadGridLoai();
                LoadComboLoai();
                LoadGridMon();      // TenLoai hiển thị trên tab Món
                SelectRowByMa(_gridLoai, "MaLoai", ma);
            }
        }

        private void XoaLoai()
        {
            if (_maLoaiDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn loại món cần xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var cf = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa loại \"{_txtTenLoai.Text}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cf != DialogResult.Yes) return;

            var (ok, msg) = _loaiMonBUS.Xoa(_maLoaiDangChon);
            MessageBox.Show(msg, ok ? "Thành công" : "Cảnh báo",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) { LoadGridLoai(); LoadComboLoai(); LamMoiLoai(); }
        }

        private void LamMoiLoai()
        {
            _dangLoadLoai = true;
            try
            {
                _maLoaiDangChon = 0;
                _txtTenLoai.Clear();
                _txtMoTa.Clear();
                _gridLoai.ClearSelection();
                _gridLoai.CurrentCell = null;
            }
            finally { _dangLoadLoai = false; }
            _txtTenLoai.Focus();
        }

        // ============================================================
        //  HELPERS
        // ============================================================
        private static string GetString(DataGridViewRow row, string col) =>
            row.Cells[col]?.Value == null || row.Cells[col].Value == DBNull.Value
                ? string.Empty
                : row.Cells[col].Value.ToString()!;

        private static int GetInt(DataGridViewRow row, string col) =>
            row.Cells[col]?.Value == null || row.Cells[col].Value == DBNull.Value
                ? 0
                : Convert.ToInt32(row.Cells[col].Value);

        private static void SelectRowByMa(DataGridView grid, string col, int ma)
        {
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (row.Cells[col].Value != null &&
                    Convert.ToInt32(row.Cells[col].Value) == ma)
                {
                    row.Selected = true;

                    // Tìm ô đầu tiên đang hiển thị (không bị ẩn) để đặt con trỏ
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Visible)
                        {
                            grid.CurrentCell = cell;
                            break;
                        }
                    }
                    return;
                }
            }
        }
    }
}