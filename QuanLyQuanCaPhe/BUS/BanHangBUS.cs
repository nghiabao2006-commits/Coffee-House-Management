using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.BUS
{
    public class BanHangBUS
    {
        private readonly BanHangDAL _dal = new BanHangDAL();

        public int LuuHoaDonTienMat(
            int maNhanVien,
            IReadOnlyList<(int MaMon, int SoLuong, decimal DonGia)> cacMon,
            decimal tienKhachDua, int? maKhach = null, int? donBan = null, decimal giamGia = 0,
            bool laQuanLy = false)
        {
            if (maNhanVien <= 0 || cacMon == null || cacMon.Count == 0)
            {
                throw new InvalidOperationException("Cần đăng nhập và chọn món trước khi thu tiền.");
            }

            if (giamGia > 0 && !laQuanLy)
                throw new InvalidOperationException("Chỉ quản lý mới được áp dụng giảm giá.");

            var (monTheoThuTu, tongTien) = KiemTraVaChuanHoaMon(cacMon);

            if (giamGia < 0 || giamGia > tongTien || decimal.Truncate(giamGia) != giamGia)
                throw new InvalidOperationException("Mức giảm giá không hợp lệ.");

            if (tienKhachDua < tongTien - giamGia || decimal.Truncate(tienKhachDua) != tienKhachDua)
            {
                throw new InvalidOperationException("Số tiền khách đưa không hợp lệ.");
            }

            // Các giao dịch cập nhật món theo cùng thứ tự khóa.
            var hoaDon = new HoaDonDTO(
                donBan ?? 0,
                maNhanVien,
                maKhach,
                tongTien,
                giamGia,
                monTheoThuTu);
            return _dal.LuuHoaDonTienMat(hoaDon, laQuanLy);
        }

        public DataTable TheSo() => _dal.TheSo();
        public DataTable BanTrong() => _dal.BanTrong();
        public DataTable DonDangMo(int maThe, int maNV) => _dal.DonDangMo(maThe, maNV);
        public DataTable DonTamDangMo(int maNV)
        {
            if (maNV <= 0) throw new InvalidOperationException("Cần đăng nhập để xem đơn chờ.");
            return _dal.DonTamDangMo(maNV);
        }
        public DataTable ChiTietDonDangMo(int maHD, int maNV, bool laQuanLy = false)
        {
            if (maHD <= 0 || maNV <= 0) throw new InvalidOperationException("Đơn chờ không hợp lệ.");
            return _dal.ChiTietDonDangMo(maHD, maNV, laQuanLy);
        }
        public int LuuDonBan(int maNV,int? maThe,int? maBan,int? maHD,int? maKhach,decimal giamGia,
            IReadOnlyList<(int MaMon,int SoLuong,decimal DonGia)> mon, bool laQuanLy = false)
        {
            if (maNV <= 0 || maThe is <= 0 || maHD is <= 0 || maBan is <= 0 ||
                mon == null || mon.Count == 0)
                throw new InvalidOperationException("Cần nhân viên và ít nhất một món để lưu đơn.");
            if (giamGia > 0 && !laQuanLy)
                throw new InvalidOperationException("Chỉ quản lý mới được áp dụng giảm giá.");
            if (maKhach is <= 0)
                throw new InvalidOperationException("Khách hàng không hợp lệ.");
            var (chiTiet, tongTien) = KiemTraVaChuanHoaMon(mon);
            if (giamGia < 0 || giamGia > tongTien || decimal.Truncate(giamGia) != giamGia)
                throw new InvalidOperationException("Mức giảm giá không hợp lệ.");
            return _dal.LuuDonBan(maNV,maThe,maBan,maHD,maKhach,giamGia,chiTiet,laQuanLy);
        }

        private static (ChiTietHoaDonDTO[] ChiTiet, decimal TongTien) KiemTraVaChuanHoaMon(
            IReadOnlyList<(int MaMon, int SoLuong, decimal DonGia)> cacMon)
        {
            const decimal gioiHanTien = 999999999999999999m;
            var maMonDaCo = new HashSet<int>();
            decimal tongTien = 0;

            foreach (var mon in cacMon)
            {
                if (mon.MaMon <= 0 || mon.SoLuong <= 0 || !maMonDaCo.Add(mon.MaMon) ||
                    mon.DonGia < 0 || mon.DonGia > gioiHanTien ||
                    decimal.Truncate(mon.DonGia) != mon.DonGia)
                    throw new InvalidOperationException("Giỏ có dòng món hoặc giá không hợp lệ.");

                tongTien += mon.DonGia * mon.SoLuong;
                if (tongTien > gioiHanTien)
                    throw new InvalidOperationException("Tổng tiền vượt giới hạn lưu hóa đơn.");
            }

            ChiTietHoaDonDTO[] chiTiet = cacMon.OrderBy(mon => mon.MaMon)
                .Select(mon => new ChiTietHoaDonDTO(mon.MaMon, mon.SoLuong, mon.DonGia))
                .ToArray();
            return (chiTiet, tongTien);
        }

        public void BoDonBanRong(int maHoaDon,int maNV,bool laQuanLy = false) => _dal.BoDonBanRong(maHoaDon,maNV,laQuanLy);

        public List<(int MaMon, string TenMon, decimal Gia, int SoLuongTon)> LayMonDangBan()
        {
            var danhSach = new List<(int MaMon, string TenMon, decimal Gia, int SoLuongTon)>();
            DataTable bangMon = _dal.LayMonDangBan();

            foreach (DataRow dong in bangMon.Rows)
            {
                danhSach.Add((
                    (int)dong["MaMon"],
                    (string)dong["TenMon"],
                    (decimal)dong["Gia"],
                    (int)dong["SoLuongTon"]));
            }

            return danhSach;
        }
    }
}

