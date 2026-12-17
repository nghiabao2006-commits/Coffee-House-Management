using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyQuanCaPhe.DAL
{
    public class ThongKeDAL
    {
        public DataTable TongQuan(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT
                    COUNT(hd.MaHD) AS SoHoaDon,
                    ISNULL(SUM(hd.ThanhTien), 0) AS TongDoanhThu,
                    ISNULL((
                        SELECT SUM(ct.SoLuong)
                        FROM dbo.ChiTietHoaDon ct
                        JOIN dbo.HoaDon h2 ON h2.MaHD = ct.MaHD
                        WHERE h2.TrangThai = N'Đã thanh toán'
                          AND COALESCE(h2.NgayThanhToan, h2.NgayLap) >= @TuNgay
                          AND COALESCE(h2.NgayThanhToan, h2.NgayLap) < DATEADD(DAY, 1, @DenNgay)
                    ), 0) AS SoMonBanRa,
                    (SELECT COUNT(1) FROM dbo.The WHERE TrangThai = N'Đang sử dụng') AS TheDangDung,
                    (SELECT COUNT(1) FROM dbo.The) AS TongSoThe
                FROM dbo.HoaDon hd
                WHERE hd.TrangThai = N'Đã thanh toán'
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) >= @TuNgay
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) < DATEADD(DAY, 1, @DenNgay);";

            return DatabaseHelper.Query(
                sql,
                DateParam("@TuNgay", tuNgay),
                DateParam("@DenNgay", denNgay));
        }

        public DataTable DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT
                    CAST(COALESCE(hd.NgayThanhToan, hd.NgayLap) AS DATE) AS Ngay,
                    COUNT(hd.MaHD) AS SoHoaDon,
                    ISNULL(SUM(hd.ThanhTien), 0) AS DoanhThu
                FROM dbo.HoaDon hd
                WHERE hd.TrangThai = N'Đã thanh toán'
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) >= @TuNgay
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) < DATEADD(DAY, 1, @DenNgay)
                GROUP BY CAST(COALESCE(hd.NgayThanhToan, hd.NgayLap) AS DATE)
                ORDER BY Ngay ASC;";

            return DatabaseHelper.Query(
                sql,
                DateParam("@TuNgay", tuNgay),
                DateParam("@DenNgay", denNgay));
        }

        public DataTable MonBanChay(DateTime tuNgay, DateTime denNgay, int top = 10)
        {
            const string sql = @"
                SELECT TOP (@Top)
                    m.TenMon,
                    ISNULL(SUM(ct.SoLuong), 0) AS SoLuongBan,
                    ISNULL(SUM(ct.ThanhTien), 0) AS DoanhThu
                FROM dbo.ChiTietHoaDon ct
                JOIN dbo.HoaDon hd ON hd.MaHD = ct.MaHD
                JOIN dbo.Mon m ON m.MaMon = ct.MaMon
                WHERE hd.TrangThai = N'Đã thanh toán'
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) >= @TuNgay
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) < DATEADD(DAY, 1, @DenNgay)
                GROUP BY m.MaMon, m.TenMon
                ORDER BY SoLuongBan DESC, DoanhThu DESC, m.TenMon ASC;";

            return DatabaseHelper.Query(
                sql,
                new SqlParameter("@Top", SqlDbType.Int) { Value = top },
                DateParam("@TuNgay", tuNgay),
                DateParam("@DenNgay", denNgay));
        }

        public DataTable TheoPhuongThucThanhToan(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT
                    ISNULL(NULLIF(LTRIM(RTRIM(hd.PhuongThucThanhToan)), N''), N'Chưa rõ') AS PhuongThuc,
                    COUNT(hd.MaHD) AS SoHoaDon,
                    ISNULL(SUM(hd.ThanhTien), 0) AS DoanhThu
                FROM dbo.HoaDon hd
                WHERE hd.TrangThai = N'Đã thanh toán'
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) >= @TuNgay
                  AND COALESCE(hd.NgayThanhToan, hd.NgayLap) < DATEADD(DAY, 1, @DenNgay)
                GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(hd.PhuongThucThanhToan)), N''), N'Chưa rõ')
                ORDER BY DoanhThu DESC, SoHoaDon DESC;";

            return DatabaseHelper.Query(
                sql,
                DateParam("@TuNgay", tuNgay),
                DateParam("@DenNgay", denNgay));
        }

        private static SqlParameter DateParam(string name, DateTime value)
        {
            return new SqlParameter(name, SqlDbType.Date) { Value = value.Date };
        }
    }
}