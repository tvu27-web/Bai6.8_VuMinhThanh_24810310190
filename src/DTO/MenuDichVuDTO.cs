namespace DTO;

public class MenuDichVuDTO
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = "Đồ uống";
    public decimal DonGia { get; set; }
    public int TonKho { get; set; }

    public string DisplayText => $"{TenDV} ({DonGia:N0}đ - Tồn: {TonKho})";
}
