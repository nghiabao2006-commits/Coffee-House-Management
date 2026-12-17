using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLyQuanCaPhe.DAL
{
    public class HoaDonDAL
    {
        public DataTable LayChiTietHoaDon(int? maNhanVien, int maHoaDon) =>
            DatabaseHelper.Query(@"
                SELECT ct.MaMon,m.TenMon,ct.SoLuong,ct.DonGia,ct.ThanhTien
                FROM dbo.HoaDon hd JOIN dbo.ChiTietHoaDon ct ON ct.MaHD=hd.MaHD
                JOIN dbo.Mon m ON m.MaMon=ct.MaMon
                WHERE hd.MaHD=@MaHD AND (@MaNV IS NULL OR hd.MaNV=@MaNV)
                ORDER BY ct.MaCT;", So("@MaHD",maHoaDon), So("@MaNV",maNhanVien));

        private const string SqlDieuKienLoc = @"
                FROM dbo.HoaDon hd JOIN dbo.NhanVien nv ON nv.MaNV=hd.MaNV
                LEFT JOIN dbo.KhachHang kh ON kh.MaKH=hd.MaKH
                LEFT JOIN dbo.The t ON t.MaThe=hd.MaThe LEFT JOIN dbo.Ban b ON b.MaBan=hd.MaBan
                WHERE (@MaNV IS NULL OR hd.MaNV=@MaNV) AND (@MaHD IS NULL OR hd.MaHD=@MaHD)
                  AND (@TrangThai IS NULL OR hd.TrangThai=@TrangThai)
                  AND (@TuNgay IS NULL OR hd.NgayLap>=@TuNgay)
                  AND (@DenNgay IS NULL OR hd.NgayLap<DATEADD(day,1,@DenNgay))
                  AND (@TuKhoa=N'' OR CHARINDEX(@TuKhoa, CONCAT(nv.TenNV,N' ',kh.TenKH,N' ',kh.SoDienThoai,
                    N' ',b.TenBan,N' ',t.SoThe) COLLATE Latin1_General_100_CI_AI)>0)";

        public DataTable LayDanhSachHoaDon(int? maNhanVien, int? maHoaDon, string tuKhoa = "",
            string trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null) =>
            DatabaseHelper.Query(@"
                SELECT TOP (100) hd.MaHD,hd.NgayLap,hd.NgayThanhToan,nv.TenNV,
                    kh.TenKH,CONCAT(COALESCE(CONVERT(nvarchar(15),t.SoThe),N'—'),N' · ',COALESCE(b.TenBan,N'Mang đi')) AS TheBan,
                    hd.PhuongThucThanhToan,hd.TrangThai,hd.ThanhTien" + SqlDieuKienLoc + @"
                ORDER BY hd.NgayLap DESC,hd.MaHD DESC;",
                ThamSoLoc(maNhanVien, maHoaDon, tuKhoa, trangThai, tuNgay, denNgay));

        public (int SoDaThu, decimal TongDaThu) LayTongDaThanhToan(int? maNhanVien, int? maHoaDon, string tuKhoa = "",
            string trangThai = null, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            DataTable kq = DatabaseHelper.Query(@"
                SELECT COUNT(hd.MaHD) AS SoDaThu, ISNULL(SUM(hd.ThanhTien), 0) AS TongDaThu" + SqlDieuKienLoc + @"
                  AND hd.TrangThai = N'Đã thanh toán';",
                ThamSoLoc(maNhanVien, maHoaDon, tuKhoa, trangThai, tuNgay, denNgay));
            if (kq.Rows.Count == 0) return (0, 0m);
            DataRow r = kq.Rows[0];
            return (Convert.ToInt32(r["SoDaThu"]), Convert.ToDecimal(r["TongDaThu"]));
        }

        private static SqlParameter[] ThamSoLoc(int? maNhanVien, int? maHoaDon, string tuKhoa,
            string trangThai, DateTime? tuNgay, DateTime? denNgay) => new[]
        {
            So("@MaNV", maNhanVien),
            So("@MaHD", maHoaDon),
            new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100) { Value = tuKhoa ?? string.Empty },
            new SqlParameter("@TrangThai", SqlDbType.NVarChar, 30) { Value = (object)trangThai ?? DBNull.Value },
            new SqlParameter("@TuNgay", SqlDbType.Date) { Value = (object)tuNgay ?? DBNull.Value },
            new SqlParameter("@DenNgay", SqlDbType.Date) { Value = (object)denNgay ?? DBNull.Value }
        };

        public void HuyDonChuaThanhToan(int ma)
        {
            using var cn = new SqlConnection(DatabaseHelper.ConnectionString);
            cn.Open();
            using var tx = cn.BeginTransaction();
            using var cmd = new SqlCommand(@"UPDATE dbo.HoaDon SET TrangThai=N'Đã hủy'
                WHERE MaHD=@Id AND TrangThai=N'Chưa thanh toán';",cn,tx);
            cmd.Parameters.Add(So("@Id",ma));
            if(cmd.ExecuteNonQuery()!=1)
                throw new InvalidOperationException("Chỉ hủy được hóa đơn chưa thanh toán.");
            BanHangDAL.TraTheVaBan(cn,tx,ma);
            tx.Commit();
        }

        private static SqlParameter So(string ten,int? value) =>
            new SqlParameter(ten,SqlDbType.Int) { Value = (object)value ?? DBNull.Value };
    }
}
