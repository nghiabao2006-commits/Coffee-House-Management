using System;
using System.Data;
using System.Linq;
using System.Drawing.Printing;
using QuanLyQuanCaPhe.GUI.Printing;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmHoaDon : Form
    {
        private readonly HoaDonBUS _hoaDon = new HoaDonBUS();
        private readonly TextBox _oMaHoaDon = new TextBox
        {
            Width = 160,
            PlaceholderText = "Mã, thẻ, bàn, khách", MaxLength = 100
        };
        private readonly DateTimePicker _tu = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Width = 115 };
        private readonly DateTimePicker _den = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Width = 115 };
        private readonly ComboBox _tinhTrang = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 };
        private readonly DataGridView _bang = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };
        private readonly Label _trangThai = new Label { AutoSize = true };

        public frmHoaDon()
        {
            Text = "Hóa đơn";
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(16)
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var congCu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 8)
            };
            var tim = new Button { Text = "Tìm", AutoSize = true };
            var tatCa = new Button { Text = "Tải lại danh sách", AutoSize = true };
            tim.Click += (sender, args) => TaiDanhSach();
            tatCa.Click += (sender, args) =>
            {
                _oMaHoaDon.Clear();
                _tu.Checked = _den.Checked = false;
                _tinhTrang.SelectedIndex = 0;
                TaiDanhSach();
            };
            _oMaHoaDon.KeyDown += (sender, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.SuppressKeyPress = true;
                    TaiDanhSach();
                }
            };

            congCu.Controls.Add(_oMaHoaDon);
            congCu.Controls.Add(tim);
            congCu.Controls.Add(tatCa);
            var xemChiTiet = new Button { Text = "Xem chi tiết", AutoSize = true };
            xemChiTiet.Click += (sender, args) => XemChiTiet();
            congCu.Controls.Add(xemChiTiet);
            _tinhTrang.Items.AddRange(new object[] { "Mọi trạng thái", "Chưa thanh toán", "Đã thanh toán", "Đã hủy" });
            _tinhTrang.SelectedIndex = 0;
            congCu.Controls.Add(new Label { Text = "Từ", AutoSize = true });
            congCu.Controls.Add(_tu);
            congCu.Controls.Add(new Label { Text = "Đến", AutoSize = true });
            congCu.Controls.Add(_den);
            congCu.Controls.Add(_tinhTrang);
            var inDon = new Button { Text = "Xem bản in", AutoSize = true };
            inDon.Click += (_, _) => InDon();
            congCu.Controls.Add(inDon);
            if (Session.IsQuanLy)
            {
                var huy = new Button { Text = "Hủy đơn chờ", AutoSize = true };
                huy.Click += (_, _) => HuyDon();
                congCu.Controls.Add(huy);
            }

            ThemCot("MaHD", "Mã", 65);
            ThemCot("NgayLap", "Ngày lập", 145, "dd/MM/yyyy HH:mm");
            ThemCot("NgayThanhToan", "Thanh toán lúc", 145, "dd/MM/yyyy HH:mm");
            ThemCot("TenNV", "Nhân viên", 135);
            ThemCot("TenKH", "Khách hàng", 125);
            ThemCot("TheBan", "Thẻ · Bàn", 130);
            ThemCot("PhuongThucThanhToan", "Phương thức", 105);
            ThemCot("TrangThai", "Trạng thái", 120);
            ThemCot("ThanhTien", "Thành tiền (đ)", 120, "N0");

            layout.Controls.Add(congCu, 0, 0);
            layout.Controls.Add(_bang, 0, 1);
            layout.Controls.Add(_trangThai, 0, 2);
            Controls.Add(layout);

            Load += (sender, args) => TaiDanhSach();
        }

        private void ThemCot(string truong, string tieuDe, int rong, string dinhDang = null)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = truong,
                HeaderText = tieuDe,
                Width = rong
            };
            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
            }
            if (truong == "ThanhTien")
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            _bang.Columns.Add(cot);
        }

        private void XemChiTiet()
        {
            if (_bang.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                _trangThai.Text = "Chọn một hóa đơn để xem chi tiết.";
                return;
            }

            int maHoaDon = (int)dong["MaHD"];
            DataTable chiTiet;

            try
            {
                chiTiet = _hoaDon.LayChiTietHoaDon(Session.MaNV, maHoaDon, Session.IsQuanLy);
            }
            catch (SqlException)
            {
                _trangThai.Text = "Không tải được chi tiết hóa đơn. Kiểm tra kết nối SQL.";
                return;
            }
            catch (InvalidOperationException ex)
            {
                _trangThai.Text = ex.Message;
                return;
            }

            if (chiTiet.Rows.Count == 0)
            {
                _trangThai.Text = "Không tìm thấy dòng món của hóa đơn đã chọn.";
                return;
            }

            using var hopThoai = new Form
            {
                Text = $"Chi tiết hóa đơn #{maHoaDon}",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(660, 360),
                MinimumSize = new Size(480, 260),
                ShowInTaskbar = false,
                MinimizeBox = false
            };

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ColumnCount = 1,
                RowCount = 3
            };
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var bangChiTiet = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            ThemCotChiTiet(bangChiTiet, "TenMon", "Món", 42);
            ThemCotChiTiet(bangChiTiet, "SoLuong", "Số lượng", 14);
            ThemCotChiTiet(bangChiTiet, "DonGia", "Đơn giá (đ)", 20, true);
            ThemCotChiTiet(bangChiTiet, "ThanhTien", "Thành tiền (đ)", 24, true);
            bangChiTiet.DataSource = chiTiet;

            var vanHoa = CultureInfo.GetCultureInfo("vi-VN");
            var tongThu = new Label
            {
                AutoSize = true,
                Margin = new Padding(3, 0, 3, 8),
                Text = $"Tổng thanh toán: {((decimal)dong["ThanhTien"]).ToString("N0", vanHoa)} đ"
            };
            var dongLai = new Button
            {
                Text = "Đóng",
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };

            boCuc.Controls.Add(tongThu, 0, 0);
            boCuc.Controls.Add(bangChiTiet, 0, 1);
            boCuc.Controls.Add(dongLai, 0, 2);
            hopThoai.CancelButton = dongLai;
            hopThoai.Controls.Add(boCuc);
            hopThoai.ShowDialog(this);
        }

        private static void ThemCotChiTiet(
            DataGridView bang, string truong, string tieuDe, float tiLe, bool laTien = false)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = truong,
                HeaderText = tieuDe,
                FillWeight = tiLe
            };

            if (laTien)
            {
                cot.DefaultCellStyle.Format = "N0";
                cot.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            bang.Columns.Add(cot);
        }

        private void InDon()
        {
            if (_bang.CurrentRow?.DataBoundItem is not DataRowView dong) return;
            try
            {
                int id = (int)dong["MaHD"];
                var mon = _hoaDon.LayChiTietHoaDon(Session.MaNV,id,Session.IsQuanLy).Rows.Cast<DataRow>()
                    .Select(r => ((string)r["TenMon"], (int)r["SoLuong"], (decimal)r["DonGia"])).ToArray();
                if (mon.Length == 0)
                {
                    _trangThai.Text = "Hóa đơn không có dòng món để in.";
                    return;
                }
                string loai = (string)dong["TrangThai"] == "Chưa thanh toán" ? "Phiếu tạm tính" : "Hóa đơn";
                InvoicePrinter.XemTruoc(this,$"{loai} #{id}",$"{dong["TrangThai"]} · {dong["TheBan"]} · {dong["TenNV"]}",
                    mon,(decimal)dong["ThanhTien"]);
            }
            catch (InvalidPrinterException) { _trangThai.Text = "Hãy cấu hình máy in mặc định rồi thử lại."; }
            catch (SqlException) { _trangThai.Text = "Không tải được nội dung in từ SQL Server."; }
        }

        private void HuyDon()
        {
            if (!Session.IsQuanLy || _bang.CurrentRow?.DataBoundItem is not DataRowView dong) return;
            int ma = (int)dong["MaHD"];
            if ((string)dong["TrangThai"] != "Chưa thanh toán")
            {
                _trangThai.Text = "Chỉ hủy được hóa đơn chưa thanh toán.";
                return;
            }
            if (MessageBox.Show(this,$"Hủy đơn #{ma} và trả thẻ về quầy?",Text,MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try { _hoaDon.HuyDon(ma,Session.IsQuanLy); TaiDanhSach(); }
            catch (InvalidOperationException ex) { _trangThai.Text = ex.Message; }
            catch (SqlException) { _trangThai.Text = "Không xác nhận được thao tác hủy. Tải lại để đối chiếu."; }
        }

        private void TaiDanhSach()
        {
            string noiDung = _oMaHoaDon.Text.Trim();
            string chuoiMa = noiDung.TrimStart('#').Trim();
            int? maHoaDon = int.TryParse(chuoiMa, NumberStyles.None, CultureInfo.InvariantCulture, out int ma) && ma > 0
                ? ma : null;

            try
            {
                DataTable danhSach = _hoaDon.LayDanhSachHoaDon(Session.MaNV, maHoaDon, Session.IsQuanLy,
                    maHoaDon.HasValue ? "" : noiDung, _tinhTrang.SelectedIndex > 0 ? _tinhTrang.Text : null,
                    _tu.Checked ? _tu.Value.Date : null, _den.Checked ? _den.Value.Date : null);
                _bang.DataSource = danhSach;
                _trangThai.Text = danhSach.Rows.Count == 0
                    ? "Không tìm thấy hóa đơn."
                    : $"Số hóa đơn hiển thị: {danhSach.Rows.Count}";
            }
            catch (SqlException)
            {
                _bang.DataSource = null;
                _trangThai.Text = "Không tải được hóa đơn. Kiểm tra kết nối SQL rồi tải lại.";
            }
            catch (InvalidOperationException ex)
            {
                _bang.DataSource = null;
                _trangThai.Text = ex.Message;
            }
        }
    }
}

