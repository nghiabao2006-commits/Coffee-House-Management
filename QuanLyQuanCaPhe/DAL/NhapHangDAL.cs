using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class NhapHangDAL
    {
        public DataTable NhaCungCap() => DatabaseHelper.Query(@"
            SELECT MaNCC,TenNCC,TrangThai FROM dbo.NhaCungCap ORDER BY TenNCC,MaNCC;");
        public DataTable Mon() => DatabaseHelper.Query("SELECT MaMon,TenMon FROM dbo.Mon ORDER BY TenMon,MaMon;");
        public DataTable DanhSach() => DatabaseHelper.Query(@"
            SELECT TOP (200) p.MaPN,p.MaNCC,n.TenNCC,p.NgayNhap,p.TongTien,p.TrangThai,p.GhiChu
            FROM dbo.PhieuNhap p JOIN dbo.NhaCungCap n ON n.MaNCC=p.MaNCC
            ORDER BY p.MaPN DESC;");
        public DataTable ChiTiet(int ma) => DatabaseHelper.Query(@"
            SELECT c.MaMon,m.TenMon,c.SoLuong,c.DonGiaNhap
            FROM dbo.ChiTietPhieuNhap c JOIN dbo.Mon m ON m.MaMon=c.MaMon
            WHERE c.MaPN=@Id ORDER BY c.MaMon;", new SqlParameter("@Id", SqlDbType.Int) { Value = ma });

        public int Luu(PhieuNhapDTO phieu, int maNV, decimal tong)
        {
            using var cn = new SqlConnection(DatabaseHelper.ConnectionString);
            cn.Open();
            using var tx = cn.BeginTransaction();
            const string insert = @"INSERT dbo.PhieuNhap(MaNCC,MaNV,TongTien,GhiChu)
                OUTPUT INSERTED.MaPN SELECT @Ncc,@Nv,@Tong,@GhiChu FROM dbo.NhaCungCap
                WHERE MaNCC=@Ncc AND TrangThai=N'Đang hợp tác';";
            const string update = @"UPDATE dbo.PhieuNhap SET MaNCC=@Ncc,TongTien=@Tong,GhiChu=@GhiChu
                OUTPUT INSERTED.MaPN WHERE MaPN=@Id AND TrangThai=N'Chờ xác nhận'
                AND EXISTS (SELECT 1 FROM dbo.NhaCungCap WHERE MaNCC=@Ncc AND TrangThai=N'Đang hợp tác');";
            using var hd = new SqlCommand(phieu.MaPN == 0 ? insert : update, cn, tx);
            Int(hd,"@Ncc",phieu.MaNCC); Int(hd,"@Nv",maNV); Int(hd,"@Id",phieu.MaPN); Tien(hd,"@Tong",tong);
            hd.Parameters.Add("@GhiChu",SqlDbType.NVarChar,250).Value=(object)phieu.GhiChu ?? DBNull.Value;
            if (hd.ExecuteScalar() is not int ma)
                throw new InvalidOperationException("Phiếu đã đổi trạng thái hoặc nhà cung cấp đã ngừng hợp tác.");
            if (phieu.MaPN != 0)
            {
                using var xoa = new SqlCommand("DELETE dbo.ChiTietPhieuNhap WHERE MaPN=@Id;", cn, tx);
                Int(xoa,"@Id",ma);
                xoa.ExecuteNonQuery();
            }

            foreach (var dong in phieu.CacMon)
            {
                using var ct = new SqlCommand(@"
                    INSERT dbo.ChiTietPhieuNhap(MaPN,MaMon,SoLuong,DonGiaNhap)
                    VALUES(@Id,@Mon,@Sl,@Gia);", cn, tx);
                Int(ct,"@Id",ma); Int(ct,"@Mon",dong.MaMon); Int(ct,"@Sl",dong.SoLuong); Tien(ct,"@Gia",dong.DonGiaNhap);
                ct.ExecuteNonQuery();
            }

            tx.Commit();
            return ma;
        }

        public void Chot(int ma, bool xacNhan)
        {
            using var cn = new SqlConnection(DatabaseHelper.ConnectionString);
            cn.Open();
            using var tx = cn.BeginTransaction();
            using var phieu = new SqlCommand(@"
                UPDATE dbo.PhieuNhap SET TrangThai=@TrangThai
                WHERE MaPN=@Id AND TrangThai=N'Chờ xác nhận'
                AND (@XacNhan=0 OR (EXISTS (SELECT 1 FROM dbo.ChiTietPhieuNhap WHERE MaPN=@Id)
                    AND EXISTS (SELECT 1 FROM dbo.NhaCungCap n
                                WHERE n.MaNCC=dbo.PhieuNhap.MaNCC AND n.TrangThai=N'Đang hợp tác')));", cn, tx);
            Int(phieu,"@Id",ma);
            phieu.Parameters.Add("@XacNhan",SqlDbType.Bit).Value = xacNhan;
            phieu.Parameters.Add("@TrangThai",SqlDbType.NVarChar,30).Value = xacNhan ? "Đã xác nhận" : "Đã hủy";
            if (phieu.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Phiếu không còn chờ xác nhận, không có món hoặc nhà cung cấp đã ngừng hợp tác.");
            if (xacNhan)
            {
                using var ton = new SqlCommand(@"
                    UPDATE m SET SoLuongTon=m.SoLuongTon+c.SoLuong, GiaNhap=c.DonGiaNhap
                    FROM dbo.Mon m JOIN dbo.ChiTietPhieuNhap c ON c.MaMon=m.MaMon
                    WHERE c.MaPN=@Id;", cn, tx);
                Int(ton,"@Id",ma);
                ton.ExecuteNonQuery();
            }
            tx.Commit();
        }

        private static void Int(SqlCommand cmd, string ten, int value) =>
            cmd.Parameters.Add(ten,SqlDbType.Int).Value = value;

        private static void Tien(SqlCommand cmd, string ten, decimal value)
        {
            var p = cmd.Parameters.Add(ten,SqlDbType.Decimal);
            p.Precision=18; p.Scale=0; p.Value=value;
        }
    }
}
