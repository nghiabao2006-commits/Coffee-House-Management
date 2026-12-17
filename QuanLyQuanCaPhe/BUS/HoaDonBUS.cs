using System;
using System.Data;
using QuanLyQuanCaPhe.DAL;

namespace QuanLyQuanCaPhe.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public DataTable LayChiTietHoaDon(int maNhanVien,int maHoaDon,bool laQuanLy = false) =>
            _dal.LayChiTietHoaDon(PhamVi(maNhanVien,laQuanLy),maHoaDon);

        public DataTable LayDanhSachHoaDon(int maNhanVien,int? maHoaDon,bool laQuanLy = false,
            string tuKhoa = "",string trangThai = null,DateTime? tuNgay = null,DateTime? denNgay = null)
        {
            if (tuNgay > denNgay) throw new InvalidOperationException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
            return _dal.LayDanhSachHoaDon(PhamVi(maNhanVien,laQuanLy),maHoaDon,tuKhoa,trangThai,tuNgay,denNgay);
        }

        public (int SoDaThu, decimal TongDaThu) LayTongDaThanhToan(int maNhanVien,int? maHoaDon,bool laQuanLy = false,
            string tuKhoa = "",string trangThai = null,DateTime? tuNgay = null,DateTime? denNgay = null)
        {
            if (tuNgay > denNgay) throw new InvalidOperationException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
            return _dal.LayTongDaThanhToan(PhamVi(maNhanVien,laQuanLy),maHoaDon,tuKhoa,trangThai,tuNgay,denNgay);
        }

        public void HuyDon(int id,bool laQuanLy)
        {
            if (!laQuanLy) throw new InvalidOperationException("Cần quyền quản lý để hủy hóa đơn.");
            _dal.HuyDonChuaThanhToan(id);
        }

        private static int? PhamVi(int maNhanVien,bool laQuanLy)
        {
            if (maNhanVien<=0) throw new InvalidOperationException("Bạn cần đăng nhập để xem hóa đơn.");
            return laQuanLy ? null : maNhanVien;
        }
    }
}
