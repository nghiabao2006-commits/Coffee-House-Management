#nullable enable
namespace QuanLyQuanCaPhe.DTO
{
    /// <summary>One immutable product line captured on an invoice.</summary>
    public sealed record ChiTietHoaDonDTO(
        int MaMon,
        int SoLuong,
        decimal DonGia,
        string? GhiChu = null);
}
