using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmKhachHang : Form
    {
        private readonly KhachHangBUS _bus = new KhachHangBUS();
        private readonly TextBox _tim = new TextBox { Width = 220, PlaceholderText = "Tên hoặc số điện thoại", MaxLength = 100 };
        private readonly DataGridView _bang = TaoBang();
        private readonly bool _chon;
        public int? MaKhachDaChon { get; private set; }
        public string TenKhachDaChon { get; private set; }

        public frmKhachHang(bool chon = false)
        {
            _chon = chon;
            Text = chon ? "Chọn khách hàng" : "Khách hàng";
            ClientSize = new Size(760, 460);
            StartPosition = FormStartPosition.CenterParent;
            var thanh = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
            thanh.Controls.Add(_tim);
            Nut(thanh, "Tìm", Tai);
            Nut(thanh, "Thêm khách", () => Sua(null));
            Nut(thanh, "Sửa", () => { if (DangChon() is DataRowView dong) Sua(dong); });
            Nut(thanh, "Lịch sử mua", XemLichSu);
            if (chon)
            {
                Nut(thanh, "Chọn", Chon);
                _bang.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Chon(); };
            }
            else if (Session.IsQuanLy)
            {
                Nut(thanh, "Xóa", Xoa);
            }
            _tim.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ThucHien(Tai); }
            };
            Controls.Add(_bang);
            Controls.Add(thanh);
            Load += (_, _) => ThucHien(Tai);
        }

        private void Tai()
        {
            _bang.DataSource = _bus.Tim(_tim.Text, _chon);
            _bang.Columns["MaKH"].Visible = false;
            _bang.Columns["TenKH"].HeaderText = "Tên khách";
            _bang.Columns["SoDienThoai"].HeaderText = "Điện thoại";
            _bang.Columns["DiaChi"].HeaderText = "Địa chỉ";
            _bang.Columns["DiemTichLuy"].HeaderText = "Điểm";
            _bang.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private DataRowView DangChon() => _bang.CurrentRow?.DataBoundItem as DataRowView;

        private void Chon()
        {
            if (DangChon() is not DataRowView dong) return;
            MaKhachDaChon = (int)dong["MaKH"];
            TenKhachDaChon = (string)dong["TenKH"];
            DialogResult = DialogResult.OK;
        }

        private void Sua(DataRowView dong)
        {
            using var form = new Form
            {
                Text = dong == null ? "Thêm khách hàng" : "Sửa khách hàng",
                StartPosition = FormStartPosition.CenterParent, AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(375, 0)
            };
            var layout = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(12) };
            TextBox ten = O(layout, "Tên khách", dong?["TenKH"], 100);
            TextBox sdt = O(layout, "Số điện thoại", dong?["SoDienThoai"], 25);
            TextBox diaChi = O(layout, "Địa chỉ", dong?["DiaChi"], 200);
            var active = new CheckBox { Text = "Đang hoạt động", AutoSize = true,
                Checked = dong == null || Convert.ToString(dong["TrangThai"]) == "Đang hoạt động" };
            layout.Controls.Add(active);
            var luu = new Button { Text = "Lưu", AutoSize = true };
            luu.Click += (_, _) => ThucHien(() =>
            {
                int ma = _bus.Luu(new KhachHangDTO(dong == null ? 0 : (int)dong["MaKH"],
                    ten.Text, sdt.Text, diaChi.Text, active.Checked));
                if (_chon && active.Checked)
                {
                    MaKhachDaChon = ma;
                    TenKhachDaChon = ten.Text.Trim();
                }
                form.DialogResult = DialogResult.OK;
            });
            layout.Controls.Add(luu);
            form.AcceptButton = luu;
            form.Controls.Add(layout);
            if (form.ShowDialog(this) != DialogResult.OK) return;
            if (_chon && MaKhachDaChon.HasValue) DialogResult = DialogResult.OK;
            else Tai();
        }

        private void Xoa()
        {
            if (!Session.IsQuanLy || DangChon() is not DataRowView dong) return;
            if (MessageBox.Show(this, "Xóa hồ sơ khách đã chọn?", "Khách hàng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _bus.Xoa((int)dong["MaKH"], Session.IsQuanLy);
            Tai();
        }

        private void XemLichSu()
        {
            if (DangChon() is not DataRowView dong) return;
            using var form = new Form { Text = $"Lịch sử mua · {dong["TenKH"]}",
                StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(660, 350) };
            var bang = TaoBang();
            form.Controls.Add(bang);
            bang.DataSource = _bus.LichSu((int)dong["MaKH"]);
            form.ShowDialog(this);
        }

        private static TextBox O(TableLayoutPanel layout, string nhan, object value, int max)
        {
            layout.Controls.Add(new Label { Text = nhan, AutoSize = true });
            var o = new TextBox { Width = 300, MaxLength = max, Text = Convert.ToString(value) ?? "" };
            layout.Controls.Add(o);
            return o;
        }

        private void Nut(Control container, string text, Action action)
        {
            var nut = new Button { Text = text, AutoSize = true };
            nut.Click += (_, _) => ThucHien(action);
            container.Controls.Add(nut);
        }

        private void ThucHien(Action action)
        {
            try { action(); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message, Text); }
            catch (SqlException) { MessageBox.Show(this, "SQL Server chưa xử lý được yêu cầu.", Text); }
        }

        private static DataGridView TaoBang() => new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
    }
}
