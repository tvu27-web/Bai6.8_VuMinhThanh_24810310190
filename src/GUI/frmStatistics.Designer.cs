namespace GUI;

partial class frmStatistics
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlFilter = new Panel();
        lblTuNgay = new Label();
        dtpTuNgay = new DateTimePicker();
        lblDenNgay = new Label();
        dtpDenNgay = new DateTimePicker();
        lblLoaiBan = new Label();
        cboLoaiBan = new ComboBox();
        btnThongKe = new Button();
        btnXuatCsvDoanhThu = new Button();
        tabStats = new TabControl();
        tabRevenue = new TabPage();
        pnlKpi = new TableLayoutPanel();
        cardTongDT = new Panel();
        lblKpiTongTitle = new Label();
        lblKpiTongValue = new Label();
        lblKpiTongSub = new Label();
        cardTienGio = new Panel();
        lblKpiGioTitle = new Label();
        lblKpiGioValue = new Label();
        lblKpiGioSub = new Label();
        cardTienDv = new Panel();
        lblKpiDvTitle = new Label();
        lblKpiDvValue = new Label();
        lblKpiDvSub = new Label();
        cardLuotKhach = new Panel();
        lblKpiLuotTitle = new Label();
        lblKpiLuotValue = new Label();
        lblKpiLuotSub = new Label();
        splitCharts1 = new SplitContainer();
        chartRevenue = new StackedRevenueChart();
        chartPie = new TableTypePieChart();
        grpHieuSuat = new GroupBox();
        dgvHieuSuatBan = new DataGridView();
        tabInventory = new TabPage();
        splitCharts2 = new SplitContainer();
        chartTopServices = new HorizontalBarChart();
        chartPeakHours = new PeakHoursChart();
        grpCanhBao = new GroupBox();
        pnlCanhBaoTop = new Panel();
        lblCanhBaoNote = new Label();
        btnXuatCsvTonKho = new Button();
        dgvCanhBaoTonKho = new DataGridView();

        pnlFilter.SuspendLayout();
        tabStats.SuspendLayout();
        tabRevenue.SuspendLayout();
        pnlKpi.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitCharts1).BeginInit();
        splitCharts1.Panel1.SuspendLayout();
        splitCharts1.Panel2.SuspendLayout();
        splitCharts1.SuspendLayout();
        grpHieuSuat.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).BeginInit();
        tabInventory.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitCharts2).BeginInit();
        splitCharts2.Panel1.SuspendLayout();
        splitCharts2.Panel2.SuspendLayout();
        splitCharts2.SuspendLayout();
        grpCanhBao.SuspendLayout();
        pnlCanhBaoTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).BeginInit();
        SuspendLayout();

        // Filter bar
        pnlFilter.Dock = DockStyle.Top;
        pnlFilter.Height = 56;
        pnlFilter.BackColor = Color.FromArgb(240, 244, 250);

        lblTuNgay.Location = new Point(16, 18); lblTuNgay.AutoSize = true; lblTuNgay.Text = "Từ ngày:";
        dtpTuNgay.Location = new Point(82, 14); dtpTuNgay.Size = new Size(135, 26); dtpTuNgay.Format = DateTimePickerFormat.Short;

        lblDenNgay.Location = new Point(232, 18); lblDenNgay.AutoSize = true; lblDenNgay.Text = "Đến ngày:";
        dtpDenNgay.Location = new Point(304, 14); dtpDenNgay.Size = new Size(135, 26); dtpDenNgay.Format = DateTimePickerFormat.Short;

        lblLoaiBan.Location = new Point(455, 18); lblLoaiBan.AutoSize = true; lblLoaiBan.Text = "Loại bàn:";
        cboLoaiBan.Location = new Point(522, 14); cboLoaiBan.Size = new Size(165, 26);
        cboLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoaiBan.Items.AddRange(new object[] { "Tất cả bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });

        btnThongKe.Location = new Point(710, 11); btnThongKe.Size = new Size(130, 34);
        btnThongKe.Text = "Thống kê";
        btnThongKe.BackColor = Color.RoyalBlue; btnThongKe.ForeColor = Color.White;
        btnThongKe.FlatStyle = FlatStyle.Flat; btnThongKe.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnThongKe.Click += (s, e) => LoadAllStatistics();

        btnXuatCsvDoanhThu.Location = new Point(852, 11); btnXuatCsvDoanhThu.Size = new Size(175, 34);
        btnXuatCsvDoanhThu.Text = "Xuất Hiệu suất (CSV)";
        btnXuatCsvDoanhThu.BackColor = Color.SeaGreen; btnXuatCsvDoanhThu.ForeColor = Color.White;
        btnXuatCsvDoanhThu.FlatStyle = FlatStyle.Flat; btnXuatCsvDoanhThu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnXuatCsvDoanhThu.Click += btnXuatCsvDoanhThu_Click;

        pnlFilter.Controls.AddRange(new Control[]
        {
            lblTuNgay, dtpTuNgay, lblDenNgay, dtpDenNgay, lblLoaiBan, cboLoaiBan, btnThongKe, btnXuatCsvDoanhThu
        });

        // TabControl
        tabStats.Dock = DockStyle.Fill;
        tabStats.Controls.AddRange(new TabPage[] { tabRevenue, tabInventory });

        // === TAB 1: DOANH THU & HIỆU SUẤT BÀN ===
        tabRevenue.Text = "1. Báo cáo Doanh thu & Hiệu suất Bàn";
        tabRevenue.BackColor = Color.WhiteSmoke;
        tabRevenue.Padding = new Padding(8);

        pnlKpi.Dock = DockStyle.Top;
        pnlKpi.Height = 104;
        pnlKpi.ColumnCount = 4;
        pnlKpi.RowCount = 1;
        for (int i = 0; i < 4; i++)
            pnlKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

        SetupKpiCard(cardTongDT, lblKpiTongTitle, lblKpiTongValue, lblKpiTongSub,
            "TỔNG DOANH THU", Color.FromArgb(232, 242, 255), Color.FromArgb(20, 90, 190));
        SetupKpiCard(cardTienGio, lblKpiGioTitle, lblKpiGioValue, lblKpiGioSub,
            "DOANH THU TIỀN GIỜ", Color.FromArgb(232, 248, 237), Color.FromArgb(25, 135, 84));
        SetupKpiCard(cardTienDv, lblKpiDvTitle, lblKpiDvValue, lblKpiDvSub,
            "DOANH THU DỊCH VỤ", Color.FromArgb(254, 238, 238), Color.FromArgb(200, 40, 55));
        SetupKpiCard(cardLuotKhach, lblKpiLuotTitle, lblKpiLuotValue, lblKpiLuotSub,
            "TỔNG LƯỢT KHÁCH", Color.FromArgb(255, 247, 224), Color.FromArgb(180, 120, 0));

        pnlKpi.Controls.Add(cardTongDT, 0, 0);
        pnlKpi.Controls.Add(cardTienGio, 1, 0);
        pnlKpi.Controls.Add(cardTienDv, 2, 0);
        pnlKpi.Controls.Add(cardLuotKhach, 3, 0);

        splitCharts1.Dock = DockStyle.Top;
        splitCharts1.Height = 290;
        splitCharts1.SplitterDistance = 720;
        chartRevenue.Dock = DockStyle.Fill;
        chartPie.Dock = DockStyle.Fill;
        splitCharts1.Panel1.Controls.Add(chartRevenue);
        splitCharts1.Panel2.Controls.Add(chartPie);

        grpHieuSuat.Dock = DockStyle.Fill;
        grpHieuSuat.Text = "CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA (dgvHieuSuatBan)";
        grpHieuSuat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        dgvHieuSuatBan.Dock = DockStyle.Fill;
        dgvHieuSuatBan.ReadOnly = true;
        dgvHieuSuatBan.AllowUserToAddRows = false;
        dgvHieuSuatBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvHieuSuatBan.RowHeadersVisible = false;
        dgvHieuSuatBan.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        grpHieuSuat.Controls.Add(dgvHieuSuatBan);

        tabRevenue.Controls.Add(grpHieuSuat);
        tabRevenue.Controls.Add(splitCharts1);
        tabRevenue.Controls.Add(pnlKpi);

        // === TAB 2: TOP DỊCH VỤ, KHUNG GIỜ & CẢNH BÁO TỒN KHO ===
        tabInventory.Text = "2. Top Dịch vụ, Khung giờ & Cảnh báo Tồn kho";
        tabInventory.BackColor = Color.WhiteSmoke;
        tabInventory.Padding = new Padding(8);

        splitCharts2.Dock = DockStyle.Top;
        splitCharts2.Height = 310;
        splitCharts2.SplitterDistance = 590;
        chartTopServices.Dock = DockStyle.Fill;
        chartPeakHours.Dock = DockStyle.Fill;
        splitCharts2.Panel1.Controls.Add(chartTopServices);
        splitCharts2.Panel2.Controls.Add(chartPeakHours);

        grpCanhBao.Dock = DockStyle.Fill;
        grpCanhBao.Text = "DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (TonKho <= 10) - dgvCanhBaoTonKho";
        grpCanhBao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        pnlCanhBaoTop.Dock = DockStyle.Top;
        pnlCanhBaoTop.Height = 42;

        lblCanhBaoNote.Location = new Point(10, 12);
        lblCanhBaoNote.AutoSize = true;
        lblCanhBaoNote.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblCanhBaoNote.ForeColor = Color.Crimson;
        lblCanhBaoNote.Text = "* Các mặt hàng Đồ ăn / Đồ uống có TonKho <= 10 được tô màu đỏ cảnh báo tự động (CellFormatting).";

        btnXuatCsvTonKho.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnXuatCsvTonKho.Location = new Point(920, 4);
        btnXuatCsvTonKho.Size = new Size(210, 32);
        btnXuatCsvTonKho.Text = "Xuất Phiếu Nhập Kho (CSV)";
        btnXuatCsvTonKho.BackColor = Color.Crimson;
        btnXuatCsvTonKho.ForeColor = Color.White;
        btnXuatCsvTonKho.FlatStyle = FlatStyle.Flat;
        btnXuatCsvTonKho.Click += btnXuatCsvTonKho_Click;

        pnlCanhBaoTop.Controls.AddRange(new Control[] { lblCanhBaoNote, btnXuatCsvTonKho });

        dgvCanhBaoTonKho.Dock = DockStyle.Fill;
        dgvCanhBaoTonKho.ReadOnly = true;
        dgvCanhBaoTonKho.AllowUserToAddRows = false;
        dgvCanhBaoTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCanhBaoTonKho.RowHeadersVisible = false;
        dgvCanhBaoTonKho.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        dgvCanhBaoTonKho.CellFormatting += dgvCanhBaoTonKho_CellFormatting;

        grpCanhBao.Controls.Add(dgvCanhBaoTonKho);
        grpCanhBao.Controls.Add(pnlCanhBaoTop);

        tabInventory.Controls.Add(grpCanhBao);
        tabInventory.Controls.Add(splitCharts2);

        // frmStatistics
        ClientSize = new Size(1180, 720);
        Controls.Add(tabStats);
        Controls.Add(pnlFilter);
        Font = new Font("Segoe UI", 9.5F);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Billiards Club Management System - Báo cáo & Thống kê Doanh thu (frmStatistics)";
        WindowState = FormWindowState.Maximized;
        Load += frmStatistics_Load;

        pnlFilter.ResumeLayout(false);
        pnlFilter.PerformLayout();
        tabStats.ResumeLayout(false);
        tabRevenue.ResumeLayout(false);
        pnlKpi.ResumeLayout(false);
        splitCharts1.Panel1.ResumeLayout(false);
        splitCharts1.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitCharts1).EndInit();
        splitCharts1.ResumeLayout(false);
        grpHieuSuat.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).EndInit();
        tabInventory.ResumeLayout(false);
        splitCharts2.Panel1.ResumeLayout(false);
        splitCharts2.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitCharts2).EndInit();
        splitCharts2.ResumeLayout(false);
        grpCanhBao.ResumeLayout(false);
        pnlCanhBaoTop.ResumeLayout(false);
        pnlCanhBaoTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).EndInit();
        ResumeLayout(false);
    }

    private static void SetupKpiCard(Panel card, Label title, Label value, Label sub, string titleText, Color bg, Color fg)
    {
        card.Dock = DockStyle.Fill;
        card.Margin = new Padding(6);
        card.BackColor = bg;
        card.BorderStyle = BorderStyle.FixedSingle;

        title.Location = new Point(12, 8);
        title.AutoSize = true;
        title.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        title.ForeColor = fg;
        title.Text = titleText;

        value.Location = new Point(12, 30);
        value.AutoSize = true;
        value.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        value.ForeColor = fg;
        value.Text = "0 đ";

        sub.Location = new Point(12, 66);
        sub.AutoSize = true;
        sub.Font = new Font("Segoe UI", 8.5F);
        sub.ForeColor = Color.DimGray;
        sub.Text = "";

        card.Controls.AddRange(new Control[] { title, value, sub });
    }

    private Panel pnlFilter = null!;
    private Label lblTuNgay = null!;
    private DateTimePicker dtpTuNgay = null!;
    private Label lblDenNgay = null!;
    private DateTimePicker dtpDenNgay = null!;
    private Label lblLoaiBan = null!;
    private ComboBox cboLoaiBan = null!;
    private Button btnThongKe = null!;
    private Button btnXuatCsvDoanhThu = null!;
    private TabControl tabStats = null!;
    private TabPage tabRevenue = null!;
    private TableLayoutPanel pnlKpi = null!;
    private Panel cardTongDT = null!, cardTienGio = null!, cardTienDv = null!, cardLuotKhach = null!;
    private Label lblKpiTongTitle = null!, lblKpiTongValue = null!, lblKpiTongSub = null!;
    private Label lblKpiGioTitle = null!, lblKpiGioValue = null!, lblKpiGioSub = null!;
    private Label lblKpiDvTitle = null!, lblKpiDvValue = null!, lblKpiDvSub = null!;
    private Label lblKpiLuotTitle = null!, lblKpiLuotValue = null!, lblKpiLuotSub = null!;
    private SplitContainer splitCharts1 = null!;
    private StackedRevenueChart chartRevenue = null!;
    private TableTypePieChart chartPie = null!;
    private GroupBox grpHieuSuat = null!;
    private DataGridView dgvHieuSuatBan = null!;
    private TabPage tabInventory = null!;
    private SplitContainer splitCharts2 = null!;
    private HorizontalBarChart chartTopServices = null!;
    private PeakHoursChart chartPeakHours = null!;
    private GroupBox grpCanhBao = null!;
    private Panel pnlCanhBaoTop = null!;
    private Label lblCanhBaoNote = null!;
    private Button btnXuatCsvTonKho = null!;
    private DataGridView dgvCanhBaoTonKho = null!;
}
