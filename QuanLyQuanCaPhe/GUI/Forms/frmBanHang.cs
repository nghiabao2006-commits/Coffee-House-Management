using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using QuanLyQuanCaPhe.GUI.Printing;
using System.Linq;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using QuanLyQuanCaPhe.BUS;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmBanHang : Form
    {
        private static readonly CultureInfo VanHoaVietNam =
            CultureInfo.GetCultureInfo("vi-VN");

        private static readonly Color NenQuay = Color.FromArgb(239, 241, 231);
        private static readonly Color MatThe = Color.FromArgb(255, 254, 249);
        private static readonly Color XanhQuay = Color.FromArgb(34, 77, 59);
        private static readonly Color VienQuay = Color.FromArgb(207, 218, 203);
        private static readonly Color NenNut = Color.FromArgb(233, 239, 226);
        private static readonly Color VangQuay = Color.FromArgb(255, 207, 106);
        private static readonly Font ChuQuay = new Font("Segoe UI", 10F);
        private static readonly Font ChuNut = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font ChuTieuDe = new Font("Segoe UI", 18F, FontStyle.Bold);
        private static readonly Font ChuTien = new Font("Segoe UI", 21F, FontStyle.Bold);

        private readonly Label _tomTatTien = new Label();
        private readonly BanHangBUS _banHang = new BanHangBUS();
        private readonly List<DongDonHang> _donHang = new List<DongDonHang>();
        private readonly ListView _danhSachDon = new ListView();
        private readonly Label _tongTien = new Label();
        private readonly Button _thuTienMat = new Button
        {
            Text = "Thu tiền mặt",
            Dock = DockStyle.Fill,
            Height = 48,
            Enabled = false,
            Margin = new Padding(0, 10, 0, 0)
        };
        private decimal _tongDonHang;
        private decimal _giamGia;
        private int? _maKhach;
        private int? _maThe;
        private int? _maBan;
        private int? _donBan;
        private Action _napLaiThucDon;
        private readonly Button _chonThe = new Button { Text = "Mang đi · Chọn thẻ", AutoSize = true };
        private readonly Button _chonKhach = new Button { Text = "Khách lẻ · Chọn khách", AutoSize = true };
        private bool _choDoiSoatHoaDon;
        private readonly Button _tangSoLuong = TaoNutChinhDon("+ Tăng");
        private readonly Button _giamSoLuong = TaoNutChinhDon("− Giảm");
        private readonly Button _xoaMon = TaoNutChinhDon("Xóa món");

        public frmBanHang()
        {
            Text = "Bán hàng";
            BackColor = NenQuay;
            ForeColor = XanhQuay;
            Font = ChuQuay;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14),
                BackColor = NenQuay
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            layout.Controls.Add(TaoKhuThucDon(), 0, 0);
            layout.Controls.Add(TaoKhuDonHang(), 1, 0);
            Controls.Add(layout);
        }

        private Control TaoKhuThucDon()
        {
            var khuThucDon = TaoCot();
            khuThucDon.Margin = new Padding(0, 0, 12, 0);
            khuThucDon.BackColor = MatThe;
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuThucDon.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var oTimKiem = new OTimMonTextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Tìm món theo tên…",
                Font = ChuQuay,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = MatThe,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 8, 0, 12)
            };

            var danhSachMon = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Margin = Padding.Empty
            };

            _napLaiThucDon = () =>
            {
                while (danhSachMon.Controls.Count > 0)
                    danhSachMon.Controls[0].Dispose();

                try
                {
                    foreach (var mon in _banHang.LayMonDangBan())
                    {
                        danhSachMon.Controls.Add(
                            TaoNutMon(mon.MaMon, mon.TenMon, mon.Gia, mon.SoLuongTon));
                    }

                    if (danhSachMon.Controls.Count == 0)
                        danhSachMon.Controls.Add(TaoTieuDe("Chưa có món đang bán."));
                }
                catch (SqlException)
                {
                    danhSachMon.Controls.Add(TaoTieuDe(
                        "Không tải được thực đơn. Kiểm tra kết nối SQL và mở lại Bán hàng."));
                }

                CanCotMon(danhSachMon);
                LocThucDon(danhSachMon, oTimKiem.Text);
            };
            _napLaiThucDon();

            oTimKiem.TuKhoaThayDoi += tuKhoa =>
            {
                LocThucDon(danhSachMon, tuKhoa);
            };

            danhSachMon.Resize += (_, _) => CanCotMon(danhSachMon);
            khuThucDon.Controls.Add(TaoTieuDeLon("Thực đơn"), 0, 0);
            khuThucDon.Controls.Add(oTimKiem, 0, 1);
            khuThucDon.Controls.Add(danhSachMon, 0, 2);

            return khuThucDon;
        }

        private static void LocThucDon(FlowLayoutPanel danhSachMon, string noiDung)
        {
            string[] tuKhoa = BoDau(noiDung)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            danhSachMon.SuspendLayout();

            try
            {
                foreach (Control control in danhSachMon.Controls)
                {
                    if (control is not Button nutMon)
                    {
                        continue;
                    }

                    string tenTimKiem = (string)nutMon.Tag;
                    nutMon.Visible = Array.TrueForAll(tuKhoa, tu =>
                        tenTimKiem.Contains(tu, StringComparison.OrdinalIgnoreCase));
                }
            }
            finally
            {
                danhSachMon.ResumeLayout();
            }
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

        private Control TaoKhuDonHang()
        {
            var khuDonHang = TaoCot();
            khuDonHang.BackColor = MatThe;
            khuDonHang.RowCount = 6;
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            khuDonHang.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            _danhSachDon.Dock = DockStyle.Fill;
            _danhSachDon.BackColor = MatThe;
            _danhSachDon.ForeColor = XanhQuay;
            _danhSachDon.Font = ChuQuay;
            _danhSachDon.BorderStyle = BorderStyle.FixedSingle;
            _danhSachDon.Margin = new Padding(0, 7, 0, 8);
            _danhSachDon.MultiSelect = false;
            _danhSachDon.HideSelection = false;
            _danhSachDon.SelectedIndexChanged += (sender, args) => CapNhatNutChinhDon();
            _danhSachDon.View = View.Details;
            _danhSachDon.FullRowSelect = true;
            _danhSachDon.Columns.Add("Món", 130);
            _danhSachDon.Columns.Add("SL", 40, HorizontalAlignment.Center);
            _danhSachDon.Columns.Add(
                "Thành tiền", 95, HorizontalAlignment.Right);
            _danhSachDon.SizeChanged += (_, _) =>
            {
                int rong = _danhSachDon.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
                _danhSachDon.Columns[1].Width = 38;
                _danhSachDon.Columns[2].Width = Math.Max(84, rong / 3);
                _danhSachDon.Columns[0].Width = Math.Max(70, rong - 38 - _danhSachDon.Columns[2].Width);
            };

            _tongTien.AutoSize = true;
            _tongTien.Margin = new Padding(0, 10, 0, 0);
            _tongTien.Text = DinhDangTien(0);
            _tongTien.Font = ChuTien;
            _tongTien.ForeColor = XanhQuay;
            _tomTatTien.AutoSize = true;
            _tomTatTien.Text = "Tổng thanh toán";
            _tomTatTien.Font = ChuQuay;
            _tomTatTien.ForeColor = XanhQuay;

            var dauDon = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            foreach (var nut in new[] { _chonKhach, _chonThe })
                KieuNut(nut, NenNut);
            dauDon.Controls.Add(_chonKhach);
            _chonKhach.Click += (_, _) =>
            {
                using var form = new frmKhachHang(true);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _maKhach = form.MaKhachDaChon;
                    _chonKhach.Text = form.TenKhachDaChon;
                }
            };
            var boKhach = new Button { Text = "Khách lẻ", AutoSize = true };
            boKhach.Click += (_, _) => DatKhachLe();
            KieuNut(boKhach, NenNut);
            dauDon.Controls.Add(boKhach);
            _chonThe.Click += (_, _) => ThaoTacDon(ChonTheVaBan);
            dauDon.Controls.Add(_chonThe);
            var luuDon = new Button { Text = "Lưu đơn bàn", AutoSize = true };
            luuDon.Click += (_, _) => ThaoTacDon(() =>
            {
                LuuDonBan();
                MessageBox.Show(this, $"Đã lưu đơn #{_donBan}.", Text);
            });
            KieuNut(luuDon, NenNut);
            dauDon.Controls.Add(luuDon);
            var thanhTien = new TableLayoutPanel
            {
                AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 1,
                BackColor = NenNut, Padding = new Padding(10), Margin = new Padding(0, 6, 0, 0)
            };
            thanhTien.Controls.Add(_tomTatTien);
            thanhTien.Controls.Add(_tongTien);
            khuDonHang.Controls.Add(TaoTieuDeLon("Đơn hàng"), 0, 0);
            khuDonHang.Controls.Add(dauDon, 0, 1);
            khuDonHang.Controls.Add(_danhSachDon, 0, 2);
            khuDonHang.Controls.Add(TaoThanhChinhDon(), 0, 3);
            khuDonHang.Controls.Add(thanhTien, 0, 4);
            KieuNut(_thuTienMat, VangQuay);
            _thuTienMat.Height = 54;
            _thuTienMat.Click += (sender, args) => MoHopThuTienMat();
            khuDonHang.Controls.Add(_thuTienMat, 0, 5);
            CapNhatNutChinhDon();

            return khuDonHang;
        }

        private Button TaoNutMon(int maMon, string tenMon, decimal donGia, int soLuongTon)
        {
            var nut = new Button
            {
                Text = soLuongTon > 0
                    ? $"{tenMon}\r\n{DinhDangTien(donGia)}"
                    : $"{tenMon}\r\nHết hàng",
                Enabled = soLuongTon > 0,
                Tag = BoDau(tenMon),
                Width = 150,
                Height = 88,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 8, 0),
                Margin = new Padding(0, 0, 10, 10)
            };

            KieuNut(nut, soLuongTon > 0 ? MatThe : NenNut);
            nut.Click += (sender, args) => ThemMonVaoDon(maMon, tenMon, donGia, soLuongTon);
            return nut;
        }

        private void ThemMonVaoDon(int maMon, string tenMon, decimal donGia, int soLuongTon)
        {
            DongDonHang dong = _donHang.Find(mon => mon.MaMon == maMon);

            if ((dong?.SoLuong ?? 0) >= soLuongTon)
            {
                MessageBox.Show(this, "Số lượng đã đạt mức tồn khi tải thực đơn.",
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
            _danhSachDon.BeginUpdate();

            try
            {
                _danhSachDon.Items.Clear();

                foreach (DongDonHang dong in _donHang)
                {
                    decimal thanhTien = dong.DonGia * dong.SoLuong;
                    tong += thanhTien;

                    var muc = new ListViewItem(dong.TenMon) { Tag = dong };
                    muc.SubItems.Add(dong.SoLuong.ToString());
                    muc.SubItems.Add(DinhDangTien(thanhTien));
                    _danhSachDon.Items.Add(muc);

                    if (dong == dongCanChon)
                    {
                        muc.Selected = true;
                        muc.EnsureVisible();
                    }
                }
            }
            finally
            {
                _danhSachDon.EndUpdate();
            }

            _giamGia = Math.Min(_giamGia, tong);
            _tongDonHang = tong - _giamGia;
            _tomTatTien.Text = _giamGia == 0 ? "Tổng thanh toán" :
                $"Tạm tính {DinhDangTien(tong)}\nGiảm {DinhDangTien(_giamGia)} · Cần thu";
            _tongTien.Text = DinhDangTien(_tongDonHang);
            _thuTienMat.Enabled = _donHang.Count > 0 && !_choDoiSoatHoaDon;
            CapNhatNutChinhDon();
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
                MinimumSize = new Size(420, 0)
            };

            var noiDung = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(18)
            };

            var oTienKhachDua = new TextBox
            {
                Dock = DockStyle.Fill,
                PlaceholderText = "Ví dụ 100000",
                MaxLength = 18
            };

            var thongTinTienThoi = new Label
            {
                AutoSize = true,
                Margin = new Padding(3, 8, 3, 8)
            };

            var nutXacNhan = new Button
            {
                Text = "Xác nhận thu tiền",
                Width = 145,
                Height = 42,
                Enabled = false,
                DialogResult = DialogResult.OK
            };

            var nutQuayLai = new Button
            {
                Text = "Quay lại",
                Width = 95,
                Height = 42,
                DialogResult = DialogResult.Cancel
            };

            void CapNhatTienThoi()
            {
                string chuoiTien = oTienKhachDua.Text.Trim();
                bool hopLe = decimal.TryParse(
                    chuoiTien, NumberStyles.None, CultureInfo.InvariantCulture,
                    out tienKhachDua);

                nutXacNhan.Enabled = hopLe && tienKhachDua >= canThu;

                if (chuoiTien.Length == 0)
                {
                    thongTinTienThoi.Text = "Nhập số tiền khách đưa.";
                }
                else if (!hopLe)
                {
                    thongTinTienThoi.Text = "Nhập số nguyên VND, ví dụ 100000.";
                }
                else if (tienKhachDua < canThu)
                {
                    thongTinTienThoi.Text =
                        "Còn thiếu: " + DinhDangTien(canThu - tienKhachDua);
                }
                else
                {
                    thongTinTienThoi.Text =
                        "Tiền thối: " + DinhDangTien(tienKhachDua - canThu);
                }
            }

            oTienKhachDua.TextChanged += (sender, args) => CapNhatTienThoi();

            var thanhNut = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = false
            };

            hopThoai.BackColor = MatThe;
            oTienKhachDua.Font = ChuQuay;
            thongTinTienThoi.Font = ChuNut;
            thongTinTienThoi.ForeColor = XanhQuay;
            KieuNut(nutXacNhan, VangQuay);
            KieuNut(nutQuayLai, NenNut);
            nutXacNhan.Width = 160;
            thanhNut.Controls.Add(nutXacNhan);
            thanhNut.Controls.Add(nutQuayLai);

            noiDung.Controls.Add(TaoTieuDeLon("Cần thu: " + DinhDangTien(canThu)));
            noiDung.Controls.Add(TaoTieuDe("Tiền khách đưa (VND)"));
            noiDung.Controls.Add(oTienKhachDua);
            noiDung.Controls.Add(thongTinTienThoi);
            noiDung.Controls.Add(thanhNut);

            hopThoai.Controls.Add(noiDung);
            hopThoai.AcceptButton = nutXacNhan;
            hopThoai.CancelButton = nutQuayLai;
            hopThoai.ActiveControl = oTienKhachDua;
            CapNhatTienThoi();

            if (hopThoai.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            if (_maThe.HasValue && !_donBan.HasValue)
            {
                if (!ThaoTacDon(LuuDonBan)) return;
            }

            int maHoaDon;

            try
            {
                var cacMon = _donHang.Select(dong =>
                    (dong.MaMon, dong.SoLuong, dong.DonGia)).ToArray();

                maHoaDon = _banHang.LuuHoaDonTienMat(
                    QuanLyQuanCaPhe.GUI.Session.MaNV, cacMon, tienKhachDua, _maKhach, _donBan, _giamGia);
            }
            catch (DataException ex)
            {
                _choDoiSoatHoaDon = true;
                _thuTienMat.Enabled = false;
                MessageBox.Show(this, ex.Message, "Cần đối soát",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Chưa lưu hóa đơn",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (SqlException)
            {
                MessageBox.Show(this,
                    "Giao dịch SQL không hoàn tất. Giỏ hàng vẫn còn để bạn kiểm tra.",
                    "Chưa lưu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal tienThoi = tienKhachDua - canThu;
            _donHang.Clear();
            _napLaiThucDon?.Invoke();
            DatKhachLe();
            _maThe = _maBan = _donBan = null;
            _chonThe.Text = "Mang đi · Chọn thẻ";
            CapNhatHienThiDon(null);

            MessageBox.Show(
                this,
                $"Đã lưu hóa đơn #{maHoaDon}.\nTiền thối: {DinhDangTien(tienThoi)}",
                "Thu tiền mặt",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool ThaoTacDon(Action action)
        {
            if (_choDoiSoatHoaDon) return false;
            try { action(); return true; }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message, Text); }
            catch (SqlException) { MessageBox.Show(this, "SQL Server chưa xử lý được đơn. Kiểm tra trạng thái trước khi thử lại.", Text); }
            return false;
        }

        private void LuuDonBan()
        {
            if (!_maThe.HasValue) throw new InvalidOperationException("Chọn thẻ và bàn trước.");
            _donBan = _banHang.LuuDonBan(Session.MaNV, _maThe.Value, _maBan, _donBan, _maKhach, _giamGia,
                _donHang.Select(d => (d.MaMon,d.SoLuong,d.DonGia)).ToArray());
            _chonThe.Text = $"Đơn bàn #{_donBan}";
        }

        private void ChonTheVaBan()
        {
            if (_donHang.Count > 0 || _donBan.HasValue)
                throw new InvalidOperationException("Hãy hoàn tất đơn đang mở trước khi đổi thẻ.");

            var dsThe = _banHang.TheSo();
            dsThe.Columns.Add("Nhan", typeof(string));
            foreach (DataRow dong in dsThe.Rows)
                dong["Nhan"] = $"Thẻ #{dong["SoThe"]} · {dong["TrangThai"]} {dong["TenKhuVuc"]} {dong["TenBan"]}";
            using var hop = new Form
            {
                Text = "Chọn thẻ và bàn", ClientSize = new Size(480, 205),
                StartPosition = FormStartPosition.CenterParent
            };
            var cot = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, Padding = new Padding(12) };
            var the = new ComboBox { Width = 430, DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Nhan", ValueMember = "MaThe", DataSource = dsThe };
            var ban = new ComboBox { Width = 430, DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "Nhan", ValueMember = "MaBan", DataSource = _banHang.BanTrong() };
            bool DangOQuay() => the.SelectedItem is DataRowView dong && (string)dong["TrangThai"] == "Ở quầy";
            the.SelectedIndexChanged += (_, _) => ban.Enabled = DangOQuay();
            ban.Enabled = DangOQuay();
            var chon = new Button { Text = "Chọn", AutoSize = true, DialogResult = DialogResult.OK };
            cot.Controls.Add(new Label { Text = "Thẻ số", AutoSize = true }); cot.Controls.Add(the);
            cot.Controls.Add(new Label { Text = "Bàn trống khi cấp thẻ mới", AutoSize = true }); cot.Controls.Add(ban);
            cot.Controls.Add(chon); hop.Controls.Add(cot);
            if (hop.ShowDialog(this) != DialogResult.OK || the.SelectedValue is not int maThe) return;

            if (DangOQuay())
            {
                if (ban.SelectedValue is not int maBan)
                    throw new InvalidOperationException("Không còn bàn trống để cấp thẻ.");
                _maThe=maThe; _maBan=maBan; _donBan=null;
                _chonThe.Text = Convert.ToString(((DataRowView)the.SelectedItem)["Nhan"]);
                return;
            }

            DataTable don = _banHang.DonDangMo(maThe,Session.MaNV);
            if (don.Rows.Count == 0)
                throw new InvalidOperationException("Thẻ chưa có đơn mở thuộc nhân viên đang đăng nhập.");
            _maThe=maThe; _maBan=null; _donBan=(int)don.Rows[0]["MaHD"];
            _giamGia = (decimal)don.Rows[0]["GiamGia"];
            _maKhach = don.Rows[0]["MaKH"] is int maKhach ? maKhach : null;
            _chonKhach.Text = _maKhach.HasValue ? $"Khách #{_maKhach}" : "Khách lẻ · Chọn khách";
            _chonThe.Text=$"Đơn bàn #{_donBan}";
            foreach (DataRow dong in don.Rows)
            {
                if (dong.IsNull("MaMon")) continue;
                var chiTiet = new DongDonHang((int)dong["MaMon"],(string)dong["TenMon"],(decimal)dong["DonGia"],(int)dong["SoLuongTon"]);
                chiTiet.SoLuong=(int)dong["SoLuong"];
                _donHang.Add(chiTiet);
            }
            CapNhatHienThiDon(null);
        }

        private void NhapGiamGia()
        {
            if (!Session.IsQuanLy || _donHang.Count == 0) return;
            using var hop = new Form { Text = "Giảm giá (đ)", ClientSize = new Size(270, 100),
                StartPosition = FormStartPosition.CenterParent };
            var cot = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            var tien = new NumericUpDown { Width = 145, Maximum = _tongDonHang + _giamGia, Value = _giamGia, ThousandsSeparator = true };
            var chon = new Button { Text = "Áp dụng", AutoSize = true, DialogResult = DialogResult.OK };
            cot.Controls.Add(tien); cot.Controls.Add(chon); hop.Controls.Add(cot); hop.AcceptButton = chon;
            if (hop.ShowDialog(this) != DialogResult.OK) return;
            _giamGia = tien.Value;
            CapNhatHienThiDon(LayMonDangChon());
        }

        private void DatKhachLe()
        {
            _maKhach = null;
            _chonKhach.Text = "Khách lẻ · Chọn khách";
        }

        private Control TaoThanhChinhDon()
        {
            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = Padding.Empty
            };

            _tangSoLuong.Click += (sender, args) => DoiSoLuongMon(1);
            _giamSoLuong.Click += (sender, args) => DoiSoLuongMon(-1);
            _xoaMon.Click += (sender, args) => XoaMonDangChon();

            thanhNut.Controls.Add(_tangSoLuong);
            thanhNut.Controls.Add(_giamSoLuong);
            thanhNut.Controls.Add(_xoaMon);
            var inTamTinh = TaoNutChinhDon("Tạm tính");
            inTamTinh.Click += (_, _) =>
            {
                if (_donHang.Count == 0) return;
                try
                {
                    InvoicePrinter.XemTruoc(this, "Phiếu tạm tính", $"{Session.TenNV} · {_chonThe.Text}",
                        _donHang.Select(dong => (dong.TenMon,dong.SoLuong,dong.DonGia)).ToArray(), _tongDonHang);
                }
                catch (InvalidPrinterException)
                {
                    MessageBox.Show(this,"Hãy cấu hình máy in mặc định rồi thử lại.",Text);
                }
            };
            thanhNut.Controls.Add(inTamTinh);
            if (Session.IsQuanLy)
            {
                var giam = TaoNutChinhDon("Giảm giá");
                giam.Click += (_, _) => NhapGiamGia();
                thanhNut.Controls.Add(giam);
            }
            return thanhNut;
        }

        private static Button TaoNutChinhDon(string nhan)
        {
            var nut = new Button
            {
                Text = nhan,
                Width = 88,
                Height = 46,
                Margin = new Padding(0, 4, 6, 4)
            };
            KieuNut(nut, NenNut);
            return nut;
        }

        private DongDonHang LayMonDangChon()
        {
            return _danhSachDon.SelectedItems.Count == 1
                ? _danhSachDon.SelectedItems[0].Tag as DongDonHang
                : null;
        }

        private void CapNhatNutChinhDon()
        {
            DongDonHang dong = LayMonDangChon();
            _tangSoLuong.Enabled = dong != null && dong.SoLuong < dong.SoLuongTon;
            _giamSoLuong.Enabled = dong != null && dong.SoLuong > 1;
            _xoaMon.Enabled = dong != null;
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
                dong.SoLuong -= thayDoi;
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
                if (MessageBox.Show(this,"Xóa món cuối và trả thẻ về quầy?",Text,MessageBoxButtons.YesNo)
                    != DialogResult.Yes) return;
                if (!ThaoTacDon(() => _banHang.BoDonBanRong(_donBan.Value,Session.MaNV))) return;
                _maThe = _maBan = _donBan = null;
                _chonThe.Text = "Mang đi · Chọn thẻ";
                DatKhachLe();
            }

            int viTri = _donHang.IndexOf(dong);
            _donHang.RemoveAt(viTri);
            if (_donBan.HasValue && !ThaoTacDon(LuuDonBan))
            {
                _donHang.Insert(viTri,dong);
                return;
            }

            DongDonHang dongKeTiep = _donHang.Count == 0
                ? null
                : _donHang[Math.Min(viTri, _donHang.Count - 1)];

            CapNhatHienThiDon(dongKeTiep);
        }

        private static TableLayoutPanel TaoCot()
        {
            var cot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12),
                Margin = Padding.Empty
            };

            cot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            return cot;
        }

        private static void KieuNut(Button nut, Color nen)
        {
            nut.UseVisualStyleBackColor = false;
            nut.FlatStyle = FlatStyle.Flat;
            nut.FlatAppearance.BorderColor = VienQuay;
            nut.FlatAppearance.MouseOverBackColor = nen == VangQuay
                ? Color.FromArgb(255, 220, 143) : NenNut;
            nut.FlatAppearance.MouseDownBackColor = Color.FromArgb(210, 225, 209);
            nut.MinimumSize = new Size(0, 34);
            nut.BackColor = nen;
            nut.ForeColor = XanhQuay;
            nut.Font = ChuNut;
        }

        private static void CanCotMon(FlowLayoutPanel panel)
        {
            int rong = panel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2;
            int soCot = rong >= 735 ? 4 : rong >= 525 ? 3 : rong >= 315 ? 2 : 1;
            int rongNut = Math.Max(80, rong / soCot - 10);

            panel.SuspendLayout();
            try
            {
                foreach (Control item in panel.Controls)
                    if (item is Button) item.Width = rongNut;
            }
            finally
            {
                panel.ResumeLayout();
            }
        }

        private static Label TaoTieuDeLon(string noiDung)
        {
            return new Label { Text = noiDung, AutoSize = true, Font = ChuTieuDe, ForeColor = XanhQuay,
                Margin = new Padding(0, 0, 0, 8) };
        }

        private static Label TaoTieuDe(string noiDung)
        {
            return new Label
            {
                Text = noiDung,
                AutoSize = true,
                Margin = Padding.Empty
            };
        }

        private static string DinhDangTien(decimal soTien)
        {
            return soTien.ToString("N0", VanHoaVietNam) + " đ";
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




