using BUS;
using DTO;

namespace GUI;

public partial class frmQuanLyMenu : Form
{
    private readonly MenuDichVuBUS _bus = new();
    private int _selectedMaDV;

    public frmQuanLyMenu()
    {
        InitializeComponent();
    }

    private void frmQuanLyMenu_Load(object? sender, EventArgs e)
    {
        cboLoaiDV.SelectedIndex = 0;
        LoadData();
    }

    private void LoadData()
    {
        dgvMenu.DataSource = _bus.LayMenuDataTable();
    }

    private void dgvMenu_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvMenu.CurrentRow is null) return;
        _selectedMaDV = Convert.ToInt32(dgvMenu.CurrentRow.Cells["MaDV"].Value);
        txtTenDV.Text = dgvMenu.CurrentRow.Cells["TenDV"].Value?.ToString() ?? "";
        cboLoaiDV.SelectedItem = dgvMenu.CurrentRow.Cells["LoaiDV"].Value?.ToString() ?? "Đồ uống";
        nudDonGia.Value = Convert.ToDecimal(dgvMenu.CurrentRow.Cells["DonGia"].Value);
        nudTonKho.Value = Convert.ToInt32(dgvMenu.CurrentRow.Cells["TonKho"].Value);
    }

    private MenuDichVuDTO ReadInput() => new()
    {
        MaDV = _selectedMaDV,
        TenDV = txtTenDV.Text,
        LoaiDV = cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
        DonGia = nudDonGia.Value,
        TonKho = (int)nudTonKho.Value
    };

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        var res = _bus.ThemDichVu(ReadInput());
        MessageBox.Show(res.Message, "Menu Dịch vụ", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success) LoadData();
    }

    private void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (_selectedMaDV <= 0) return;
        var res = _bus.CapNhatDichVu(ReadInput());
        MessageBox.Show(res.Message, "Menu Dịch vụ", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success) LoadData();
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedMaDV <= 0) return;
        var res = _bus.XoaDichVu(_selectedMaDV);
        MessageBox.Show(res.Message, "Menu Dịch vụ", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (res.Success)
        {
            ClearForm();
            LoadData();
        }
    }

    private void ClearForm()
    {
        _selectedMaDV = 0;
        txtTenDV.Clear();
        cboLoaiDV.SelectedIndex = 0;
        nudDonGia.Value = 0;
        nudTonKho.Value = 0;
        txtTenDV.Focus();
    }
}
