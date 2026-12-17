using System.Collections.Generic;
namespace QuanLyQuanCaPhe.DTO
{
    public record PhieuNhapDTO(int MaPN, int MaNCC, string GhiChu, IReadOnlyList<ChiTietPhieuNhapDTO> CacMon);
}
