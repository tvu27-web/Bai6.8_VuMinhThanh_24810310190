namespace DTO;

public class KpiTongQuanDTO
{
    public decimal TongDoanhThu { get; set; }
    public decimal TongTienGio { get; set; }
    public decimal TongTienDichVu { get; set; }
    public decimal TongGiamGia { get; set; }
    public int TongLuotKhach { get; set; }

    public double TyTrongTienGio => TongDoanhThu > 0 ? (double)(TongTienGio / TongDoanhThu * 100m) : 0;
    public double TyTrongDichVu => TongDoanhThu > 0 ? (double)(TongTienDichVu / TongDoanhThu * 100m) : 0;
    public decimal TrungBinhHoaDon => TongLuotKhach > 0 ? TongDoanhThu / TongLuotKhach : 0;
}

public class DoanhThuNgayDTO
{
    public DateTime Ngay { get; set; }
    public decimal TienGio { get; set; }
    public decimal TienDichVu { get; set; }
    public decimal TongCong { get; set; }
}

public class TyTrongLoaiBanDTO
{
    public string LoaiBan { get; set; } = string.Empty;
    public decimal DoanhThu { get; set; }
    public int SoLuot { get; set; }
}

public class HieuSuatBanDTO
{
    public int MaBan { get; set; }
    public string TenBan { get; set; } = string.Empty;
    public string LoaiBan { get; set; } = string.Empty;
    public int SoLuotMo { get; set; }
    public double TongGioChoi { get; set; }
    public decimal DoanhThuGio { get; set; }
    public decimal DoanhThuDichVu { get; set; }
    public decimal TongCong { get; set; }
}

public class TopDichVuDTO
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = string.Empty;
    public int TongSoLuong { get; set; }
    public decimal TongDoanhThu { get; set; }
}

public class KhungGioDTO
{
    public string KhungGio { get; set; } = string.Empty;
    public int SoLuotMo { get; set; }
}

public class CanhBaoTonKhoDTO
{
    public int MaDV { get; set; }
    public string TenDV { get; set; } = string.Empty;
    public string LoaiDV { get; set; } = string.Empty;
    public decimal DonGia { get; set; }
    public int TonKho { get; set; }
    public int DinhMucToiThieu { get; set; } = 10;
    public string TrangThaiCanhBao { get; set; } = string.Empty;
}
