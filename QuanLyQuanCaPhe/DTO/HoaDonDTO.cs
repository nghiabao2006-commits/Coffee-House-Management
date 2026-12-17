#nullable enable
using System.Collections.Generic;

namespace QuanLyQuanCaPhe.DTO
{
    /// <summary>Invoice header and its lines passed between sales BUS and DAL.</summary>
    public sealed record HoaDonDTO(
        int MaHD,
        int MaNV,
        int? MaKH,
        decimal TongTien,
        decimal GiamGia,
        IReadOnlyList<ChiTietHoaDonDTO> CacMon,
        string PhuongThucThanhToan = "Tiền mặt",
        string TrangThai = "Đã thanh toán");
}
