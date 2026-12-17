using System;
using System.Data;
using QuanLyQuanCaPhe.DAL;

namespace QuanLyQuanCaPhe.BUS
{
    public class ThongKeTongQuan
    {
        public decimal TongDoanhThu { get; set; }
        public int SoHoaDon { get; set; }
        public int SoMonBanRa { get; set; }
        public decimal TrungBinhHoaDon { get; set; }
        public int TheDangDung { get; set; }
        public int TongSoThe { get; set; }
    }

    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public ThongKeTongQuan LayTongQuan(
            DateTime tuNgay,
            DateTime denNgay,
            bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);
            KiemTraKhoangNgay(tuNgay, denNgay);

            DataTable table = _dal.TongQuan(tuNgay.Date, denNgay.Date);
            if (table.Rows.Count == 0)
            {
                return new ThongKeTongQuan();
            }

            DataRow row = table.Rows[0];
            int soHoaDon = Convert.ToInt32(row["SoHoaDon"]);
            decimal tongDoanhThu = Convert.ToDecimal(row["TongDoanhThu"]);

            return new ThongKeTongQuan
            {
                SoHoaDon = soHoaDon,
                TongDoanhThu = tongDoanhThu,
                SoMonBanRa = Convert.ToInt32(row["SoMonBanRa"]),
                TrungBinhHoaDon = soHoaDon > 0
                    ? Math.Round(tongDoanhThu / soHoaDon, 0, MidpointRounding.AwayFromZero)
                    : 0m,
                TheDangDung = Convert.ToInt32(row["TheDangDung"]),
                TongSoThe = Convert.ToInt32(row["TongSoThe"])
            };
        }

        public DataTable LayDoanhThuTheoNgay(
            DateTime tuNgay,
            DateTime denNgay,
            bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);
            KiemTraKhoangNgay(tuNgay, denNgay);
            return _dal.DoanhThuTheoNgay(tuNgay.Date, denNgay.Date);
        }

        public DataTable LayMonBanChay(
            DateTime tuNgay,
            DateTime denNgay,
            bool laQuanLy,
            int top = 10)
        {
            YeuCauQuanLy(laQuanLy);
            KiemTraKhoangNgay(tuNgay, denNgay);

            int gioiHan = top <= 0 ? 10 : Math.Min(top, 50);
            return _dal.MonBanChay(tuNgay.Date, denNgay.Date, gioiHan);
        }

        public DataTable LayTheoPhuongThucThanhToan(
            DateTime tuNgay,
            DateTime denNgay,
            bool laQuanLy)
        {
            YeuCauQuanLy(laQuanLy);
            KiemTraKhoangNgay(tuNgay, denNgay);
            return _dal.TheoPhuongThucThanhToan(tuNgay.Date, denNgay.Date);
        }

        private static void KiemTraKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
            {
                throw new InvalidOperationException(
                    "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
            }
        }

        private static void YeuCauQuanLy(bool laQuanLy)
        {
            if (!laQuanLy)
            {
                throw new InvalidOperationException(
                    "Chỉ quản lý được phép xem thống kê.");
            }
        }
    }
}