namespace QuanLyQuanCaPhe.DTO
{
    public class MonDTO
    {
        public string? HinhAnh { get; set; }
        public decimal DonGia
        {
            get { return Gia; }
            set { Gia = value; }
        }
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public int MaLoai { get; set; }
        public decimal Gia { get; set; }
        public decimal GiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public string DonViTinh { get; set; } = "Ly";
        public bool TrangThai { get; set; } = true;
        public string? MoTa { get; set; }
        public string TenLoai { get; set; } = string.Empty; // Để hiển thị lên Grid
    }
}