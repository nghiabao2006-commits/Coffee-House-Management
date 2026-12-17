using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public partial class BanHangDAL
    {
        public DataTable TheSo() => DatabaseHelper.Query(@"
            SELECT t.MaThe,t.SoThe,t.TrangThai,k.TenKhuVuc,b.TenBan
            FROM dbo.The t LEFT JOIN dbo.Ban b ON b.MaBan=t.MaBan
            LEFT JOIN dbo.KhuVuc k ON k.MaKhuVuc=b.MaKhuVuc ORDER BY t.SoThe;");

        public DataTable BanTrong() => DatabaseHelper.Query(@"
            SELECT b.MaBan,CONCAT(k.TenKhuVuc,N' · ',b.TenBan) AS Nhan
            FROM dbo.Ban b JOIN dbo.KhuVuc k ON k.MaKhuVuc=b.MaKhuVuc
            WHERE b.TrangThai=N'Trống' ORDER BY k.TenKhuVuc,b.TenBan;");

        public DataTable DonDangMo(int maThe, int maNV) => DatabaseHelper.Query(@"
            SELECT h.MaHD,h.MaKH,kh.TenKH,h.GiamGia,c.MaMon,m.TenMon,c.DonGia,c.SoLuong,m.SoLuongTon
            FROM dbo.HoaDon h LEFT JOIN dbo.KhachHang kh ON kh.MaKH=h.MaKH
            LEFT JOIN dbo.ChiTietHoaDon c ON h.MaHD=c.MaHD
            LEFT JOIN dbo.Mon m ON m.MaMon=c.MaMon
            WHERE h.MaThe=@The AND h.MaNV=@Nv AND h.TrangThai=N'Chưa thanh toán'
            ORDER BY c.MaCT;",
            new SqlParameter("@The",SqlDbType.Int) { Value = maThe },
            new SqlParameter("@Nv",SqlDbType.Int) { Value = maNV });

        public DataTable DonTamDangMo(int maNV) => DatabaseHelper.Query(@"
            SELECT h.MaHD,
                   h.NgayLap,
                   h.ThanhTien,
                   ISNULL(kh.TenKH, N'Khách lẻ') AS TenKH,
                   CASE
                       WHEN h.MaThe IS NULL THEN N'Mang đi · Đơn chờ'
                       ELSE CONCAT(N'Thẻ #', t.SoThe, N' · ', COALESCE(b.TenBan, N'Không bàn'))
                   END AS NguonDon
            FROM dbo.HoaDon h
            LEFT JOIN dbo.KhachHang kh ON kh.MaKH = h.MaKH
            LEFT JOIN dbo.The t ON t.MaThe = h.MaThe
            LEFT JOIN dbo.Ban b ON b.MaBan = h.MaBan
            WHERE h.MaNV = @Nv AND h.TrangThai = N'Chưa thanh toán'
            ORDER BY h.NgayLap DESC, h.MaHD DESC;",
            new SqlParameter("@Nv", SqlDbType.Int) { Value = maNV });

        public DataTable ChiTietDonDangMo(int maHD, int maNV, bool laQuanLy = false) => DatabaseHelper.Query(@"
            SELECT h.MaHD,h.MaThe,h.MaBan,h.MaKH,kh.TenKH,h.GiamGia,c.MaMon,m.TenMon,c.DonGia,c.SoLuong,m.SoLuongTon
            FROM dbo.HoaDon h LEFT JOIN dbo.KhachHang kh ON kh.MaKH=h.MaKH
            LEFT JOIN dbo.ChiTietHoaDon c ON h.MaHD=c.MaHD
            LEFT JOIN dbo.Mon m ON m.MaMon=c.MaMon
            WHERE h.MaHD=@Id AND (@LaQuanLy=1 OR h.MaNV=@Nv) AND h.TrangThai=N'Chưa thanh toán'
            ORDER BY c.MaCT;",
            new SqlParameter("@Id", SqlDbType.Int) { Value = maHD },
            new SqlParameter("@Nv", SqlDbType.Int) { Value = maNV },
            new SqlParameter("@LaQuanLy", SqlDbType.Bit) { Value = laQuanLy });

        public int LuuDonBan(int maNV, int? maThe, int? maBan, int? maHD, int? maKhach, decimal giamGia,
            IReadOnlyList<ChiTietHoaDonDTO> mon, bool laQuanLy = false)
        {
            using var cn = new SqlConnection(DatabaseHelper.ConnectionString);
            cn.Open();
            using var tx = cn.BeginTransaction();
            if (maKhach.HasValue)
            {
                using var kh = new SqlCommand(@"SELECT 1 FROM dbo.KhachHang
                    WHERE MaKH=@Kh AND TrangThai=N'Đang hoạt động';", cn, tx);
                Int(kh, "@Kh", maKhach);
                if (kh.ExecuteScalar() == null)
                    throw new InvalidOperationException("Khách hàng đã ngừng hoạt động. Hãy chọn lại khách.");
            }
            if (!maHD.HasValue)
            {
                if (maThe.HasValue)
                {
                    if (!maBan.HasValue) throw new InvalidOperationException("Chọn bàn trống để cấp thẻ.");
                    using var the = new SqlCommand(@"UPDATE dbo.The SET MaBan=@Ban,TrangThai=N'Đang sử dụng'
                        WHERE MaThe=@The AND MaBan IS NULL AND TrangThai=N'Ở quầy';",cn,tx);
                    Int(the,"@The",maThe); Int(the,"@Ban",maBan);
                    if (the.ExecuteNonQuery()!=1) throw new InvalidOperationException("Thẻ không còn ở quầy.");
                    using var ban = new SqlCommand(@"UPDATE dbo.Ban SET TrangThai=N'Đang sử dụng'
                        WHERE MaBan=@Ban AND TrangThai=N'Trống';",cn,tx);
                    Int(ban,"@Ban",maBan);
                    if (ban.ExecuteNonQuery()!=1) throw new InvalidOperationException("Bàn đã được sử dụng.");
                }
                using var them = new SqlCommand(@"INSERT dbo.HoaDon(MaNV,MaBan,MaThe,MaKH)
                    OUTPUT INSERTED.MaHD VALUES(@Nv,@Ban,@The,@Kh);",cn,tx);
                Int(them,"@Nv",maNV); Int(them,"@Ban",maThe.HasValue ? maBan : null); Int(them,"@The",maThe); Int(them,"@Kh",maKhach);
                maHD=(int)them.ExecuteScalar();
            }

            decimal tong=0;
            foreach (var dong in mon) tong += dong.DonGia*dong.SoLuong;
            using var capNhat = new SqlCommand(@"UPDATE dbo.HoaDon SET MaKH=@Kh,TongTien=@Tong,GiamGia=@Giam
                WHERE MaHD=@Id AND (@LaQuanLy=1 OR MaNV=@Nv) AND TrangThai=N'Chưa thanh toán'
                  AND ((@The IS NULL AND MaThe IS NULL) OR MaThe=@The);",cn,tx);
            Int(capNhat,"@Kh",maKhach); Int(capNhat,"@Id",maHD); Int(capNhat,"@The",maThe); Int(capNhat,"@Nv",maNV);
            capNhat.Parameters.Add("@LaQuanLy", SqlDbType.Bit).Value = laQuanLy;
            ThemThamSoTien(capNhat,"@Tong").Value=tong;
            ThemThamSoTien(capNhat,"@Giam").Value=Math.Min(tong,giamGia);
            if (capNhat.ExecuteNonQuery()!=1) throw new InvalidOperationException("Đơn bàn không còn mở.");
            ThayChiTiet(cn,tx,maHD.Value,mon);
            tx.Commit();
            return maHD.Value;
        }

        public void BoDonBanRong(int maHoaDon, int maNV, bool laQuanLy = false)
        {
            using var cn = new SqlConnection(DatabaseHelper.ConnectionString);
            cn.Open();
            using var tx = cn.BeginTransaction();
            using var dong = new SqlCommand(@"UPDATE dbo.HoaDon SET TrangThai=N'Đã hủy',TongTien=0,GiamGia=0
                WHERE MaHD=@Id AND (@LaQuanLy=1 OR MaNV=@Nv) AND TrangThai=N'Chưa thanh toán';",cn,tx);
            Int(dong,"@Id",maHoaDon); Int(dong,"@Nv",maNV);
            dong.Parameters.Add("@LaQuanLy", SqlDbType.Bit).Value = laQuanLy;
            if(dong.ExecuteNonQuery()!=1) throw new InvalidOperationException("Đơn bàn không còn mở.");
            using var xoa = new SqlCommand("DELETE dbo.ChiTietHoaDon WHERE MaHD=@Id;",cn,tx);
            Int(xoa,"@Id",maHoaDon); xoa.ExecuteNonQuery();
            TraTheVaBan(cn,tx,maHoaDon);
            tx.Commit();
        }

        private static void ThayChiTiet(SqlConnection cn, SqlTransaction tx, int ma,
            IReadOnlyList<ChiTietHoaDonDTO> mon)
        {
            using var xoa = new SqlCommand("DELETE dbo.ChiTietHoaDon WHERE MaHD=@Id;",cn,tx);
            Int(xoa,"@Id",ma); xoa.ExecuteNonQuery();
            foreach (var dong in mon)
            {
                using var them = new SqlCommand(@"INSERT dbo.ChiTietHoaDon(MaHD,MaMon,SoLuong,DonGia)
                    SELECT @Id,MaMon,@Sl,@Gia FROM dbo.Mon WHERE MaMon=@Mon AND TrangThai=1
                    AND Gia=@Gia AND SoLuongTon>=@Sl;",cn,tx);
                Int(them,"@Id",ma); Int(them,"@Mon",dong.MaMon); Int(them,"@Sl",dong.SoLuong);
                ThemThamSoTien(them,"@Gia").Value=dong.DonGia;
                if (them.ExecuteNonQuery()!=1)
                    throw new InvalidOperationException($"Món #{dong.MaMon} thiếu tồn hoặc đã đổi giá.");
            }
        }

        internal static void TraTheVaBan(SqlConnection cn, SqlTransaction tx, int maHoaDon)
        {
            using var cmd = new SqlCommand(@"
                DECLARE @The int, @Ban int;
                SELECT @The=MaThe,@Ban=MaBan FROM dbo.HoaDon WHERE MaHD=@Id;
                IF @The IS NOT NULL AND @Ban IS NOT NULL
                BEGIN
                    UPDATE dbo.The SET MaBan=NULL,TrangThai=N'Ở quầy'
                    WHERE MaThe=@The AND MaBan=@Ban
                      AND NOT EXISTS(SELECT 1 FROM dbo.HoaDon WHERE MaHD<>@Id AND MaThe=@The AND TrangThai=N'Chưa thanh toán');
                    IF @@ROWCOUNT = 1
                        UPDATE dbo.Ban SET TrangThai=N'Trống'
                        WHERE MaBan=@Ban AND NOT EXISTS(SELECT 1 FROM dbo.The WHERE MaBan=@Ban);
                END;",cn,tx);
            Int(cmd,"@Id",maHoaDon); cmd.ExecuteNonQuery();
        }

        private static void Int(SqlCommand cmd,string name,int? value) =>
            cmd.Parameters.Add(name,SqlDbType.Int).Value=(object)value ?? DBNull.Value;
    }
}
