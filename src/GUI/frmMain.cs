using System.Data;
using BUS;
using DTO;

namespace GUI;

public partial class frmMain : Form
{
    private readonly BanBidaBUS _banBus = new();
    private readonly MenuDichVuBUS _menuBus = new();
    private readonly HoaDonBUS _hoaDonBus = new();

    private List<BanBidaDTO> _tables = [];
    private readonly Dictionary<int, Button> _tableButtons = [];
    private BanBidaDTO? _selectedTable;
    private HoaDonDTO? _currentInvoice;
    private DataTable? _currentDetailsTable;

    public frmMain()
    {
        InitializeComponent();
    }

    private void frmMain_Load(object sender, EventArgs e)
    {
        ConfigureOrderGrid();
        var conn = _banBus.KiemTraKetNoi();
        lblDbStatus.Text = conn.Message;
        lblDbStatus.ForeColor = conn.Ok ? Color.DarkGreen : Color.Red;

        if (!conn.Ok)
        {
            MessageBox.Show(
                "Không thể kết nối CSDL BilliardsDB trên (localdb)\\MSSQLLocalDB.\n" +
                "Vui lòng chạy file Database\\ScriptDB.sql trước khi sử dụng.",
                "Chưa khởi tạo CSDL",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        RefreshAllData();
        tmrRealtime.Start();
    }

    private void ConfigureOrderGrid()
    {
        dgvChiTiet.AutoGenerateColumns = false;
        dgvChiTiet.Columns.Clear();

        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "MaDV",
            DataPropertyName = "MaDV",
            HeaderText = "Mã",
            FillWeight = 10
        });
        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TenDV",
            DataPropertyName = "TenDV",
            HeaderText = "Tên dịch vụ / Món",
            FillWeight = 36
        });
        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "LoaiDV",
            DataPropertyName = "LoaiDV",
            HeaderText = "Nhóm",
            FillWeight = 16
        });
        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "SoLuong",
            DataPropertyName = "SoLuong",
            HeaderText = "SL",
            FillWeight = 10,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
        });
        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DonGia",
            DataPropertyName = "DonGia",
            HeaderText = "Đơn giá",
            FillWeight = 14,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
        });
        dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ThanhTien",
            DataPropertyName = "ThanhTien",
            HeaderText = "Thành tiền",
            FillWeight = 16,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) }
        });
    }

    private void RefreshAllData(int? keepSelectedMaBan = null)
    {
        int? targetMaBan = keepSelectedMaBan ?? _selectedTable?.MaBan;
        LoadTablesGrid();
        LoadMenuComboBox();
        LoadAvailableTablesComboBox();

        if (targetMaBan.HasValue)
        {
            var found = _tables.FirstOrDefault(t => t.MaBan == targetMaBan.Value);
            if (found is not null)
                SelectTable(found);
        }
    }

    private void LoadTablesGrid()
    {
        _tables = _banBus.LayDanhSachBan();
        _tableButtons.Clear();
        flpTables.SuspendLayout();
        flpTables.Controls.Clear();

        foreach (var ban in _tables)
        {
            var btn = new Button
            {
                Width = 185,
                Height = 122,
                Margin = new Padding(10),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Tag = ban,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.White;
            ApplyTableButtonVisual(btn, ban);
            btn.Click += TableButton_Click;

            _tableButtons[ban.MaBan] = btn;
            flpTables.Controls.Add(btn);
        }

        flpTables.ResumeLayout();
    }

    private static void ApplyTableButtonVisual(Button btn, BanBidaDTO ban)
    {
        if (ban.TrangThai == "Trống")
        {
            btn.BackColor = ColorTranslator.FromHtml("#28A745");
            btn.Text = $"{ban.TenBan}\n[{ban.LoaiBan}]\n{ban.GiaTheoGio:N0} đ/giờ\n● TRỐNG";
        }
        else if (ban.TrangThai == "Đang chơi")
        {
            btn.BackColor = ColorTranslator.FromHtml("#DC3545");
            string elapsed = ban.GioBatDauHienTai.HasValue
                ? FormatElapsed(DateTime.Now - ban.GioBatDauHienTai.Value)
                : "00:00:00";
            btn.Text = $"{ban.TenBan}\n[{ban.LoaiBan}]\n{ban.GiaTheoGio:N0} đ/giờ\n⏱ {elapsed}";
        }
        else
        {
            btn.BackColor = ColorTranslator.FromHtml("#6C757D");
            btn.Text = $"{ban.TenBan}\n[{ban.LoaiBan}]\n{ban.GiaTheoGio:N0} đ/giờ\n⚙ BẢO TRÌ";
        }
    }

    private static string FormatElapsed(TimeSpan ts)
    {
        if (ts.TotalSeconds < 0) ts = TimeSpan.Zero;
        return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
    }

    private void LoadMenuComboBox()
    {
        var menu = _menuBus.LayDanhSachMenu();
        cboMenu.DataSource = null;
        cboMenu.DataSource = menu;
        cboMenu.DisplayMember = "DisplayText";
        cboMenu.ValueMember = "MaDV";
    }

    private void LoadAvailableTablesComboBox()
    {
        var available = _banBus.LayDanhSachBanTrong();
        cboBanTrong.DataSource = null;
        cboBanTrong.DataSource = available;
        cboBanTrong.DisplayMember = "TenBan";
        cboBanTrong.ValueMember = "MaBan";
    }

    private void TableButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn.Tag is BanBidaDTO ban)
        {
            SelectTable(ban);
        }
    }

    private void SelectTable(BanBidaDTO ban)
    {
        _selectedTable = ban;

        foreach (var kv in _tableButtons)
        {
            kv.Value.FlatAppearance.BorderColor = kv.Key == ban.MaBan ? Color.Gold : Color.White;
            kv.Value.FlatAppearance.BorderSize = kv.Key == ban.MaBan ? 4 : 2;
        }

        lblTableInfo.Text = $"{ban.TenBan} — {ban.LoaiBan} — {ban.GiaTheoGio:N0} đ/giờ [{ban.TrangThai}]";

        bool isEmpty = ban.TrangThai == "Trống";
        bool isPlaying = ban.TrangThai == "Đang chơi";
        bool isMaintenance = ban.TrangThai == "Bảo trì";

        btnMoBan.Enabled = isEmpty;
        btnBaoTri.Enabled = isEmpty || isMaintenance;
        btnBaoTri.Text = isMaintenance ? "Mở lại bàn" : "Chuyển Bảo trì";
        btnChuyenBan.Enabled = isPlaying && cboBanTrong.Items.Count > 0;
        btnThemMon.Enabled = isPlaying;
        btnGiamMon.Enabled = isPlaying;
        btnXoaMon.Enabled = isPlaying;
        btnThanhToan.Enabled = isPlaying;

        if (isPlaying)
        {
            _currentInvoice = _hoaDonBus.LayHoaDonDangMo(ban.MaBan);
            if (_currentInvoice is not null)
            {
                LoadInvoiceDetails(_currentInvoice.MaHD);
                UpdateSelectedElapsedLabel();
            }
        }
        else
        {
            _currentInvoice = null;
            _currentDetailsTable = null;
            dgvChiTiet.DataSource = null;
            lblElapsedTime.Text = isMaintenance
                ? "Bàn đang bảo trì — Vô hiệu hóa mở bàn"
                : "Bàn đang trống — Bấm [Mở bàn] để bắt đầu tính giờ";
            lblTamTinh.Text = "Tạm tính dịch vụ: 0 đ";
        }
    }

    private void LoadInvoiceDetails(int maHD)
    {
        _currentDetailsTable = _hoaDonBus.LayChiTietHoaDon(maHD);
        dgvChiTiet.DataSource = _currentDetailsTable;

        decimal tongDv = _hoaDonBus.TinhTongTienDichVu(_currentDetailsTable);
        lblTamTinh.Text = $"Tạm tính dịch vụ: {tongDv:N0} đ";
    }

    private void UpdateSelectedElapsedLabel()
    {
        if (_currentInvoice is null) return;
        TimeSpan elapsed = DateTime.Now - _currentInvoice.GioBatDau;
        var calc = _hoaDonBus.TinhTienGioChoi(_currentInvoice.GioBatDau, DateTime.Now, _currentInvoice.GiaTheoGio, true);
        lblElapsedTime.Text = $"Bắt đầu: {_currentInvoice.GioBatDau:HH:mm:ss} | Đã chơi: {FormatElapsed(elapsed)} | Tạm tính giờ (block 15p): {calc.TienGio:N0} đ";
    }

    private void tmrRealtime_Tick(object? sender, EventArgs e)
    {
        lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        foreach (var ban in _tables)
        {
            if (ban.TrangThai == "Đang chơi" && _tableButtons.TryGetValue(ban.MaBan, out var btn))
            {
                ApplyTableButtonVisual(btn, ban);
            }
        }

        if (_selectedTable?.TrangThai == "Đang chơi" && _currentInvoice is not null)
        {
            UpdateSelectedElapsedLabel();
        }
    }

    private void btnMoBan_Click(object? sender, EventArgs e)
    {
        if (_selectedTable is null) return;
        var res = _hoaDonBus.MoBan(_selectedTable);
        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        RefreshAllData(_selectedTable.MaBan);
    }

    private void btnBaoTri_Click(object? sender, EventArgs e)
    {
        if (_selectedTable is null) return;
        string nextStatus = _selectedTable.TrangThai == "Bảo trì" ? "Trống" : "Bảo trì";
        var res = _banBus.CapNhatTrangThaiBan(_selectedTable.MaBan, nextStatus);
        MessageBox.Show(res.Message, "Trạng thái bàn", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        RefreshAllData(_selectedTable.MaBan);
    }

    private void btnChuyenBan_Click(object? sender, EventArgs e)
    {
        if (_selectedTable is null || _currentInvoice is null || cboBanTrong.SelectedItem is not BanBidaDTO target)
            return;

        var confirm = MessageBox.Show(
            $"Chuyển hóa đơn #{_currentInvoice.MaHD} từ {_selectedTable.TenBan} sang {target.TenBan}?",
            "Xác nhận Chuyển bàn",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        var res = _hoaDonBus.ChuyenBan(_currentInvoice.MaHD, _selectedTable.MaBan, target.MaBan);
        MessageBox.Show(res.Message, "Chuyển bàn", MessageBoxButtons.OK,
            res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (res.Success)
            RefreshAllData(target.MaBan);
    }

    private void btnThemMon_Click(object? sender, EventArgs e)
    {
        if (_currentInvoice is null || cboMenu.SelectedItem is not MenuDichVuDTO dv)
            return;

        var res = _hoaDonBus.ThemMonVaoHoaDon(_currentInvoice.MaHD, dv.MaDV, (int)nudQty.Value);
        if (!res.Success)
        {
            MessageBox.Show(res.Message, "Kiểm tra tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LoadInvoiceDetails(_currentInvoice.MaHD);
        nudQty.Value = 1;
    }

    private void btnGiamMon_Click(object? sender, EventArgs e)
    {
        if (_currentInvoice is null || dgvChiTiet.CurrentRow is null) return;
        int maDV = Convert.ToInt32(dgvChiTiet.CurrentRow.Cells["MaDV"].Value);
        _hoaDonBus.GiamSoLuongMon(_currentInvoice.MaHD, maDV, 1);
        LoadInvoiceDetails(_currentInvoice.MaHD);
    }

    private void btnXoaMon_Click(object? sender, EventArgs e)
    {
        if (_currentInvoice is null || dgvChiTiet.CurrentRow is null) return;
        int maDV = Convert.ToInt32(dgvChiTiet.CurrentRow.Cells["MaDV"].Value);
        string tenDV = dgvChiTiet.CurrentRow.Cells["TenDV"].Value?.ToString() ?? "";

        var confirm = MessageBox.Show($"Xóa '{tenDV}' khỏi hóa đơn hiện tại?", "Xác nhận Xóa món",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;

        _hoaDonBus.XoaMonKhoiHoaDon(_currentInvoice.MaHD, maDV);
        LoadInvoiceDetails(_currentInvoice.MaHD);
    }

    private void btnThanhToan_Click(object? sender, EventArgs e)
    {
        if (_selectedTable is null || _currentInvoice is null || _currentDetailsTable is null)
            return;

        using var frm = new frmThanhToan(_currentInvoice, _currentDetailsTable);
        if (frm.ShowDialog(this) == DialogResult.OK)
        {
            RefreshAllData(_selectedTable.MaBan);
        }
    }

    private void mnuQuanLyMenu_Click(object? sender, EventArgs e)
    {
        using var frm = new frmQuanLyMenu();
        frm.ShowDialog(this);
        LoadMenuComboBox();
    }

    private void mnuBaoCao_Click(object? sender, EventArgs e)
    {
        using var frm = new frmStatistics();
        frm.ShowDialog(this);
    }
}
