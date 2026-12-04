namespace GUI;

partial class frmQuanLyMenu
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
        pnlTop = new Panel();
        lblTen = new Label();
        txtTenDV = new TextBox();
        lblLoai = new Label();
        cboLoaiDV = new ComboBox();
        lblGia = new Label();
        nudDonGia = new NumericUpDown();
        lblTon = new Label();
        nudTonKho = new NumericUpDown();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        dgvMenu = new DataGridView();

        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
        ((System.ComponentModel.ISupportInitialize)nudTonKho).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
        SuspendLayout();

        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 148;
        pnlTop.BackColor = Color.FromArgb(245, 248, 252);

        lblTen.Location = new Point(16, 18); lblTen.AutoSize = true; lblTen.Text = "Tên dịch vụ:";
        txtTenDV.Location = new Point(110, 15); txtTenDV.Size = new Size(270, 26);

        lblLoai.Location = new Point(400, 18); lblLoai.AutoSize = true; lblLoai.Text = "Nhóm hàng:";
        cboLoaiDV.Location = new Point(495, 15); cboLoaiDV.Size = new Size(185, 26);
        cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });

        lblGia.Location = new Point(16, 56); lblGia.AutoSize = true; lblGia.Text = "Đơn giá (đ):";
        nudDonGia.Location = new Point(110, 53); nudDonGia.Size = new Size(170, 26);
        nudDonGia.Maximum = 10000000M; nudDonGia.Increment = 5000M; nudDonGia.ThousandsSeparator = true;

        lblTon.Location = new Point(400, 56); lblTon.AutoSize = true; lblTon.Text = "Tồn kho:";
        nudTonKho.Location = new Point(495, 53); nudTonKho.Size = new Size(120, 26);
        nudTonKho.Maximum = 100000M;

        btnAdd.Location = new Point(110, 96); btnAdd.Size = new Size(110, 34); btnAdd.Text = "Thêm mới";
        btnAdd.BackColor = Color.SeaGreen; btnAdd.ForeColor = Color.White; btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Click += btnAdd_Click;

        btnUpdate.Location = new Point(232, 96); btnUpdate.Size = new Size(110, 34); btnUpdate.Text = "Cập nhật";
        btnUpdate.BackColor = Color.RoyalBlue; btnUpdate.ForeColor = Color.White; btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Click += btnUpdate_Click;

        btnDelete.Location = new Point(354, 96); btnDelete.Size = new Size(110, 34); btnDelete.Text = "Xóa";
        btnDelete.BackColor = Color.IndianRed; btnDelete.ForeColor = Color.White; btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Click += btnDelete_Click;

        btnClear.Location = new Point(476, 96); btnClear.Size = new Size(110, 34); btnClear.Text = "Làm mới";
        btnClear.Click += (s, e) => ClearForm();

        pnlTop.Controls.AddRange(new Control[]
        {
            lblTen, txtTenDV, lblLoai, cboLoaiDV, lblGia, nudDonGia, lblTon, nudTonKho,
            btnAdd, btnUpdate, btnDelete, btnClear
        });

        dgvMenu.Dock = DockStyle.Fill;
        dgvMenu.ReadOnly = true;
        dgvMenu.AllowUserToAddRows = false;
        dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvMenu.MultiSelect = false;
        dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvMenu.RowHeadersVisible = false;
        dgvMenu.SelectionChanged += dgvMenu_SelectionChanged;

        ClientSize = new Size(720, 480);
        Controls.Add(dgvMenu);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 9.5F);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Quản lý Menu Dịch vụ & Tồn kho";
        Load += frmQuanLyMenu_Load;

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
        ((System.ComponentModel.ISupportInitialize)nudTonKho).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTop = null!;
    private Label lblTen = null!;
    private TextBox txtTenDV = null!;
    private Label lblLoai = null!;
    private ComboBox cboLoaiDV = null!;
    private Label lblGia = null!;
    private NumericUpDown nudDonGia = null!;
    private Label lblTon = null!;
    private NumericUpDown nudTonKho = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnClear = null!;
    private DataGridView dgvMenu = null!;
}
