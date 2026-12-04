using System.Text;
using DAL;
using DTO;

namespace BUS;

public class ThongKeBUS
{
    private readonly ThongKeDAL _dal = new();

    public KpiTongQuanDTO LayKpiTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan)
        => _dal.GetKpiTongQuan(tuNgay, denNgay, loaiBan == "Tất cả bàn" ? null : loaiBan);

    public List<DoanhThuNgayDTO> LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan)
        => _dal.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan == "Tất cả bàn" ? null : loaiBan);

    public List<TyTrongLoaiBanDTO> LayTyTrongLoaiBan(DateTime tuNgay, DateTime denNgay)
        => _dal.GetTyTrongLoaiBan(tuNgay, denNgay);

    public List<HieuSuatBanDTO> LayHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan)
        => _dal.GetHieuSuatTungBan(tuNgay, denNgay, loaiBan == "Tất cả bàn" ? null : loaiBan);

    public List<TopDichVuDTO> LayTop5DichVu(DateTime tuNgay, DateTime denNgay)
        => _dal.GetTop5DichVu(tuNgay, denNgay);

    public List<KhungGioDTO> LayThongKeKhungGio(DateTime tuNgay, DateTime denNgay)
        => _dal.GetThongKeKhungGio(tuNgay, denNgay);

    public List<CanhBaoTonKhoDTO> LayCanhBaoTonKho(int nguongTon = 10)
        => _dal.GetDanhSachCanhBaoTonKho(nguongTon);

    public void XuatCsvCanhBaoTonKho(string filePath, List<CanhBaoTonKhoDTO> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("MaDV,TenDichVu,NhomHang,DonGia,TonKhoHienTai,DinhMucToiThieu,TrangThaiCanhBao");
        foreach (var x in items)
        {
            string safeTen = x.TenDV.Replace("\"", "\"\"");
            sb.AppendLine($"{x.MaDV},\"{safeTen}\",\"{x.LoaiDV}\",{x.DonGia:F0},{x.TonKho},{x.DinhMucToiThieu},\"{x.TrangThaiCanhBao}\"");
        }
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
    }

    public void XuatCsvHieuSuatBan(string filePath, List<HieuSuatBanDTO> items)
    {
        var sb = new StringBuilder();
        sb.AppendLine("MaBan,TenBan,LoaiBan,SoLuotMo,TongGioChoi,DoanhThuGio,DoanhThuDichVu,TongCong");
        foreach (var x in items)
        {
            sb.AppendLine($"{x.MaBan},\"{x.TenBan}\",\"{x.LoaiBan}\",{x.SoLuotMo},{x.TongGioChoi:F2},{x.DoanhThuGio:F0},{x.DoanhThuDichVu:F0},{x.TongCong:F0}");
        }
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
    }
}
