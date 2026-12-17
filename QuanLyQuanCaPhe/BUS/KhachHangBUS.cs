using System;
using System.Data;
using System.Text.RegularExpressions;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public DataTable Tim(string tu, bool chiHoatDong = false) => _dal.Tim((tu ?? "").Trim(), chiHoatDong);
        public DataTable LichSu(int ma) => _dal.LichSu(ma);

        public int Luu(KhachHangDTO kh)
        {
            string ten = (kh.TenKH ?? "").Trim();
            string dienThoai = Regex.Replace(kh.SoDienThoai ?? "", @"[\s.\-]", "");
            string diaChi = (kh.DiaChi ?? "").Trim();

            if (ten.Length == 0 || ten.Length > 100 || diaChi.Length > 200 ||
                (dienThoai.Length > 0 && !Regex.IsMatch(dienThoai, @"^\+?[0-9]{7,14}$")))
                throw new InvalidOperationException("Kiểm tra tên, số điện thoại và địa chỉ.");

            return _dal.Luu(kh with { TenKH = ten, SoDienThoai = RongThanhNull(dienThoai),
                DiaChi = RongThanhNull(diaChi) });
        }

        public void Xoa(int ma, bool laQuanLy)
        {
            if (!laQuanLy) throw new InvalidOperationException("Cần quyền quản lý để xóa khách.");
            _dal.Xoa(ma);
        }

        private static string RongThanhNull(string value) => value.Length == 0 ? null : value;
    }
}
