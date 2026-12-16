using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCaPhe.DAL;

namespace QuanLyQuanCaPhe.BUS
{
    public class BanHangBUS
    {
        private readonly BanHangDAL _dal = new BanHangDAL();

        public int LuuHoaDonTienMat(
            int maNhanVien,
            IReadOnlyList<(int MaMon, int SoLuong, decimal DonGia)> cacMon,
            decimal tienKhachDua, int? maKhach = null, int? donBan = null, decimal giamGia = 0)
        {
            if (maNhanVien <= 0 || cacMon.Count == 0)
            {
                throw new InvalidOperationException("Cần đăng nhập và chọn món trước khi thu tiền.");
            }

            const decimal gioiHanTien = 999999999999999999m;
            var maMonDaCo = new HashSet<int>();
            decimal tongTien = 0;

            foreach (var mon in cacMon)
            {
                if (mon.MaMon <= 0 || mon.SoLuong <= 0 || !maMonDaCo.Add(mon.MaMon) ||
                    mon.DonGia < 0 || mon.DonGia > gioiHanTien ||
                    decimal.Truncate(mon.DonGia) != mon.DonGia)
                {
                    throw new InvalidOperationException("Giỏ có dòng món hoặc giá không hợp lệ.");
                }

                tongTien += mon.DonGia * mon.SoLuong;

                if (tongTien > gioiHanTien)
                {
                    throw new InvalidOperationException("Tổng tiền vượt giới hạn lưu hóa đơn.");
                }
            }

            if (giamGia < 0 || giamGia > tongTien || decimal.Truncate(giamGia) != giamGia)
                throw new InvalidOperationException("Mức giảm giá không hợp lệ.");

            if (tienKhachDua < tongTien - giamGia || decimal.Truncate(tienKhachDua) != tienKhachDua)
            {
                throw new InvalidOperationException("Số tiền khách đưa không hợp lệ.");
            }

            // Các giao dịch cập nhật món theo cùng thứ tự khóa.
            var monTheoThuTu = cacMon.OrderBy(mon => mon.MaMon).ToArray();
            return _dal.LuuHoaDonTienMat(maNhanVien, tongTien, monTheoThuTu, maKhach, donBan, giamGia);
        }

        public DataTable TheSo() => _dal.TheSo();
        public DataTable BanTrong() => _dal.BanTrong();
        public DataTable DonDangMo(int maThe, int maNV) => _dal.DonDangMo(maThe, maNV);
        public int LuuDonBan(int maNV,int maThe,int? maBan,int? maHD,int? maKhach,decimal giamGia,
            IReadOnlyList<(int MaMon,int SoLuong,decimal DonGia)> mon)
        {
            if (maNV<=0 || maThe<=0 || mon.Count==0)
                throw new InvalidOperationException("Cần nhân viên, thẻ và ít nhất một món.");
            return _dal.LuuDonBan(maNV,maThe,maBan,maHD,maKhach,giamGia,mon.OrderBy(dong=>dong.MaMon).ToArray());
        }

        public void BoDonBanRong(int maHoaDon,int maNV) => _dal.BoDonBanRong(maHoaDon,maNV);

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

