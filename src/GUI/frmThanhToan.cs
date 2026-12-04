using System.Data;
using BUS;
using DTO;

namespace GUI;

public partial class frmThanhToan : Form
{
    private readonly HoaDonBUS _bus = new();
    private readonly HoaDonDTO _hoaDon;
    private readonly DataTable _chiTiet;
    private readonly DateTime _gioKetThuc = DateTime.Now;

    private decimal _tienGio;
    private decimal _tienDichVu;

    public frmThanhToan(HoaDonDTO hoaDon, DataTable chiTiet)
    {
        InitializeComponent();
        _hoaDon = hoaDon;
        _chiTiet = chiTiet;
    }

    private void frmThanhToan_Load(object? sender, EventArgs e)
    {
        dgvItems.DataSource = _chiTiet;
        _tienDichVu = _bus.TinhTongTienDichVu(_chiTiet);
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        var calc = _bus.TinhTienGioChoi(_hoaDon.GioBatDau, _gioKetThuc, _hoaDon.GiaTheoGio, chkBlock15.Checked);
        _tienGio = calc.TienGio;

        lblInfo.Text =
            $"Hóa đơn #{_hoaDon.MaHD} — {_hoaDon.TenBan} (Giá: {_hoaDon.GiaTheoGio:N0} đ/giờ)\n" +
            $"Giờ vào: {_hoaDon.GioBatDau:HH:mm:ss} | Giờ ra: {_gioKetThuc:HH:mm:ss} | Tổng: {calc.TongPhut:F0} phút ({calc.SoGioTinhTien:F2} giờ tính tiền)";

        lblTienGio.Text = $"Tiền giờ chơi: {_tienGio:N0} VNĐ";
        lblTienDichVu.Text = $"Tiền dịch vụ & đồ uống: {_tienDichVu:N0} VNĐ";

        decimal tong = Math.Max(0, _tienGio + _tienDichVu - nudGiamGia.Value);
        lblTongCong.Text = $"TỔNG THANH TOÁN: {tong:N0} VNĐ";
    }

    private void btnVip10_Click(object? sender, EventArgs e)
    {
        nudGiamGia.Value = Math.Round((_tienGio + _tienDichVu) * 0.10m, 0);
    }

    private void btnXacNhan_Click(object? sender, EventArgs e)
    {
        var res = _bus.ThanhToan(_hoaDon.MaHD, _hoaDon.MaBan, _tienGio, _tienDichVu, nudGiamGia.Value);
        MessageBox.Show(res.Message, "Thanh toán Hóa đơn",
            MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

        if (res.Success)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
