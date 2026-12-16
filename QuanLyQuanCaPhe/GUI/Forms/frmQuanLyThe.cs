using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmQuanLyThe : Form
    {
        private static void DatTieuDe(DataGridView grid, string tenCot, string tieuDe)
        {
            if (grid.Columns.Contains(tenCot))
                grid.Columns[tenCot].HeaderText = tieuDe;
        }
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
        private readonly TheBUS _theBus = new();
        private readonly BanBUS _banBus = new();

        private readonly KhuVucBUS _khuVucBus = new();

        private TabControl _tabs;

        // --- Tab Thẻ ---
        private DataGridView _gridThe;
        private TextBox _txtSoThe, _txtGhiChuThe;
        private ComboBox _cboTrangThaiThe;
        private Button _btnThemThe, _btnSuaThe, _btnXoaThe, _btnGanThe, _btnThuHoiThe;
        private int _selectedMaThe = -1;

        // --- Tab Bàn ---
        private DataGridView _gridBan;
        private TextBox _txtTenBan, _txtSoCho;
        private ComboBox _cboKhuVucBan, _cboTrangThaiBan;   // ĐÚNG
        private Button _btnThemBan, _btnSuaBan, _btnXoaBan;
        private int _selectedMaBan = -1;

        // --- Tab Khu Vực ---
        private DataGridView _gridKhuVuc;
        private TextBox _txtTenKhuVuc, _txtMoTaKhuVuc;
        private Button _btnThemKV, _btnSuaKV, _btnXoaKV;
        private int _selectedMaKV = -1;

        public frmQuanLyThe()
        {
            Text = "Quản lý Thẻ số, Bàn & Khu vực";
            BuildUi();
            LoadAllData();
        }

        // Hàm phụ trợ tạo Label có tọa độ
        private Label CreateLabel(string text, int x, int y)
        {
            var lbl = Theme.CreateFieldLabel(text);
            lbl.Location = new Point(x, y);
            return lbl;
        }

        private void BuildUi()
        {
            _tabs = new TabControl { Dock = DockStyle.Fill, Font = Theme.Font(11f) };
            var tabThe = new TabPage("Thẻ số");
            var tabBan = new TabPage("Bàn");
            var tabKhuVuc = new TabPage("Khu vực");

            BuildTabThe(tabThe);
            BuildTabBan(tabBan);
            BuildTabKhuVuc(tabKhuVuc);

            _tabs.TabPages.AddRange(new[] { tabThe, tabBan, tabKhuVuc });
            Controls.Add(_tabs);
        }

        // ==========================================
        // TAB 1: THẺ SỐ
        // ==========================================
        private void BuildTabThe(TabPage tab)
        {
            var pnlInput = Theme.CreateCard(); pnlInput.Dock = DockStyle.Top; pnlInput.Height = 120;

            _txtSoThe = Theme.CreateTextBox(); _txtSoThe.Location = new Point(20, 20); _txtSoThe.Width = 120;
            ChiNhapSo(_txtSoThe, 5);
            _txtGhiChuThe = Theme.CreateTextBox(); _txtGhiChuThe.Location = new Point(160, 20); _txtGhiChuThe.Width = 250;
            _cboTrangThaiThe = new ComboBox { Location = new Point(430, 20), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboTrangThaiThe.Items.AddRange(new object[] { "Ở quầy", "Đang sử dụng" }); _cboTrangThaiThe.SelectedIndex = 0;

            _btnThemThe = Theme.CreateButton("Thêm", true); _btnThemThe.Location = new Point(20, 60); _btnThemThe.Click += BtnThemThe_Click;
            _btnSuaThe = Theme.CreateButton("Sửa", false); _btnSuaThe.Location = new Point(120, 60); _btnSuaThe.Click += BtnSuaThe_Click;
            _btnXoaThe = Theme.CreateButton("Xóa", false); _btnXoaThe.Location = new Point(220, 60); _btnXoaThe.Click += BtnXoaThe_Click;
            _btnGanThe = Theme.CreateButton("Gán thẻ cho bàn", false); _btnGanThe.Location = new Point(320, 60); _btnGanThe.Width = 140; _btnGanThe.Click += BtnGanThe_Click;
            _btnThuHoiThe = Theme.CreateButton("Thu hồi thẻ", false); _btnThuHoiThe.Location = new Point(470, 60); _btnThuHoiThe.Width = 120; _btnThuHoiThe.Click += BtnThuHoiThe_Click;

            pnlInput.Controls.AddRange(new Control[] {
                CreateLabel("Số thẻ", 20, 0), _txtSoThe,
                CreateLabel("Ghi chú", 160, 0), _txtGhiChuThe,
                CreateLabel("Trạng thái", 430, 0), _cboTrangThaiThe,
                _btnThemThe, _btnSuaThe, _btnXoaThe, _btnGanThe, _btnThuHoiThe
            });

            _gridThe = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_gridThe);
            _gridThe.CellClick += (s, e) => { if (e.RowIndex >= 0) ChonThe(_gridThe.Rows[e.RowIndex]); };

            tab.Controls.Add(_gridThe);
            tab.Controls.Add(pnlInput);
        }

        private void LoadThe()
        {
            _gridThe.DataSource = _theBus.GetAll();
            if (_gridThe.Columns["MaThe"] != null) _gridThe.Columns["MaThe"].Visible = false;
            if (_gridThe.Columns["MaBan"] != null) _gridThe.Columns["MaBan"].Visible = false;
            DatTieuDe(_gridThe, "SoThe", "Số thẻ");
            DatTieuDe(_gridThe, "TrangThai", "Trạng thái");
            DatTieuDe(_gridThe, "GhiChu", "Ghi chú");
            DatTieuDe(_gridThe, "TenBan", "Tên bàn");
            DatTieuDe(_gridThe, "TenKhuVuc", "Khu vực");
            _gridThe.ClearSelection();
            _selectedMaThe = -1;
            _txtSoThe.Clear(); _txtGhiChuThe.Clear(); _cboTrangThaiThe.SelectedIndex = 0;
        }

        private void ChonThe(DataGridViewRow row)
        {
            _selectedMaThe = Convert.ToInt32(row.Cells["MaThe"].Value);
            _txtSoThe.Text = row.Cells["SoThe"].Value?.ToString();
            _txtGhiChuThe.Text = row.Cells["GhiChu"].Value?.ToString();
            _cboTrangThaiThe.Text = row.Cells["TrangThai"].Value?.ToString();
        }

        private void BtnThemThe_Click(object sender, EventArgs e)
        {
            var dto = new TheDTO { SoThe = int.TryParse(_txtSoThe.Text, out int s) ? s : 0, GhiChu = _txtGhiChuThe.Text, TrangThai = _cboTrangThaiThe.Text };
            var res = _theBus.Them(dto);
            MessageBox.Show(res.Msg, "Thông báo", MessageBoxButtons.OK, res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (res.Ok) LoadThe();
        }

        private void BtnSuaThe_Click(object sender, EventArgs e)
        {
            if (_selectedMaThe == -1) return;
            var dto = new TheDTO { MaThe = _selectedMaThe, SoThe = int.TryParse(_txtSoThe.Text, out int s) ? s : 0, GhiChu = _txtGhiChuThe.Text, TrangThai = _cboTrangThaiThe.Text };
            var res = _theBus.Sua(dto);
            MessageBox.Show(res.Msg, "Thông báo", MessageBoxButtons.OK, res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (res.Ok) LoadThe();
        }

        private void BtnXoaThe_Click(object sender, EventArgs e)
        {
            if (_selectedMaThe == -1) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa thẻ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = _theBus.Xoa(_selectedMaThe);
                MessageBox.Show(res.Msg, "Thông báo", MessageBoxButtons.OK, res.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (res.Ok) LoadAllData();   // trước đây là LoadThe();
            }
        }

        private void BtnGanThe_Click(object sender, EventArgs e)
        {
            if (_selectedMaThe == -1) { MessageBox.Show("Vui lòng chọn thẻ!"); return; }
            if (_cboTrangThaiThe.Text == "Đang sử dụng") { MessageBox.Show("Thẻ này đang được sử dụng!"); return; }

            using var f = new Form { Text = "Chọn bàn", Size = new Size(300, 150), StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false };
            var cboBan = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList };
            cboBan.DataSource = _banBus.GetBanTrong(); cboBan.DisplayMember = "TenBan"; cboBan.ValueMember = "MaBan";
            var btnOk = Theme.CreateButton("Xác nhận", true); btnOk.Dock = DockStyle.Bottom; btnOk.Height = 40;

            btnOk.Click += (s, ev) => {
                if (cboBan.SelectedValue == null) return;
                var res = _theBus.GanTheChoBan(_selectedMaThe, (int)cboBan.SelectedValue);
                MessageBox.Show(res.Msg);
                if (res.Ok) { f.DialogResult = DialogResult.OK; f.Close(); }
            };

            f.Controls.Add(btnOk); f.Controls.Add(cboBan);
            if (f.ShowDialog() == DialogResult.OK) LoadAllData();
        }

        private void BtnThuHoiThe_Click(object sender, EventArgs e)
        {
            if (_selectedMaThe == -1) return;
            var res = _theBus.ThuHoiThe(_selectedMaThe);
            MessageBox.Show(res.Msg);
            if (res.Ok) LoadAllData();
        }

        // ==========================================
        // TAB 2: BÀN
        // ==========================================
        private void BuildTabBan(TabPage tab)
        {
            var pnlInput = Theme.CreateCard(); pnlInput.Dock = DockStyle.Top; pnlInput.Height = 120;

            _txtTenBan = Theme.CreateTextBox(); _txtTenBan.Location = new Point(20, 20); _txtTenBan.Width = 150;
            
            _txtSoCho = Theme.CreateTextBox(); _txtSoCho.Location = new Point(190, 20); _txtSoCho.Width = 80;
            ChiNhapSo(_txtSoCho, 3);
            _cboKhuVucBan = new ComboBox { Location = new Point(290, 20), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboTrangThaiBan = new ComboBox { Location = new Point(510, 20), Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboTrangThaiBan.Items.AddRange(new object[] { "Trống", "Đang sử dụng", "Đã đặt" });
            _cboTrangThaiBan.SelectedIndex = 0;

            _btnThemBan = Theme.CreateButton("Thêm", true); _btnThemBan.Location = new Point(20, 60); _btnThemBan.Click += BtnThemBan_Click;
            _btnSuaBan = Theme.CreateButton("Sửa", false); _btnSuaBan.Location = new Point(120, 60); _btnSuaBan.Click += BtnSuaBan_Click;
            _btnXoaBan = Theme.CreateButton("Xóa", false); _btnXoaBan.Location = new Point(220, 60); _btnXoaBan.Click += BtnXoaBan_Click;

            pnlInput.Controls.AddRange(new Control[] {
                CreateLabel("Tên bàn", 20, 0), _txtTenBan,
                CreateLabel("Số chỗ", 190, 0), _txtSoCho,
                CreateLabel("Khu vực", 290, 0), _cboKhuVucBan,
                CreateLabel("Trạng thái", 510, 0), _cboTrangThaiBan,   // THÊM
                _btnThemBan, _btnSuaBan, _btnXoaBan
            });

            _gridBan = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_gridBan);
            _gridBan.CellClick += (s, e) => { if (e.RowIndex >= 0) ChonBan(_gridBan.Rows[e.RowIndex]); };

            tab.Controls.Add(_gridBan);
            tab.Controls.Add(pnlInput);
        }

        private void LoadBan()
        {
            _cboKhuVucBan.DataSource = _khuVucBus.GetAll();
            _cboKhuVucBan.DisplayMember = "TenKhuVuc";
            _cboKhuVucBan.ValueMember = "MaKhuVuc";

            _gridBan.DataSource = _banBus.GetAll();
            if (_gridBan.Columns["MaBan"] != null) _gridBan.Columns["MaBan"].Visible = false;
            if (_gridBan.Columns["MaKhuVuc"] != null) _gridBan.Columns["MaKhuVuc"].Visible = false;
            DatTieuDe(_gridBan, "TenBan", "Tên bàn");
            DatTieuDe(_gridBan, "SoCho", "Số chỗ");
            DatTieuDe(_gridBan, "TrangThai", "Trạng thái");
            DatTieuDe(_gridBan, "TenKhuVuc", "Khu vực");
            _gridBan.ClearSelection();
            _selectedMaBan = -1;
            _txtTenBan.Clear(); _txtSoCho.Clear(); _cboTrangThaiBan.SelectedIndex = 0;
        }

        private void ChonBan(DataGridViewRow row)
        {
            _selectedMaBan = Convert.ToInt32(row.Cells["MaBan"].Value);
            _txtTenBan.Text = row.Cells["TenBan"].Value?.ToString();

            // Chỉ lấy dữ liệu nếu cột SoCho tồn tại
            if (row.Cells["SoCho"] != null)
                _txtSoCho.Text = row.Cells["SoCho"].Value?.ToString();

            _cboKhuVucBan.SelectedValue = row.Cells["MaKhuVuc"].Value;
            if (_gridBan.Columns.Contains("TrangThai"))
            {
                string tt = row.Cells["TrangThai"].Value?.ToString();
                int idx = _cboTrangThaiBan.Items.IndexOf(tt);
                _cboTrangThaiBan.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void BtnThemBan_Click(object sender, EventArgs e)
        {
            if (_cboKhuVucBan.SelectedValue == null) { MessageBox.Show("Chưa có khu vực!"); return; }

            var dto = new BanDTO
            {
                TenBan = _txtTenBan.Text,
                SoCho = int.TryParse(_txtSoCho.Text, out int sc) ? sc : 0,
                MaKhuVuc = (int)_cboKhuVucBan.SelectedValue,
                TrangThai = _cboTrangThaiBan.Text
            };

            var res = _banBus.Them(dto);
            MessageBox.Show(res.Msg);
            if (res.Ok) LoadBan();
        }

        private void BtnSuaBan_Click(object sender, EventArgs e)
        {
            if (_selectedMaBan == -1) return;

            var dto = new BanDTO
            {
                MaBan = _selectedMaBan,
                TenBan = _txtTenBan.Text,
                SoCho = int.TryParse(_txtSoCho.Text, out int sc) ? sc : 0,
                MaKhuVuc = (int)_cboKhuVucBan.SelectedValue,
                TrangThai = _cboTrangThaiBan.Text
            };

            var res = _banBus.Sua(dto);
            MessageBox.Show(res.Msg);
            if (res.Ok) LoadBan();
        }
        //private void BtnThemBan_Click(object sender, EventArgs e)
        //{
        //    if (_cboKhuVucBan.SelectedValue == null) { MessageBox.Show("Chưa có khu vực!"); return; }
        //    var dto = new BanDTO { TenBan = _txtTenBan.Text, SoCho = int.TryParse(_txtSoCho.Text, out int sc) ? sc : 0, MaKhuVuc = (int)_cboKhuVucBan.SelectedValue };
        //    var res = _banBus.Them(dto);
        //    var dto = new BanDTO { ..., MaKhuVuc = (int)_cboKhuVucBan.SelectedValue, TrangThai = _cboTrangThaiBan.Text };
        //    MessageBox.Show(res.Msg);
        //    if (res.Ok) LoadBan();
        //}

        //private void BtnSuaBan_Click(object sender, EventArgs e)
        //{
        //    if (_selectedMaBan == -1) return;
        //    var dto = new BanDTO { MaBan = _selectedMaBan, TenBan = _txtTenBan.Text, SoCho = int.TryParse(_txtSoCho.Text, out int sc) ? sc : 0, MaKhuVuc = (int)_cboKhuVucBan.SelectedValue };
        //    var res = _banBus.Sua(dto);
        //    var dto = new BanDTO { ..., MaKhuVuc = (int)_cboKhuVucBan.SelectedValue, TrangThai = _cboTrangThaiBan.Text };
        //    MessageBox.Show(res.Msg);
        //    if (res.Ok) LoadBan();
        //}

        private void BtnXoaBan_Click(object sender, EventArgs e)
        {
            if (_selectedMaBan == -1) return;
            if (MessageBox.Show("Xóa bàn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var res = _banBus.Xoa(_selectedMaBan);
                MessageBox.Show(res.Msg);
                if (res.Ok) LoadBan();
            }
        }

        // ==========================================
        // TAB 3: KHU VỰC
        // ==========================================
        private void BuildTabKhuVuc(TabPage tab)
        {
            var pnlInput = Theme.CreateCard(); pnlInput.Dock = DockStyle.Top; pnlInput.Height = 120;

            _txtTenKhuVuc = Theme.CreateTextBox(); _txtTenKhuVuc.Location = new Point(20, 20); _txtTenKhuVuc.Width = 200;
            _txtMoTaKhuVuc = Theme.CreateTextBox(); _txtMoTaKhuVuc.Location = new Point(240, 20); _txtMoTaKhuVuc.Width = 300;

            _btnThemKV = Theme.CreateButton("Thêm", true); _btnThemKV.Location = new Point(20, 60); _btnThemKV.Click += BtnThemKV_Click;
            _btnSuaKV = Theme.CreateButton("Sửa", false); _btnSuaKV.Location = new Point(120, 60); _btnSuaKV.Click += BtnSuaKV_Click;
            _btnXoaKV = Theme.CreateButton("Xóa", false); _btnXoaKV.Location = new Point(220, 60); _btnXoaKV.Click += BtnXoaKV_Click;

            pnlInput.Controls.AddRange(new Control[] {
                CreateLabel("Tên khu vực", 20, 0), _txtTenKhuVuc,
                CreateLabel("Mô tả", 240, 0), _txtMoTaKhuVuc,
                _btnThemKV, _btnSuaKV, _btnXoaKV
            });

            _gridKhuVuc = new DataGridView { Dock = DockStyle.Fill };
            Theme.StyleGrid(_gridKhuVuc);
            _gridKhuVuc.CellClick += (s, e) => { if (e.RowIndex >= 0) ChonKhuVuc(_gridKhuVuc.Rows[e.RowIndex]); };

            tab.Controls.Add(_gridKhuVuc);
            tab.Controls.Add(pnlInput);
        }

        private void LoadKhuVuc()
        {
            _gridKhuVuc.DataSource = _khuVucBus.GetAll();
            if (_gridKhuVuc.Columns["MaKhuVuc"] != null) _gridKhuVuc.Columns["MaKhuVuc"].Visible = false;
            DatTieuDe(_gridKhuVuc, "TenKhuVuc", "Tên khu vực");
            DatTieuDe(_gridKhuVuc, "MoTa", "Mô tả");
            _gridKhuVuc.ClearSelection();
            _selectedMaKV = -1;
            _txtTenKhuVuc.Clear(); _txtMoTaKhuVuc.Clear();
        }

        private void ChonKhuVuc(DataGridViewRow row)
        {
            _selectedMaKV = Convert.ToInt32(row.Cells["MaKhuVuc"].Value);
            _txtTenKhuVuc.Text = row.Cells["TenKhuVuc"].Value?.ToString();

            // Thêm kiểm tra an toàn: Nếu cột MoTa có tồn tại thì mới lấy dữ liệu
            if (row.Cells["MoTa"] != null)
                _txtMoTaKhuVuc.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private void BtnThemKV_Click(object sender, EventArgs e)
        {
            var dto = new KhuVucDTO { TenKhuVuc = _txtTenKhuVuc.Text, MoTa = _txtMoTaKhuVuc.Text };
            var res = _khuVucBus.Them(dto);
            MessageBox.Show(res.Msg);
            if (res.Ok) { LoadKhuVuc(); LoadBan(); }
        }

        private void BtnSuaKV_Click(object sender, EventArgs e)
        {
            if (_selectedMaKV == -1) return;
            var dto = new KhuVucDTO { MaKhuVuc = _selectedMaKV, TenKhuVuc = _txtTenKhuVuc.Text, MoTa = _txtMoTaKhuVuc.Text };
            var res = _khuVucBus.Sua(dto);
            MessageBox.Show(res.Msg);
            if (res.Ok) { LoadKhuVuc(); LoadBan(); }
        }

        private void BtnXoaKV_Click(object sender, EventArgs e)
        {
            if (_selectedMaKV == -1) return;
            if (MessageBox.Show("Xóa khu vực này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var res = _khuVucBus.Xoa(_selectedMaKV);
                MessageBox.Show(res.Msg);
                if (res.Ok) LoadKhuVuc();
            }
        }

        private void LoadAllData()
        {
            LoadThe();
            LoadBan();
            LoadKhuVuc();
        }
    }
}