using System.Data;
using DAL;
using DTO;

namespace BUS;

public class MenuDichVuBUS
{
    private readonly MenuDichVuDAL _dal = new();

    public List<MenuDichVuDTO> LayDanhSachMenu() => _dal.GetAll();

    public DataTable LayMenuDataTable() => _dal.GetAllAsDataTable();

    public (bool Success, string Message) ThemDichVu(MenuDichVuDTO item)
    {
        var check = Validate(item);
        if (!check.Ok) return check;
        return _dal.Insert(item) ? (true, "Thêm dịch vụ mới thành công.") : (false, "Thêm dịch vụ thất bại.");
    }

    public (bool Success, string Message) CapNhatDichVu(MenuDichVuDTO item)
    {
        var check = Validate(item);
        if (!check.Ok) return check;
        return _dal.Update(item) ? (true, "Cập nhật dịch vụ thành công.") : (false, "Cập nhật thất bại.");
    }

    public (bool Success, string Message) XoaDichVu(int maDV)
    {
        try
        {
            return _dal.Delete(maDV)
                ? (true, "Xóa dịch vụ thành công.")
                : (false, "Không tìm thấy dịch vụ cần xóa.");
        }
        catch
        {
            return (false, "Không thể xóa dịch vụ đã từng phát sinh trong hóa đơn.");
        }
    }

    private static (bool Ok, string Message) Validate(MenuDichVuDTO item)
    {
        if (string.IsNullOrWhiteSpace(item.TenDV))
            return (false, "Tên dịch vụ không được để trống.");
        if (item.DonGia < 0)
            return (false, "Đơn giá không được nhỏ hơn 0.");
        if (item.TonKho < 0)
            return (false, "Tồn kho không được nhỏ hơn 0.");
        item.TenDV = item.TenDV.Trim();
        return (true, string.Empty);
    }
}
