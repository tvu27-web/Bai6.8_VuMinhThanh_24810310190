namespace DTO;

public class BanBidaDTO
{
    public int MaBan { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public string LoaiBan { get; set; } = "Pool (Lỗ)";
    public decimal GiaTheoGio { get; set; }
    public string TrangThai { get; set; } = "Trống";

    // Thông tin hỗ trợ hiển thị trực tiếp trên sơ đồ bàn
    public int? MaHDHienTai { get; set; }
    public DateTime? GioBatDauHienTai { get; set; }
}
