using System.Collections.Generic;
namespace QuanLyQuanCaPhe.DTO
{
    public record ChiTietPhieuNhapDTO(int MaMon, int SoLuong, decimal DonGiaNhap);
    public record PhieuNhapDTO(int MaPN, int MaNCC, string GhiChu, IReadOnlyList<ChiTietPhieuNhapDTO> CacMon);
}
