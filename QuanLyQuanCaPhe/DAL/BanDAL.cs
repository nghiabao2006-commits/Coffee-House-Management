using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace QuanLyQuanCaPhe.DAL
{
    public class BanDAL
    {
        // SELECT dùng chung, JOIN để có TenKhuVuc
        private const string BaseSelect = @"
            SELECT b.MaBan, b.TenBan, b.MaKhuVuc, k.TenKhuVuc, b.TrangThai
            FROM Ban b
            INNER JOIN KhuVuc k ON k.MaKhuVuc = b.MaKhuVuc";

        // ----------------------------------------------------------
        // Lấy tất cả bàn (kèm tên khu vực)
        // ----------------------------------------------------------
        public DataTable GetBanTrong()
        {
            // Lấy các bàn có trạng thái là Trống
            return DatabaseHelper.Query("SELECT * FROM Ban WHERE TrangThai = N'Trống'");
        }
        public DataTable GetAll()
        {
            // Sửa lại câu lệnh SELECT để lấy đủ các cột bao gồm SoCho
            string sql = @"
        SELECT b.MaBan, b.TenBan, b.MaKhuVuc, b.SoCho, b.TrangThai, k.TenKhuVuc 
        FROM Ban b 
        JOIN KhuVuc k ON b.MaKhuVuc = k.MaKhuVuc";
            return DatabaseHelper.Query(sql);
        }

        // ----------------------------------------------------------
        // Lấy bàn theo khu vực
        // ----------------------------------------------------------
        public DataTable GetByKhuVuc(int maKhuVuc)
        {
            return DatabaseHelper.Query(BaseSelect + " WHERE b.MaKhuVuc = @Ma ORDER BY b.TenBan",
                new[] { new SqlParameter("@Ma", maKhuVuc) });
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(BanDTO dto)
        {
            string sql = "INSERT INTO Ban (TenBan, MaKhuVuc, SoCho, TrangThai) VALUES (@TenBan, @MaKhuVuc, @SoCho, @TrangThai)";
            return DatabaseHelper.Execute(sql,
                new SqlParameter("@TenBan", dto.TenBan),
                new SqlParameter("@MaKhuVuc", dto.MaKhuVuc),
                new SqlParameter("@SoCho", dto.SoCho),
                new SqlParameter("@TrangThai", string.IsNullOrWhiteSpace(dto.TrangThai) ? "Trống" : dto.TrangThai));
        }

        public int Update(BanDTO dto)
        {
            string sql = "UPDATE Ban SET TenBan = @TenBan, MaKhuVuc = @MaKhuVuc, SoCho = @SoCho, TrangThai = @TrangThai WHERE MaBan = @MaBan";
            return DatabaseHelper.Execute(sql,
                new SqlParameter("@TenBan", dto.TenBan),
                new SqlParameter("@MaKhuVuc", dto.MaKhuVuc),
                new SqlParameter("@SoCho", dto.SoCho),
                new SqlParameter("@TrangThai", string.IsNullOrWhiteSpace(dto.TrangThai) ? "Trống" : dto.TrangThai),
                new SqlParameter("@MaBan", dto.MaBan));
        }
        //public int Insert(BanDTO dto)
        //{
        //    string sql = "INSERT INTO Ban (TenBan, MaKhuVuc, SoCho, TrangThai) VALUES (@TenBan, @MaKhuVuc, @SoCho, N'Trống')";
        //    return DatabaseHelper.Execute(sql, new SqlParameter("@TenBan", dto.TenBan), new SqlParameter("@MaKhuVuc", dto.MaKhuVuc), new SqlParameter("@SoCho", dto.SoCho));
        //}

        //public int Update(BanDTO dto)
        //{
        //    string sql = "UPDATE Ban SET TenBan = @TenBan, MaKhuVuc = @MaKhuVuc, SoCho = @SoCho WHERE MaBan = @MaBan";
        //    return DatabaseHelper.Execute(sql, new SqlParameter("@TenBan", dto.TenBan), new SqlParameter("@MaKhuVuc", dto.MaKhuVuc), new SqlParameter("@SoCho", dto.SoCho), new SqlParameter("@MaBan", dto.MaBan));
        //}
        //public int Insert(BanDTO dto)
        //{
        //    const string sql = @"
        //        INSERT INTO Ban(TenBan, MaKhuVuc, TrangThai)
        //        VALUES(@Ten, @Kv, @Tt)";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@Ten", dto.TenBan ?? string.Empty),
        //        new SqlParameter("@Kv",  dto.MaKhuVuc),
        //        new SqlParameter("@Tt",  dto.TrangThai ?? "Trống")
        //    });
        //}

        //// ----------------------------------------------------------
        //// Cập nhật
        //// ----------------------------------------------------------
        //public int Update(BanDTO dto)
        //{
        //    const string sql = @"
        //        UPDATE Ban
        //        SET TenBan = @Ten, MaKhuVuc = @Kv, TrangThai = @Tt
        //        WHERE MaBan = @Ma";
        //    return DatabaseHelper.Execute(sql, new[]
        //    {
        //        new SqlParameter("@Ten", dto.TenBan ?? string.Empty),
        //        new SqlParameter("@Kv",  dto.MaKhuVuc),
        //        new SqlParameter("@Tt",  dto.TrangThai ?? "Trống"),
        //        new SqlParameter("@Ma",  dto.MaBan)
        //    });
        //}

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maBan)
        {
            const string sql = "DELETE FROM Ban WHERE MaBan = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ma", maBan)
            });
        }

        // ----------------------------------------------------------
        // Cập nhật nhanh trạng thái (dùng khi mở/đóng bàn)
        // ----------------------------------------------------------
        public int UpdateTrangThai(int maBan, string trangThai)
        {
            const string sql = "UPDATE Ban SET TrangThai = @Tt WHERE MaBan = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Tt", trangThai ?? "Trống"),
                new SqlParameter("@Ma", maBan)
            });
        }

        // ----------------------------------------------------------
        // Kiểm tra trùng tên bàn trong cùng một khu vực
        // ----------------------------------------------------------
        public bool ExistsNameInKhuVuc(string tenBan, int maKhuVuc, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(*) FROM Ban
                WHERE TenBan = @Ten AND MaKhuVuc = @Kv AND MaBan <> @Ex";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ten", tenBan),
                new SqlParameter("@Kv",  maKhuVuc),
                new SqlParameter("@Ex",  excludeId)
            }));
            return count > 0;
        }
        public bool KiemTraTrungTenBan(string tenBan, int maKhuVuc, int excludeMaBan = 0)
        {
            string sql = "SELECT COUNT(*) FROM Ban WHERE TenBan = @TenBan AND MaKhuVuc = @MaKhuVuc AND MaBan <> @MaBan";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql,
                new SqlParameter("@TenBan", tenBan),
                new SqlParameter("@MaKhuVuc", maKhuVuc),
                new SqlParameter("@MaBan", excludeMaBan)
            ));
            return count > 0;
        }
    }
}