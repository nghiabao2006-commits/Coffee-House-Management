using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class NhapHangBUS
    {
        private readonly NhapHangDAL _dal = new NhapHangDAL();
        public DataTable NhaCungCap() => _dal.NhaCungCap();
        public DataTable Mon() => _dal.Mon();
        public DataTable DanhSach() => _dal.DanhSach();
        public DataTable ChiTiet(int ma) => _dal.ChiTiet(ma);

        public int Luu(PhieuNhapDTO phieu, int maNV, bool laQuanLy)
        {
            KiemTraQuyen(laQuanLy);
            if (maNV <= 0 || phieu.MaNCC <= 0 || phieu.CacMon.Count == 0 || phieu.GhiChu?.Length > 250)
                throw new InvalidOperationException("Chọn nhà cung cấp và thêm ít nhất một món.");
            const decimal gioiHan = 999999999999999999m;
            decimal tong = 0;
            var maMon = new HashSet<int>();
            foreach (var dong in phieu.CacMon)
            {
                if (dong.MaMon <= 0 || dong.SoLuong <= 0 || dong.DonGiaNhap < 0 ||
                    dong.DonGiaNhap > gioiHan || decimal.Truncate(dong.DonGiaNhap) != dong.DonGiaNhap ||
                    !maMon.Add(dong.MaMon))
                    throw new InvalidOperationException("Món, số lượng hoặc đơn giá nhập không hợp lệ.");
                tong += dong.SoLuong * dong.DonGiaNhap;
                if (tong > gioiHan) throw new InvalidOperationException("Tổng tiền vượt giới hạn.");
            }
            return _dal.Luu(phieu, maNV, tong);
        }

        public void Chot(int ma, bool xacNhan, bool laQuanLy)
        {
            KiemTraQuyen(laQuanLy);
            _dal.Chot(ma, xacNhan);
        }

        private static void KiemTraQuyen(bool laQuanLy)
        {
            if (!laQuanLy) throw new InvalidOperationException("Cần quyền quản lý để thao tác phiếu nhập.");
        }
    }
}
