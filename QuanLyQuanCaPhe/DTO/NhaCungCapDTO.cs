using System;

namespace QuanLyQuanCaPhe.DTO
{
    /// <summary>
    /// DTO đại diện cho bảng [NhaCungCap] (Nhà cung cấp)
    /// </summary>
    public class NhaCungCapDTO
    {
        public int MaNCC { get; set; }

        public string TenNCC { get; set; }

        /// <summary>Số điện thoại (có thể NULL)</summary>
        public string DienThoai { get; set; }

        /// <summary>Địa chỉ (có thể NULL)</summary>
        public string DiaChi { get; set; }

        /// <summary>Ghi chú (có thể NULL)</summary>
        public string GhiChu { get; set; }

        /// <summary>Trạng thái: 'Đang hợp tác' hoặc 'Ngừng hợp tác'</summary>
        public string TrangThai { get; set; }

        /// <summary>Ngày tạo bản ghi (mặc định khi tạo mới: DateTime.Now)</summary>
        public DateTime NgayTao { get; set; }

        // ---- Constructor mặc định ----
        public NhaCungCapDTO() { }

        // ---- Constructor đầy đủ ----
        public NhaCungCapDTO(int maNCC, string tenNCC, string dienThoai,
                             string diaChi, string ghiChu, string trangThai, DateTime ngayTao)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DienThoai = dienThoai;
            DiaChi = diaChi;
            GhiChu = ghiChu;
            TrangThai = trangThai;
            NgayTao = ngayTao;
        }
    }
}