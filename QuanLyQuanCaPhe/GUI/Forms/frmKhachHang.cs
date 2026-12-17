using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmKhachHang : Form
    {
        private static readonly CultureInfo VanHoaVietNam = CultureInfo.GetCultureInfo("vi-VN");

        // Bảng màu tham chiếu Web POS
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

        private static readonly Font ChuChinh = new Font("Segoe UI", 10F);
        private static readonly Font ChuNho = new Font("Segoe UI", 9.25F);
        private static readonly Font ChuNhoDam = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        private static readonly Font ChuNut = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static readonly Font ChuTieuDe = new Font("Segoe UI", 14F, FontStyle.Bold);

        private readonly KhachHangBUS _bus = new KhachHangBUS();
        private readonly TextBox _tim = new TextBox
        {
            Width = 250,
            PlaceholderText = "Tìm theo tên hoặc số điện thoại…",
            MaxLength = 100,
            Font = new Font("Segoe UI", 10.5F),
            BorderStyle = BorderStyle.None,
            BackColor = NenPhu,
            ForeColor = XanhQuay
        };
        private readonly DataGridView _bang = TaoBang();
        private readonly Label _thongKe = new Label { AutoSize = true, Font = ChuNhoDam, ForeColor = ChuPhu };
        private readonly bool _chon;

        public int? MaKhachDaChon { get; private set; }
        public string TenKhachDaChon { get; private set; }

        public frmKhachHang(bool chon = false)
        {
            _chon = chon;
            Text = chon ? "Chọn khách hàng thành viên" : "Khách hàng";
            ClientSize = new Size(900, 540);
            MinimumSize = new Size(680, 400);
            StartPosition = FormStartPosition.CenterParent;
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

            // 1. Thẻ thanh công cụ lọc & thao tác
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

            var khungTim = new Panel
            {
                Width = 285,
                Height = 38,
                BackColor = NenPhu,
                Padding = new Padding(10, 7, 10, 5),
                Margin = new Padding(0, 0, 8, 4)
            };
            GanVienKhung(khungTim, VienQuay);
            _tim.Dock = DockStyle.Fill;
            khungTim.Controls.Add(_tim);
            cumTrai.Controls.Add(khungTim);

            Nut(cumTrai, "Tìm khách", Tai, KieuNutChinhXanh);
            Nut(cumTrai, "Tải lại", () =>
            {
                _tim.Clear();
                Tai();
            }, KieuNutPhu);

            Nut(cumTrai, "+ Thêm khách", () => Sua(null), _chon ? KieuNutPhu : KieuNutChinhXanh);
            Nut(cumTrai, "Sửa hồ sơ", () =>
            {
                if (DangChon() is DataRowView dong) Sua(dong);
                else _thongKe.Text = "Hãy chọn một khách hàng trong bảng để sửa.";
            }, KieuNutPhu);
            Nut(cumTrai, "Lịch sử mua", XemLichSu, KieuNutPhu);

            var cumPhai = new FlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = false,
                Margin = Padding.Empty
            };

            if (chon)
            {
                var nutChon = Nut(cumPhai, "Chọn khách này", Chon, KieuNutVang);
                AcceptButton = nutChon;

                var nutDong = new Button
                {
                    Text = "Đóng",
                    AutoSize = true,
                    Height = 38,
                    Padding = new Padding(12, 0, 12, 0),
                    Margin = new Padding(6, 0, 0, 4),
                    DialogResult = DialogResult.Cancel
                };
                KieuNutPhu(nutDong);
                cumPhai.Controls.Add(nutDong);
                CancelButton = nutDong;

                _bang.CellDoubleClick += (_, e) =>
                {
                    if (e.RowIndex >= 0) Chon();
                };
            }
            else
            {
                _bang.CellDoubleClick += (_, e) =>
                {
                    if (e.RowIndex >= 0 && DangChon() is DataRowView dong) Sua(dong);
                };

                if (Session.IsQuanLy)
                {
                    Nut(cumPhai, "Xóa khách", Xoa, KieuNutNguyHiem);
                }
            }

            _tim.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ThucHien(Tai);
                }
            };

            bangCongCu.Controls.Add(cumTrai, 0, 0);
            bangCongCu.Controls.Add(cumPhai, 1, 0);

            // 2. Khung bảng dữ liệu khách hàng
            var theBang = TaoKhungThe(new Padding(0, 0, 0, 8));
            theBang.Controls.Add(_bang);

            _bang.CellFormatting += (_, e) =>
            {
                if (e.RowIndex < 0 || e.Value == null) return;
                if (_bang.Columns[e.ColumnIndex].Name == "TrangThai")
                {
                    string tt = Convert.ToString(e.Value);
                    e.CellStyle.Font = ChuNhoDam;
                    e.CellStyle.ForeColor = tt == "Đang hoạt động" ? XanhQuay : ChuNguyHiem;
                }
            };

            // 3. Thanh trạng thái chân trang
            var chanTrang = new Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(4, 2, 4, 2)
            };
            chanTrang.Controls.Add(_thongKe);

            boCuc.Controls.Add(bangCongCu, 0, 0);
            boCuc.Controls.Add(theBang, 0, 1);
            boCuc.Controls.Add(chanTrang, 0, 2);
            Controls.Add(boCuc);

            Load += (_, _) => ThucHien(Tai);
        }

        private void Tai()
        {
            DataTable duLieu = _bus.Tim(_tim.Text, _chon);
            _bang.DataSource = duLieu;

            if (_bang.Columns["MaKH"] != null)
            {
                _bang.Columns["MaKH"].Visible = false;
            }
            DinhDangCot(_bang, "TenKH", "Tên khách hàng", 26F, 140);
            DinhDangCot(_bang, "SoDienThoai", "Số điện thoại", 16F, 110);
            DinhDangCot(_bang, "DiaChi", "Địa chỉ", 30F, 150);
            DinhDangCot(_bang, "DiemTichLuy", "Điểm tích lũy", 13F, 95, canPhai: true, dinhDangSo: true);
            DinhDangCot(_bang, "TrangThai", "Trạng thái", 15F, 115);

            string goiY = _chon
                ? "  ·  Nhấp đúp vào dòng khách hàng hoặc nhấn 'Chọn khách này'."
                : "  ·  Nhấp đúp vào dòng để sửa nhanh thông tin.";
            _thongKe.Text = duLieu.Rows.Count == 0
                ? "Không tìm thấy khách hàng phù hợp."
                : $"Hiển thị {duLieu.Rows.Count} khách hàng{goiY}";
        }

        private static void DinhDangCot(
            DataGridView bang, string tenCot, string tieuDe, float tiLe, int rongToiThieu,
            bool canPhai = false, bool dinhDangSo = false)
        {
            DataGridViewColumn cot = bang.Columns[tenCot];
            if (cot == null) return;
            cot.HeaderText = tieuDe;
            cot.FillWeight = tiLe;
            cot.MinimumWidth = rongToiThieu;
            if (dinhDangSo)
            {
                cot.DefaultCellStyle.Format = "N0";
                cot.DefaultCellStyle.FormatProvider = VanHoaVietNam;
                cot.DefaultCellStyle.Font = ChuNut;
            }
            if (canPhai)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private DataRowView DangChon() => _bang.CurrentRow?.DataBoundItem as DataRowView;

        private void Chon()
        {
            if (DangChon() is not DataRowView dong)
            {
                _thongKe.Text = "Hãy chọn một khách hàng trước.";
                return;
            }
            MaKhachDaChon = (int)dong["MaKH"];
            TenKhachDaChon = (string)dong["TenKH"];
            DialogResult = DialogResult.OK;
        }

        private void Sua(DataRowView dong)
        {
            using var form = new Form
            {
                Text = dong == null ? "Thêm khách hàng mới" : "Cập nhật hồ sơ khách hàng",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(440, 0),
                BackColor = MatThe,
                ForeColor = XanhQuay,
                Font = ChuChinh
            };

            var layout = new TableLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(20)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            var tieuDe = new Label
            {
                Text = dong == null ? "Thông tin khách hàng mới" : $"Hồ sơ: {dong["TenKH"]}",
                AutoSize = true,
                Font = ChuTieuDe,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 0, 0, 12)
            };
            layout.Controls.Add(tieuDe);

            TextBox ten = O(layout, "Tên khách hàng (*)", dong?["TenKH"], 100, "Ví dụ: Nguyễn Văn An");
            TextBox sdt = O(layout, "Số điện thoại", dong?["SoDienThoai"], 25, "Ví dụ: 0901234567");
            TextBox diaChi = O(layout, "Địa chỉ", dong?["DiaChi"], 200, "Số nhà, đường, quận/huyện");

            var active = new CheckBox
            {
                Text = "Đang hoạt động (cho phép tích điểm khi mua hàng)",
                AutoSize = true,
                Font = ChuNut,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 4, 0, 16),
                Checked = dong == null || Convert.ToString(dong["TrangThai"]) == "Đang hoạt động"
            };
            layout.Controls.Add(active);

            var thanhNut = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = Padding.Empty
            };

            var luu = new Button
            {
                Text = "Lưu hồ sơ",
                Width = 130,
                Height = 40,
                Margin = new Padding(8, 0, 0, 0)
            };
            KieuNutChinhXanh(luu);
            luu.Click += (_, _) => ThucHien(() =>
            {
                int ma = _bus.Luu(new KhachHangDTO(
                    dong == null ? 0 : (int)dong["MaKH"],
                    ten.Text,
                    sdt.Text,
                    diaChi.Text,
                    active.Checked));
                if (_chon && active.Checked)
                {
                    MaKhachDaChon = ma;
                    TenKhachDaChon = ten.Text.Trim();
                }
                form.DialogResult = DialogResult.OK;
            });

            var huy = new Button
            {
                Text = "Hủy",
                Width = 90,
                Height = 40,
                DialogResult = DialogResult.Cancel,
                Margin = Padding.Empty
            };
            KieuNutPhu(huy);

            thanhNut.Controls.Add(luu);
            thanhNut.Controls.Add(huy);
            layout.Controls.Add(thanhNut);

            form.AcceptButton = luu;
            form.CancelButton = huy;
            form.Controls.Add(layout);

            if (form.ShowDialog(ChuSoHuu()) != DialogResult.OK) return;
            if (_chon && MaKhachDaChon.HasValue) DialogResult = DialogResult.OK;
            else Tai();
        }

        private void Xoa()
        {
            if (!Session.IsQuanLy || DangChon() is not DataRowView dong) return;
            if (MessageBox.Show(ChuSoHuu(), $"Xóa hồ sơ khách hàng '{dong["TenKH"]}'?", "Khách hàng",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            _bus.Xoa((int)dong["MaKH"], Session.IsQuanLy);
            Tai();
        }

        private void XemLichSu()
        {
            if (DangChon() is not DataRowView dong)
            {
                _thongKe.Text = "Chọn một khách hàng để xem lịch sử mua hàng.";
                return;
            }

            using var form = new Form
            {
                Text = $"Lịch sử mua hàng · {dong["TenKH"]}",
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(740, 420),
                MinimumSize = new Size(560, 320),
                ShowInTaskbar = false,
                MinimizeBox = false,
                BackColor = NenQuay,
                ForeColor = XanhQuay,
                Font = ChuChinh
            };

            var boCuc = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(14)
            };
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            DataTable lichSu = _bus.LichSu((int)dong["MaKH"]);
            var tómTat = new Label
            {
                Text = $"Khách hàng: {dong["TenKH"]}  ·  Điểm tích lũy: {Convert.ToInt32(dong["DiemTichLuy"]).ToString("N0", VanHoaVietNam)} điểm  ·  {lichSu.Rows.Count} giao dịch gần nhất",
                AutoSize = true,
                Font = ChuNut,
                ForeColor = XanhQuay,
                Margin = new Padding(0, 0, 0, 10)
            };

            var theBang = TaoKhungThe(new Padding(0, 0, 0, 10));
            var bang = TaoBang();
            theBang.Controls.Add(bang);
            bang.DataSource = lichSu;

            form.Shown += (_, _) =>
            {
                DinhDangCot(bang, "MaHD", "Mã HĐ", 12F, 70);
                if (bang.Columns["NgayThanhToan"] != null)
                {
                    bang.Columns["NgayThanhToan"].HeaderText = "Thời gian thanh toán";
                    bang.Columns["NgayThanhToan"].FillWeight = 28F;
                    bang.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
                DinhDangCot(bang, "ThanhTien", "Thành tiền (đ)", 22F, 110, canPhai: true, dinhDangSo: true);
                DinhDangCot(bang, "PhuongThucThanhToan", "Phương thức", 18F, 100);
                DinhDangCot(bang, "TrangThai", "Trạng thái", 20F, 110);
            };

            var dongNut = new Button
            {
                Text = "Đóng",
                Width = 100,
                Height = 38,
                Anchor = AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };
            KieuNutPhu(dongNut);

            boCuc.Controls.Add(tómTat, 0, 0);
            boCuc.Controls.Add(theBang, 0, 1);
            boCuc.Controls.Add(dongNut, 0, 2);
            form.CancelButton = dongNut;
            form.Controls.Add(boCuc);
            form.ShowDialog(ChuSoHuu());
        }

        private static TextBox O(TableLayoutPanel layout, string nhan, object value, int max, string goiY)
        {
            layout.Controls.Add(new Label
            {
                Text = nhan,
                AutoSize = true,
                Font = ChuNhoDam,
                ForeColor = ChuPhu,
                Margin = new Padding(0, 0, 0, 4)
            });

            var o = new TextBox
            {
                Dock = DockStyle.Fill,
                Width = 380,
                MaxLength = max,
                PlaceholderText = goiY,
                Font = new Font("Segoe UI", 10.5F),
                Text = Convert.ToString(value) ?? string.Empty,
                Margin = new Padding(0, 0, 0, 12)
            };
            layout.Controls.Add(o);
            return o;
        }

        private Button Nut(Control container, string text, Action action, Action<Button> kieu)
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
            nut.Click += (_, _) => ThucHien(action);
            container.Controls.Add(nut);
            return nut;
        }

        private IWin32Window ChuSoHuu() => TopLevel ? this : (Parent?.FindForm() ?? (IWin32Window)this);

        private void ThucHien(Action action)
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
                MessageBox.Show(ChuSoHuu(), "SQL Server chưa xử lý được yêu cầu.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static DataGridView TaoBang()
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
