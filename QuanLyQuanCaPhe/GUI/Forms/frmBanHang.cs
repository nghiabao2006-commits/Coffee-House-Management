using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.GUI.Printing;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmBanHang : Form
    {
        private static readonly CultureInfo VanHoaVietNam =
            CultureInfo.GetCultureInfo("vi-VN");

        // Bảng màu tham chiếu từ Web POS (Green Grounds: kem ấm, xanh rừng đậm, vàng nhấn vừa phải)
        private static readonly Color NenQuay = Color.FromArgb(239, 241, 231);
        private static readonly Color MatThe = Color.FromArgb(255, 254, 249);
        private static readonly Color NenPhu = Color.FromArgb(244, 246, 238);
        private static readonly Color XanhQuay = Color.FromArgb(31, 74, 56);
        private static readonly Color XanhDamHover = Color.FromArgb(42, 94, 71);
        private static readonly Color ChuPhu = Color.FromArgb(92, 112, 101);
        private static readonly Color VienQuay = Color.FromArgb(207, 218, 203);
        private static readonly Color VienNhe = Color.FromArgb(226, 232, 221);
        private static readonly Color NenNut = Color.FromArgb(233, 239, 226);
        private static readonly Color NenNutHover = Color.FromArgb(219, 230, 211);
        private static readonly Color NenChon = Color.FromArgb(215, 233, 220);
        private static readonly Color VangQuay = Color.FromArgb(248, 201, 92);
        private static readonly Color VangHover = Color.FromArgb(255, 214, 118);
        private static readonly Color VienVang = Color.FromArgb(217, 166, 54);
        private static readonly Color NenTat = Color.FromArgb(236, 238, 231);
        private static readonly Color ChuTat = Color.FromArgb(146, 156, 148);
        private static readonly Color NenNguyHiem = Color.FromArgb(252, 238, 235);
        private static readonly Color VienNguyHiem = Color.FromArgb(232, 195, 188);
        private static readonly Color ChuNguyHiem = Color.FromArgb(166, 48, 38);
        private static readonly Color ChuCanhBao = Color.FromArgb(168, 104, 20);

        private static readonly Font ChuQuay = new Font("Segoe UI", 10F);
        private static readonly Font ChuNho = new Font("Segoe UI", 9F);
        private static readonly Font ChuNhoDam = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Font ChuNut = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font ChuMon = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        private static readonly Font ChuGiaMon = new Font("Segoe UI", 11F, FontStyle.Bold);
        private static readonly Font ChuThuTien = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        private static readonly Font ChuTieuDe = new Font("Segoe UI", 16F, FontStyle.Bold);
        private static readonly Font ChuTien = new Font("Segoe UI", 20F, FontStyle.Bold);

        private readonly BanHangBUS _banHang = new BanHangBUS();
        private readonly List<DongDonHang> _donHang = new List<DongDonHang>();
        private readonly DataGridView _bangDon = new DataGridView();
        private readonly Label _nhanDemMon = new Label();
        private readonly Label _nhanCheDoDon = new Label();
        private readonly Label _tomTatTien = new Label();
        private readonly Label _chiTietGiamGia = new Label();
        private readonly Label _tongTien = new Label();
        private readonly Button _chonThe = new Button { Text = "Mang đi · Chọn thẻ / Đơn chờ", UseMnemonic = false };
        private readonly Button _luuDonBan = new Button { Text = "Lưu đơn chờ", UseMnemonic = false };
        private readonly Button _chonKhach = new Button { Text = "Khách lẻ · Chọn khách" };
        private readonly Button _boKhach = new Button { Text = "Khách lẻ" };
        private readonly Button _tangSoLuong = new Button { Text = "+ Tăng" };
        private readonly Button _giamSoLuong = new Button { Text = "− Giảm" };
        private readonly Button _xoaMon = new Button { Text = "Xóa món" };
        private readonly Button _inTamTinh = new Button { Text = "Xem tạm tính" };
        private readonly Button _nutGiamGia = new Button { Text = "Giảm giá" };
        private readonly Button _thuTienMat = new Button
        {
            Text = "Thu tiền mặt",
            Dock = DockStyle.Fill,
            Height = 48,
            Enabled = false,
            Margin = new Padding(0, 8, 0, 0)
        };

        private decimal _tongDonHang;
        private decimal _giamGia;
        private int? _maKhach;
        private string _tenKhach;
        private int? _maThe;
        private int? _maBan;
        private int? _donBan;
        private int _tongMonDangBan;
        private Action _napLaiThucDon;
        private bool _choDoiSoatHoaDon;
        private bool _dangCapNhatBangDon;

        // Giữ giỏ mang đi chưa lưu theo nhân viên khi frmMain Dispose form lúc chuyển tab
        private static int _maNvNhap;
        private static readonly List<DongDonHang> _gioNhapMangDi = new List<DongDonHang>();
        private static int? _maKhachNhap;
        private static string _tenKhachNhap;
        private static decimal _giamGiaNhap;
        private static int? _maHdCanMoLai;
        private static int _maNvCanMoLai;

        internal static void DatDonCanMoLai(int maHD, int maNV)
        {
            _maHdCanMoLai = maHD;
            _maNvCanMoLai = maNV;
        }

        public frmBanHang()
        {
            Text = "Bán hàng";
            BackColor = NenQuay;
            ForeColor = XanhQuay;
            Font = ChuQuay;
            DoubleBuffered = true;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(8),
                BackColor = NenQuay
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 360F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(TaoKhuThucDon(), 0, 0);
            layout.Controls.Add(TaoKhuDonHang(), 1, 0);
            layout.Resize += (_, _) => CapNhatBoCucChinh(layout);
            Load += (_, _) =>
            {
                CapNhatBoCucChinh(layout);
                MoDonDuocChuyenTuHoaDon();
            };
            DpiChanged += (_, _) => CapNhatBoCucChinh(layout);
            Controls.Add(layout);

            if (!(_maHdCanMoLai.HasValue && _maNvCanMoLai == Session.MaNV))
            {
                KhoiPhucGioNhapMangDi();
            }
        }

        private void MoDonDuocChuyenTuHoaDon()
        {
            if (!_maHdCanMoLai.HasValue || _maNvCanMoLai != Session.MaNV)
            {
                return;
            }

            int maHd = _maHdCanMoLai.Value;
            _maHdCanMoLai = null;
            _maNvCanMoLai = 0;
            bool moThanhCong = ThaoTacDon(() => NapDonDangMo(_banHang.ChiTietDonDangMo(maHd, Session.MaNV, Session.IsQuanLy)));
            if (!moThanhCong && !_donBan.HasValue && _donHang.Count == 0)
            {
                KhoiPhucGioNhapMangDi();
            }
        }

        private void KhoiPhucGioNhapMangDi()
        {
            if (_maNvNhap != Session.MaNV || _gioNhapMangDi.Count == 0)
            {
                return;
            }

            _donHang.Clear();
            foreach (DongDonHang dong in _gioNhapMangDi)
            {
                _donHang.Add(new DongDonHang(dong.MaMon, dong.TenMon, dong.DonGia, dong.SoLuongTon)
                {
                    SoLuong = dong.SoLuong
                });
            }
            _maKhach = _maKhachNhap;
            _tenKhach = _tenKhachNhap;
            _chonKhach.Text = !string.IsNullOrWhiteSpace(_tenKhach)
                ? "Khách: " + _tenKhach
                : (_maKhach.HasValue ? $"Khách #{_maKhach}" : "Khách lẻ · Chọn khách");
            _giamGia = _giamGiaNhap;
            CapNhatHienThiDon(null);
        }

        private static void XoaGioNhapMangDi()
        {
            _maNvNhap = 0;
            _gioNhapMangDi.Clear();
            _maKhachNhap = null;
            _tenKhachNhap = null;
            _giamGiaNhap = 0;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (!_donBan.HasValue && !_maThe.HasValue && _donHang.Count > 0 && Session.MaNV > 0)
                {
                    _maNvNhap = Session.MaNV;
                    _gioNhapMangDi.Clear();
                    foreach (DongDonHang dong in _donHang)
                    {
                        _gioNhapMangDi.Add(new DongDonHang(dong.MaMon, dong.TenMon, dong.DonGia, dong.SoLuongTon)
                        {
                            SoLuong = dong.SoLuong
                        });
                    }
                    _maKhachNhap = _maKhach;
                    _tenKhachNhap = _tenKhach;
                    _giamGiaNhap = _giamGia;
                }
                else
                {
                    XoaGioNhapMangDi();
                }
            }
            base.Dispose(disposing);
        }

        private IWin32Window ChuSoHuu() => TopLevel ? this : (Parent?.FindForm() ?? (IWin32Window)this);

        private void CapNhatBoCucChinh(TableLayoutPanel layout)
        {
            float tiLeDpi = DeviceDpi > 0 ? DeviceDpi / 96F : 1F;
            int rongKhaDung = layout.ClientSize.Width - layout.Padding.Horizontal;
            if (rongKhaDung <= 0)
            {
                return;
            }

            int toiThieuDon = (int)Math.Round(336 * tiLeDpi);
            int toiDaDon = Math.Max((int)Math.Round(260 * tiLeDpi), (int)Math.Round(rongKhaDung * 0.47F));
            int mucTieu38 = (int)Math.Round(rongKhaDung * 0.38F);
            int rongCotDon = Math.Clamp(mucTieu38, Math.Min(toiThieuDon, toiDaDon), toiDaDon);

            if (Math.Abs(layout.ColumnStyles[1].Width - rongCotDon) >= 2F)
            {
                layout.ColumnStyles[1].SizeType = SizeType.Absolute;
                layout.ColumnStyles[1].Width = rongCotDon;
            }
        }

        private Control TaoKhuThucDon()
        {
            var theThucDon = TaoKhungThe(new Padding(0, 0, 10, 0));
            var khuThucDon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(14),
                BackColor = MatThe
            };
            khuThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Hàng tiêu đề: Thực đơn + số món + nút Tải lại thực đơn
            var dauThucDon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 3,
                Margin = new Padding(0, 0, 0, 10)
            };
            dauThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dauThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauThucDon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var tieuDe = TaoTieuDeLon("Thực đơn");
            tieuDe.Margin = new Padding(0, 2, 10, 0);

            _nhanDemMon.AutoSize = true;
            _nhanDemMon.Font = ChuNhoDam;
            _nhanDemMon.ForeColor = ChuPhu;
            _nhanDemMon.BackColor = NenNut;
            _nhanDemMon.Padding = new Padding(10, 5, 10, 5);
            _nhanDemMon.Margin = new Padding(0, 4, 8, 0);

            var taiLaiMon = new Button
            {
                Text = "Tải lại món",
                AutoSize = true,
                Height = 36,
                Padding = new Padding(10, 0, 10, 0),
                Margin = Padding.Empty
            };
            KieuNutPhu(taiLaiMon);

            dauThucDon.Controls.Add(tieuDe, 0, 0);
            dauThucDon.Controls.Add(_nhanDemMon, 1, 0);
            dauThucDon.Controls.Add(taiLaiMon, 2, 0);

            // Hàng tìm kiếm món có hỗ trợ bộ gõ tiếng Việt live + nút xóa nhanh
            var khungTim = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 42,
                BackColor = NenPhu,
                Padding = new Padding(12, 8, 8, 6),
                Margin = new Padding(0, 0, 0, 12)
            };
            GanVienKhung(khungTim, VienQuay);

            var nhanKinhLup = new Label
            {
                Text = "Tìm:",
                AutoSize = true,
                Dock = DockStyle.Left,
                Font = ChuNhoDam,
                ForeColor = ChuPhu,
                Padding = new Padding(0, 3, 8, 0)
            };

            var oTimKiem = new OTimMonTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Gõ tên món có dấu hoặc không dấu (ví dụ: bạc xỉu, trà đào)…",
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.None,
                BackColor = NenPhu,
                ForeColor = XanhQuay
            };

            var xoaTim = new Button
            {
                Text = "Xóa",
                Dock = DockStyle.Right,
                Width = 54,
                Visible = false,
                Margin = Padding.Empty
            };
            KieuNutPhu(xoaTim);
            xoaTim.MinimumSize = new Size(50, 26);

            khungTim.Controls.Add(oTimKiem);
            khungTim.Controls.Add(nhanKinhLup);
            khungTim.Controls.Add(xoaTim);

            var danhSachMon = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                BackColor = MatThe,
                Margin = Padding.Empty,
                Padding = new Padding(0, 2, 0, 4)
            };
            BatDoubleBuffer(danhSachMon);

            _napLaiThucDon = () =>
            {
                danhSachMon.SuspendLayout();
                try
                {
                    while (danhSachMon.Controls.Count > 0)
                    {
                        danhSachMon.Controls[0].Dispose();
                    }

                    _tongMonDangBan = 0;
                    try
                    {
                        foreach (var mon in _banHang.LayMonDangBan())
                        {
                            _tongMonDangBan++;
                            danhSachMon.Controls.Add(
                                TaoNutMon(mon.MaMon, mon.TenMon, mon.Gia, mon.SoLuongTon));
                        }

                        if (_tongMonDangBan == 0)
                        {
                            danhSachMon.Controls.Add(TaoThongBaoRong("Chưa có món đang mở bán."));
                        }
                    }
                    catch (SqlException)
                    {
                        danhSachMon.Controls.Add(TaoThongBaoRong(
                            "Không tải được thực đơn. Kiểm tra kết nối SQL Server rồi nhấn 'Tải lại món'."));
                    }
                }
                finally
                {
                    danhSachMon.ResumeLayout();
                }

                CanCotMon(danhSachMon);
                LocThucDon(danhSachMon, oTimKiem.Text);
            };

            taiLaiMon.Click += (_, _) => _napLaiThucDon();
            xoaTim.Click += (_, _) =>
            {
                oTimKiem.Clear();
                oTimKiem.Focus();
            };

            oTimKiem.TuKhoaThayDoi += tuKhoa =>
            {
                xoaTim.Visible = !string.IsNullOrEmpty(tuKhoa);
                LocThucDon(danhSachMon, tuKhoa);
            };

            danhSachMon.Resize += (_, _) => CanCotMon(danhSachMon);
            _napLaiThucDon();

            khuThucDon.Controls.Add(dauThucDon, 0, 0);
            khuThucDon.Controls.Add(khungTim, 0, 1);
            khuThucDon.Controls.Add(danhSachMon, 0, 2);
            theThucDon.Controls.Add(khuThucDon);
            return theThucDon;
        }

        private void LocThucDon(FlowLayoutPanel danhSachMon, string noiDung)
        {
            string[] tuKhoa = BoDau(noiDung ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int dangHien = 0;
            danhSachMon.SuspendLayout();
            try
            {
                foreach (Control control in danhSachMon.Controls)
                {
                    if (control is not Button nutMon || nutMon.Tag is not ThongTinNutMon info)
                    {
                        continue;
                    }

                    bool khop = Array.TrueForAll(tuKhoa, tu =>
                        info.TenTimKiem.Contains(tu, StringComparison.OrdinalIgnoreCase));
                    nutMon.Visible = khop;
                    if (khop)
                    {
                        dangHien++;
                    }
                }
            }
            finally
            {
                danhSachMon.ResumeLayout();
            }

            if (_tongMonDangBan == 0)
            {
                _nhanDemMon.Text = "0 món";
            }
            else if (tuKhoa.Length == 0)
            {
                _nhanDemMon.Text = $"{_tongMonDangBan} món";
            }
            else
            {
                _nhanDemMon.Text = $"Hiện {dangHien}/{_tongMonDangBan} món";
            }
        }

        private Control TaoKhuDonHang()
        {
            var theDonHang = TaoKhungThe(Padding.Empty);
            var khuDonHang = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = MatThe
            };
            khuDonHang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 0: Tiêu đề đơn
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 1: Thẻ/Bàn + Khách
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 2: Bảng món
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 3: Thanh chỉnh dòng món
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 4: Hộp tổng tiền
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 5: Nút Thu tiền mặt

            // 0. Hàng tiêu đề Đơn đang mở + Nhãn chế độ
            var dauDon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                Margin = new Padding(0, 0, 0, 8)
            };
            dauDon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dauDon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var tieuDeDon = TaoTieuDeLon("Đơn đang mở");
            tieuDeDon.Margin = Padding.Empty;

            _nhanCheDoDon.AutoSize = true;
            _nhanCheDoDon.Font = ChuNhoDam;
            _nhanCheDoDon.BackColor = NenNut;
            _nhanCheDoDon.ForeColor = XanhQuay;
            _nhanCheDoDon.Padding = new Padding(10, 5, 10, 5);
            _nhanCheDoDon.Margin = new Padding(6, 3, 0, 0);
            _nhanCheDoDon.Text = "Tại quầy / Mang đi";

            dauDon.Controls.Add(tieuDeDon, 0, 0);
            dauDon.Controls.Add(_nhanCheDoDon, 1, 0);

            // 1. Cụm chọn Thẻ/Bàn và Khách hàng chia 2 hàng rõ ràng, chống bấm nhầm
            var khuThongTinPhucVu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 8)
            };
            khuThongTinPhucVu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            khuThongTinPhucVu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            _chonThe.Dock = DockStyle.Fill;
            _chonThe.Height = 38;
            _chonThe.TextAlign = ContentAlignment.MiddleLeft;
            _chonThe.Padding = new Padding(10, 0, 10, 0);
            _chonThe.Margin = new Padding(0, 0, 6, 6);
            _chonThe.AutoEllipsis = true;
            KieuNutPhu(_chonThe);
            _chonThe.Click += (_, _) => ThaoTacDon(ChonTheVaBan);

            _luuDonBan.AutoSize = true;
            _luuDonBan.Height = 38;
            _luuDonBan.Padding = new Padding(10, 0, 10, 0);
            _luuDonBan.Margin = new Padding(0, 0, 0, 6);
            KieuNutChinhXanh(_luuDonBan);
            _luuDonBan.EnabledChanged += (_, _) => CapNhatGiaoDienNutLuuDon();
            _luuDonBan.Click += (_, _) => ThaoTacDon(() =>
            {
                LuuDonBan();
                int? maDaLuu = _donBan;
                DatLaiDonHienTai();
                MessageBox.Show(ChuSoHuu(), $"Đã lưu đơn chờ #{maDaLuu} vào hệ thống.\nSẵn sàng phục vụ khách tiếp theo.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            _chonKhach.Dock = DockStyle.Fill;
            _chonKhach.Height = 38;
            _chonKhach.TextAlign = ContentAlignment.MiddleLeft;
            _chonKhach.Padding = new Padding(10, 0, 10, 0);
            _chonKhach.Margin = new Padding(0, 0, 6, 0);
            _chonKhach.AutoEllipsis = true;
            KieuNutPhu(_chonKhach);
            _chonKhach.Click += (_, _) =>
            {
                using var form = new frmKhachHang(true);
                if (form.ShowDialog(ChuSoHuu()) == DialogResult.OK)
                {
                    _maKhach = form.MaKhachDaChon;
                    _tenKhach = form.TenKhachDaChon?.Trim();
                    _chonKhach.Text = string.IsNullOrWhiteSpace(_tenKhach)
                        ? "Khách lẻ · Chọn khách"
                        : "Khách: " + _tenKhach;
                    CapNhatTrangThaiPhucVu();
                }
            };

            _boKhach.AutoSize = true;
            _boKhach.Height = 38;
            _boKhach.Padding = new Padding(10, 0, 10, 0);
            _boKhach.Margin = Padding.Empty;
            KieuNutPhu(_boKhach);
            _boKhach.Click += (_, _) =>
            {
                if (_maKhach.HasValue)
                {
                    DatKhachLe();
                    return;
                }
                if (_donHang.Count > 0 && !_donBan.HasValue)
                {
                    if (MessageBox.Show(ChuSoHuu(), "Xóa giỏ hiện tại chưa lưu để tạo đơn mới?", Text,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                }
                DatLaiDonHienTai();
            };

            khuThongTinPhucVu.Controls.Add(_chonThe, 0, 0);
            khuThongTinPhucVu.Controls.Add(_luuDonBan, 1, 0);
            khuThongTinPhucVu.Controls.Add(_chonKhach, 0, 1);
            khuThongTinPhucVu.Controls.Add(_boKhach, 1, 1);

            // 2. Bảng giỏ hàng DataGridView dòng cao 38px dễ quét mắt & chạm chọn
            CauHinhBangDon();
            var khungBangDon = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = MatThe,
                Padding = new Padding(1),
                Margin = new Padding(0, 2, 0, 8)
            };
            GanVienKhung(khungBangDon, VienQuay);
            khungBangDon.Controls.Add(_bangDon);

            // 3. Thanh chỉnh số lượng / xóa món / tạm tính / giảm giá
            var thanhChinhDon = TaoThanhChinhDon();

            // 4. Hộp tóm tắt tổng thanh toán
            var khungThanhTien = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                BackColor = NenPhu,
                Padding = new Padding(10, 8, 10, 8),
                Margin = new Padding(0, 6, 0, 0)
            };
            GanVienKhung(khungThanhTien, VienQuay);

            var bangThanhTien = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2
            };
            bangThanhTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            bangThanhTien.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            _chiTietGiamGia.AutoSize = true;
            _chiTietGiamGia.Font = ChuNho;
            _chiTietGiamGia.ForeColor = ChuPhu;
            _chiTietGiamGia.Margin = new Padding(0, 0, 0, 2);
            _chiTietGiamGia.Visible = false;
            bangThanhTien.SetColumnSpan(_chiTietGiamGia, 2);

            _tomTatTien.AutoSize = true;
            _tomTatTien.Text = "Tổng thanh toán (0 món)";
            _tomTatTien.Font = ChuNut;
            _tomTatTien.ForeColor = XanhQuay;
            _tomTatTien.Anchor = AnchorStyles.Left;
            _tomTatTien.Margin = Padding.Empty;

            _tongTien.AutoSize = true;
            _tongTien.Text = DinhDangTien(0);
            _tongTien.Font = ChuTien;
            _tongTien.ForeColor = XanhQuay;
            _tongTien.Anchor = AnchorStyles.Right;
            _tongTien.TextAlign = ContentAlignment.MiddleRight;
            _tongTien.Margin = Padding.Empty;

            bangThanhTien.Controls.Add(_chiTietGiamGia, 0, 0);
            bangThanhTien.Controls.Add(_tomTatTien, 0, 1);
            bangThanhTien.Controls.Add(_tongTien, 1, 1);
            khungThanhTien.Controls.Add(bangThanhTien);

            // 5. Nút chính Thu tiền mặt (vàng nhấn đúng chuẩn Web POS)
            CapNhatMauNutThuTien();
            _thuTienMat.EnabledChanged += (_, _) => CapNhatMauNutThuTien();
            _thuTienMat.Click += (_, _) => MoHopThuTienMat();

            khuDonHang.Controls.Add(dauDon, 0, 0);
            khuDonHang.Controls.Add(khuThongTinPhucVu, 0, 1);
            khuDonHang.Controls.Add(khungBangDon, 0, 2);
            khuDonHang.Controls.Add(thanhChinhDon, 0, 3);
            khuDonHang.Controls.Add(khungThanhTien, 0, 4);
            khuDonHang.Controls.Add(_thuTienMat, 0, 5);

            CapNhatTrangThaiPhucVu();
            CapNhatNutChinhDon();

            theDonHang.Controls.Add(khuDonHang);
            return theDonHang;
        }

        private void CauHinhBangDon()
        {
            BatDoubleBuffer(_bangDon);
            _bangDon.Dock = DockStyle.Fill;
            _bangDon.BackgroundColor = MatThe;
            _bangDon.BorderStyle = BorderStyle.None;
            _bangDon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _bangDon.GridColor = VienNhe;
            _bangDon.EnableHeadersVisualStyles = false;
            _bangDon.ReadOnly = true;
            _bangDon.AllowUserToAddRows = false;
            _bangDon.AllowUserToDeleteRows = false;
            _bangDon.AllowUserToResizeRows = false;
            _bangDon.RowHeadersVisible = false;
            _bangDon.MultiSelect = false;
            _bangDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _bangDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _bangDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            _bangDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _bangDon.ColumnHeadersHeight = 34;
            _bangDon.RowTemplate.Height = 36;

            _bangDon.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = NenNut,
                ForeColor = XanhQuay,
                SelectionBackColor = NenNut,
                SelectionForeColor = XanhQuay,
                Font = ChuNhoDam,
                WrapMode = DataGridViewTriState.False,
                Padding = new Padding(6, 0, 6, 0)
            };

            _bangDon.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = MatThe,
                ForeColor = XanhQuay,
                SelectionBackColor = NenChon,
                SelectionForeColor = XanhQuay,
                Font = ChuQuay,
                Padding = new Padding(6, 2, 6, 2)
            };

            _bangDon.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(250, 251, 246),
                ForeColor = XanhQuay,
                SelectionBackColor = NenChon,
                SelectionForeColor = XanhQuay
            };

            var cotMon = new DataGridViewTextBoxColumn
            {
                Name = "TenMon",
                HeaderText = "Món",
                FillWeight = 46F,
                MinimumWidth = 92,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };

            var cotDonGia = new DataGridViewTextBoxColumn
            {
                Name = "DonGia",
                HeaderText = "Đơn giá",
                FillWeight = 18F,
                MinimumWidth = 58,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            cotDonGia.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cotDonGia.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var cotSoLuong = new DataGridViewTextBoxColumn
            {
                Name = "SoLuong",
                HeaderText = "SL",
                FillWeight = 11F,
                MinimumWidth = 36,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            cotSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cotSoLuong.DefaultCellStyle.Font = ChuNut;
            cotSoLuong.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var cotThanhTien = new DataGridViewTextBoxColumn
            {
                Name = "ThanhTien",
                HeaderText = "Thành tiền",
                FillWeight = 25F,
                MinimumWidth = 78,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            cotThanhTien.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cotThanhTien.DefaultCellStyle.Font = ChuNut;
            cotThanhTien.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            _bangDon.Columns.AddRange(cotMon, cotDonGia, cotSoLuong, cotThanhTien);
            _bangDon.SizeChanged += (_, _) =>
            {
                float tiLeDpi = DeviceDpi > 0 ? DeviceDpi / 96F : 1F;
                bool duRongHienDonGia = _bangDon.ClientSize.Width >= (int)Math.Round(335 * tiLeDpi);
                if (cotDonGia.Visible != duRongHienDonGia)
                {
                    cotDonGia.Visible = duRongHienDonGia;
                }
            };
            _bangDon.SelectionChanged += (_, _) =>
            {
                if (!_dangCapNhatBangDon)
                {
                    CapNhatNutChinhDon();
                }
            };
        }

        private Button TaoNutMon(int maMon, string tenMon, decimal donGia, int soLuongTon)
        {
            bool conHang = soLuongTon > 0;
            string giaText = DinhDangTien(donGia);
            string tonText = !conHang ? "Hết hàng" : $"Còn {soLuongTon}";

            var nut = new Button
            {
                Text = string.Empty,
                AccessibleName = conHang ? $"{tenMon}, {giaText}, {tonText}" : $"{tenMon}, Hết hàng",
                Enabled = conHang,
                Tag = new ThongTinNutMon(BoDau(tenMon), tenMon, giaText, tonText, soLuongTon),
                Width = 175,
                Height = 96,
                Margin = new Padding(0, 0, 10, 10),
                Cursor = conHang ? Cursors.Hand : Cursors.Default,
                UseVisualStyleBackColor = false,
                FlatStyle = FlatStyle.Flat,
                BackColor = conHang ? MatThe : NenTat,
                ForeColor = conHang ? XanhQuay : ChuTat
            };

            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = VienQuay;
            nut.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 244, 236);
            nut.FlatAppearance.MouseDownBackColor = NenChon;

            nut.Paint += VeTheMon;
            nut.Click += (_, _) => ThemMonVaoDon(maMon, tenMon, donGia, soLuongTon);
            return nut;
        }

        private static void VeTheMon(object sender, PaintEventArgs e)
        {
            if (sender is not Button nut || nut.Tag is not ThongTinNutMon info)
            {
                return;
            }

            Graphics g = e.Graphics;
            Rectangle rect = nut.ClientRectangle;
            bool conHang = info.SoLuongTon > 0;

            if (nut.Focused && conHang)
            {
                using var butFocus = new Pen(XanhQuay, 2F);
                g.DrawRectangle(butFocus, 1, 1, rect.Width - 3, rect.Height - 3);
            }

            // Vùng tên món tối đa 2 dòng ở nửa trên thẻ
            var vungTen = new Rectangle(12, 10, Math.Max(40, rect.Width - 24), Math.Max(28, rect.Height - 46));
            TextRenderer.DrawText(
                g,
                info.TenMon,
                ChuMon,
                vungTen,
                conHang ? XanhQuay : ChuTat,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis);

            // Vùng chân thẻ: bên trái là Giá bán rõ nét, bên phải là nhãn Tồn kho & dấu +
            int chanY = rect.Height - 31;
            var vungGia = new Rectangle(12, chanY, Math.Max(40, rect.Width - 92), 22);
            TextRenderer.DrawText(
                g,
                conHang ? info.GiaHienThi : "Tạm hết",
                ChuGiaMon,
                vungGia,
                conHang ? XanhQuay : ChuNguyHiem,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            string nhanPhu = conHang ? $"{info.TonHienThi}  +" : "0";
            Size kichThuocNhan = TextRenderer.MeasureText(g, nhanPhu, ChuNhoDam);
            int rongHop = Math.Min(rect.Width / 2, kichThuocNhan.Width + 12);
            var hopTon = new Rectangle(rect.Width - rongHop - 10, chanY, rongHop, 22);

            Color nenTon = !conHang
                ? NenNguyHiem
                : info.SoLuongTon <= 10 ? Color.FromArgb(254, 243, 219) : NenNut;
            Color chuTon = !conHang
                ? ChuNguyHiem
                : info.SoLuongTon <= 10 ? ChuCanhBao : XanhQuay;

            using (var coNen = new SolidBrush(nenTon))
            {
                g.FillRectangle(coNen, hopTon);
            }

            TextRenderer.DrawText(
                g,
                nhanPhu,
                ChuNhoDam,
                hopTon,
                chuTon,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void ThemMonVaoDon(int maMon, string tenMon, decimal donGia, int soLuongTon)
        {
            DongDonHang dong = _donHang.Find(mon => mon.MaMon == maMon);

            if ((dong?.SoLuong ?? 0) >= soLuongTon)
            {
                MessageBox.Show(ChuSoHuu(), "Số lượng đã đạt mức tồn khi tải thực đơn.",
                    "Tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool dongMoi = dong == null;
            if (dongMoi)
            {
                dong = new DongDonHang(maMon, tenMon, donGia, soLuongTon);
                _donHang.Add(dong);
            }
            else
            {
                dong.SoLuong++;
            }

            if (_maThe.HasValue && !ThaoTacDon(LuuDonBan))
            {
                if (dongMoi) _donHang.Remove(dong);
                else dong.SoLuong--;
                CapNhatHienThiDon(null);
                return;
            }

            CapNhatHienThiDon(dong);
        }

        private void CapNhatHienThiDon(DongDonHang dongCanChon)
        {
            decimal tong = 0;
            int tongSoLy = 0;
            int dongChonIndex = -1;

            _dangCapNhatBangDon = true;
            _bangDon.SuspendLayout();
            try
            {
                _bangDon.Rows.Clear();

                for (int i = 0; i < _donHang.Count; i++)
                {
                    DongDonHang dong = _donHang[i];
                    decimal thanhTien = dong.DonGia * dong.SoLuong;
                    tong += thanhTien;
                    tongSoLy += dong.SoLuong;

                    int rowIdx = _bangDon.Rows.Add(
                        dong.TenMon,
                        dong.DonGia.ToString("N0", VanHoaVietNam),
                        dong.SoLuong.ToString(VanHoaVietNam),
                        DinhDangTien(thanhTien));
                    _bangDon.Rows[rowIdx].Tag = dong;

                    if (dong == dongCanChon)
                    {
                        dongChonIndex = rowIdx;
                    }
                }

                _bangDon.ClearSelection();
                if (dongChonIndex >= 0 && dongChonIndex < _bangDon.Rows.Count)
                {
                    _bangDon.Rows[dongChonIndex].Selected = true;
                    _bangDon.CurrentCell = _bangDon.Rows[dongChonIndex].Cells[0];
                }
                else if (_bangDon.Rows.Count > 0)
                {
                    int cuoi = _bangDon.Rows.Count - 1;
                    _bangDon.Rows[cuoi].Selected = true;
                    _bangDon.CurrentCell = _bangDon.Rows[cuoi].Cells[0];
                }
            }
            finally
            {
                _bangDon.ResumeLayout();
                _dangCapNhatBangDon = false;
            }

            _giamGia = Math.Min(_giamGia, tong);
            _tongDonHang = tong - _giamGia;

            if (_giamGia > 0)
            {
                _chiTietGiamGia.Visible = true;
                _chiTietGiamGia.Text = $"Tạm tính: {DinhDangTien(tong)}  ·  Giảm giá: −{DinhDangTien(_giamGia)}";
                _tomTatTien.Text = $"Cần thu ({tongSoLy} món)";
            }
            else
            {
                _chiTietGiamGia.Visible = false;
                _tomTatTien.Text = $"Tổng thanh toán ({tongSoLy} món)";
            }

            _tongTien.Text = DinhDangTien(_tongDonHang);
            _thuTienMat.Text = _donHang.Count > 0
                ? $"Thu tiền mặt  ·  {DinhDangTien(_tongDonHang)}"
                : "Thu tiền mặt";
            _thuTienMat.Enabled = _donHang.Count > 0 && !_choDoiSoatHoaDon;

            CapNhatTrangThaiPhucVu();
            CapNhatNutChinhDon();
        }

        private void CapNhatTrangThaiPhucVu()
        {
            if (_donBan.HasValue)
            {
                _nhanCheDoDon.Text = _maThe.HasValue ? $"Đơn bàn #{_donBan}" : $"Đơn chờ #{_donBan}";
                _nhanCheDoDon.BackColor = NenChon;
            }
            else if (_maThe.HasValue)
            {
                _nhanCheDoDon.Text = "Đã chọn thẻ bàn";
                _nhanCheDoDon.BackColor = NenChon;
            }
            else
            {
                _nhanCheDoDon.Text = "Tại quầy / Mang đi";
                _nhanCheDoDon.BackColor = NenNut;
            }

            _luuDonBan.Enabled = _donHang.Count > 0 && !_choDoiSoatHoaDon;
            CapNhatGiaoDienNutLuuDon();
            if (_maKhach.HasValue)
            {
                _boKhach.Text = "Khách lẻ";
                _boKhach.Enabled = !_choDoiSoatHoaDon;
            }
            else
            {
                _boKhach.Text = "Đơn mới";
                _boKhach.Enabled = !_choDoiSoatHoaDon && (_donHang.Count > 0 || _donBan.HasValue || _maThe.HasValue);
            }
        }

        private void CapNhatGiaoDienNutLuuDon()
        {
            _luuDonBan.UseVisualStyleBackColor = false;
            _luuDonBan.FlatStyle = FlatStyle.Flat;
            _luuDonBan.FlatAppearance.BorderSize = 1;
            _luuDonBan.Font = ChuNut;

            if (!_luuDonBan.Enabled)
            {
                _luuDonBan.Text = _maThe.HasValue ? "Lưu đơn bàn" : "Lưu đơn chờ";
                _luuDonBan.BackColor = NenTat;
                _luuDonBan.ForeColor = ChuPhu;
                _luuDonBan.FlatAppearance.BorderColor = VienQuay;
                _luuDonBan.Cursor = Cursors.Default;
            }
            else
            {
                _luuDonBan.Text = _maThe.HasValue ? "Lưu đơn bàn" : "Lưu đơn chờ";
                _luuDonBan.BackColor = XanhQuay;
                _luuDonBan.ForeColor = Color.White;
                _luuDonBan.FlatAppearance.BorderColor = XanhQuay;
                _luuDonBan.FlatAppearance.MouseOverBackColor = XanhDamHover;
                _luuDonBan.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
                _luuDonBan.Cursor = Cursors.Hand;
            }
        }

        private void MoHopThuTienMat()
        {
            if (_donHang.Count == 0 || _choDoiSoatHoaDon)
            {
                return;
            }

            decimal canThu = _tongDonHang;
            decimal tienKhachDua = 0;

            using var hopThoai = new Form
            {
                Text = "Thu tiền mặt",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MaximizeBox = false,
                MinimizeBox = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(460, 0),
                BackColor = MatThe,
                ForeColor = XanhQuay,
                Font = ChuQuay
            };

            var noiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(20)
            };

            var khungCanThu = new Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                BackColor = NenPhu,
                Padding = new Padding(14, 10, 14, 10),
                Margin = new Padding(0, 0, 0, 12)
            };
            GanVienKhung(khungCanThu, VienQuay);

            var nhanCanThu = new Label
            {
                Text = "Khách cần thanh toán:  " + DinhDangTien(canThu),
                AutoSize = true,
                Font = ChuTieuDe,
                ForeColor = XanhQuay
            };
            khungCanThu.Controls.Add(nhanCanThu);

            var nhanNhap = new Label
            {
                Text = "Số tiền khách đưa (VNĐ — chọn mệnh giá nhanh hoặc nhập số):",
                AutoSize = true,
                Font = ChuNhoDam,
                ForeColor = ChuPhu,
                Margin = new Padding(0, 0, 0, 6)
            };

            var oTienKhachDua = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Ví dụ: 100000",
                MaxLength = 18,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 0, 0, 8)
            };

            // Hàng gợi ý mệnh giá tiền mặt nhanh cho thu ngân quầy nhỏ
            var hangMenhGia = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            var menhGiaGoiY = new List<decimal> { canThu };
            foreach (decimal muc in new[] { 50000m, 100000m, 200000m, 500000m })
            {
                if (muc >= canThu && !menhGiaGoiY.Contains(muc))
                {
                    menhGiaGoiY.Add(muc);
                }
            }

            foreach (decimal muc in menhGiaGoiY)
            {
                var nutMenhGia = new Button
                {
                    Text = muc == canThu ? $"Đủ ({DinhDangTien(muc)})" : DinhDangTien(muc),
                    AutoSize = true,
                    Height = 36,
                    Padding = new Padding(8, 0, 8, 0),
                    Margin = new Padding(0, 0, 6, 6)
                };
                KieuNutPhu(nutMenhGia);
                decimal giaTriChon = muc;
                nutMenhGia.Click += (_, _) =>
                {
                    oTienKhachDua.Text = decimal.Truncate(giaTriChon).ToString(CultureInfo.InvariantCulture);
                    oTienKhachDua.SelectionStart = oTienKhachDua.Text.Length;
                    oTienKhachDua.Focus();
                };
                hangMenhGia.Controls.Add(nutMenhGia);
            }

            var thongTinTienThoi = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = XanhQuay,
                Margin = new Padding(2, 4, 2, 14)
            };

            var nutXacNhan = new Button
            {
                Text = "Xác nhận thu tiền",
                Width = 185,
                Height = 44,
                Enabled = false,
                DialogResult = DialogResult.OK,
                Margin = new Padding(0, 0, 8, 0)
            };
            KieuNutVang(nutXacNhan);

            var nutQuayLai = new Button
            {
                Text = "Quay lại sửa đơn",
                Width = 145,
                Height = 44,
                DialogResult = DialogResult.Cancel,
                Margin = Padding.Empty
            };
            KieuNutPhu(nutQuayLai);

            void CapNhatTienThoi()
            {
                string chuoiTien = oTienKhachDua.Text.Trim();
                bool hopLe = decimal.TryParse(
                    chuoiTien, NumberStyles.None, CultureInfo.InvariantCulture,
                    out tienKhachDua);

                nutXacNhan.Enabled = hopLe && tienKhachDua >= canThu;

                if (chuoiTien.Length == 0)
                {
                    thongTinTienThoi.ForeColor = ChuPhu;
                    thongTinTienThoi.Text = "Nhập hoặc chọn số tiền khách đưa.";
                }
                else if (!hopLe)
                {
                    thongTinTienThoi.ForeColor = ChuNguyHiem;
                    thongTinTienThoi.Text = "Chỉ nhập số nguyên VNĐ (ví dụ: 100000).";
                }
                else if (tienKhachDua < canThu)
                {
                    thongTinTienThoi.ForeColor = ChuNguyHiem;
                    thongTinTienThoi.Text = "Còn thiếu: " + DinhDangTien(canThu - tienKhachDua);
                }
                else
                {
                    thongTinTienThoi.ForeColor = XanhQuay;
                    thongTinTienThoi.Text = "Tiền thối lại khách: " + DinhDangTien(tienKhachDua - canThu);
                }
            }

            oTienKhachDua.TextChanged += (_, _) => CapNhatTienThoi();

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };
            // RightToLeft: đưa nút Xác nhận ra ngoài cùng bên phải hoặc trái rõ ràng
            nutXacNhan.Margin = new Padding(8, 0, 0, 0);
            thanhNut.Controls.Add(nutXacNhan);
            thanhNut.Controls.Add(nutQuayLai);

            noiDung.Controls.Add(khungCanThu);
            noiDung.Controls.Add(nhanNhap);
            noiDung.Controls.Add(oTienKhachDua);
            noiDung.Controls.Add(hangMenhGia);
            noiDung.Controls.Add(thongTinTienThoi);
            noiDung.Controls.Add(thanhNut);

            hopThoai.Controls.Add(noiDung);
            hopThoai.AcceptButton = nutXacNhan;
            hopThoai.CancelButton = nutQuayLai;
            hopThoai.ActiveControl = oTienKhachDua;
            CapNhatTienThoi();

            if (hopThoai.ShowDialog(ChuSoHuu()) != DialogResult.OK)
            {
                return;
            }

            if (_maThe.HasValue && !_donBan.HasValue)
            {
                if (!ThaoTacDon(LuuDonBan)) return;
            }

            int maHoaDon;
            _thuTienMat.Enabled = false;
            try
            {
                var cacMon = _donHang.Select(dong =>
                    (dong.MaMon, dong.SoLuong, dong.DonGia)).ToArray();

                maHoaDon = _banHang.LuuHoaDonTienMat(
                    Session.MaNV, cacMon, tienKhachDua, _maKhach, _donBan, _giamGia, Session.IsQuanLy);
            }
            catch (DataException ex)
            {
                _choDoiSoatHoaDon = true;
                _thuTienMat.Enabled = false;
                CapNhatTrangThaiPhucVu();
                MessageBox.Show(ChuSoHuu(), ex.Message, "Cần đối soát",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                _thuTienMat.Enabled = _donHang.Count > 0 && !_choDoiSoatHoaDon;
                MessageBox.Show(ChuSoHuu(), ex.Message, "Chưa lưu hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (ex.Message.Contains("Đơn bàn", StringComparison.Ordinal))
                {
                    DatLaiDonHienTai();
                }
                return;
            }
            catch (SqlException)
            {
                _thuTienMat.Enabled = _donHang.Count > 0 && !_choDoiSoatHoaDon;
                MessageBox.Show(ChuSoHuu(),
                    "Giao dịch SQL không hoàn tất. Giỏ hàng vẫn còn để bạn kiểm tra.",
                    "Chưa lưu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal tienThoi = tienKhachDua - canThu;
            DatLaiDonHienTai();

            MessageBox.Show(
                ChuSoHuu(),
                $"Đã lưu hóa đơn #{maHoaDon}.\nTiền thối: {DinhDangTien(tienThoi)}",
                "Thu tiền mặt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DatLaiDonHienTai()
        {
            _donHang.Clear();
            _giamGia = 0;
            _maThe = _maBan = _donBan = null;
            _chonThe.Text = "Mang đi · Chọn thẻ / Đơn chờ";
            XoaGioNhapMangDi();
            _napLaiThucDon?.Invoke();
            DatKhachLe();
            CapNhatHienThiDon(null);
        }

        private bool ThaoTacDon(Action action)
        {
            if (_choDoiSoatHoaDon) return false;
            try
            {
                action();
                return true;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ChuSoHuu(), ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (ex.Message.Contains("Đơn bàn", StringComparison.Ordinal))
                {
                    DatLaiDonHienTai();
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(ChuSoHuu(),
                    "SQL Server chưa xử lý được đơn. Kiểm tra trạng thái trước khi thử lại.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void LuuDonBan()
        {
            if (_donHang.Count == 0) throw new InvalidOperationException("Chưa có món trong đơn để lưu.");
            _donBan = _banHang.LuuDonBan(Session.MaNV, _maThe, _maBan, _donBan, _maKhach, _giamGia,
                _donHang.Select(d => (d.MaMon, d.SoLuong, d.DonGia)).ToArray(), Session.IsQuanLy);
            _chonThe.Text = _maThe.HasValue ? $"Đơn bàn #{_donBan}" : $"Đơn chờ #{_donBan}";
            CapNhatTrangThaiPhucVu();
        }

        private void ChonTheVaBan()
        {
            if (_donBan.HasValue)
                throw new InvalidOperationException("Hãy hoàn tất đơn đang mở trước khi đổi thẻ.");

            var dsThe = _banHang.TheSo();
            dsThe.Columns.Add("Nhan", typeof(string));
            foreach (DataRow dong in dsThe.Rows)
            {
                string viTri = $"{dong["TenKhuVuc"]} {dong["TenBan"]}".Trim();
                dong["Nhan"] = string.IsNullOrEmpty(viTri)
                    ? $"Thẻ #{dong["SoThe"]} · {dong["TrangThai"]}"
                    : $"Thẻ #{dong["SoThe"]} · {dong["TrangThai"]} ({viTri})";
            }

            using var hop = new Form
            {
                Text = "Chọn thẻ rung và bàn phục vụ",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(480, 0),
                BackColor = MatThe,
                ForeColor = XanhQuay,
                Font = ChuQuay
            };

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(18)
            };

            var the = new ComboBox
            {
                Dock = DockStyle.Fill,
                Width = 430,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Nhan",
                ValueMember = "MaThe",
                DataSource = dsThe,
                Margin = new Padding(0, 4, 0, 12)
            };

            var ban = new ComboBox
            {
                Dock = DockStyle.Fill,
                Width = 430,
                Font = new Font("Segoe UI", 10.5F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Nhan",
                ValueMember = "MaBan",
                DataSource = _banHang.BanTrong(),
                Margin = new Padding(0, 4, 0, 8)
            };

            var goiY = new Label
            {
                AutoSize = true,
                Font = ChuNho,
                ForeColor = ChuPhu,
                Margin = new Padding(0, 0, 0, 14)
            };

            bool DangOQuay() => the.SelectedItem is DataRowView dong && (string)dong["TrangThai"] == "Ở quầy";
            void CapNhatGoiY()
            {
                bool oQuay = DangOQuay();
                ban.Enabled = oQuay;
                goiY.Text = oQuay
                    ? "Thẻ đang ở quầy: chọn bàn trống để cấp thẻ mới cho khách."
                    : "Thẻ đang phục vụ: nhấn 'Xác nhận' để mở lại đơn đang chờ thanh toán.";
            }

            the.SelectedIndexChanged += (_, _) => CapNhatGoiY();
            CapNhatGoiY();

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };

            var dsDonCho = _banHang.DonTamDangMo(Session.MaNV);
            dsDonCho.Columns.Add("Nhan", typeof(string));
            foreach (DataRow dong in dsDonCho.Rows)
            {
                decimal tien = dong["ThanhTien"] is decimal t ? t : 0m;
                dong["Nhan"] = $"Đơn #{dong["MaHD"]} · {dong["NguonDon"]} · {dong["TenKH"]} ({DinhDangTien(tien)})";
            }

            var donChoBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                Width = 430,
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Nhan",
                ValueMember = "MaHD",
                DataSource = dsDonCho,
                Enabled = dsDonCho.Rows.Count > 0,
                Margin = new Padding(0, 4, 0, 10)
            };

            var moDonCho = new Button
            {
                Text = "Mở đơn chờ đã lưu",
                Width = 175,
                Height = 40,
                Enabled = dsDonCho.Rows.Count > 0 && _donHang.Count == 0,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutVang(moDonCho);
            int? maDonChoChon = null;
            moDonCho.Click += (_, _) =>
            {
                if (donChoBox.SelectedValue is int maHd)
                {
                    maDonChoChon = maHd;
                    hop.DialogResult = DialogResult.Yes;
                }
            };

            var chon = new Button
            {
                Text = "Xác nhận chọn thẻ",
                Width = 155,
                Height = 40,
                DialogResult = DialogResult.OK,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutChinhXanh(chon);

            var huy = new Button
            {
                Text = "Đóng",
                Width = 88,
                Height = 40,
                DialogResult = DialogResult.Cancel,
                Margin = Padding.Empty
            };
            KieuNutPhu(huy);

            thanhNut.Controls.Add(chon);
            thanhNut.Controls.Add(moDonCho);
            thanhNut.Controls.Add(huy);

            boCuc.Controls.Add(new Label { Text = "1. Chọn thẻ số", AutoSize = true, Font = ChuNut });
            boCuc.Controls.Add(the);
            boCuc.Controls.Add(new Label { Text = "2. Bàn trống (khi cấp thẻ mới)", AutoSize = true, Font = ChuNut });
            boCuc.Controls.Add(ban);
            boCuc.Controls.Add(goiY);
            boCuc.Controls.Add(new Label
            {
                Text = dsDonCho.Rows.Count > 0
                    ? $"Hoặc mở lại đơn chờ chưa thanh toán ({dsDonCho.Rows.Count} đơn):"
                    : "Chưa có đơn chờ chưa thanh toán:",
                AutoSize = true,
                Font = ChuNut
            });
            boCuc.Controls.Add(donChoBox);
            boCuc.Controls.Add(thanhNut);

            hop.Controls.Add(boCuc);
            hop.AcceptButton = chon;
            hop.CancelButton = huy;

            DialogResult kq = hop.ShowDialog(ChuSoHuu());
            if (kq == DialogResult.Yes && maDonChoChon.HasValue)
            {
                NapDonDangMo(_banHang.ChiTietDonDangMo(maDonChoChon.Value, Session.MaNV, Session.IsQuanLy));
                return;
            }
            if (kq != DialogResult.OK) return;
            if (the.SelectedValue is not int maThe)
                throw new InvalidOperationException("Không có thẻ số khả dụng để chọn.");

            if (DangOQuay())
            {
                if (ban.SelectedValue is not int maBan)
                    throw new InvalidOperationException("Không còn bàn trống để cấp thẻ.");
                _maThe = maThe;
                _maBan = maBan;
                _donBan = null;
                _chonThe.Text = Convert.ToString(((DataRowView)the.SelectedItem)["Nhan"]);
                CapNhatTrangThaiPhucVu();
                return;
            }

            if (!DangOQuay() && _donHang.Count > 0)
                throw new InvalidOperationException("Hãy hoàn tất đơn đang mở trước khi đổi thẻ.");

            NapDonDangMo(_banHang.DonDangMo(maThe, Session.MaNV));
        }

        private void NapDonDangMo(DataTable don)
        {
            if (don.Rows.Count == 0)
                throw new InvalidOperationException("Không tìm thấy đơn mở thuộc nhân viên đang đăng nhập.");

            _donHang.Clear();
            _maThe = don.Columns.Contains("MaThe") && don.Rows[0]["MaThe"] is int maThe ? maThe : null;
            _maBan = don.Columns.Contains("MaBan") && don.Rows[0]["MaBan"] is int maBan ? maBan : null;
            _donBan = (int)don.Rows[0]["MaHD"];
            _giamGia = (decimal)don.Rows[0]["GiamGia"];
            _maKhach = don.Rows[0]["MaKH"] is int maKhach ? maKhach : null;
            string tenKhach = Convert.ToString(don.Rows[0]["TenKH"])?.Trim();
            _tenKhach = string.IsNullOrWhiteSpace(tenKhach) ? null : tenKhach;
            _chonKhach.Text = _tenKhach != null ? "Khách: " + _tenKhach : "Khách lẻ · Chọn khách";
            _chonThe.Text = _maThe.HasValue ? $"Đơn bàn #{_donBan}" : $"Đơn chờ #{_donBan}";
            foreach (DataRow dong in don.Rows)
            {
                if (dong.IsNull("MaMon")) continue;
                var chiTiet = new DongDonHang(
                    (int)dong["MaMon"],
                    (string)dong["TenMon"],
                    (decimal)dong["DonGia"],
                    (int)dong["SoLuongTon"]);
                chiTiet.SoLuong = (int)dong["SoLuong"];
                _donHang.Add(chiTiet);
            }
            CapNhatHienThiDon(null);
        }

        private void NhapGiamGia()
        {
            if (!Session.IsQuanLy || _donHang.Count == 0) return;

            decimal gioiHan = _tongDonHang + _giamGia;
            using var hop = new Form
            {
                Text = "Giảm giá đơn hàng",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(360, 0),
                BackColor = MatThe,
                ForeColor = XanhQuay,
                Font = ChuQuay
            };

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                Padding = new Padding(18)
            };

            var nhan = new Label
            {
                Text = $"Nhập số tiền giảm (tối đa {DinhDangTien(gioiHan)}):",
                AutoSize = true,
                Font = ChuNut,
                Margin = new Padding(0, 0, 0, 8)
            };

            var tien = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Maximum = gioiHan,
                Increment = 1000,
                Value = Math.Min(_giamGia, gioiHan),
                ThousandsSeparator = true,
                Margin = new Padding(0, 0, 0, 14)
            };

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };

            var chon = new Button
            {
                Text = "Áp dụng",
                Width = 110,
                Height = 38,
                DialogResult = DialogResult.OK,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutChinhXanh(chon);

            var boGiam = new Button
            {
                Text = "Đặt 0 đ",
                Width = 90,
                Height = 38,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutPhu(boGiam);
            boGiam.Click += (_, _) => tien.Value = 0;

            var huy = new Button
            {
                Text = "Hủy",
                Width = 80,
                Height = 38,
                DialogResult = DialogResult.Cancel,
                Margin = Padding.Empty
            };
            KieuNutPhu(huy);

            thanhNut.Controls.Add(chon);
            thanhNut.Controls.Add(boGiam);
            thanhNut.Controls.Add(huy);

            boCuc.Controls.Add(nhan);
            boCuc.Controls.Add(tien);
            boCuc.Controls.Add(thanhNut);
            hop.Controls.Add(boCuc);
            hop.AcceptButton = chon;
            hop.CancelButton = huy;

            if (hop.ShowDialog(ChuSoHuu()) != DialogResult.OK) return;
            decimal giamGiaCu = _giamGia;
            _giamGia = tien.Value;
            if (_donBan.HasValue && !ThaoTacDon(LuuDonBan))
            {
                if (_donBan.HasValue)
                {
                    _giamGia = giamGiaCu;
                }
            }
            CapNhatHienThiDon(LayMonDangChon());
        }

        private void DatKhachLe()
        {
            _maKhach = null;
            _tenKhach = null;
            _chonKhach.Text = "Khách lẻ · Chọn khách";
            CapNhatTrangThaiPhucVu();
        }

        private Control TaoThanhChinhDon()
        {
            var khung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty
            };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            // Hàng 1: Giảm / Tăng / Xóa món (tách khoảng cách rõ để tránh bấm nhầm Xóa)
            var hangChinhMon = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 3,
                Margin = new Padding(0, 0, 0, 6)
            };
            hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            hangChinhMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));

            _giamSoLuong.Dock = DockStyle.Fill;
            _giamSoLuong.Height = 38;
            _giamSoLuong.Margin = new Padding(0, 0, 6, 0);
            KieuNutPhu(_giamSoLuong);
            _giamSoLuong.Click += (_, _) => DoiSoLuongMon(-1);

            _tangSoLuong.Dock = DockStyle.Fill;
            _tangSoLuong.Height = 38;
            _tangSoLuong.Margin = new Padding(0, 0, 8, 0);
            KieuNutPhu(_tangSoLuong);
            _tangSoLuong.Click += (_, _) => DoiSoLuongMon(1);

            _xoaMon.Dock = DockStyle.Fill;
            _xoaMon.Height = 38;
            _xoaMon.Margin = Padding.Empty;
            KieuNutNguyHiem(_xoaMon);
            _xoaMon.Click += (_, _) => XoaMonDangChon();

            hangChinhMon.Controls.Add(_giamSoLuong, 0, 0);
            hangChinhMon.Controls.Add(_tangSoLuong, 1, 0);
            hangChinhMon.Controls.Add(_xoaMon, 2, 0);

            // Hàng 2: Xem phiếu tạm tính + Giảm giá (chỉ Quản lý)
            int soCotTienIch = Session.IsQuanLy ? 2 : 1;
            var hangTienIch = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = soCotTienIch,
                Margin = Padding.Empty
            };
            for (int i = 0; i < soCotTienIch; i++)
            {
                hangTienIch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / soCotTienIch));
            }

            _inTamTinh.Dock = DockStyle.Fill;
            _inTamTinh.Height = 38;
            _inTamTinh.Margin = Session.IsQuanLy ? new Padding(0, 0, 6, 0) : Padding.Empty;
            KieuNutPhu(_inTamTinh);
            _inTamTinh.Click += (_, _) =>
            {
                if (_donHang.Count == 0) return;
                try
                {
                    string khach = string.IsNullOrWhiteSpace(_tenKhach) ? "Khách lẻ" : _tenKhach;
                    InvoicePrinter.XemTruoc(
                        ChuSoHuu(),
                        "Phiếu tạm tính",
                        $"{_chonThe.Text} · KH: {khach} · NV: {Session.TenNV}",
                        _donHang.Select(dong => (dong.TenMon, dong.SoLuong, dong.DonGia)).ToArray(),
                        _tongDonHang);
                }
                catch (InvalidPrinterException)
                {
                    MessageBox.Show(ChuSoHuu(), "Hãy cấu hình máy in mặc định rồi thử lại.", Text,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            hangTienIch.Controls.Add(_inTamTinh, 0, 0);

            if (Session.IsQuanLy)
            {
                _nutGiamGia.Dock = DockStyle.Fill;
                _nutGiamGia.Height = 38;
                _nutGiamGia.Margin = Padding.Empty;
                KieuNutPhu(_nutGiamGia);
                _nutGiamGia.Click += (_, _) => NhapGiamGia();
                hangTienIch.Controls.Add(_nutGiamGia, 1, 0);
            }

            khung.Controls.Add(hangChinhMon, 0, 0);
            khung.Controls.Add(hangTienIch, 0, 1);
            return khung;
        }

        private DongDonHang LayMonDangChon()
        {
            if (_bangDon.CurrentRow?.Tag is DongDonHang dong)
            {
                return dong;
            }

            return _bangDon.SelectedRows.Count == 1
                ? _bangDon.SelectedRows[0].Tag as DongDonHang
                : null;
        }

        private void CapNhatNutChinhDon()
        {
            DongDonHang dong = LayMonDangChon();
            bool khoa = _choDoiSoatHoaDon;
            _tangSoLuong.Enabled = !khoa && dong != null && dong.SoLuong < dong.SoLuongTon;
            _giamSoLuong.Enabled = !khoa && dong != null && dong.SoLuong > 1;
            _xoaMon.Enabled = !khoa && dong != null;
            _inTamTinh.Enabled = _donHang.Count > 0;
            _nutGiamGia.Enabled = !khoa && Session.IsQuanLy && _donHang.Count > 0;
        }

        private void DoiSoLuongMon(int thayDoi)
        {
            DongDonHang dong = LayMonDangChon();

            if (dong == null || dong.SoLuong + thayDoi < 1 ||
                dong.SoLuong + thayDoi > dong.SoLuongTon)
            {
                return;
            }

            dong.SoLuong += thayDoi;
            if (_donBan.HasValue && !ThaoTacDon(LuuDonBan))
            {
                dong.SoLuong -= thayDoi;
            }
            CapNhatHienThiDon(dong);
        }

        private void XoaMonDangChon()
        {
            DongDonHang dong = LayMonDangChon();

            if (dong == null)
            {
                return;
            }

            if (_donBan.HasValue && _donHang.Count == 1)
            {
                if (MessageBox.Show(ChuSoHuu(), "Xóa món cuối và trả thẻ về quầy?", Text,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                if (!ThaoTacDon(() => _banHang.BoDonBanRong(_donBan.Value, Session.MaNV, Session.IsQuanLy)))
                {
                    return;
                }
                _maThe = _maBan = _donBan = null;
                _giamGia = 0;
                _chonThe.Text = "Mang đi · Chọn thẻ & bàn";
                DatKhachLe();
            }

            int viTri = _donHang.IndexOf(dong);
            _donHang.RemoveAt(viTri);
            if (_donBan.HasValue && !ThaoTacDon(LuuDonBan))
            {
                if (_donBan.HasValue)
                {
                    _donHang.Insert(viTri, dong);
                }
                return;
            }

            DongDonHang dongKeTiep = _donHang.Count == 0
                ? null
                : _donHang[Math.Min(viTri, _donHang.Count - 1)];

            CapNhatHienThiDon(dongKeTiep);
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

        private static void KieuNutPhu(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = VienQuay;
            nut.FlatAppearance.MouseOverBackColor = NenNutHover;
            nut.FlatAppearance.MouseDownBackColor = NenChon;
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 36);
            nut.BackColor = NenNut;
            nut.ForeColor = XanhQuay;
            nut.Font = ChuNut;
        }

        private static void KieuNutChinhXanh(Button nut)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.BorderColor = XanhQuay;
            nut.FlatAppearance.MouseOverBackColor = XanhDamHover;
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(24, 58, 43);
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 36);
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
            nut.FlatAppearance.MouseOverBackColor = VangHover;
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
            nut.Cursor = Cursors.Hand;
            nut.MinimumSize = new Size(0, 42);
            nut.BackColor = VangQuay;
            nut.ForeColor = XanhQuay;
            nut.Font = ChuThuTien;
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
            nut.MinimumSize = new Size(0, 36);
            nut.BackColor = NenNguyHiem;
            nut.ForeColor = ChuNguyHiem;
            nut.Font = ChuNut;
        }

        private void CapNhatMauNutThuTien()
        {
            _thuTienMat.UseVisualStyleBackColor = false;
            _thuTienMat.FlatStyle = FlatStyle.Flat;
            _thuTienMat.FlatAppearance.BorderSize = 1;
            _thuTienMat.Font = ChuThuTien;

            if (_thuTienMat.Enabled)
            {
                _thuTienMat.BackColor = VangQuay;
                _thuTienMat.ForeColor = XanhQuay;
                _thuTienMat.FlatAppearance.BorderColor = VienVang;
                _thuTienMat.FlatAppearance.MouseOverBackColor = VangHover;
                _thuTienMat.FlatAppearance.MouseDownBackColor = Color.FromArgb(236, 185, 68);
                _thuTienMat.Cursor = Cursors.Hand;
            }
            else
            {
                _thuTienMat.BackColor = NenTat;
                _thuTienMat.ForeColor = ChuTat;
                _thuTienMat.FlatAppearance.BorderColor = VienQuay;
                _thuTienMat.Cursor = Cursors.Default;
            }
        }

        private void CanCotMon(FlowLayoutPanel panel)
        {
            float tiLeDpi = DeviceDpi > 0 ? DeviceDpi / 96F : 1F;
            int khoangCach = (int)Math.Round(10 * tiLeDpi);
            int caoNut = (int)Math.Round(96 * tiLeDpi);
            int rong = panel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 4;

            int nguong4 = (int)Math.Round(740 * tiLeDpi);
            int nguong3 = (int)Math.Round(520 * tiLeDpi);
            int nguong2 = (int)Math.Round(320 * tiLeDpi);

            int soCot = rong >= nguong4 ? 4 : rong >= nguong3 ? 3 : rong >= nguong2 ? 2 : 1;
            int rongNut = Math.Max((int)Math.Round(130 * tiLeDpi), (rong - khoangCach * soCot) / soCot);

            panel.SuspendLayout();
            try
            {
                foreach (Control item in panel.Controls)
                {
                    if (item is Button nut)
                    {
                        nut.Width = rongNut;
                        nut.Height = caoNut;
                        nut.Margin = new Padding(0, 0, khoangCach, khoangCach);
                    }
                    else if (item is Label thongBao)
                    {
                        thongBao.MaximumSize = new Size(Math.Max(200, rong - 12), 0);
                    }
                }
            }
            finally
            {
                panel.ResumeLayout();
            }
        }

        private static void BatDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private static Label TaoTieuDeLon(string noiDung)
        {
            return new Label
            {
                Text = noiDung,
                AutoSize = true,
                Font = ChuTieuDe,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 0, 0, 8)
            };
        }

        private static Label TaoThongBaoRong(string noiDung)
        {
            return new Label
            {
                Text = noiDung,
                AutoSize = true,
                Font = ChuNut,
                ForeColor = ChuPhu,
                Padding = new Padding(8, 12, 8, 12)
            };
        }

        private static string BoDau(string vanBan)
        {
            var ketQua = new StringBuilder();

            foreach (char kyTu in vanBan.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(kyTu) ==
                    UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                ketQua.Append(kyTu switch
                {
                    'đ' => 'd',
                    'Đ' => 'D',
                    _ => kyTu
                });
            }

            return ketQua.ToString();
        }

        private void InitializeComponent()
        {

        }

        private static string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", VanHoaVietNam) + " đ";
        }

        private sealed class ThongTinNutMon
        {
            public ThongTinNutMon(string tenTimKiem, string tenMon, string giaHienThi, string tonHienThi, int soLuongTon)
            {
                TenTimKiem = tenTimKiem;
                TenMon = tenMon;
                GiaHienThi = giaHienThi;
                TonHienThi = tonHienThi;
                SoLuongTon = soLuongTon;
            }

            public string TenTimKiem { get; }
            public string TenMon { get; }
            public string GiaHienThi { get; }
            public string TonHienThi { get; }
            public int SoLuongTon { get; }
        }

        private sealed class OTimMonTextBox : TextBox
        {
            private const int BatDauSoan = 0x010D;
            private const int KetThucSoan = 0x010E;
            private const int CapNhatSoan = 0x010F;
            private const int ChuoiDangSoan = 0x0008;
            private const int ChuoiDaChot = 0x0800;

            private string _truocViTriSoan = string.Empty;
            private string _sauViTriSoan = string.Empty;
            private bool _dangSoan;

            public event Action<string> TuKhoaThayDoi;

            protected override void OnTextChanged(EventArgs e)
            {
                base.OnTextChanged(e);

                if (!_dangSoan)
                {
                    TuKhoaThayDoi?.Invoke(Text);
                }
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == BatDauSoan)
                {
                    LuuViTriSoan();
                }
                else if (m.Msg == CapNhatSoan)
                {
                    long co = m.LParam.ToInt64();

                    if ((co & ChuoiDaChot) != 0)
                    {
                        _dangSoan = false;
                    }
                    else if ((co & ChuoiDangSoan) != 0)
                    {
                        if (!_dangSoan)
                        {
                            LuuViTriSoan();
                        }

                        string chuoi = DocChuoiDangSoan(m.HWnd);

                        if (chuoi != null)
                        {
                            TuKhoaThayDoi?.Invoke(
                                _truocViTriSoan + chuoi + _sauViTriSoan);
                        }
                    }
                }
                else if (m.Msg == KetThucSoan)
                {
                    _dangSoan = false;
                    base.WndProc(ref m);
                    TuKhoaThayDoi?.Invoke(Text);
                    return;
                }

                base.WndProc(ref m);
            }

            private void LuuViTriSoan()
            {
                string noiDung = Text;
                int batDau = Math.Min(SelectionStart, noiDung.Length);
                int ketThuc = Math.Min(batDau + SelectionLength, noiDung.Length);
                _truocViTriSoan = noiDung.Substring(0, batDau);
                _sauViTriSoan = noiDung.Substring(ketThuc);
                _dangSoan = true;
            }

            private static string DocChuoiDangSoan(IntPtr cuaSo)
            {
                IntPtr nguCanh = ImmGetContext(cuaSo);

                if (nguCanh == IntPtr.Zero)
                {
                    return null;
                }

                try
                {
                    int kichThuoc =
                        ImmGetCompositionStringW(nguCanh, ChuoiDangSoan, null, 0);

                    if (kichThuoc <= 0)
                    {
                        return kichThuoc == 0 ? string.Empty : null;
                    }

                    var duLieu = new byte[kichThuoc];
                    int soByte = ImmGetCompositionStringW(
                        nguCanh, ChuoiDangSoan, duLieu, duLieu.Length);

                    return soByte >= 0 && soByte <= duLieu.Length
                        ? Encoding.Unicode.GetString(duLieu, 0, soByte)
                        : null;
                }
                finally
                {
                    ImmReleaseContext(cuaSo, nguCanh);
                }
            }

            [DllImport("imm32.dll", ExactSpelling = true)]
            private static extern IntPtr ImmGetContext(IntPtr hWnd);

            [DllImport("imm32.dll", ExactSpelling = true)]
            private static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hImc);

            [DllImport("imm32.dll", ExactSpelling = true)]
            private static extern int ImmGetCompositionStringW(
                IntPtr hImc, int loai, [Out] byte[] duLieu, int kichThuoc);
        }

        private sealed class DongDonHang
        {
            public DongDonHang(int maMon, string tenMon, decimal donGia, int soLuongTon)
            {
                MaMon = maMon;
                SoLuongTon = soLuongTon;
                TenMon = tenMon;
                DonGia = donGia;
                SoLuong = 1;
            }

            public int MaMon { get; }
            public int SoLuongTon { get; }
            public string TenMon { get; }
            public decimal DonGia { get; }
            public int SoLuong { get; set; }
        }
    }
}
