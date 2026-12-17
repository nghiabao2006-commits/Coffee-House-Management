using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.GUI.Printing;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmHoaDon : Form
    {
        private static readonly CultureInfo VanHoaVietNam = CultureInfo.GetCultureInfo("vi-VN");

        // Bảng màu tham chiếu Web POS (Sổ bán hàng / Hóa đơn)
        private static readonly Color NenQuay = Color.FromArgb(239, 241, 231);
        private static readonly Color MatThe = Color.FromArgb(255, 254, 249);
        private static readonly Color NenPhu = Color.FromArgb(244, 246, 238);
        private static readonly Color XanhQuay = Color.FromArgb(31, 74, 56);
        private static readonly Color XanhHover = Color.FromArgb(42, 94, 71);
        private static readonly Color ChuPhu = Color.FromArgb(92, 112, 101);
        private static readonly Color VienQuay = Color.FromArgb(207, 218, 203);
        private static readonly Color VienNhe = Color.FromArgb(226, 232, 221);
        private static readonly Color NenNut = Color.FromArgb(233, 239, 226);
        private static readonly Color NenNutHover = Color.FromArgb(219, 230, 211);
        private static readonly Color NenChon = Color.FromArgb(215, 233, 220);
        private static readonly Color VangQuay = Color.FromArgb(248, 201, 92);
        private static readonly Color VienVang = Color.FromArgb(217, 166, 54);
        private static readonly Color NenNguyHiem = Color.FromArgb(252, 238, 235);
        private static readonly Color VienNguyHiem = Color.FromArgb(232, 195, 188);
        private static readonly Color ChuNguyHiem = Color.FromArgb(166, 48, 38);
        private static readonly Color ChuCho = Color.FromArgb(168, 104, 20);

        private static readonly Font ChuChinh = new Font("Segoe UI", 10F);
        private static readonly Font ChuNhoDam = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        private static readonly Font ChuNut = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font ChuTieuDe = new Font("Segoe UI", 14F, FontStyle.Bold);

        private readonly HoaDonBUS _hoaDon = new HoaDonBUS();
        private readonly TextBox _oMaHoaDon = new TextBox
        {
            Width = 175,
            PlaceholderText = "Mã HĐ, thẻ, bàn, khách…",
            MaxLength = 100,
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.None,
            BackColor = NenPhu,
            ForeColor = XanhQuay
        };
        private readonly DateTimePicker _tu = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = true,
            Checked = false,
            Width = 114,
            Font = new Font("Segoe UI", 9.75F)
        };
        private readonly DateTimePicker _den = new DateTimePicker
        {
            Format = DateTimePickerFormat.Short,
            ShowCheckBox = true,
            Checked = false,
            Width = 114,
            Font = new Font("Segoe UI", 9.75F)
        };
        private readonly ComboBox _tinhTrang = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 138,
            Font = new Font("Segoe UI", 9.75F)
        };
        private readonly DataGridView _bang = TaoBangChinh();
        private readonly Label _trangThai = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = ChuNhoDam,
            ForeColor = XanhQuay,
            Margin = new Padding(2, 3, 2, 0)
        };
        private readonly Label _kpiTongThu = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Font = ChuNhoDam,
            ForeColor = XanhQuay,
            BackColor = NenNut,
            Padding = new Padding(10, 4, 10, 4),
            Margin = Padding.Empty
        };

        public frmHoaDon()
        {
            Text = "Hóa đơn";
            BackColor = NenQuay;
            ForeColor = XanhQuay;
            Font = ChuChinh;
            DoubleBuffered = true;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10),
                BackColor = NenQuay
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 1. Thanh công cụ gọn trên 1 dải (tự co khít chiều cao, không tốn diện tích dọc)
            var thanhCongCu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = MatThe,
                Padding = new Padding(10, 7, 10, 5),
                Margin = new Padding(0, 0, 0, 8)
            };
            GanVienKhung(thanhCongCu, VienQuay);

            var khungTim = new Panel
            {
                Width = 195,
                Height = 34,
                BackColor = NenPhu,
                Padding = new Padding(8, 6, 8, 4),
                Margin = new Padding(0, 0, 6, 2)
            };
            GanVienKhung(khungTim, VienQuay);
            _oMaHoaDon.Dock = DockStyle.Fill;
            khungTim.Controls.Add(_oMaHoaDon);

            _tinhTrang.Items.AddRange(new object[]
            {
                "Mọi trạng thái", "Chưa thanh toán", "Đã thanh toán", "Đã hủy"
            });
            _tinhTrang.SelectedIndex = 0;
            _tinhTrang.Margin = new Padding(0, 4, 8, 2);
            _tu.Margin = new Padding(0, 5, 6, 2);
            _den.Margin = new Padding(0, 5, 8, 2);

            var tim = TaoNut("Lọc", KieuNutChinhXanh);
            var tatCa = TaoNut("Đặt lại", KieuNutPhu);

            tim.Click += (_, _) => TaiDanhSach();
            tatCa.Click += (_, _) =>
            {
                _oMaHoaDon.Clear();
                _tu.Checked = _den.Checked = false;
                _tinhTrang.SelectedIndex = 0;
                TaiDanhSach();
            };
            _oMaHoaDon.KeyDown += (_, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    args.SuppressKeyPress = true;
                    TaiDanhSach();
                }
            };

            var vachNgan = new Panel
            {
                Width = 1,
                Height = 24,
                BackColor = VienQuay,
                Margin = new Padding(4, 5, 8, 2)
            };

            var xemChiTiet = TaoNut("Chi tiết", KieuNutPhu);
            xemChiTiet.Click += (_, _) => XemChiTiet();

            var moLaiBanHang = TaoNut("Mở lại bán hàng", KieuNutChinhXanh);
            moLaiBanHang.Click += (_, _) => MoLaiBanHang();

            var inDon = TaoNut("Xem bản in", KieuNutVang);
            inDon.Click += (_, _) => InDon();

            thanhCongCu.Controls.Add(khungTim);
            thanhCongCu.Controls.Add(_tinhTrang);
            thanhCongCu.Controls.Add(TaoNhanLoc("Từ:"));
            thanhCongCu.Controls.Add(_tu);
            thanhCongCu.Controls.Add(TaoNhanLoc("Đến:"));
            thanhCongCu.Controls.Add(_den);
            thanhCongCu.Controls.Add(tim);
            thanhCongCu.Controls.Add(tatCa);
            thanhCongCu.Controls.Add(vachNgan);
            thanhCongCu.Controls.Add(xemChiTiet);
            thanhCongCu.Controls.Add(moLaiBanHang);
            thanhCongCu.Controls.Add(inDon);

            if (Session.IsQuanLy)
            {
                var huy = TaoNut("Hủy đơn chờ", KieuNutNguyHiem);
                huy.Margin = new Padding(4, 0, 0, 2);
                huy.Click += (_, _) => HuyDon();
                thanhCongCu.Controls.Add(huy);
            }

            // 2. Bảng sổ hóa đơn co giãn toàn chiều ngang màn hình
            ThemCot("MaHD", "Mã HĐ", 7F, 64);
            ThemCot("NgayLap", "Ngày lập", 14F, 128, "dd/MM/yyyy HH:mm");
            ThemCot("NgayThanhToan", "Thanh toán lúc", 14F, 128, "dd/MM/yyyy HH:mm");
            ThemCot("TenNV", "Nhân viên", 13F, 108);
            ThemCot("TenKH", "Khách hàng", 13F, 108);
            ThemCot("TheBan", "Thẻ · Bàn", 13F, 108);
            ThemCot("PhuongThucThanhToan", "Phương thức", 10F, 92);
            ThemCot("TrangThai", "Trạng thái", 11F, 108);
            ThemCot("ThanhTien", "Thành tiền (đ)", 12F, 110, "N0");

            _bang.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) XemChiTiet();
            };

            _bang.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.Value == null) return;
                if (_bang.Columns[e.ColumnIndex].DataPropertyName == "TrangThai")
                {
                    string tt = Convert.ToString(e.Value);
                    e.CellStyle.Font = ChuNhoDam;
                    e.CellStyle.ForeColor = tt == "Đã thanh toán"
                        ? XanhQuay
                        : tt == "Chưa thanh toán" ? ChuCho : ChuNguyHiem;
                }
            };

            var theBang = TaoKhungThe(new Padding(0, 0, 0, 6));
            theBang.Controls.Add(_bang);

            var chanTrang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Margin = Padding.Empty
            };
            chanTrang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chanTrang.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            chanTrang.Controls.Add(_trangThai, 0, 0);
            chanTrang.Controls.Add(_kpiTongThu, 1, 0);

            layout.Controls.Add(thanhCongCu, 0, 0);
            layout.Controls.Add(theBang, 0, 1);
            layout.Controls.Add(chanTrang, 0, 2);
            Controls.Add(layout);

            Load += (_, _) => TaiDanhSach();
        }

        private void ThemCot(string truong, string tieuDe, float tiLe, int rongToiThieu, string dinhDang = null)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                Name = truong,
                DataPropertyName = truong,
                HeaderText = tieuDe,
                FillWeight = tiLe,
                MinimumWidth = rongToiThieu
            };
            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = VanHoaVietNam;
            }
            if (truong == "ThanhTien")
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.DefaultCellStyle.Font = ChuNut;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            _bang.Columns.Add(cot);
        }

        private void XemChiTiet()
        {
            if (_bang.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                _trangThai.Text = "Chọn một hóa đơn trong bảng để xem chi tiết.";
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
                ClientSize = new Size(720, 440),
                MinimumSize = new Size(540, 320),
                ShowInTaskbar = false,
                MinimizeBox = false,
                BackColor = NenQuay,
                ForeColor = XanhQuay,
                Font = ChuChinh
            };

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                ColumnCount = 1,
                RowCount = 3
            };
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Thẻ thông tin tóm tắt đầu hóa đơn
            var khungThongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 0, 0, 10),
                BackColor = MatThe
            };
            GanVienKhung(khungThongTin, VienQuay);
            khungThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            khungThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));

            string khach = string.IsNullOrWhiteSpace(Convert.ToString(dong["TenKH"]))
                ? "Khách lẻ"
                : Convert.ToString(dong["TenKH"]);
            var nhanPhu = new Label
            {
                AutoSize = true,
                Font = ChuChinh,
                ForeColor = ChuPhu,
                Text = $"Thẻ · Bàn: {dong["TheBan"]}   |   Khách: {khach}\r\nNhân viên: {dong["TenNV"]}   |   Trạng thái: {dong["TrangThai"]}"
            };

            var tongThu = new Label
            {
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                Font = ChuTieuDe,
                ForeColor = XanhQuay,
                TextAlign = ContentAlignment.MiddleRight,
                Text = $"{((decimal)dong["ThanhTien"]).ToString("N0", VanHoaVietNam)} đ"
            };

            khungThongTin.Controls.Add(nhanPhu, 0, 0);
            khungThongTin.Controls.Add(tongThu, 1, 0);

            // Bảng chi tiết món
            var bangChiTiet = TaoBangChinh();
            ThemCotChiTiet(bangChiTiet, "TenMon", "Tên món", 44F);
            ThemCotChiTiet(bangChiTiet, "SoLuong", "Số lượng", 14F, canGiua: true);
            ThemCotChiTiet(bangChiTiet, "DonGia", "Đơn giá (đ)", 20F, laTien: true);
            ThemCotChiTiet(bangChiTiet, "ThanhTien", "Thành tiền (đ)", 22F, laTien: true);
            bangChiTiet.DataSource = chiTiet;

            var theBang = TaoKhungThe(new Padding(0, 0, 0, 10));
            theBang.Controls.Add(bangChiTiet);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };

            var dongLai = new Button
            {
                Text = "Đóng",
                Width = 100,
                Height = 38,
                DialogResult = DialogResult.Cancel,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutPhu(dongLai);

            var xemBanIn = new Button
            {
                Text = "Xem bản in",
                Width = 130,
                Height = 38,
                Margin = Padding.Empty
            };
            KieuNutVang(xemBanIn);
            xemBanIn.Click += (_, _) => InDon();

            thanhNut.Controls.Add(dongLai);
            thanhNut.Controls.Add(xemBanIn);

            boCuc.Controls.Add(khungThongTin, 0, 0);
            boCuc.Controls.Add(theBang, 0, 1);
            boCuc.Controls.Add(thanhNut, 0, 2);
            hopThoai.CancelButton = dongLai;
            hopThoai.Controls.Add(boCuc);
            hopThoai.ShowDialog(ChuSoHuu());
        }

        private static void ThemCotChiTiet(
            DataGridView bang, string truong, string tieuDe, float tiLe, bool laTien = false, bool canGiua = false)
        {
            var cot = new DataGridViewTextBoxColumn
            {
                DataPropertyName = truong,
                HeaderText = tieuDe,
                FillWeight = tiLe
            };

            if (canGiua)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cot.DefaultCellStyle.Font = ChuNut;
            }
            else if (laTien)
            {
                cot.DefaultCellStyle.Format = "N0";
                cot.DefaultCellStyle.FormatProvider = VanHoaVietNam;
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                if (truong == "ThanhTien")
                {
                    cot.DefaultCellStyle.Font = ChuNut;
                }
            }

            bang.Columns.Add(cot);
        }

        private void InDon()
        {
            if (_bang.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                _trangThai.Text = "Chọn một hóa đơn để xem bản in.";
                return;
            }
            try
            {
                int id = (int)dong["MaHD"];
                var mon = _hoaDon.LayChiTietHoaDon(Session.MaNV, id, Session.IsQuanLy).Rows.Cast<DataRow>()
                    .Select(r => ((string)r["TenMon"], (int)r["SoLuong"], (decimal)r["DonGia"])).ToArray();
                if (mon.Length == 0)
                {
                    _trangThai.Text = "Hóa đơn không có dòng món để in.";
                    return;
                }
                string loai = (string)dong["TrangThai"] == "Chưa thanh toán" ? "Phiếu tạm tính" : "Hóa đơn";
                string tenKhach = Convert.ToString(dong["TenKH"])?.Trim();
                string khach = string.IsNullOrWhiteSpace(tenKhach) ? "Khách lẻ" : tenKhach;
                InvoicePrinter.XemTruoc(
                    ChuSoHuu(),
                    $"{loai} #{id}",
                    $"{dong["TrangThai"]} · {dong["TheBan"]} · KH: {khach} · NV: {dong["TenNV"]}",
                    mon,
                    (decimal)dong["ThanhTien"]);
            }
            catch (InvalidPrinterException)
            {
                _trangThai.Text = "Hãy cấu hình máy in mặc định rồi thử lại.";
            }
            catch (SqlException)
            {
                _trangThai.Text = "Không tải được nội dung in từ SQL Server.";
            }
        }

        private void MoLaiBanHang()
        {
            if (_bang.CurrentRow?.DataBoundItem is not DataRowView dong)
            {
                _trangThai.Text = "Chọn một hóa đơn chưa thanh toán để mở lại bán hàng.";
                return;
            }
            if (Convert.ToString(dong["TrangThai"]) != "Chưa thanh toán")
            {
                _trangThai.Text = "Chỉ mở lại được hóa đơn đang ở trạng thái 'Chưa thanh toán'.";
                return;
            }

            Button nutBanHang = TimNutDieuHuong(Parent?.FindForm(), "Bán hàng");
            if (nutBanHang == null)
            {
                _trangThai.Text = "Không tìm thấy tab Bán hàng trên màn hình chính.";
                return;
            }

            frmBanHang.DatDonCanMoLai((int)dong["MaHD"], Session.MaNV);
            nutBanHang.PerformClick();
        }

        private static Button TimNutDieuHuong(Control root, string key)
        {
            if (root == null) return null;
            foreach (Control c in root.Controls)
            {
                if (c is Button b && Equals(b.Tag, key))
                {
                    return b;
                }
                Button found = TimNutDieuHuong(c, key);
                if (found != null) return found;
            }
            return null;
        }

        private void HuyDon()
        {
            if (!Session.IsQuanLy || _bang.CurrentRow?.DataBoundItem is not DataRowView dong) return;
            int ma = (int)dong["MaHD"];
            if ((string)dong["TrangThai"] != "Chưa thanh toán")
            {
                _trangThai.Text = "Chỉ hủy được hóa đơn đang ở trạng thái 'Chưa thanh toán'.";
                return;
            }
            if (MessageBox.Show(ChuSoHuu(), $"Hủy đơn chờ #{ma} và trả thẻ về quầy?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _hoaDon.HuyDon(ma, Session.IsQuanLy);
                TaiDanhSach();
            }
            catch (InvalidOperationException ex)
            {
                _trangThai.Text = ex.Message;
            }
            catch (SqlException)
            {
                _trangThai.Text = "Không xác nhận được thao tác hủy. Tải lại để đối chiếu.";
            }
        }

        private void TaiDanhSach()
        {
            string noiDung = _oMaHoaDon.Text.Trim();
            string chuoiMa = noiDung.TrimStart('#').Trim();
            int? maHoaDon = int.TryParse(chuoiMa, NumberStyles.None, CultureInfo.InvariantCulture, out int ma) && ma > 0
                ? ma : null;

            try
            {
                string tuKhoaLoc = maHoaDon.HasValue ? string.Empty : noiDung;
                string trangThaiLoc = _tinhTrang.SelectedIndex > 0 ? _tinhTrang.Text : null;
                DateTime? tuNgayLoc = _tu.Checked ? _tu.Value.Date : null;
                DateTime? denNgayLoc = _den.Checked ? _den.Value.Date : null;

                DataTable danhSach = _hoaDon.LayDanhSachHoaDon(
                    Session.MaNV,
                    maHoaDon,
                    Session.IsQuanLy,
                    tuKhoaLoc,
                    trangThaiLoc,
                    tuNgayLoc,
                    denNgayLoc);

                _bang.DataSource = danhSach;

                var (soDaThu, tongDaThu) = _hoaDon.LayTongDaThanhToan(
                    Session.MaNV,
                    maHoaDon,
                    Session.IsQuanLy,
                    tuKhoaLoc,
                    trangThaiLoc,
                    tuNgayLoc,
                    denNgayLoc);

                _kpiTongThu.Text = $"Đã thanh toán: {soDaThu} đơn  ·  {tongDaThu.ToString("N0", VanHoaVietNam)} đ";
                _trangThai.Text = danhSach.Rows.Count == 0
                    ? "Không tìm thấy hóa đơn phù hợp bộ lọc."
                    : $"Hiển thị {danhSach.Rows.Count} hóa đơn  ·  Nhấp đúp vào dòng để xem chi tiết món.";
            }
            catch (SqlException)
            {
                _bang.DataSource = null;
                _kpiTongThu.Text = "Đã thanh toán: 0 đ";
                _trangThai.Text = "Không tải được hóa đơn. Kiểm tra kết nối SQL rồi tải lại.";
            }
            catch (InvalidOperationException ex)
            {
                _bang.DataSource = null;
                _kpiTongThu.Text = "Đã thanh toán: 0 đ";
                _trangThai.Text = ex.Message;
            }
        }

        private IWin32Window ChuSoHuu() => TopLevel ? this : (Parent?.FindForm() ?? (IWin32Window)this);

        private static Label TaoNhanLoc(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = ChuNhoDam,
                ForeColor = ChuPhu,
                Margin = new Padding(0, 8, 3, 0)
            };
        }

        private static Button TaoNut(string text, Action<Button> kieu)
        {
            var nut = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 34,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 6, 2)
            };
            kieu(nut);
            nut.MinimumSize = new Size(0, 34);
            return nut;
        }

        private static DataGridView TaoBangChinh()
        {
            var bang = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = MatThe,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = VienNhe,
                EnableHeadersVisualStyles = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 40
            };
            bang.RowTemplate.Height = 38;

            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(bang, true, null);

            bang.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = NenNut,
                ForeColor = XanhQuay,
                SelectionBackColor = NenNut,
                SelectionForeColor = XanhQuay,
                Font = ChuNut,
                Padding = new Padding(8, 0, 8, 0)
            };

            bang.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = MatThe,
                ForeColor = XanhQuay,
                SelectionBackColor = NenChon,
                SelectionForeColor = XanhQuay,
                Font = ChuChinh,
                Padding = new Padding(8, 2, 8, 2)
            };

            bang.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(249, 250, 245),
                ForeColor = XanhQuay,
                SelectionBackColor = NenChon,
                SelectionForeColor = XanhQuay
            };

            return bang;
        }

        private static Panel TaoKhungThe(Padding margin)
        {
            var the = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = MatThe,
                Padding = new Padding(1),
                Margin = margin
            };
            GanVienKhung(the, VienQuay);
            return the;
        }

        private static void GanVienKhung(Control khung, Color mauVien)
        {
            khung.Paint += (_, e) =>
            {
                using var but = new Pen(mauVien);
                e.Graphics.DrawRectangle(but, 0, 0, khung.Width - 1, khung.Height - 1);
            };
            khung.Resize += (_, _) => khung.Invalidate();
        }

        private static void KieuNutChinhXanh(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = XanhQuay;
            nut.FlatAppearance.MouseOverBackColor = XanhHover;
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 38);
            nut.BackColor = XanhQuay;
            nut.ForeColor = Color.White;
            nut.Font = ChuNut;
        }

        private static void KieuNutVang(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = VienVang;
            nut.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 214, 118);
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 38);
            nut.BackColor = VangQuay;
            nut.ForeColor = XanhQuay;
            nut.Font = ChuNut;
        }

        private static void KieuNutPhu(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = VienQuay;
            nut.FlatAppearance.MouseOverBackColor = NenNutHover;
            nut.FlatAppearance.MouseDownBackColor = NenChon;
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 38);
            nut.BackColor = NenNut;
            nut.ForeColor = XanhQuay;
            nut.Font = ChuNut;
        }

        private static void KieuNutNguyHiem(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = VienNguyHiem;
            nut.FlatAppearance.MouseOverBackColor = Color.FromArgb(247, 223, 218);
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 206, 199);
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 38);
            nut.BackColor = NenNguyHiem;
            nut.ForeColor = ChuNguyHiem;
            nut.Font = ChuNut;
        }
    }
}
