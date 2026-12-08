using System;
using System.Collections.Generic;
using QuanLyQuanCaPhe.GUI.Forms;

namespace QuanLyQuanCaPhe.GUI.Navigation
{
    /// <summary>
    /// Nơi duy nhất đăng ký các trang nghiệp vụ của frmMain.
    /// Mỗi mốc chỉ cần thêm một dòng vào danh sách bên dưới.
    /// </summary>
    public static class PageCatalog
    {
        public static List<PageItem> Create()
        {
            var pages = new List<PageItem>
            {
                // Không đăng ký "Trang chủ" tại đây; frmMain tự dựng trang chủ.

                // M2 - Thành viên 2
                new PageItem("Thực đơn", () => new frmThucDon(), true),
                new PageItem("Quản lý thẻ & Bàn", () => new frmQuanLyThe(), true),
                // new PageItem("Thực đơn", () => new frmThucDon(), true),
                // new PageItem("Quản lý thẻ & Bàn", () => new frmQuanLyThe(), true),

                // M3 - Thành viên 2
                new PageItem("Nhà cung cấp", () => new frmNhaCungCap(), true),

                // M4 - Thành viên 3
                // new PageItem("Khách hàng", () => new frmKhachHang(), false),

                // M5 - Thành viên 3
                // new PageItem("Nhập hàng", () => new frmNhapHang(), true),

                // M6 - Thành viên 3
                // new PageItem("Bán hàng", () => new frmBanHang(), false),
                // new PageItem("Hóa đơn", () => new frmHoaDon(), false),

                // M7 - Thành viên 1
                // new PageItem("Nhân viên", () => new frmNhanVien(), true),
                // new PageItem("Thống kê", () => new frmThongKe(), true),
            };

            EnsureUniqueKeys(pages);
            return pages;
        }

        private static void EnsureUniqueKeys(List<PageItem> pages)
        {
            var keys = new HashSet<string>();
            foreach (PageItem page in pages)
            {
                if (!keys.Add(page.Key))
                {
                    throw new InvalidOperationException("Trang bị trùng khóa: " + page.Key);
                }
            }
        }
    }
}
