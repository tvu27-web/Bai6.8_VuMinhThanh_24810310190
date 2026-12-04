namespace GUI;

partial class frmThanhToan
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
        lblHeader = new Label();
        lblInfo = new Label();
        chkBlock15 = new CheckBox();
        dgvItems = new DataGridView();
        lblTienGio = new Label();
        lblTienDichVu = new Label();
        lblGiamGiaLabel = new Label();
        nudGiamGia = new NumericUpDown();
        btnVip10 = new Button();
        lblTongCong = new Label();
        btnXacNhan = new Button();
        btnHuy = new Button();

        ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudGiamGia).BeginInit();
        SuspendLayout();

        lblHeader.Location = new Point(20, 14);
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblHeader.ForeColor = Color.Navy;
        lblHeader.Text = "XÁC NHẬN THANH TOÁN HÓA ĐƠN BIDA";

        lblInfo.Location = new Point(20, 48);
        lblInfo.Size = new Size(540, 46);
        lblInfo.Font = new Font("Segoe UI", 9.5F);

        chkBlock15.Location = new Point(20, 100);
        chkBlock15.AutoSize = true;
        chkBlock15.Checked = true;
        chkBlock15.Text = "Làm tròn tiền giờ theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)";
        chkBlock15.CheckedChanged += (s, e) => RecalculateTotals();

        dgvItems.Location = new Point(20, 130);
        dgvItems.Size = new Size(545, 195);
        dgvItems.ReadOnly = true;
        dgvItems.AllowUserToAddRows = false;
        dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvItems.RowHeadersVisible = false;

        lblTienGio.Location = new Point(20, 338);
        lblTienGio.AutoSize = true;
        lblTienGio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        lblTienDichVu.Location = new Point(20, 366);
        lblTienDichVu.AutoSize = true;
        lblTienDichVu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

        lblGiamGiaLabel.Location = new Point(20, 398);
        lblGiamGiaLabel.AutoSize = true;
        lblGiamGiaLabel.Font = new Font("Segoe UI", 10F);
        lblGiamGiaLabel.Text = "Giảm giá (VNĐ):";

        nudGiamGia.Location = new Point(155, 396);
        nudGiamGia.Size = new Size(160, 26);
        nudGiamGia.Maximum = 100000000M;
        nudGiamGia.Increment = 5000M;
        nudGiamGia.ThousandsSeparator = true;
        nudGiamGia.ValueChanged += (s, e) => RecalculateTotals();

        btnVip10.Location = new Point(328, 394);
        btnVip10.Size = new Size(145, 30);
        btnVip10.Text = "Giảm 10% (VIP)";
        btnVip10.Click += btnVip10_Click;

        lblTongCong.Location = new Point(20, 438);
        lblTongCong.AutoSize = true;
        lblTongCong.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTongCong.ForeColor = Color.Crimson;

        btnXacNhan.Location = new Point(275, 485);
        btnXacNhan.Size = new Size(175, 40);
        btnXacNhan.Text = "Xác nhận Thanh toán";
        btnXacNhan.BackColor = ColorTranslator.FromHtml("#28A745");
        btnXacNhan.ForeColor = Color.White;
        btnXacNhan.FlatStyle = FlatStyle.Flat;
        btnXacNhan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnXacNhan.Click += btnXacNhan_Click;

        btnHuy.Location = new Point(460, 485);
        btnHuy.Size = new Size(105, 40);
        btnHuy.Text = "Đóng";
        btnHuy.DialogResult = DialogResult.Cancel;

        ClientSize = new Size(585, 540);
        Controls.AddRange(new Control[]
        {
            lblHeader, lblInfo, chkBlock15, dgvItems,
            lblTienGio, lblTienDichVu, lblGiamGiaLabel, nudGiamGia, btnVip10,
            lblTongCong, btnXacNhan, btnHuy
        });
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Thanh toán Hóa đơn (SqlTransaction)";
        Load += frmThanhToan_Load;

        ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudGiamGia).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblHeader = null!;
    private Label lblInfo = null!;
    private CheckBox chkBlock15 = null!;
    private DataGridView dgvItems = null!;
    private Label lblTienGio = null!;
    private Label lblTienDichVu = null!;
    private Label lblGiamGiaLabel = null!;
    private NumericUpDown nudGiamGia = null!;
    private Button btnVip10 = null!;
    private Label lblTongCong = null!;
    private Button btnXacNhan = null!;
    private Button btnHuy = null!;
}
