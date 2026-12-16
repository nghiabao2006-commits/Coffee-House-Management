using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.GUI.Forms
{
    public class frmNhapHang : Form
    {
        private readonly NhapHangBUS _bus = new NhapHangBUS();
        private readonly DataGridView _bang = Bang();

        public frmNhapHang()
        {
            Text = "Nhập hàng";
            var thanh = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            Nut(thanh, "Phiếu mới", () => Mo(null));
            Nut(thanh, "Xem / sửa phiếu", () => { if (Chon() is DataRowView dong) Mo(dong); });
            Nut(thanh, "Xác nhận nhập", () => Chot(true));
            Nut(thanh, "Hủy phiếu", () => Chot(false));
            Nut(thanh, "Tải lại", Tai);
            Controls.Add(_bang);
            Controls.Add(thanh);
            Load += (_, _) => Lam(Tai);
        }

        private DataRowView Chon() => _bang.CurrentRow?.DataBoundItem as DataRowView;
        private void Tai()
        {
            if (!Session.IsQuanLy) return;
            _bang.DataSource = _bus.DanhSach();
            _bang.Columns["MaNCC"].Visible = false;
        }

        private void Chot(bool xacNhan)
        {
            if (!Session.IsQuanLy || Chon() is not DataRowView dong) return;
            string text = xacNhan ? "Xác nhận phiếu và cộng tồn kho?" : "Hủy phiếu nhập đã chọn?";
            if (MessageBox.Show(this, text, Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            _bus.Chot((int)dong["MaPN"], xacNhan, Session.IsQuanLy);
            Tai();
        }

        private void Mo(DataRowView phieu)
        {
            if (!Session.IsQuanLy) return;
            int ma = phieu == null ? 0 : (int)phieu["MaPN"];
            bool sua = phieu == null || (string)phieu["TrangThai"] == "Chờ xác nhận";
            using var hop = new Form
            {
                Text = ma == 0 ? "Phiếu nhập mới" : $"Phiếu nhập #{ma}",
                ClientSize = new Size(840, 450), StartPosition = FormStartPosition.CenterParent
            };
            var cacMon = new Dictionary<int, ChiTietPhieuNhapDTO>();
            var danhMuc = _bus.Mon();
            var tenMon = danhMuc.Rows.Cast<DataRow>().ToDictionary(d => (int)d["MaMon"], d => (string)d["TenMon"]);

            if (ma != 0)
            {
                foreach (DataRow dong in _bus.ChiTiet(ma).Rows)
                {
                    var ct = new ChiTietPhieuNhapDTO((int)dong["MaMon"], (int)dong["SoLuong"], (decimal)dong["DonGiaNhap"]);
                    cacMon.Add(ct.MaMon, ct);
                }
            }

            var ncc = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "TenNCC", ValueMember = "MaNCC", Enabled = sua };
            var nhaCungCap = _bus.NhaCungCap();
            nhaCungCap.DefaultView.RowFilter = phieu == null
                ? "TrangThai = 'Đang hợp tác'" : $"TrangThai = 'Đang hợp tác' OR MaNCC = {(int)phieu["MaNCC"]}";
            ncc.DataSource = nhaCungCap.DefaultView;
            if (phieu != null) ncc.SelectedValue = phieu["MaNCC"];

            var ghiChu = new TextBox { Text = Convert.ToString(phieu?["GhiChu"]) ?? "", PlaceholderText = "Ghi chú",
                MaxLength = 250, Width = 300, Enabled = sua };
            var mon = new ComboBox { Width = 175, DropDownStyle = ComboBoxStyle.DropDownList,
                DisplayMember = "TenMon", ValueMember = "MaMon", DataSource = danhMuc };
            var soLuong = new NumericUpDown { Minimum = 1, Maximum = int.MaxValue, Width = 80 };
            var gia = new NumericUpDown { Maximum = 999999999999999999m, Width = 130, ThousandsSeparator = true };
            var bang = Bang();
            var tong = new Label { AutoSize = true };

            void HienThi()
            {
                var table = new DataTable();
                table.Columns.Add("MaMon", typeof(int));
                table.Columns.Add("Món", typeof(string));
                table.Columns.Add("Số lượng", typeof(int));
                table.Columns.Add("Đơn giá nhập", typeof(decimal));
                table.Columns.Add("Thành tiền", typeof(decimal));

                decimal total = 0;
                foreach (var ct in cacMon.Values.OrderBy(c => c.MaMon))
                {
                    decimal tien = ct.SoLuong * ct.DonGiaNhap;
                    table.Rows.Add(ct.MaMon, tenMon[ct.MaMon], ct.SoLuong, ct.DonGiaNhap, tien);
                    total += tien;
                }
                bang.DataSource = table;
                bang.Columns["MaMon"].Visible = false;
                tong.Text = $"Tổng: {total:N0} đ";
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

            var tren = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
            tren.Controls.Add(ncc);
            tren.Controls.Add(ghiChu);
            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
            if (sua)
            {
                tren.Controls.Add(new Label { Text = "Món / SL / Giá nhập", AutoSize = true });
                tren.Controls.Add(mon);
                tren.Controls.Add(soLuong);
                tren.Controls.Add(gia);
                Nut(tren, "Thêm / cập nhật", () =>
                {
                    if (mon.SelectedValue is not int maMon) return;
                    cacMon[maMon] = new ChiTietPhieuNhapDTO(maMon, (int)soLuong.Value, gia.Value);
                    HienThi();
                });
                Nut(duoi, "Xóa dòng", () =>
                {
                    if (bang.CurrentRow?.DataBoundItem is not DataRowView dong) return;
                    cacMon.Remove((int)dong["MaMon"]);
                    HienThi();
                });
                Nut(duoi, "Lưu phiếu chờ xác nhận", () =>
                {
                    if (ncc.SelectedValue is not int maNcc)
                        throw new InvalidOperationException("Chọn nhà cung cấp.");
                    _bus.Luu(new PhieuNhapDTO(ma, maNcc, ghiChu.Text.Trim(), cacMon.Values.ToList()),
                        Session.MaNV, Session.IsQuanLy);
                    hop.DialogResult = DialogResult.OK;
                });
            }
            duoi.Controls.Add(tong);
            hop.Controls.Add(bang);
            hop.Controls.Add(duoi);
            hop.Controls.Add(tren);
            HienThi();
            if (hop.ShowDialog(this) == DialogResult.OK) Tai();
        }

        private void Nut(Control thanh, string text, Action action)
        {
            var nut = new Button { Text = text, AutoSize = true };
            nut.Click += (_, _) => Lam(action);
            thanh.Controls.Add(nut);
        }

        private void Lam(Action action)
        {
            try { action(); }
            catch (InvalidOperationException ex) { MessageBox.Show(this, ex.Message, Text); }
            catch (SqlException) { MessageBox.Show(this, "SQL Server chưa xử lý được phiếu nhập. Tải lại để đối chiếu trạng thái.", Text); }
        }

        private static DataGridView Bang() => new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
            RowHeadersVisible = false, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
    }
}
