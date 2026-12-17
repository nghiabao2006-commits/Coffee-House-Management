using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class TheDAL
    {
        // ----------------------------------------------------------
        // SELECT dùng chung — LEFT JOIN để lấy TenBan, TenKhuVuc
        // (thẻ chưa gán bàn → TenBan, TenKhuVuc = NULL)
        // ----------------------------------------------------------
        private const string BaseSelect = @"
            SELECT t.MaThe, t.SoThe, t.MaBan, t.TrangThai, t.GhiChu,
                   b.TenBan, k.TenKhuVuc
            FROM The t
            LEFT JOIN Ban    b ON b.MaBan    = t.MaBan
            LEFT JOIN KhuVuc k ON k.MaKhuVuc = b.MaKhuVuc";

        // ----------------------------------------------------------
        // Lấy tất cả thẻ (kèm tên bàn + khu vực nếu có)
        // ----------------------------------------------------------
        public bool KiemTraTrungSoThe(int soThe, int excludeMaThe = 0)
        {
            string sql = "SELECT COUNT(*) FROM The WHERE SoThe = @SoThe AND MaThe <> @MaThe";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql,
                new SqlParameter("@SoThe", soThe),
                new SqlParameter("@MaThe", excludeMaThe)
            ));
            return count > 0;
        }
        public DataTable GetAll()
        {
            return DatabaseHelper.Query(BaseSelect + " ORDER BY t.SoThe");
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(TheDTO dto)
        {
            string sql = "INSERT INTO The (SoThe, GhiChu, TrangThai) VALUES (@SoThe, @GhiChu, N'Ở quầy')";
            return DatabaseHelper.Execute(sql, new SqlParameter("@SoThe", dto.SoThe), new SqlParameter("@GhiChu", (object)dto.GhiChu ?? DBNull.Value));
        }
        //public int Insert(TheDTO dto)
        //{
        //    const string sql = @"
        //        INSERT INTO The(SoThe, MaBan, TrangThai, GhiChu)
        //        VALUES(@SoThe, @MaBan, @Tt, @Gc)";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@SoThe", dto.SoThe),
        //        new SqlParameter("@MaBan", (object?)dto.MaBan ?? DBNull.Value),
        //        new SqlParameter("@Tt",    dto.TrangThai ?? "Ở quầy"),
        //        new SqlParameter("@Gc",    (object?)dto.GhiChu ?? DBNull.Value)
        //    });
        //}

        // ----------------------------------------------------------
        // Cập nhật thông tin thẻ (không động tới nghiệp vụ gán/trả)
        // ----------------------------------------------------------
        public int Update(TheDTO dto)
        {
            string sql = "UPDATE The SET SoThe = @SoThe, GhiChu = @GhiChu WHERE MaThe = @MaThe";
            return DatabaseHelper.Execute(sql, new SqlParameter("@SoThe", dto.SoThe), new SqlParameter("@GhiChu", (object)dto.GhiChu ?? DBNull.Value), new SqlParameter("@MaThe", dto.MaThe));
        }
        //public int Update(TheDTO dto)
        //{
        //    const string sql = @"
        //        UPDATE The
        //        SET SoThe     = @SoThe,
        //            MaBan     = @MaBan,
        //            TrangThai = @Tt,
        //            GhiChu    = @Gc
        //        WHERE MaThe = @Ma";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@SoThe", dto.SoThe),
        //        new SqlParameter("@MaBan", (object?)dto.MaBan ?? DBNull.Value),
        //        new SqlParameter("@Tt",    dto.TrangThai ?? "Ở quầy"),
        //        new SqlParameter("@Gc",    (object?)dto.GhiChu ?? DBNull.Value),
        //        new SqlParameter("@Ma",    dto.MaThe)
        //    });
        //}

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maThe)
        {
            const string sql = @"
        SET XACT_ABORT ON;
        BEGIN TRAN;
            UPDATE Ban SET TrangThai = N'Trống'
            WHERE MaBan = (SELECT MaBan FROM The WHERE MaThe = @Ma);
            DELETE FROM The WHERE MaThe = @Ma;
        COMMIT;";
            return DatabaseHelper.Execute(sql, new[]
            {
        new SqlParameter("@Ma", maThe)
    });
        }
        //public int Delete(int maThe)
        //{
        //    const string sql = "DELETE FROM The WHERE MaThe = @Ma";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@Ma", maThe)
        //    });
        //}

        // ----------------------------------------------------------
        // Gán thẻ cho bàn — đặt trạng thái 'Đang sử dụng'
        // ----------------------------------------------------------

        public int GanTheChoBan(int maThe, int maBan)
        {
            string sql = @"
        UPDATE The SET MaBan = @MaBan, TrangThai = N'Đang sử dụng' WHERE MaThe = @MaThe;
        UPDATE Ban SET TrangThai = N'Đang sử dụng' WHERE MaBan = @MaBan;";
            return DatabaseHelper.Execute(sql, new SqlParameter("@MaBan", maBan), new SqlParameter("@MaThe", maThe));
        }
        //public int GanTheChoBan(int maThe, int maBan)
        //{
        //    const string sql = @"
        //        UPDATE The
        //        SET MaBan = @MaBan, TrangThai = N'Đang sử dụng'
        //        WHERE MaThe = @MaThe";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@MaBan", maBan),
        //        new SqlParameter("@MaThe", maThe)
        //    });
        //}

        // ----------------------------------------------------------
        // Thu hồi thẻ — trả bàn về NULL, trạng thái 'Ở quầy'
        // ----------------------------------------------------------
        public int ThuHoiThe(int maThe)
        {
            string sql = @"
        DECLARE @MaBan INT;
        SELECT @MaBan = MaBan FROM The WHERE MaThe = @MaThe;
        UPDATE The SET MaBan = NULL, TrangThai = N'Ở quầy' WHERE MaThe = @MaThe;
        UPDATE Ban SET TrangThai = N'Trống' WHERE MaBan = @MaBan;";
            return DatabaseHelper.Execute(sql, new SqlParameter("@MaThe", maThe));
        }
        //public int ThuHoiThe(int maThe)
        //{
        //    const string sql = @"
        //        UPDATE The
        //        SET MaBan = NULL, TrangThai = N'Ở quầy'
        //        WHERE MaThe = @MaThe";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@MaThe", maThe)
        //    });
        //}

        // ----------------------------------------------------------
        // Kiểm tra thẻ đã từng được dùng trong hóa đơn chưa (chặn xóa)
        // ----------------------------------------------------------
        public bool KiemTraTheDaDung(int maThe)
        {
            const string sql = "SELECT COUNT(*) FROM HoaDon WHERE MaThe = @Ma";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ma", maThe)
            }));
            return count > 0;
        }

        // ----------------------------------------------------------
        // Kiểm tra số thẻ đã tồn tại chưa (phục vụ validate BUS)
        // ----------------------------------------------------------
        public bool ExistsSoThe(int soThe, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(*) FROM The
                WHERE SoThe = @SoThe AND MaThe <> @Ex";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@SoThe", soThe),
                new SqlParameter("@Ex",    excludeId)
            }));
            return count > 0;
        }

        // ----------------------------------------------------------
        // Kiểm tra bàn có thẻ khác đang sử dụng không
        // (trả về MaThe của thẻ đang dùng bàn đó, hoặc 0 nếu không có)
        // ----------------------------------------------------------
        public int TimTheDangDungBan(int maBan, int excludeMaThe = 0)
        {
            const string sql = @"
                SELECT TOP 1 MaThe FROM The
                WHERE MaBan = @MaBan
                  AND TrangThai = N'Đang sử dụng'
                  AND MaThe <> @Ex";
            object? result = DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@MaBan", maBan),
                new SqlParameter("@Ex",    excludeMaThe)
            });
            if (result == null || result == DBNull.Value) return 0;
            return Convert.ToInt32(result);
        }
    }
}