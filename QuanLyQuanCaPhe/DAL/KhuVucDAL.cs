using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class KhuVucDAL
    {
        // ----------------------------------------------------------
        // Lấy tất cả khu vực
        // ----------------------------------------------------------
        public DataTable GetAll()
        {
            const string sql = @"
                SELECT MaKhuVuc, TenKhuVuc, MoTa
                FROM KhuVuc
                ORDER BY TenKhuVuc";
            return DatabaseHelper.Query(sql);
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(KhuVucDTO dto)
        {
            // Thêm MoTa vào câu lệnh SQL
            const string sql = "INSERT INTO KhuVuc(TenKhuVuc, MoTa) VALUES(@Ten, @MoTa)";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten", dto.TenKhuVuc ?? string.Empty),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value)
            });
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public int Update(KhuVucDTO dto)
        {
            // Thêm MoTa vào câu lệnh SQL
            const string sql = "UPDATE KhuVuc SET TenKhuVuc = @Ten, MoTa = @MoTa WHERE MaKhuVuc = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten", dto.TenKhuVuc ?? string.Empty),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value),
                new SqlParameter("@Ma",  dto.MaKhuVuc)
            });
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maKhuVuc)
        {
            const string sql = "DELETE FROM KhuVuc WHERE MaKhuVuc = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ma", maKhuVuc)
            });
        }

        // ----------------------------------------------------------
        // Kiểm tra khu vực có bàn hay không (để chặn xóa)
        // ----------------------------------------------------------
        public bool KiemTraCoBan(int maKhuVuc)
        {
            const string sql = "SELECT COUNT(*) FROM Ban WHERE MaKhuVuc = @Ma";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ma", maKhuVuc)
            }));
            return count > 0;
        }

        // ----------------------------------------------------------
        // Kiểm tra trùng tên (dùng cho BUS validate)
        // ----------------------------------------------------------
        public bool ExistsName(string tenKhuVuc, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(*) FROM KhuVuc
                WHERE TenKhuVuc = @Ten AND MaKhuVuc <> @Ex";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ten", tenKhuVuc),
                new SqlParameter("@Ex",  excludeId)
            }));
            return count > 0;
        }

        public bool KiemTraTrungTenKhuVuc(string tenKhuVuc, int excludeMaKV = 0)
        {
            string sql = "SELECT COUNT(*) FROM KhuVuc WHERE TenKhuVuc = @TenKhuVuc AND MaKhuVuc <> @MaKhuVuc";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql,
                new SqlParameter("@TenKhuVuc", tenKhuVuc),
                new SqlParameter("@MaKhuVuc", excludeMaKV)
            ));
            return count > 0;
        }
    }
}