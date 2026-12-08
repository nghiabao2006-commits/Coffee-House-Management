using System;

namespace QuanLyQuanCaPhe.DTO
{
    public class BanDTO
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int MaKhuVuc { get; set; }
        public int SoCho { get; set; }
        public string TrangThai { get; set; } = "Trống"; // "Trống" | "Đang sử dụng"

        // Thuộc tính phụ để hiển thị lên Grid (lấy từ JOIN bảng KhuVuc)
        public string TenKhuVuc { get; set; } = string.Empty;
    }
}