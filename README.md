# BÀI TẬP 6.8: HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)

- **Sinh viên thực hiện:** Vũ Minh Thành
- **MSV:** 24810310190
- **Nền tảng:** .NET 10 (WinForms) — Kiến trúc 3-Tier (`DTO` – `DAL` – `BUS` – `GUI`) + SQL Server (`BilliardsDB`)
- **Link Video Demo:** *https://drive.google.com/file/d/1jQTbzdmPA9HHps_UkM4xrV19VUpwvohL/view?usp=sharing*

---

## 1. Cấu trúc thư mục
```text
D19CNPM3_24810310190_VuMinhThanh_BilliardsClub/
├── .gitignore
├── README.md
├── Database/
│   └── ScriptDB.sql          # Script tạo CSDL BilliardsDB (4 bảng) + dữ liệu mẫu 7 ngày
├── docs/                     # Lưu 5 ảnh chụp màn hình chức năng
│   ├── 01_so_do_ban.png
│   ├── 02_goi_dich_vu.png
│   ├── 03_thanh_toan.png
│   ├── 04_bao_cao_doanh_thu.png
│   └── 05_canh_bao_ton_kho.png
└── src/
    ├── BilliardsClub.sln
    ├── DTO/                  # BanBidaDTO, MenuDichVuDTO, HoaDonDTO, ChiTietHoaDonDTO, ThongKeDTO
    ├── DAL/                  # DBConnection, BanBidaDAL, MenuDichVuDAL, HoaDonDAL (SqlTransaction), ThongKeDAL
    ├── BUS/                  # BanBidaBUS, MenuDichVuBUS, HoaDonBUS, ThongKeBUS
    └── GUI/                  # frmMain, frmThanhToan, frmStatistics, frmQuanLyMenu
```

## 2. Chức năng chính đã hoàn thiện
1. **Sơ đồ bàn Bida trực quan (`frmMain`):** Tự động sinh Button trong `FlowLayoutPanel` theo 3 màu trạng thái (*Trống* `#28A745`, *Đang chơi* `#DC3545` kèm `Timer` đếm giờ thời gian thực, *Bảo trì* `#6C757D`), hỗ trợ **Mở bàn**, **Chuyển bàn** và bật/tắt bảo trì.
2. **Gọi món & Dịch vụ (Disconnected Model):** Sử dụng `SqlDataAdapter` + `DataTable` hiển thị lên `DataGridView` (`AutoGenerateColumns = false`), kiểm tra tồn kho nhóm *Đồ ăn / Đồ uống*, cộng dồn/giảm/xóa món trước khi thanh toán.
3. **Thanh toán toàn vẹn (`frmThanhToan` + `SqlTransaction`):** Tính tiền giờ theo block 15 phút (tối thiểu 0.25 giờ) hoặc chính xác theo phút, hỗ trợ giảm giá VIP. Thực thi trọn gói trong `SqlTransaction` tại `HoaDonDAL` (chốt hóa đơn, trừ tồn kho bỏ qua nhóm *Phụ kiện*, trả bàn về *Trống*, `Commit`/`Rollback`).
4. **Báo cáo & Thống kê (`frmStatistics`):**
   - Thẻ KPI doanh thu, biểu đồ cột chồng (Tiền giờ vs. Dịch vụ), biểu đồ tròn (Tỷ trọng theo loại bàn), bảng hiệu suất từng bàn.
   - Biểu đồ Top 5 dịch vụ bán chạy, phân bố khung giờ vàng (Sáng/Chiều/Tối), cảnh báo tồn kho `TonKho <= 10` (tô đỏ bằng `CellFormatting`) và xuất file **CSV**.

## 3. Hướng dẫn cài đặt & chạy trên Visual Studio
1. Mở file **`src/BilliardsClub.sln`** bằng Visual Studio (.NET 10 SDK).
2. Vào **View → SQL Server Object Explorer** → chuột phải vào **`(localdb)\MSSQLLocalDB`** → chọn **New Query...**.
3. Copy toàn bộ nội dung file **`Database/ScriptDB.sql`**, dán vào cửa sổ Query và nhấn **Execute (`Ctrl + Shift + E`)** để tạo CSDL `BilliardsDB` cùng dữ liệu mẫu.
4. Trong **Solution Explorer**, chuột phải vào project **`GUI`** → chọn **Set as Startup Project** → nhấn **F5**.

---

## 4. Ảnh chụp màn hình chức năng (5 ảnh)

### Ảnh 1: Sơ đồ bàn trực quan (Trống / Đang chơi / Bảo trì / Đếm giờ)
![Sơ đồ bàn Bida](docs/01_so_do_ban.png)

### Ảnh 2: Giao diện gọi đồ uống & DataGridView (Disconnected Model)
![Gọi dịch vụ](docs/02_goi_dich_vu.png)

### Ảnh 3: Xác nhận thanh toán & Tính tiền tự động (SqlTransaction)
![Thanh toán](docs/03_thanh_toan.png)

### Ảnh 4: Báo cáo cơ cấu doanh thu & Hiệu suất bàn (`frmStatistics`)
![Báo cáo doanh thu](docs/04_bao_cao_doanh_thu.png)

### Ảnh 5: Thống kê dịch vụ bán chạy & Cảnh báo tồn kho (`CellFormatting` + CSV)
![Cảnh báo tồn kho](docs/05_canh_bao_ton_kho.png)
