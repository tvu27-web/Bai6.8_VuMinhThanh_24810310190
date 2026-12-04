using BUS;
using DTO;

namespace GUI;

public partial class frmStatistics : Form
{
    private readonly ThongKeBUS _bus = new();
    private List<HieuSuatBanDTO> _hieuSuatList = [];
    private List<CanhBaoTonKhoDTO> _canhBaoList = [];

    public frmStatistics()
    {
        InitializeComponent();
    }

    private void frmStatistics_Load(object? sender, EventArgs e)
    {
        dtpTuNgay.Value = DateTime.Today.AddDays(-7);
        dtpDenNgay.Value = DateTime.Today;
        cboLoaiBan.SelectedIndex = 0;

        ConfigureGrids();
        LoadAllStatistics();
    }

    private void ConfigureGrids()
    {
        dgvHieuSuatBan.AutoGenerateColumns = false;
        dgvHieuSuatBan.Columns.Clear();
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaBan", HeaderText = "Mã Bàn", FillWeight = 10 });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Tên Bàn", FillWeight = 20 });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiBan", HeaderText = "Loại Bàn", FillWeight = 16 });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuotMo", HeaderText = "Số Lượt Mở", FillWeight = 12, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TongGioChoi", HeaderText = "Tổng Giờ Chơi", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Format = "N1", Alignment = DataGridViewContentAlignment.MiddleRight } });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DoanhThuGio", HeaderText = "Doanh Thu Giờ", FillWeight = 16, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DoanhThuDichVu", HeaderText = "Doanh Thu Dịch Vụ", FillWeight = 16, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TongCong", HeaderText = "Tổng Cộng", FillWeight = 18, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9F, FontStyle.Bold) } });

        dgvCanhBaoTonKho.AutoGenerateColumns = false;
        dgvCanhBaoTonKho.Columns.Clear();
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaDV", HeaderText = "Mã DV", FillWeight = 10 });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên Dịch Vụ / Mặt Hàng", FillWeight = 28 });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Nhóm Hàng", FillWeight = 14 });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DonGia", HeaderText = "Đơn Giá Bán", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight } });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TonKho", HeaderText = "Tồn Kho Hiện Tại", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DinhMucToiThieu", HeaderText = "Định Mức Tối Thiểu", FillWeight = 14, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
        dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThaiCanhBao", HeaderText = "Trạng Thái Cảnh Báo", FillWeight = 24 });
    }

    private void LoadAllStatistics()
    {
        DateTime tuNgay = dtpTuNgay.Value.Date;
        DateTime denNgay = dtpDenNgay.Value.Date;
        string? loaiBan = cboLoaiBan.SelectedItem?.ToString();

        var kpi = _bus.LayKpiTongQuan(tuNgay, denNgay, loaiBan);
        lblKpiTongValue.Text = $"{kpi.TongDoanhThu:N0} đ";
        lblKpiTongSub.Text = $"Tổng giảm giá: {kpi.TongGiamGia:N0} đ";

        lblKpiGioValue.Text = $"{kpi.TongTienGio:N0} đ";
        lblKpiGioSub.Text = $"Chiếm {kpi.TyTrongTienGio:F1}% tổng doanh thu";

        lblKpiDvValue.Text = $"{kpi.TongTienDichVu:N0} đ";
        lblKpiDvSub.Text = $"Chiếm {kpi.TyTrongDichVu:F1}% tổng doanh thu";

        lblKpiLuotValue.Text = $"{kpi.TongLuotKhach} Hóa đơn";
        lblKpiLuotSub.Text = $"Trung bình {kpi.TrungBinhHoaDon:N0} đ/bàn";

        chartRevenue.SetData(_bus.LayDoanhThuTheoNgay(tuNgay, denNgay, loaiBan));
        chartPie.SetData(_bus.LayTyTrongLoaiBan(tuNgay, denNgay));

        _hieuSuatList = _bus.LayHieuSuatTungBan(tuNgay, denNgay, loaiBan);
        dgvHieuSuatBan.DataSource = null;
        dgvHieuSuatBan.DataSource = _hieuSuatList;

        chartTopServices.SetData(_bus.LayTop5DichVu(tuNgay, denNgay));
        chartPeakHours.SetData(_bus.LayThongKeKhungGio(tuNgay, denNgay));

        _canhBaoList = _bus.LayCanhBaoTonKho(10);
        dgvCanhBaoTonKho.DataSource = null;
        dgvCanhBaoTonKho.DataSource = _canhBaoList;
    }

    private void dgvCanhBaoTonKho_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _canhBaoList.Count) return;
        var item = _canhBaoList[e.RowIndex];

        if (item.LoaiDV is "Đồ ăn" or "Đồ uống" && item.TonKho <= 10)
        {
            e.CellStyle.BackColor = Color.FromArgb(255, 232, 232);
            e.CellStyle.ForeColor = Color.DarkRed;
            e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }
        else if (item.LoaiDV == "Phụ kiện")
        {
            e.CellStyle.BackColor = Color.FromArgb(232, 248, 235);
            e.CellStyle.ForeColor = Color.DarkGreen;
        }
    }

    private void btnXuatCsvTonKho_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Xuất Báo cáo Nhập hàng (CSV)",
            Filter = "CSV Files (*.csv)|*.csv",
            FileName = $"PhieuNhapKho_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            _bus.XuatCsvCanhBaoTonKho(sfd.FileName, _canhBaoList);
            MessageBox.Show($"Đã xuất báo cáo nhập hàng thành công tại:\n{sfd.FileName}",
                "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnXuatCsvDoanhThu_Click(object? sender, EventArgs e)
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Xuất Báo cáo Hiệu suất Bàn (CSV)",
            Filter = "CSV Files (*.csv)|*.csv",
            FileName = $"HieuSuatBan_{DateTime.Now:yyyyMMdd_HHmm}.csv"
        };

        if (sfd.ShowDialog(this) == DialogResult.OK)
        {
            _bus.XuatCsvHieuSuatBan(sfd.FileName, _hieuSuatList);
            MessageBox.Show($"Đã xuất báo cáo hiệu suất bàn thành công tại:\n{sfd.FileName}",
                "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
