using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmNhapHang : Form
    {
        private static readonly CultureInfo VanHoaVietNam = CultureInfo.GetCultureInfo("vi-VN");

        // Bảng màu tham chiếu Web POS (Nhập kho / Báo giá)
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

        private readonly NhapHangBUS _bus = new NhapHangBUS();
        private readonly DataGridView _bang = Bang();
        private readonly Label _thongKe = new Label { AutoSize = true, Font = ChuNhoDam, ForeColor = ChuPhu };

        public frmNhapHang()
        {
            Text = "Nhập hàng";
            BackColor = NenQuay;
            ForeColor = XanhQuay;
            Font = ChuChinh;
            DoubleBuffered = true;

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10),
                BackColor = NenQuay
            };
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 1. Thẻ thanh công cụ: tách nút Xác nhận nhập kho và Hủy phiếu sang 2 phía để tránh bấm nhầm
            var bangCongCu = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(10, 8, 10, 6),
                Margin = new Padding(0, 0, 0, 8),
                BackColor = MatThe
            };
            GanVienKhung(bangCongCu, VienQuay);
            bangCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bangCongCu.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var cumTrai = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = true,
                Margin = Padding.Empty
            };

            Nut(cumTrai, "+ Phiếu nhập mới", () => Mo(null), KieuNutChinhXanh);
            Nut(cumTrai, "Xem / Sửa phiếu", () =>
            {
                if (Chon() is DataRowView dong) Mo(dong);
                else _thongKe.Text = "Hãy chọn một phiếu nhập trong bảng.";
            }, KieuNutPhu);
            Nut(cumTrai, "Xác nhận nhập kho", () => Chot(true), KieuNutVang);
            Nut(cumTrai, "Tải lại", Tai, KieuNutPhu);

            var cumPhai = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Margin = Padding.Empty
            };
            Nut(cumPhai, "Hủy phiếu chờ", () => Chot(false), KieuNutNguyHiem);

            bangCongCu.Controls.Add(cumTrai, 0, 0);
            bangCongCu.Controls.Add(cumPhai, 1, 0);

            // 2. Bảng danh sách phiếu nhập
            _bang.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && Chon() is DataRowView dong) Mo(dong);
            };

            _bang.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.Value == null) return;
                if (_bang.Columns[e.ColumnIndex].Name == "TrangThai")
                {
                    string tt = Convert.ToString(e.Value);
                    e.CellStyle.Font = ChuNhoDam;
                    e.CellStyle.ForeColor = tt == "Đã xác nhận"
                        ? XanhQuay
                        : tt == "Chờ xác nhận" ? ChuCho : ChuNguyHiem;
                }
            };

            var theBang = TaoKhungThe(new Padding(0, 0, 0, 8));
            theBang.Controls.Add(_bang);

            boCuc.Controls.Add(bangCongCu, 0, 0);
            boCuc.Controls.Add(theBang, 0, 1);
            boCuc.Controls.Add(_thongKe, 0, 2);
            Controls.Add(boCuc);

            Load += (_, _) => Lam(Tai);
        }

        private DataRowView Chon() => _bang.CurrentRow?.DataBoundItem as DataRowView;

        private void Tai()
        {
            if (!Session.IsQuanLy) return;
            DataTable ds = _bus.DanhSach();
            _bang.DataSource = ds;

            if (_bang.Columns["MaNCC"] != null)
            {
                _bang.Columns["MaNCC"].Visible = false;
            }
            DinhDangCot(_bang, "MaPN", "Mã phiếu", 10F, 75);
            DinhDangCot(_bang, "TenNCC", "Nhà cung cấp", 26F, 150);
            DinhDangCot(_bang, "NgayNhap", "Ngày lập", 18F, 135, dinhDangNgay: true);
            DinhDangCot(_bang, "TongTien", "Tổng tiền (đ)", 16F, 115, laTien: true);
            DinhDangCot(_bang, "TrangThai", "Trạng thái", 14F, 115);
            DinhDangCot(_bang, "GhiChu", "Ghi chú", 22F, 130);

            int soCho = 0;
            foreach (DataRow r in ds.Rows)
            {
                if (Convert.ToString(r["TrangThai"]) == "Chờ xác nhận") soCho++;
            }

            _thongKe.Text = ds.Rows.Count == 0
                ? "Chưa có phiếu nhập kho nào. Nhấn '+ Phiếu nhập mới' để bắt đầu."
                : $"Hiển thị {ds.Rows.Count} phiếu nhập ({soCho} phiếu đang chờ xác nhận)  ·  Nhấp đúp vào dòng để xem hoặc sửa.";
        }

        private static void DinhDangCot(
            DataGridView bang, string tenCot, string tieuDe, float tiLe, int rongToiThieu,
            bool laTien = false, bool dinhDangNgay = false, bool canGiua = false)
        {
            DataGridViewColumn cot = bang.Columns[tenCot];
            if (cot == null) return;
            cot.HeaderText = tieuDe;
            cot.FillWeight = tiLe;
            cot.MinimumWidth = rongToiThieu;

            if (dinhDangNgay)
            {
                cot.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                cot.DefaultCellStyle.FormatProvider = VanHoaVietNam;
            }
            else if (laTien)
            {
                cot.DefaultCellStyle.Format = "N0";
                cot.DefaultCellStyle.FormatProvider = VanHoaVietNam;
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.DefaultCellStyle.Font = ChuNut;
            }
            else if (canGiua)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                cot.DefaultCellStyle.Font = ChuNut;
            }
        }

        private void Chot(bool xacNhan)
        {
            if (!Session.IsQuanLy || Chon() is not DataRowView dong)
            {
                _thongKe.Text = "Hãy chọn một phiếu chờ xác nhận trước.";
                return;
            }
            int maPhieu = (int)dong["MaPN"];
            string text = xacNhan
                ? $"Xác nhận phiếu nhập #{maPhieu} và cộng tồn kho + cập nhật giá nhập?"
                : $"Hủy phiếu nhập #{maPhieu} đã chọn?";
            if (MessageBox.Show(ChuSoHuu(), text, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            _bus.Chot(maPhieu, xacNhan, Session.IsQuanLy);
            Tai();
        }

        private void Mo(DataRowView phieu)
        {
            if (!Session.IsQuanLy) return;
            int ma = phieu == null ? 0 : (int)phieu["MaPN"];
            bool sua = phieu == null || (string)phieu["TrangThai"] == "Chờ xác nhận";

            using var hop = new Form
            {
                Text = ma == 0 ? "Lập phiếu nhập kho mới" : $"Chi tiết phiếu nhập #{ma} ({phieu["TrangThai"]})",
                ClientSize = new Size(900, 560),
                MinimumSize = new Size(720, 440),
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                MinimizeBox = false,
                BackColor = NenQuay,
                ForeColor = XanhQuay,
                Font = ChuChinh
            };

            var cacMon = new Dictionary<int, ChiTietPhieuNhapDTO>();
            var danhMuc = _bus.Mon();
            var tenMon = danhMuc.Rows.Cast<DataRow>().ToDictionary(d => (int)d["MaMon"], d => (string)d["TenMon"]);

            if (ma != 0)
            {
                foreach (DataRow dong in _bus.ChiTiet(ma).Rows)
                {
                    var ct = new ChiTietPhieuNhapDTO(
                        (int)dong["MaMon"],
                        (int)dong["SoLuong"],
                        (decimal)dong["DonGiaNhap"]);
                    cacMon.Add(ct.MaMon, ct);
                }
            }

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = sua ? 4 : 3,
                Padding = new Padding(14)
            };
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 0: NCC + Ghi chú
            if (sua)
            {
                boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // 1: Thêm dòng món
            }
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Bảng dòng món
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize)); // Chân tổng tiền + nút lưu

            // Khối 1: Nhà cung cấp & Ghi chú
            var bangThongTin = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 2,
                Padding = new Padding(12, 10, 12, 10),
                Margin = new Padding(0, 0, 0, 10),
                BackColor = MatThe
            };
            GanVienKhung(bangThongTin, VienQuay);
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            bangThongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));

            var ncc = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.25F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "TenNCC",
                ValueMember = "MaNCC",
                Enabled = sua,
                Margin = new Padding(0, 4, 12, 0)
            };
            var nhaCungCap = _bus.NhaCungCap();
            nhaCungCap.DefaultView.RowFilter = phieu == null
                ? "TrangThai = 'Đang hợp tác'"
                : $"TrangThai = 'Đang hợp tác' OR MaNCC = {(int)phieu["MaNCC"]}";
            ncc.DataSource = nhaCungCap.DefaultView;
            if (phieu != null) ncc.SelectedValue = phieu["MaNCC"];

            var ghiChu = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = Convert.ToString(phieu?["GhiChu"]) ?? string.Empty,
                PlaceholderText = "Ghi chú lô hàng, số chứng từ nhà cung cấp…",
                MaxLength = 250,
                Font = new Font("Segoe UI", 10.25F),
                Enabled = sua,
                Margin = new Padding(0, 4, 0, 0)
            };

            bangThongTin.Controls.Add(TaoNhanTruong("Nhà cung cấp (*)"), 0, 0);
            bangThongTin.Controls.Add(TaoNhanTruong("Ghi chú phiếu nhập"), 1, 0);
            bangThongTin.Controls.Add(ncc, 0, 1);
            bangThongTin.Controls.Add(ghiChu, 1, 1);

            // Các control thêm/sửa dòng chi tiết
            var mon = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.25F),
                DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "TenMon",
                ValueMember = "MaMon",
                DataSource = danhMuc,
                Margin = new Padding(0, 4, 10, 0)
            };
            var soLuong = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = int.MaxValue,
                Font = new Font("Segoe UI", 10.25F),
                ThousandsSeparator = true,
                Margin = new Padding(0, 4, 10, 0)
            };
            var gia = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Maximum = 999999999999999999m,
                Increment = 1000,
                Font = new Font("Segoe UI", 10.25F),
                ThousandsSeparator = true,
                Margin = new Padding(0, 4, 12, 0)
            };

            var bang = Bang();
            var tong = new Label
            {
                AutoSize = true,
                Font = ChuTieuDe,
                ForeColor = XanhQuay,
                Anchor = AnchorStyles.Left,
                Margin = Padding.Empty
            };

            void DinhDangBangChiTiet()
            {
                if (bang.Columns["MaMon"] != null)
                {
                    bang.Columns["MaMon"].Visible = false;
                }
                DinhDangCot(bang, "Mon", "Món nhập kho", 42F, 160);
                DinhDangCot(bang, "SoLuong", "Số lượng", 14F, 80, canGiua: true);
                DinhDangCot(bang, "DonGiaNhap", "Đơn giá nhập (đ)", 22F, 120, laTien: true);
                DinhDangCot(bang, "ThanhTien", "Thành tiền (đ)", 22F, 130, laTien: true);
            }

            void HienThi()
            {
                var table = new DataTable();
                table.Columns.Add("MaMon", typeof(int));
                table.Columns.Add("Mon", typeof(string));
                table.Columns.Add("SoLuong", typeof(int));
                table.Columns.Add("DonGiaNhap", typeof(decimal));
                table.Columns.Add("ThanhTien", typeof(decimal));

                decimal total = 0;
                foreach (var ct in cacMon.Values.OrderBy(c => c.MaMon))
                {
                    decimal tien = ct.SoLuong * ct.DonGiaNhap;
                    table.Rows.Add(ct.MaMon, tenMon[ct.MaMon], ct.SoLuong, ct.DonGiaNhap, tien);
                    total += tien;
                }
                bang.DataSource = table;
                if (hop.Visible)
                {
                    DinhDangBangChiTiet();
                }

                tong.Text = $"Tổng tiền phiếu ({cacMon.Count} dòng):  {total.ToString("N0", VanHoaVietNam)} đ";
            }

            bang.SelectionChanged += (_, _) =>
            {
                if (bang.CurrentRow?.DataBoundItem is DataRowView dong &&
                    cacMon.TryGetValue((int)dong["MaMon"], out var ct))
                {
                    mon.SelectedValue = ct.MaMon;
                    soLuong.Value = ct.SoLuong;
                    gia.Value = ct.DonGiaNhap;
                }
            };

            int rowIndex = 0;
            boCuc.Controls.Add(bangThongTin, 0, rowIndex++);

            if (sua)
            {
                var bangThemMon = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    ColumnCount = 5,
                    RowCount = 2,
                    Padding = new Padding(12, 10, 12, 10),
                    Margin = new Padding(0, 0, 0, 10),
                    BackColor = MatThe
                };
                GanVienKhung(bangThemMon, VienQuay);
                bangThemMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
                bangThemMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
                bangThemMon.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
                bangThemMon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                bangThemMon.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

                bangThemMon.Controls.Add(TaoNhanTruong("Chọn món"), 0, 0);
                bangThemMon.Controls.Add(TaoNhanTruong("Số lượng"), 1, 0);
                bangThemMon.Controls.Add(TaoNhanTruong("Đơn giá nhập (VNĐ)"), 2, 0);

                bangThemMon.Controls.Add(mon, 0, 1);
                bangThemMon.Controls.Add(soLuong, 1, 1);
                bangThemMon.Controls.Add(gia, 2, 1);

                var nutThemDong = new Button
                {
                    Text = "+ Thêm / Cập nhật",
                    AutoSize = true,
                    Height = 36,
                    Padding = new Padding(12, 0, 12, 0),
                    Margin = new Padding(0, 2, 8, 0)
                };
                KieuNutChinhXanh(nutThemDong);
                nutThemDong.MinimumSize = new Size(0, 34);
                nutThemDong.Click += (_, _) => Lam(() =>
                {
                    if (mon.SelectedValue is not int maMon) return;
                    cacMon[maMon] = new ChiTietPhieuNhapDTO(maMon, (int)soLuong.Value, gia.Value);
                    HienThi();
                });

                var nutXoaDong = new Button
                {
                    Text = "Xóa dòng",
                    AutoSize = true,
                    Height = 36,
                    Padding = new Padding(10, 0, 10, 0),
                    Margin = new Padding(0, 2, 0, 0)
                };
                KieuNutNguyHiem(nutXoaDong);
                nutXoaDong.MinimumSize = new Size(0, 34);
                nutXoaDong.Click += (_, _) => Lam(() =>
                {
                    if (bang.CurrentRow?.DataBoundItem is not DataRowView dong) return;
                    cacMon.Remove((int)dong["MaMon"]);
                    HienThi();
                });

                bangThemMon.Controls.Add(nutThemDong, 3, 1);
                bangThemMon.Controls.Add(nutXoaDong, 4, 1);
                boCuc.Controls.Add(bangThemMon, 0, rowIndex++);
            }

            var theBangChiTiet = TaoKhungThe(new Padding(0, 0, 0, 10));
            theBangChiTiet.Controls.Add(bang);
            boCuc.Controls.Add(theBangChiTiet, 0, rowIndex++);

            // Chân hộp thoại: Tổng tiền bên trái, Lưu & Đóng bên phải
            var bangChan = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(14, 10, 14, 10),
                BackColor = MatThe
            };
            GanVienKhung(bangChan, VienQuay);
            bangChan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bangChan.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var cumNutChan = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };

            var nutDong = new Button
            {
                Text = "Đóng",
                Width = 96,
                Height = 40,
                DialogResult = DialogResult.Cancel,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutPhu(nutDong);
            cumNutChan.Controls.Add(nutDong);

            if (sua)
            {
                var nutLuuPhieu = new Button
                {
                    Text = "Lưu phiếu chờ xác nhận",
                    AutoSize = true,
                    Height = 40,
                    Padding = new Padding(14, 0, 14, 0),
                    Margin = Padding.Empty
                };
                KieuNutChinhXanh(nutLuuPhieu);
                nutLuuPhieu.Click += (_, _) => Lam(() =>
                {
                    if (ncc.SelectedValue is not int maNcc)
                        throw new InvalidOperationException("Chọn nhà cung cấp.");
                    _bus.Luu(
                        new PhieuNhapDTO(ma, maNcc, ghiChu.Text.Trim(), cacMon.Values.ToList()),
                        Session.MaNV,
                        Session.IsQuanLy);
                    hop.DialogResult = DialogResult.OK;
                });
                cumNutChan.Controls.Add(nutLuuPhieu);
            }

            bangChan.Controls.Add(tong, 0, 0);
            bangChan.Controls.Add(cumNutChan, 1, 0);
            boCuc.Controls.Add(bangChan, 0, rowIndex);

            hop.CancelButton = nutDong;
            hop.Controls.Add(boCuc);
            hop.Shown += (_, _) => DinhDangBangChiTiet();
            HienThi();

            if (hop.ShowDialog(ChuSoHuu()) == DialogResult.OK) Tai();
        }

        private static Label TaoNhanTruong(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = ChuNhoDam,
                ForeColor = ChuPhu,
                Margin = Padding.Empty
            };
        }

        private void Nut(Control thanh, string text, Action action, Action<Button> kieu)
        {
            var nut = new Button
            {
                Text = text,
                AutoSize = true,
                Height = 38,
                Padding = new Padding(12, 0, 12, 0),
                Margin = new Padding(0, 0, 8, 4)
            };
            kieu(nut);
            nut.Click += (_, _) => Lam(action);
            thanh.Controls.Add(nut);
        }

        private IWin32Window ChuSoHuu() => TopLevel ? this : (Parent?.FindForm() ?? (IWin32Window)this);

        private void Lam(Action action)
        {
            try
            {
                action();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ChuSoHuu(), ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show(ChuSoHuu(),
                    "SQL Server chưa xử lý được phiếu nhập. Tải lại để đối chiếu trạng thái.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static DataGridView Bang()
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
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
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
