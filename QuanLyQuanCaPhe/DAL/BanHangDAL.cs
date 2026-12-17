using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public partial class BanHangDAL
    {
        public DataTable LayMonDangBan()
        {
            const string sql = @"
                SELECT MaMon, TenMon, Gia, SoLuongTon
                FROM dbo.Mon
                WHERE TrangThai = 1
                ORDER BY TenMon, MaMon;";

            return DatabaseHelper.Query(sql);
        }

        public int LuuHoaDonTienMat(HoaDonDTO hoaDon, bool laQuanLy = false)
        {
            ArgumentNullException.ThrowIfNull(hoaDon);
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            const string themMoi = @"
                INSERT INTO dbo.HoaDon
                    (MaNV, MaKH, NgayThanhToan, TongTien, GiamGia, PhuongThucThanhToan, TrangThai)
                OUTPUT INSERTED.MaHD
                VALUES
                    (@MaNV, @MaKH, GETDATE(), @TongTien, @GiamGia, @PhuongThuc, @TrangThai);";
            const string chotDonBan = @"UPDATE dbo.HoaDon SET MaKH=@MaKH,
                NgayThanhToan=GETDATE(),TongTien=@TongTien,GiamGia=@GiamGia,PhuongThucThanhToan=@PhuongThuc,
                TrangThai=@TrangThai
                OUTPUT INSERTED.MaHD
                WHERE MaHD=@Id AND (@LaQuanLy=1 OR MaNV=@MaNV) AND TrangThai=N'Chưa thanh toán';";
            int? donBan = hoaDon.MaHD > 0 ? hoaDon.MaHD : null;
            using var themHoaDon = new SqlCommand(donBan.HasValue ? chotDonBan : themMoi,
                connection, transaction);
            themHoaDon.Parameters.Add("@MaNV", SqlDbType.Int).Value = hoaDon.MaNV;
            themHoaDon.Parameters.Add("@LaQuanLy", SqlDbType.Bit).Value = laQuanLy;
            themHoaDon.Parameters.Add("@MaKH", SqlDbType.Int).Value = (object)hoaDon.MaKH ?? DBNull.Value;
            ThemThamSoTien(themHoaDon, "@TongTien").Value = hoaDon.TongTien;
            ThemThamSoTien(themHoaDon, "@GiamGia").Value = hoaDon.GiamGia;
            themHoaDon.Parameters.Add("@PhuongThuc", SqlDbType.NVarChar, 30).Value = hoaDon.PhuongThucThanhToan;
            themHoaDon.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 30).Value = hoaDon.TrangThai;
            Int(themHoaDon, "@Id", donBan);
            if (themHoaDon.ExecuteScalar() is not int maHoaDon)
                throw new InvalidOperationException("Đơn bàn đã thanh toán, đã hủy hoặc không thuộc phiên này.");

            if (donBan.HasValue)
            {
                using var xoa = new SqlCommand("DELETE dbo.ChiTietHoaDon WHERE MaHD=@Id;", connection, transaction);
                Int(xoa,"@Id",maHoaDon); xoa.ExecuteNonQuery();
            }

            using var truTon = new SqlCommand(@"
                UPDATE dbo.Mon
                SET SoLuongTon = SoLuongTon - @SoLuong
                WHERE MaMon = @MaMon
                    AND TrangThai = 1
                    AND Gia = @DonGia
                    AND SoLuongTon >= @SoLuong;",
                connection, transaction);
            var maMonTon = truTon.Parameters.Add("@MaMon", SqlDbType.Int);
            var soLuongTon = truTon.Parameters.Add("@SoLuong", SqlDbType.Int);
            var giaTon = ThemThamSoTien(truTon, "@DonGia");

            using var themChiTiet = new SqlCommand(@"
                INSERT INTO dbo.ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia)
                VALUES (@MaHD, @MaMon, @SoLuong, @DonGia);",
                connection, transaction);
            themChiTiet.Parameters.Add("@MaHD", SqlDbType.Int).Value = maHoaDon;
            var maMonChiTiet = themChiTiet.Parameters.Add("@MaMon", SqlDbType.Int);
            var soLuongChiTiet = themChiTiet.Parameters.Add("@SoLuong", SqlDbType.Int);
            var giaChiTiet = ThemThamSoTien(themChiTiet, "@DonGia");

            foreach (var mon in hoaDon.CacMon)
            {
                maMonTon.Value = mon.MaMon;
                soLuongTon.Value = mon.SoLuong;
                giaTon.Value = mon.DonGia;

                if (truTon.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        $"Món #{mon.MaMon} đã đổi giá, ngừng bán hoặc không đủ tồn. " +
                        "Bạn có thể ghi lại giỏ rồi mở lại Bán hàng để cập nhật thực đơn.");
                }

                maMonChiTiet.Value = mon.MaMon;
                soLuongChiTiet.Value = mon.SoLuong;
                giaChiTiet.Value = mon.DonGia;
                themChiTiet.ExecuteNonQuery();
            }

            if (hoaDon.MaKH.HasValue)
            {
                using var diem = new SqlCommand(@"
                    UPDATE dbo.KhachHang
                    SET DiemTichLuy = DiemTichLuy + @Diem
                    WHERE MaKH = @Id AND TrangThai = N'Đang hoạt động';",
                    connection, transaction);
                diem.Parameters.Add("@Id", SqlDbType.Int).Value = hoaDon.MaKH.Value;
                decimal sauGiam = Math.Max(0m, hoaDon.TongTien - hoaDon.GiamGia);
                decimal diemTinh = decimal.Truncate(sauGiam / 10000m);
                int diemCong = diemTinh >= int.MaxValue ? int.MaxValue : (int)diemTinh;
                diem.Parameters.Add("@Diem", SqlDbType.Int).Value = diemCong;
                if (diem.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Khách hàng đã ngừng hoạt động. Hãy chọn lại khách.");
            }

            if (donBan.HasValue) TraTheVaBan(connection, transaction, maHoaDon);

            // Dispose hoàn tác giao dịch nếu có lỗi trước khi Commit.
            try
            {
                transaction.Commit();
            }
            catch (Exception ex) when (ex is SqlException || ex is InvalidOperationException)
            {
                throw new DataException(
                    $"Chưa xác định được kết quả lưu hóa đơn #{maHoaDon}. " +
                    "Kiểm tra mã hóa đơn này trong SQL trước khi thu lại.", ex);
            }

            return maHoaDon;
        }

        private static SqlParameter ThemThamSoTien(SqlCommand command, string ten)
        {
            var parameter = command.Parameters.Add(ten, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 0;
            return parameter;
        }
    }
}
