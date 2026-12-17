using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class KhachHangDAL
    {
        public DataTable Tim(string tuKhoa, bool chiHoatDong) =>
            DatabaseHelper.Query(@"
                SELECT TOP (200) MaKH, TenKH, SoDienThoai, DiaChi, DiemTichLuy, TrangThai
                FROM dbo.KhachHang
                WHERE (@HoatDong = 0 OR TrangThai = N'Đang hoạt động')
                  AND (@Tu = N'' OR CHARINDEX(@Tu, TenKH COLLATE Latin1_General_100_CI_AI) > 0
                       OR CHARINDEX(@Tu, SoDienThoai) > 0)
                ORDER BY TenKH, MaKH;",
                P("@Tu", SqlDbType.NVarChar, 100, tuKhoa),
                new SqlParameter("@HoatDong", SqlDbType.Bit) { Value = chiHoatDong });

        public DataTable LichSu(int id) => DatabaseHelper.Query(@"
            SELECT TOP (100) MaHD, NgayThanhToan, ThanhTien, PhuongThucThanhToan, TrangThai
            FROM dbo.HoaDon WHERE MaKH = @Id ORDER BY NgayLap DESC, MaHD DESC;",
            new SqlParameter("@Id", SqlDbType.Int) { Value = id });

        public int Luu(KhachHangDTO kh)
        {
            const string insert = @"INSERT dbo.KhachHang(TenKH, SoDienThoai, DiaChi, TrangThai)
                OUTPUT INSERTED.MaKH VALUES (@Ten, @Sdt, @DiaChi, @TrangThai);";
            const string update = @"UPDATE dbo.KhachHang SET TenKH=@Ten, SoDienThoai=@Sdt,
                DiaChi=@DiaChi, TrangThai=@TrangThai OUTPUT INSERTED.MaKH WHERE MaKH=@Id;";
            object id = DatabaseHelper.Scalar(kh.MaKH == 0 ? insert : update,
                new SqlParameter("@Id", SqlDbType.Int) { Value = kh.MaKH },
                P("@Ten", SqlDbType.NVarChar, 100, kh.TenKH),
                P("@Sdt", SqlDbType.VarChar, 15, kh.SoDienThoai),
                P("@DiaChi", SqlDbType.NVarChar, 200, kh.DiaChi),
                P("@TrangThai", SqlDbType.NVarChar, 20, kh.HoatDong ? "Đang hoạt động" : "Ngừng hoạt động"));

            return id is int ma ? ma : throw new InvalidOperationException("Hồ sơ khách hàng không còn.");
        }

        public void Xoa(int id)
        {
            try
            {
                int soDong = DatabaseHelper.Execute(@"DELETE dbo.KhachHang WHERE MaKH=@Id
                    AND NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaKH=@Id);",
                    new SqlParameter("@Id", SqlDbType.Int) { Value = id });
                if (soDong != 1) throw new InvalidOperationException("Khách hàng đã có hóa đơn hoặc hồ sơ không còn.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Khách hàng đã có hóa đơn.", ex);
            }
        }

        private static SqlParameter P(string ten, SqlDbType kieu, int doDai, string value) =>
            new SqlParameter(ten, kieu, doDai) { Value = (object)value ?? DBNull.Value };
    }
}
