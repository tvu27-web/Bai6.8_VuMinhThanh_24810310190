using DAL;
using DTO;

namespace BUS;

public class BanBidaBUS
{
    private readonly BanBidaDAL _dal = new();

    public (bool Ok, string Message) KiemTraKetNoi() => DBConnection.TestConnection();

    public List<BanBidaDTO> LayDanhSachBan() => _dal.GetAllTablesWithActiveSession();

    public List<BanBidaDTO> LayDanhSachBanTrong() => _dal.GetAvailableTables();

    public (bool Success, string Message) CapNhatTrangThaiBan(int maBan, string trangThai)
    {
        if (trangThai is not ("Trống" or "Đang chơi" or "Bảo trì"))
            return (false, "Trạng thái bàn không hợp lệ.");

        return _dal.UpdateTableStatus(maBan, trangThai)
            ? (true, $"Đã chuyển bàn sang trạng thái '{trangThai}'.")
            : (false, "Không thể cập nhật trạng thái bàn.");
    }
}
