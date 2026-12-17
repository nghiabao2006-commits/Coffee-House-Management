using System;

namespace QuanLyQuanCaPhe.DTO
{
    /// <summary>
    /// DTO đại diện cho bảng [The] (Thẻ số)
    /// </summary>
    public class TheDTO
    {
        public int MaThe { get; set; }

        /// <summary>Số thẻ (dùng để định danh thẻ cho khách)</summary>
        public int SoThe { get; set; }

        /// <summary>Mã bàn đang gắn với thẻ (NULL nếu chưa gán bàn)</summary>
        public int? MaBan { get; set; }

        /// <summary>Trạng thái: 'Ở quầy' hoặc 'Đang sử dụng'</summary>
        public string TrangThai { get; set; }

        /// <summary>Ghi chú (có thể NULL)</summary>
        public string GhiChu { get; set; }

        // ---- Constructor mặc định ----
        public TheDTO() { }

        // ---- Constructor đầy đủ ----
        public TheDTO(int maThe, int soThe, int? maBan, string trangThai, string ghiChu)
        {
            MaThe = maThe;
            SoThe = soThe;
            MaBan = maBan;
            TrangThai = trangThai;
            GhiChu = ghiChu;
        }
    }
}