using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class NhaCungCapDAL
    {
        // ----------------------------------------------------------
        // Lấy toàn bộ danh sách nhà cung cấp
        // ----------------------------------------------------------
        public DataTable GetAll()
        {
            const string sql = @"
                SELECT MaNCC, TenNCC, DienThoai, DiaChi, GhiChu, TrangThai, NgayTao
                FROM NhaCungCap
                ORDER BY TenNCC";
            return DatabaseHelper.Query(sql);
        }

        // ----------------------------------------------------------
        // Tìm kiếm theo Tên NCC hoặc Số điện thoại (LIKE)
        // ----------------------------------------------------------
        public DataTable Search(string keyword)
        {
            const string sql = @"
                SELECT MaNCC, TenNCC, DienThoai, DiaChi, GhiChu, TrangThai, NgayTao
                FROM NhaCungCap
                WHERE TenNCC LIKE @kw OR ISNULL(DienThoai, '') LIKE @kw
                ORDER BY TenNCC";

            var kw = "%" + (keyword ?? string.Empty).Trim() + "%";
            return DatabaseHelper.Query(sql, new[]
            {
                new SqlParameter("@kw", kw)
            });
        }

        // ----------------------------------------------------------
        // Thêm mới
        // ----------------------------------------------------------
        public int Insert(NhaCungCapDTO dto)
        {
            const string sql = @"
                INSERT INTO NhaCungCap(TenNCC, DienThoai, DiaChi, GhiChu, TrangThai, NgayTao)
                VALUES(@Ten, @Sdt, @Dc, @Gc, @Tt, @Ngay)";

            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten",  dto.TenNCC ?? string.Empty),
                new SqlParameter("@Sdt",  (object?)dto.DienThoai ?? DBNull.Value),
                new SqlParameter("@Dc",   (object?)dto.DiaChi    ?? DBNull.Value),
                new SqlParameter("@Gc",   (object?)dto.GhiChu    ?? DBNull.Value),
                new SqlParameter("@Tt",   dto.TrangThai ?? "Đang hợp tác"),
                new SqlParameter("@Ngay", dto.NgayTao == default ? DateTime.Now : dto.NgayTao)
            });
        }

        // ----------------------------------------------------------
        // Cập nhật
        // ----------------------------------------------------------
        public int Update(NhaCungCapDTO dto)
        {
            const string sql = @"
                UPDATE NhaCungCap
                SET TenNCC    = @Ten,
                    DienThoai = @Sdt,
                    DiaChi    = @Dc,
                    GhiChu    = @Gc,
                    TrangThai = @Tt
                WHERE MaNCC = @Ma";

            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ten", dto.TenNCC ?? string.Empty),
                new SqlParameter("@Sdt", (object?)dto.DienThoai ?? DBNull.Value),
                new SqlParameter("@Dc",  (object?)dto.DiaChi    ?? DBNull.Value),
                new SqlParameter("@Gc",  (object?)dto.GhiChu    ?? DBNull.Value),
                new SqlParameter("@Tt",  dto.TrangThai ?? "Đang hợp tác"),
                new SqlParameter("@Ma",  dto.MaNCC)
            });
        }

        // ----------------------------------------------------------
        // Xóa
        // ----------------------------------------------------------
        public int Delete(int maNCC)
        {
            const string sql = "DELETE FROM NhaCungCap WHERE MaNCC = @Ma";
            return DatabaseHelper.Execute(sql, new[]
            {
                new SqlParameter("@Ma", maNCC)
            });
        }

        // ----------------------------------------------------------
        // Kiểm tra NCC đã có phiếu nhập hay chưa (để chặn xóa)
        // ----------------------------------------------------------
        public bool KiemTraCoPhieuNhap(int maNCC)
        {
            const string sql = "SELECT COUNT(*) FROM PhieuNhap WHERE MaNCC = @Ma";
            int count = Convert.ToInt32(DatabaseHelper.Scalar(sql, new[]
            {
                new SqlParameter("@Ma", maNCC)
            }));
            return count > 0;
        }
    }
}