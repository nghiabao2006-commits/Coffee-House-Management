using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyQuanCaPhe.DTO;

namespace QuanLyQuanCaPhe.DAL
{
    public class NhanVienDAL
    {
        public DataTable LayDanhSachVaiTro()
        {
            const string sql = @"
                SELECT MaVaiTro, TenVaiTro
                FROM dbo.VaiTro
                ORDER BY MaVaiTro;";

            return DatabaseHelper.Query(sql);
        }

        public DataTable TimKiem(string tuKhoa)
        {
            const string sql = @"
                SELECT nv.MaNV,
                       nv.TenNV,
                       nv.TenDangNhap,
                       nv.MaVaiTro,
                       vt.TenVaiTro,
                       nv.DienThoai,
                       nv.DiaChi,
                       nv.NgayVaoLam,
                       nv.TrangThai
                FROM dbo.NhanVien nv
                JOIN dbo.VaiTro vt ON vt.MaVaiTro = nv.MaVaiTro
                WHERE (@TuKhoa = N''
                    OR CHARINDEX(@TuKhoa, nv.TenNV COLLATE Latin1_General_100_CI_AI) > 0
                    OR CHARINDEX(@TuKhoa, nv.TenDangNhap) > 0
                    OR CHARINDEX(@TuKhoa, ISNULL(nv.DienThoai, '')) > 0)
                ORDER BY nv.MaVaiTro, nv.TenNV, nv.MaNV;";

            return DatabaseHelper.Query(
                sql,
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 100)
                {
                    Value = tuKhoa ?? string.Empty
                });
        }

        public bool TonTaiTenDangNhap(string tenDangNhap, int? boQuaMaNV = null)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.NhanVien
                WHERE LOWER(TenDangNhap) = LOWER(@TenDangNhap)
                  AND (@BoQuaMaNV IS NULL OR MaNV <> @BoQuaMaNV);";

            object value = DatabaseHelper.Scalar(
                sql,
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50)
                {
                    Value = tenDangNhap ?? string.Empty
                },
                new SqlParameter("@BoQuaMaNV", SqlDbType.Int)
                {
                    Value = (object)boQuaMaNV ?? DBNull.Value
                });

            return Convert.ToInt32(value) > 0;
        }

        public int Them(NhanVienDTO nv, string matKhauBam)
        {
            const string sql = @"
                INSERT INTO dbo.NhanVien
                    (TenNV, TenDangNhap, MatKhau, MaVaiTro, DienThoai, DiaChi, NgayVaoLam, TrangThai)
                OUTPUT INSERTED.MaNV
                VALUES
                    (@TenNV, @TenDangNhap, @MatKhau, @MaVaiTro, @DienThoai, @DiaChi, @NgayVaoLam, @TrangThai);";

            try
            {
                object id = DatabaseHelper.Scalar(
                    sql,
                    new SqlParameter("@TenNV", SqlDbType.NVarChar, 100) { Value = nv.TenNV },
                    new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = nv.TenDangNhap },
                    new SqlParameter("@MatKhau", SqlDbType.VarChar, 64) { Value = matKhauBam },
                    new SqlParameter("@MaVaiTro", SqlDbType.Int) { Value = nv.MaVaiTro },
                    new SqlParameter("@DienThoai", SqlDbType.VarChar, 15)
                    {
                        Value = (object)nv.DienThoai ?? DBNull.Value
                    },
                    new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200)
                    {
                        Value = (object)nv.DiaChi ?? DBNull.Value
                    },
                    new SqlParameter("@NgayVaoLam", SqlDbType.Date)
                    {
                        Value = (object)nv.NgayVaoLam?.Date ?? DBNull.Value
                    },
                    new SqlParameter("@TrangThai", SqlDbType.NVarChar, 20) { Value = nv.TrangThai });

                return Convert.ToInt32(id);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Tên đăng nhập này đã được sử dụng.", ex);
            }
        }

        public void CapNhat(NhanVienDTO nv, string matKhauBamMoi)
        {
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                bool laQuanLyDangLam = LaQuanLyDangLam(connection, transaction, nv.MaNV);
                bool seConLaQuanLyDangLam = nv.MaVaiTro == 1 &&
                    string.Equals(nv.TrangThai, "Đang làm", StringComparison.Ordinal);

                if (laQuanLyDangLam && !seConLaQuanLyDangLam &&
                    DemQuanLyDangLamKhac(connection, transaction, nv.MaNV) == 0)
                {
                    throw new InvalidOperationException(
                        "Không thể hạ quyền hoặc chuyển nghỉ việc quản lý đang hoạt động cuối cùng.");
                }

                string sql = string.IsNullOrEmpty(matKhauBamMoi)
                    ? @"
                        UPDATE dbo.NhanVien
                        SET TenNV = @TenNV,
                            TenDangNhap = @TenDangNhap,
                            MaVaiTro = @MaVaiTro,
                            DienThoai = @DienThoai,
                            DiaChi = @DiaChi,
                            NgayVaoLam = @NgayVaoLam,
                            TrangThai = @TrangThai
                        WHERE MaNV = @MaNV;"
                    : @"
                        UPDATE dbo.NhanVien
                        SET TenNV = @TenNV,
                            TenDangNhap = @TenDangNhap,
                            MatKhau = @MatKhau,
                            MaVaiTro = @MaVaiTro,
                            DienThoai = @DienThoai,
                            DiaChi = @DiaChi,
                            NgayVaoLam = @NgayVaoLam,
                            TrangThai = @TrangThai
                        WHERE MaNV = @MaNV;";

                using var command = new SqlCommand(sql, connection, transaction);
                command.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.Int) { Value = nv.MaNV });
                command.Parameters.Add(new SqlParameter("@TenNV", SqlDbType.NVarChar, 100) { Value = nv.TenNV });
                command.Parameters.Add(new SqlParameter("@TenDangNhap", SqlDbType.VarChar, 50) { Value = nv.TenDangNhap });
                command.Parameters.Add(new SqlParameter("@MaVaiTro", SqlDbType.Int) { Value = nv.MaVaiTro });
                command.Parameters.Add(new SqlParameter("@DienThoai", SqlDbType.VarChar, 15)
                {
                    Value = (object)nv.DienThoai ?? DBNull.Value
                });
                command.Parameters.Add(new SqlParameter("@DiaChi", SqlDbType.NVarChar, 200)
                {
                    Value = (object)nv.DiaChi ?? DBNull.Value
                });
                command.Parameters.Add(new SqlParameter("@NgayVaoLam", SqlDbType.Date)
                {
                    Value = (object)nv.NgayVaoLam?.Date ?? DBNull.Value
                });
                command.Parameters.Add(new SqlParameter("@TrangThai", SqlDbType.NVarChar, 20)
                {
                    Value = nv.TrangThai
                });

                if (!string.IsNullOrEmpty(matKhauBamMoi))
                {
                    command.Parameters.Add(new SqlParameter("@MatKhau", SqlDbType.VarChar, 64)
                    {
                        Value = matKhauBamMoi
                    });
                }

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("Không tìm thấy hồ sơ nhân viên cần cập nhật.");
                }

                transaction.Commit();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Tên đăng nhập này đã được sử dụng.", ex);
            }
        }

        public void DoiMatKhau(int maNV, string matKhauBamMoi)
        {
            const string sql = @"
                UPDATE dbo.NhanVien
                SET MatKhau = @MatKhau
                WHERE MaNV = @MaNV;";

            int affected = DatabaseHelper.Execute(
                sql,
                new SqlParameter("@MaNV", SqlDbType.Int) { Value = maNV },
                new SqlParameter("@MatKhau", SqlDbType.VarChar, 64) { Value = matKhauBamMoi });

            if (affected != 1)
            {
                throw new InvalidOperationException("Không tìm thấy nhân viên để đổi mật khẩu.");
            }
        }

        public void Xoa(int maNV)
        {
            using var connection = new SqlConnection(DatabaseHelper.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                if (LaQuanLyDangLam(connection, transaction, maNV) &&
                    DemQuanLyDangLamKhac(connection, transaction, maNV) == 0)
                {
                    throw new InvalidOperationException(
                        "Không thể xóa quản lý đang hoạt động cuối cùng.");
                }

                using var command = new SqlCommand(
                    "DELETE FROM dbo.NhanVien WHERE MaNV = @MaNV;",
                    connection,
                    transaction);

                command.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.Int) { Value = maNV });

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("Hồ sơ nhân viên không còn tồn tại.");
                }

                transaction.Commit();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "Nhân viên đã phát sinh hóa đơn hoặc phiếu nhập nên không thể xóa. " +
                    "Hãy chuyển trạng thái sang \"Nghỉ việc\".",
                    ex);
            }
        }

        private static bool LaQuanLyDangLam(
            SqlConnection connection,
            SqlTransaction transaction,
            int maNV)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK)
                WHERE MaNV = @MaNV
                  AND MaVaiTro = 1
                  AND TrangThai = N'Đang làm';";

            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.Int) { Value = maNV });

            return Convert.ToInt32(command.ExecuteScalar()) > 0;
        }

        private static int DemQuanLyDangLamKhac(
            SqlConnection connection,
            SqlTransaction transaction,
            int maNV)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM dbo.NhanVien WITH (UPDLOCK, HOLDLOCK)
                WHERE MaVaiTro = 1
                  AND TrangThai = N'Đang làm'
                  AND MaNV <> @MaNV;";

            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add(new SqlParameter("@MaNV", SqlDbType.Int) { Value = maNV });

            return Convert.ToInt32(command.ExecuteScalar());
        }
    }
}