namespace GUI;

partial class frmMain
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
        components = new System.ComponentModel.Container();
        menuMain = new MenuStrip();
        mnuHeThong = new ToolStripMenuItem();
        mnuLamMoi = new ToolStripMenuItem();
        mnuThoat = new ToolStripMenuItem();
        mnuQuanLyMenu = new ToolStripMenuItem();
        mnuBaoCao = new ToolStripMenuItem();
        statusStripMain = new StatusStrip();
        lblStudent = new ToolStripStatusLabel();
        lblDbStatus = new ToolStripStatusLabel();
        lblClock = new ToolStripStatusLabel();
        splitMain = new SplitContainer();
        pnlLegend = new Panel();
        lblLegendTitle = new Label();
        lblLegendGreen = new Label();
        lblLegendRed = new Label();
        lblLegendGray = new Label();
        flpTables = new FlowLayoutPanel();
        grpSelectedTable = new GroupBox();
        lblTableInfo = new Label();
        lblElapsedTime = new Label();
        btnMoBan = new Button();
        btnBaoTri = new Button();
        lblChuyenSang = new Label();
        cboBanTrong = new ComboBox();
        btnChuyenBan = new Button();
        grpOrder = new GroupBox();
        lblMenu = new Label();
        cboMenu = new ComboBox();
        lblQty = new Label();
        nudQty = new NumericUpDown();
        btnThemMon = new Button();
        btnGiamMon = new Button();
        btnXoaMon = new Button();
        dgvChiTiet = new DataGridView();
        pnlBottomPay = new Panel();
        lblTamTinh = new Label();
        btnThanhToan = new Button();
        tmrRealtime = new System.Windows.Forms.Timer(components);

        menuMain.SuspendLayout();
        statusStripMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlLegend.SuspendLayout();
        grpSelectedTable.SuspendLayout();
        grpOrder.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
        pnlBottomPay.SuspendLayout();
        SuspendLayout();

        // menuMain
        menuMain.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLyMenu, mnuBaoCao });
        mnuHeThong.Text = "Hệ thống";
        mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuLamMoi, mnuThoat });
        mnuLamMoi.Text = "Làm mới sơ đồ bàn (F5)";
        mnuLamMoi.ShortcutKeys = Keys.F5;
        mnuLamMoi.Click += (s, e) => RefreshAllData();
        mnuThoat.Text = "Thoát";
        mnuThoat.Click += (s, e) => Application.Exit();

        mnuQuanLyMenu.Text = "Quản lý Menu & Kho";
        mnuQuanLyMenu.Click += mnuQuanLyMenu_Click;

        mnuBaoCao.Text = "Báo cáo & Thống kê";
        mnuBaoCao.Click += mnuBaoCao_Click;

        // statusStripMain
        statusStripMain.Items.AddRange(new ToolStripItem[] { lblStudent, lblDbStatus, lblClock });
        lblStudent.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblStudent.Text = "SV: Vũ Minh Thành - 24810310190";
        lblDbStatus.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblDbStatus.Text = "Đang kết nối BilliardsDB...";
        lblClock.Spring = true;
        lblClock.TextAlign = ContentAlignment.MiddleRight;
        lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.SplitterDistance = 660;
        splitMain.FixedPanel = FixedPanel.None;

        // Left Panel: Visual Table Grid
        pnlLegend.Dock = DockStyle.Top;
        pnlLegend.Height = 46;
        pnlLegend.BackColor = Color.FromArgb(242, 245, 250);
        pnlLegend.Padding = new Padding(10, 10, 10, 6);

        lblLegendTitle.Location = new Point(12, 13);
        lblLegendTitle.AutoSize = true;
        lblLegendTitle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblLegendTitle.ForeColor = Color.Navy;
        lblLegendTitle.Text = "SƠ ĐỒ BÀN BIDA:";

        lblLegendGreen.Location = new Point(170, 11);
        lblLegendGreen.Size = new Size(105, 24);
        lblLegendGreen.BackColor = ColorTranslator.FromHtml("#28A745");
        lblLegendGreen.ForeColor = Color.White;
        lblLegendGreen.TextAlign = ContentAlignment.MiddleCenter;
        lblLegendGreen.Text = "Trống";

        lblLegendRed.Location = new Point(285, 11);
        lblLegendRed.Size = new Size(115, 24);
        lblLegendRed.BackColor = ColorTranslator.FromHtml("#DC3545");
        lblLegendRed.ForeColor = Color.White;
        lblLegendRed.TextAlign = ContentAlignment.MiddleCenter;
        lblLegendRed.Text = "Đang chơi";

        lblLegendGray.Location = new Point(410, 11);
        lblLegendGray.Size = new Size(105, 24);
        lblLegendGray.BackColor = ColorTranslator.FromHtml("#6C757D");
        lblLegendGray.ForeColor = Color.White;
        lblLegendGray.TextAlign = ContentAlignment.MiddleCenter;
        lblLegendGray.Text = "Bảo trì";

        pnlLegend.Controls.AddRange(new Control[] { lblLegendTitle, lblLegendGreen, lblLegendRed, lblLegendGray });

        flpTables.Dock = DockStyle.Fill;
        flpTables.AutoScroll = true;
        flpTables.Padding = new Padding(12);
        flpTables.BackColor = Color.WhiteSmoke;

        splitMain.Panel1.Controls.Add(flpTables);
        splitMain.Panel1.Controls.Add(pnlLegend);

        // Right Panel: Table controls + Order Disconnected Model + Payment
        grpSelectedTable.Dock = DockStyle.Top;
        grpSelectedTable.Height = 165;
        grpSelectedTable.Text = "Thông tin Bàn đang chọn & Điều khiển";
        grpSelectedTable.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        lblTableInfo.Location = new Point(14, 26);
        lblTableInfo.Size = new Size(520, 24);
        lblTableInfo.ForeColor = Color.Navy;
        lblTableInfo.Text = "Chưa chọn bàn (Nhấp vào một bàn bên trái)";

        lblElapsedTime.Location = new Point(14, 54);
        lblElapsedTime.Size = new Size(520, 22);
        lblElapsedTime.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        lblElapsedTime.ForeColor = Color.Firebrick;
        lblElapsedTime.Text = "Thời gian chơi: --:--:--";

        btnMoBan.Location = new Point(14, 84);
        btnMoBan.Size = new Size(135, 34);
        btnMoBan.Text = "Mở bàn";
        btnMoBan.BackColor = ColorTranslator.FromHtml("#28A745");
        btnMoBan.ForeColor = Color.White;
        btnMoBan.FlatStyle = FlatStyle.Flat;
        btnMoBan.Enabled = false;
        btnMoBan.Click += btnMoBan_Click;

        btnBaoTri.Location = new Point(160, 84);
        btnBaoTri.Size = new Size(145, 34);
        btnBaoTri.Text = "Bật/Tắt Bảo trì";
        btnBaoTri.BackColor = ColorTranslator.FromHtml("#6C757D");
        btnBaoTri.ForeColor = Color.White;
        btnBaoTri.FlatStyle = FlatStyle.Flat;
        btnBaoTri.Enabled = false;
        btnBaoTri.Click += btnBaoTri_Click;

        lblChuyenSang.Location = new Point(14, 128);
        lblChuyenSang.AutoSize = true;
        lblChuyenSang.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
        lblChuyenSang.Text = "Chuyển sang bàn trống:";

        cboBanTrong.Location = new Point(160, 124);
        cboBanTrong.Size = new Size(195, 25);
        cboBanTrong.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBanTrong.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

        btnChuyenBan.Location = new Point(365, 122);
        btnChuyenBan.Size = new Size(125, 30);
        btnChuyenBan.Text = "Chuyển bàn";
        btnChuyenBan.BackColor = Color.DarkOrange;
        btnChuyenBan.ForeColor = Color.White;
        btnChuyenBan.FlatStyle = FlatStyle.Flat;
        btnChuyenBan.Enabled = false;
        btnChuyenBan.Click += btnChuyenBan_Click;

        grpSelectedTable.Controls.AddRange(new Control[]
        {
            lblTableInfo, lblElapsedTime, btnMoBan, btnBaoTri, lblChuyenSang, cboBanTrong, btnChuyenBan
        });

        // grpOrder
        grpOrder.Dock = DockStyle.Top;
        grpOrder.Height = 112;
        grpOrder.Text = "Gọi Đồ uống / Đồ ăn / Thuê Phụ kiện";
        grpOrder.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

        lblMenu.Location = new Point(14, 30);
        lblMenu.AutoSize = true;
        lblMenu.Font = new Font("Segoe UI", 9F);
        lblMenu.Text = "Dịch vụ:";

        cboMenu.Location = new Point(78, 27);
        cboMenu.Size = new Size(295, 25);
        cboMenu.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMenu.Font = new Font("Segoe UI", 9F);

        lblQty.Location = new Point(385, 30);
        lblQty.AutoSize = true;
        lblQty.Font = new Font("Segoe UI", 9F);
        lblQty.Text = "SL:";

        nudQty.Location = new Point(415, 27);
        nudQty.Size = new Size(75, 25);
        nudQty.Minimum = 1;
        nudQty.Maximum = 100;
        nudQty.Value = 1;
        nudQty.Font = new Font("Segoe UI", 9F);

        btnThemMon.Location = new Point(14, 64);
        btnThemMon.Size = new Size(145, 34);
        btnThemMon.Text = "+ Thêm món";
        btnThemMon.BackColor = Color.RoyalBlue;
        btnThemMon.ForeColor = Color.White;
        btnThemMon.FlatStyle = FlatStyle.Flat;
        btnThemMon.Enabled = false;
        btnThemMon.Click += btnThemMon_Click;

        btnGiamMon.Location = new Point(170, 64);
        btnGiamMon.Size = new Size(145, 34);
        btnGiamMon.Text = "- Giảm 1 món";
        btnGiamMon.BackColor = Color.Peru;
        btnGiamMon.ForeColor = Color.White;
        btnGiamMon.FlatStyle = FlatStyle.Flat;
        btnGiamMon.Enabled = false;
        btnGiamMon.Click += btnGiamMon_Click;

        btnXoaMon.Location = new Point(326, 64);
        btnXoaMon.Size = new Size(164, 34);
        btnXoaMon.Text = "Xóa món đã chọn";
        btnXoaMon.BackColor = Color.IndianRed;
        btnXoaMon.ForeColor = Color.White;
        btnXoaMon.FlatStyle = FlatStyle.Flat;
        btnXoaMon.Enabled = false;
        btnXoaMon.Click += btnXoaMon_Click;

        grpOrder.Controls.AddRange(new Control[]
        {
            lblMenu, cboMenu, lblQty, nudQty, btnThemMon, btnGiamMon, btnXoaMon
        });

        // dgvChiTiet
        dgvChiTiet.Dock = DockStyle.Fill;
        dgvChiTiet.AllowUserToAddRows = false;
        dgvChiTiet.AllowUserToDeleteRows = false;
        dgvChiTiet.ReadOnly = true;
        dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvChiTiet.MultiSelect = false;
        dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvChiTiet.RowHeadersVisible = false;
        dgvChiTiet.BackgroundColor = Color.White;

        // pnlBottomPay
        pnlBottomPay.Dock = DockStyle.Bottom;
        pnlBottomPay.Height = 68;
        pnlBottomPay.BackColor = Color.FromArgb(245, 248, 252);
        pnlBottomPay.Padding = new Padding(12);

        lblTamTinh.Location = new Point(14, 18);
        lblTamTinh.AutoSize = true;
        lblTamTinh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTamTinh.ForeColor = Color.DarkRed;
        lblTamTinh.Text = "Tạm tính dịch vụ: 0 đ";

        btnThanhToan.Dock = DockStyle.Right;
        btnThanhToan.Width = 200;
        btnThanhToan.Text = "THANH TOÁN BÀN";
        btnThanhToan.BackColor = ColorTranslator.FromHtml("#DC3545");
        btnThanhToan.ForeColor = Color.White;
        btnThanhToan.FlatStyle = FlatStyle.Flat;
        btnThanhToan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnThanhToan.Enabled = false;
        btnThanhToan.Click += btnThanhToan_Click;

        pnlBottomPay.Controls.AddRange(new Control[] { lblTamTinh, btnThanhToan });

        splitMain.Panel2.Controls.Add(dgvChiTiet);
        splitMain.Panel2.Controls.Add(grpOrder);
        splitMain.Panel2.Controls.Add(grpSelectedTable);
        splitMain.Panel2.Controls.Add(pnlBottomPay);

        // tmrRealtime (1 giây/lần)
        tmrRealtime.Interval = 1000;
        tmrRealtime.Tick += tmrRealtime_Tick;

        // frmMain
        ClientSize = new Size(1220, 720);
        Controls.Add(splitMain);
        Controls.Add(statusStripMain);
        Controls.Add(menuMain);
        Font = new Font("Segoe UI", 9.5F);
        MainMenuStrip = menuMain;
        Name = "frmMain";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Billiards Club Management System (.NET 10 - 3-Tier)";
        WindowState = FormWindowState.Maximized;
        Load += frmMain_Load;

        menuMain.ResumeLayout(false);
        menuMain.PerformLayout();
        statusStripMain.ResumeLayout(false);
        statusStripMain.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlLegend.ResumeLayout(false);
        pnlLegend.PerformLayout();
        grpSelectedTable.ResumeLayout(false);
        grpSelectedTable.PerformLayout();
        grpOrder.ResumeLayout(false);
        grpOrder.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
        pnlBottomPay.ResumeLayout(false);
        pnlBottomPay.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuMain = null!;
    private ToolStripMenuItem mnuHeThong = null!;
    private ToolStripMenuItem mnuLamMoi = null!;
    private ToolStripMenuItem mnuThoat = null!;
    private ToolStripMenuItem mnuQuanLyMenu = null!;
    private ToolStripMenuItem mnuBaoCao = null!;
    private StatusStrip statusStripMain = null!;
    private ToolStripStatusLabel lblStudent = null!;
    private ToolStripStatusLabel lblDbStatus = null!;
    private ToolStripStatusLabel lblClock = null!;
    private SplitContainer splitMain = null!;
    private Panel pnlLegend = null!;
    private Label lblLegendTitle = null!;
    private Label lblLegendGreen = null!;
    private Label lblLegendRed = null!;
    private Label lblLegendGray = null!;
    private FlowLayoutPanel flpTables = null!;
    private GroupBox grpSelectedTable = null!;
    private Label lblTableInfo = null!;
    private Label lblElapsedTime = null!;
    private Button btnMoBan = null!;
    private Button btnBaoTri = null!;
    private Label lblChuyenSang = null!;
    private ComboBox cboBanTrong = null!;
    private Button btnChuyenBan = null!;
    private GroupBox grpOrder = null!;
    private Label lblMenu = null!;
    private ComboBox cboMenu = null!;
    private Label lblQty = null!;
    private NumericUpDown nudQty = null!;
    private Button btnThemMon = null!;
    private Button btnGiamMon = null!;
    private Button btnXoaMon = null!;
    private DataGridView dgvChiTiet = null!;
    private Panel pnlBottomPay = null!;
    private Label lblTamTinh = null!;
    private Button btnThanhToan = null!;
    private System.Windows.Forms.Timer tmrRealtime = null!;
}
