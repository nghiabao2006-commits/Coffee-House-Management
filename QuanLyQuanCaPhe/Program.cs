using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using QuanLyQuanCaPhe.BUS;
using QuanLyQuanCaPhe.DAL;
using QuanLyQuanCaPhe.DTO;
using QuanLyQuanCaPhe.GUI;

namespace QuanLyQuanCaPhe
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            var culture = CultureInfo.GetCultureInfo("vi-VN");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            bool selfTest = false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, "--selftest", StringComparison.OrdinalIgnoreCase))
                {
                    selfTest = true;
                    break;
                }
            }

            if (selfTest)
            {
                RunSelfTest();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += delegate(object sender, ThreadExceptionEventArgs e)
            {
                MessageBox.Show("Đã xảy ra lỗi không mong muốn:\r\n" + e.Exception.Message,
                    "Quản lý quán cà phê T1", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            while (true)
            {
                using (var login = new GUI.Forms.frmDangNhap())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (var main = new GUI.Forms.frmMain())
                {
                    Application.Run(main);
                    if (!main.DangXuat)
                    {
                        return;
                    }
                }

                Session.Clear();
            }
        }

        /// <summary>
        /// Kiểm tra tự động phạm vi M1: kết nối, tạo CSDL, dữ liệu mẫu và đăng nhập.
        /// Chạy: QuanLyQuanCaPhe.exe --selftest (kết quả ghi vào selftest.log).
        /// </summary>
        private static void RunSelfTest()
        {
            string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "selftest.log");
            var lines = new List<string>();
            try
            {
                lines.Add("Kiểm tra tự động M1: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                DatabaseInitializer.EnsureCreated();
                lines.Add("Server: " + DatabaseHelper.Server);
                lines.Add("Database: " + DatabaseHelper.DatabaseName);

                lines.Add("VaiTro: " + Count("SELECT COUNT(*) FROM dbo.VaiTro"));
                lines.Add("NhanVien: " + Count("SELECT COUNT(*) FROM dbo.NhanVien"));
                lines.Add("KhuVuc: " + Count("SELECT COUNT(*) FROM dbo.KhuVuc"));
                lines.Add("Ban: " + Count("SELECT COUNT(*) FROM dbo.Ban"));
                lines.Add("The: " + Count("SELECT COUNT(*) FROM dbo.The"));
                lines.Add("LoaiMon: " + Count("SELECT COUNT(*) FROM dbo.LoaiMon"));
                lines.Add("Mon: " + Count("SELECT COUNT(*) FROM dbo.Mon"));
                lines.Add("CaiDat.DaKhoiTao: " + Count("SELECT COUNT(*) FROM dbo.CaiDat WHERE Khoa = N'DaKhoiTao'"));

                TaiKhoanDTO admin = TaiKhoanBUS.DangNhap("admin", "123456");
                lines.Add("Đăng nhập admin/123456: " +
                          (admin != null ? "OK (" + admin.TenNV + " - " + admin.TenVaiTro + ")" : "THẤT BẠI"));
                if (admin == null || admin.MaVaiTro != 1)
                {
                    throw new InvalidOperationException("Đăng nhập tài khoản quản lý thất bại.");
                }

                TaiKhoanDTO nhanVien = TaiKhoanBUS.DangNhap("nhanvien", "123456");
                lines.Add("Đăng nhập nhanvien/123456: " +
                          (nhanVien != null ? "OK (" + nhanVien.TenVaiTro + ")" : "THẤT BẠI"));
                if (nhanVien == null || nhanVien.MaVaiTro != 2)
                {
                    throw new InvalidOperationException("Đăng nhập tài khoản nhân viên thất bại.");
                }

                TaiKhoanDTO saiMatKhau = TaiKhoanBUS.DangNhap("admin", "sai-mat-khau");
                lines.Add("Sai mật khẩu bị chặn: " + (saiMatKhau == null ? "OK" : "KHÔNG CHẶN"));
                if (saiMatKhau != null)
                {
                    throw new InvalidOperationException("Mật khẩu sai vẫn đăng nhập được.");
                }

                int soThe = Count("SELECT COUNT(*) FROM dbo.The");
                if (soThe != 20)
                {
                    throw new InvalidOperationException("Phải có 20 thẻ số, hiện có " + soThe + ".");
                }

                if (Count("SELECT COUNT(*) FROM dbo.VaiTro") != 2)
                {
                    throw new InvalidOperationException("Bảng VaiTro phải có 2 vai trò.");
                }

                lines.Add("KẾT QUẢ: OK");
                File.WriteAllLines(logPath, lines);
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                lines.Add("KẾT QUẢ: LỖI");
                lines.Add(ex.ToString());
                try
                {
                    File.WriteAllLines(logPath, lines);
                }
                catch
                {
                    // Không ghi được log thì vẫn thoát với mã lỗi.
                }
                Environment.Exit(1);
            }
        }

        private static int Count(string sql)
        {
            return Convert.ToInt32(DatabaseHelper.Scalar(sql));
        }
    }
}
