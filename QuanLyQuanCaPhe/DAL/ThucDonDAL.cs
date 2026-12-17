using QuanLyQuanCaPhe.DTO;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading;

namespace QuanLyQuanCaPhe.DAL
{
    // ============================================================
    //  LoaiMonDAL
    // ============================================================
    public class LoaiMonDAL
    {
        // ----------------------------------------------------------
        // Lấy tất cả loại món
        // ----------------------------------------------------------
        public DataTable GetAll()
        {
            const string sql = @"
                SELECT MaLoai, TenLoai, MoTa
                FROM LoaiMon
                ORDER BY TenLoai";
            return DatabaseHelper.Query(sql);
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(LoaiMonDTO dto)
        {
            const string sql = "INSERT INTO LoaiMon(TenLoai, MoTa) VALUES(@Ten, @MoTa)";
            return DatabaseHelper.Execute(sql,
                new SqlParameter("@Ten", dto.TenLoai),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value));
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public int Update(LoaiMonDTO dto)
        {
            const string sql = "UPDATE LoaiMon SET TenLoai = @Ten, MoTa = @MoTa WHERE MaLoai = @Ma";
            return DatabaseHelper.Execute(sql,
                new SqlParameter("@Ten", dto.TenLoai),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value),   // THÊM DÒNG NÀY
                new SqlParameter("@Ma", dto.MaLoai));
        }

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maLoai)
        {
            const string sql = "DELETE FROM LoaiMon WHERE MaLoai = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ma", maLoai)
            });
        }

        // ----------------------------------------------------------
        // Kiểm tra loại món có chứa món nào không (chặn xóa)
        // ----------------------------------------------------------
        public bool KiemTraCoMon(int maLoai)
        {
            const string sql = "SELECT COUNT(*) FROM Mon WHERE MaLoai = @Ma";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ma", maLoai)
            }));
            return count > 0;
        }

        // ----------------------------------------------------------
        // Kiểm tra trùng tên loại (phục vụ validate BUS)
        // ----------------------------------------------------------
        public bool ExistsName(string tenLoai, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(*) FROM LoaiMon
                WHERE TenLoai = @Ten AND MaLoai <> @Ex";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ten", tenLoai),
                new SqlParameter("@Ex",  excludeId)
            }));
            return count > 0;
        }
    }

    // ============================================================
    //  MonDAL
    // ============================================================
    public class MonDAL
    {

        // SELECT dùng chung — JOIN để lấy TenLoai
        private const string BaseSelect = @"
            SELECT m.MaMon, m.TenMon, m.MaLoai, l.TenLoai,
                   m.Gia, m.GiaNhap, m.SoLuongTon, m.DonViTinh, m.TrangThai, m.MoTa
            FROM Mon m
            INNER JOIN LoaiMon l ON l.MaLoai = m.MaLoai";

        // ----------------------------------------------------------
        // Lấy tất cả món (kèm tên loại)
        // ----------------------------------------------------------
        public DataTable GetAll()
        {
            return DatabaseHelper.Query(BaseSelect + " ORDER BY l.TenLoai, m.TenMon");
        }

        // ----------------------------------------------------------
        // Tìm kiếm theo tên món (LIKE)
        // ----------------------------------------------------------
        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAll();

            const string sql = @"
                SELECT m.MaMon, m.TenMon, m.MaLoai, l.TenLoai,
                       m.Gia, m.GiaNhap, m.SoLuongTon, m.DonViTinh, m.TrangThai, m.MoTa
                FROM Mon m
                INNER JOIN LoaiMon l ON l.MaLoai = m.MaLoai
                WHERE m.TenMon LIKE @kw
                ORDER BY l.TenLoai, m.TenMon";

            return DatabaseHelper.Query(sql, new[]
            {
                new SqlParameter("@kw", "%" + keyword.Trim() + "%")
            });
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(MonDTO dto)
        {
            const string sql = @"
                INSERT INTO Mon(TenMon, MaLoai, Gia, GiaNhap, SoLuongTon, DonViTinh, TrangThai, MoTa)
                VALUES(@Ten, @Loai, @Gia, @GiaNhap, @SoLuongTon, @Dvt, @Tt, @MoTa)";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten",  dto.TenMon ?? string.Empty),
                new SqlParameter("@Loai", dto.MaLoai),
                new SqlParameter("@Gia",  dto.Gia),
                new SqlParameter("@GiaNhap", dto.GiaNhap),
                new SqlParameter("@SoLuongTon", dto.SoLuongTon),
                new SqlParameter("@Dvt",  (object?)dto.DonViTinh ?? DBNull.Value),
                new SqlParameter("@Tt",   dto.TrangThai),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value)
            });
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public int Update(MonDTO dto)
        {
            const string sql = @"
                UPDATE Mon
                SET TenMon    = @Ten,
                    MaLoai    = @Loai,
                    Gia       = @Gia,
                    GiaNhap   = @GiaNhap,
                    SoLuongTon= @SoLuongTon,
                    DonViTinh = @Dvt,
                    TrangThai = @Tt,
                    MoTa      = @MoTa
                WHERE MaMon = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten",  dto.TenMon ?? string.Empty),
                new SqlParameter("@Loai", dto.MaLoai),
                new SqlParameter("@Gia",  dto.Gia),
                new SqlParameter("@GiaNhap", dto.GiaNhap),
                new SqlParameter("@SoLuongTon", dto.SoLuongTon),
                new SqlParameter("@Dvt",  (object?)dto.DonViTinh ?? DBNull.Value),
                new SqlParameter("@Tt",   dto.TrangThai),
                new SqlParameter("@MoTa", (object?)dto.MoTa ?? DBNull.Value),
                new SqlParameter("@Ma",   dto.MaMon)
            });
        }

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maMon)
        {
            const string sql = "DELETE FROM Mon WHERE MaMon = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ma", maMon)
            });
        }

        // ----------------------------------------------------------
        // Kiểm tra món đã từng được bán (có trong ChiTietHoaDon)
        // ----------------------------------------------------------
        public bool KiemTraMonDaBan(int maMon)
        {
            const string sql = "SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaMon = @Ma";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ma", maMon)
            }));
            return count > 0;
        }

        // ----------------------------------------------------------
        // Kiểm tra trùng tên món trong cùng loại (phục vụ validate BUS)
        // ----------------------------------------------------------
        public bool ExistsNameInLoai(string tenMon, int maLoai, int excludeId = 0)
        {
            const string sql = @"
                SELECT COUNT(*) FROM Mon
                WHERE TenMon = @Ten AND MaLoai = @Loai AND MaMon <> @Ex";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ten",  tenMon),
                new SqlParameter("@Loai", maLoai),
                new SqlParameter("@Ex",   excludeId)
            }));
            return count > 0;
        }
    }
}