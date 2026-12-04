using System.Data;
using DAL;
using DTO;

namespace BUS;

public class HoaDonBUS
{
    private readonly HoaDonDAL _hoaDonDal = new();
    private readonly MenuDichVuDAL _menuDal = new();

    public (bool Success, string Message, int MaHD) MoBan(BanBidaDTO ban)
    {
        if (ban.TrangThai == "Bảo trì")
            return (false, "Bàn đang bảo trì, không thể mở bàn.", 0);
        if (ban.TrangThai == "Đang chơi")
            return (false, "Bàn đang có khách chơi.", 0);

        try
        {
            int maHD = _hoaDonDal.MoBan(ban.MaBan);
            return (true, $"Đã mở {ban.TenBan} (Hóa đơn #{maHD}).", maHD);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi mở bàn: {ex.Message}", 0);
        }
    }

    public (bool Success, string Message) ChuyenBan(int maHD, int maBanCu, int maBanMoi)
    {
        if (maBanCu == maBanMoi)
            return (false, "Vui lòng chọn bàn đích khác bàn hiện tại.");

        try
        {
            _hoaDonDal.ChuyenBan(maHD, maBanCu, maBanMoi);
            return (true, "Chuyển bàn thành công.");
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi chuyển bàn: {ex.Message}");
        }
    }

    public HoaDonDTO? LayHoaDonDangMo(int maBan) => _hoaDonDal.GetActiveInvoiceByTable(maBan);

    public DataTable LayChiTietHoaDon(int maHD) => _hoaDonDal.GetChiTietHoaDonTable(maHD);

    public (bool Success, string Message) ThemMonVaoHoaDon(int maHD, int maDV, int soLuong)
    {
        if (soLuong <= 0)
            return (false, "Số lượng gọi phải lớn hơn 0.");

        var item = _menuDal.GetById(maDV);
        if (item is null)
            return (false, "Không tìm thấy dịch vụ đã chọn.");

        if (item.LoaiDV is "Đồ ăn" or "Đồ uống")
        {
            int daGoi = _hoaDonDal.GetCurrentQuantityInInvoice(maHD, maDV);
            if (daGoi + soLuong > item.TonKho)
            {
                return (false,
                    $"Không đủ tồn kho cho '{item.TenDV}'! Tồn hiện tại: {item.TonKho}, đã gọi trong bàn: {daGoi}.");
            }
        }

        _hoaDonDal.AddOrIncrementService(maHD, maDV, soLuong, item.DonGia);
        return (true, $"Đã thêm {soLuong} x {item.TenDV} vào hóa đơn.");
    }

    public void GiamSoLuongMon(int maHD, int maDV, int soLuongGiam = 1)
        => _hoaDonDal.DecreaseOrRemoveService(maHD, maDV, soLuongGiam);

    public void XoaMonKhoiHoaDon(int maHD, int maDV)
        => _hoaDonDal.DeleteServiceItem(maHD, maDV);

    public (double TongPhut, double SoGioTinhTien, decimal TienGio) TinhTienGioChoi(
        DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, bool lamTronBlock15Phut = true)
    {
        double tongPhut = Math.Max(1.0, (gioKetThuc - gioBatDau).TotalMinutes);
        double soGio;

        if (lamTronBlock15Phut)
        {
            int blocks = (int)Math.Ceiling(tongPhut / 15.0);
            if (blocks < 1) blocks = 1;
            soGio = blocks * 0.25;
        }
        else
        {
            soGio = Math.Round(tongPhut / 60.0, 2);
        }

        decimal tienGio = Math.Round((decimal)soGio * giaTheoGio, 0);
        return (Math.Round(tongPhut, 1), soGio, tienGio);
    }

    public decimal TinhTongTienDichVu(DataTable chiTietTable)
    {
        decimal sum = 0;
        foreach (DataRow row in chiTietTable.Rows)
        {
            sum += Convert.ToDecimal(row["ThanhTien"]);
        }
        return sum;
    }

    public (bool Success, string Message) ThanhToan(int maHD, int maBan, decimal tienGio, decimal tienDichVu, decimal giamGia)
    {
        if (giamGia < 0)
            return (false, "Số tiền giảm giá không được nhỏ hơn 0.");

        try
        {
            _hoaDonDal.ThanhToanHoaDon(maHD, maBan, tienGio, tienDichVu, giamGia);
            return (true, "Thanh toán hóa đơn thành công! Đã cập nhật kho hàng và trả bàn về trạng thái Trống.");
        }
        catch (Exception ex)
        {
            return (false, $"Giao dịch thanh toán đã được Rollback do lỗi:\n{ex.Message}");
        }
    }
}
