using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL;

public class HoaDonDAL
{
    /// <summary>
    /// Mở bàn mới: Tạo bản ghi HoaDon (TrangThai = 0) và cập nhật BanBida = N'Đang chơi' trong 1 SqlTransaction.
    /// </summary>
    public int MoBan(int maBan)
    {
        using var conn = DBConnection.GetConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlCheck = "SELECT TrangThai FROM dbo.BanBida WHERE MaBan = @MaBan";
            using (var cmdCheck = new SqlCommand(sqlCheck, conn, tran))
            {
                cmdCheck.Parameters.AddWithValue("@MaBan", maBan);
                var status = cmdCheck.ExecuteScalar()?.ToString();
                if (status != "Trống")
                    throw new InvalidOperationException("Bàn này không ở trạng thái Trống.");
            }

            int maHD;
            const string sqlInsert = @"
                INSERT INTO dbo.HoaDon (MaBan, GioBatDau, TrangThai)
                OUTPUT INSERTED.MaHD
                VALUES (@MaBan, GETDATE(), 0)";
            using (var cmdInsert = new SqlCommand(sqlInsert, conn, tran))
            {
                cmdInsert.Parameters.AddWithValue("@MaBan", maBan);
                maHD = (int)cmdInsert.ExecuteScalar()!;
            }

            const string sqlUpdate = "UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
            using (var cmdUpd = new SqlCommand(sqlUpdate, conn, tran))
            {
                cmdUpd.Parameters.AddWithValue("@MaBan", maBan);
                cmdUpd.ExecuteNonQuery();
            }

            tran.Commit();
            return maHD;
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Chuyển bàn: Cập nhật MaBan trong HoaDon đang mở và đảo trạng thái 2 bàn trong SqlTransaction.
    /// </summary>
    public void ChuyenBan(int maHD, int maBanCu, int maBanMoi)
    {
        using var conn = DBConnection.GetConnection();
        conn.Open();
        using var tran = conn.BeginTransaction();
        try
        {
            const string sqlUpdHD = "UPDATE dbo.HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND TrangThai = 0";
            using (var cmd = new SqlCommand(sqlUpdHD, conn, tran))
            {
                cmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Không tìm thấy hóa đơn đang mở để chuyển bàn.");
            }

            const string sqlOld = "UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu";
            using (var cmdOld = new SqlCommand(sqlOld, conn, tran))
            {
                cmdOld.Parameters.AddWithValue("@MaBanCu", maBanCu);
                cmdOld.ExecuteNonQuery();
            }

            const string sqlNew = "UPDATE dbo.BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi AND TrangThai = N'Trống'";
            using (var cmdNew = new SqlCommand(sqlNew, conn, tran))
            {
                cmdNew.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                if (cmdNew.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Bàn đích không còn trống.");
            }

            tran.Commit();
        }
        catch
        {
            tran.Rollback();
            throw;
        }
    }

    public HoaDonDTO? GetActiveInvoiceByTable(int maBan)
    {
        const string sql = @"
            SELECT hd.MaHD, hd.MaBan, b.TenBan, b.GiaTheoGio,
                   hd.GioBatDau, hd.GioKetThuc, hd.TienGioChoi, hd.TienDichVu, hd.GiamGia, hd.TrangThai
            FROM dbo.HoaDon hd
            INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.MaBan = @MaBan AND hd.TrangThai = 0";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new HoaDonDTO
        {
            MaHD = reader.GetInt32(0),
            MaBan = reader.GetInt32(1),
            TenBan = reader.GetString(2),
            GiaTheoGio = reader.GetDecimal(3),
            GioBatDau = reader.GetDateTime(4),
            GioKetThuc = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
            TienGioChoi = reader.GetDecimal(6),
            TienDichVu = reader.GetDecimal(7),
            GiamGia = reader.GetDecimal(8),
            TrangThai = reader.GetBoolean(9)
        };
    }

    /// <summary>
    /// Mô hình ngắt kết nối (Disconnected Model): Dùng SqlDataAdapter + DataTable nạp chi tiết hóa đơn.
    /// </summary>
    public DataTable GetChiTietHoaDonTable(int maHD)
    {
        const string sql = @"
            SELECT ct.MaHD, ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, ct.DonGia,
                   (ct.SoLuong * ct.DonGia) AS ThanhTien
            FROM dbo.ChiTietHoaDon ct
            INNER JOIN dbo.MenuDichVu dv ON ct.MaDV = dv.MaDV
            WHERE ct.MaHD = @MaHD
            ORDER BY dv.TenDV";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaHD", maHD);
        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public int GetCurrentQuantityInInvoice(int maHD, int maDV)
    {
        const string sql = "SELECT ISNULL(SoLuong, 0) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaHD", maHD);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();
        object? val = cmd.ExecuteScalar();
        return val is null or DBNull ? 0 : Convert.ToInt32(val);
    }

    public void AddOrIncrementService(int maHD, int maDV, int soLuongThem, decimal donGia)
    {
        using var conn = DBConnection.GetConnection();
        conn.Open();

        const string sqlExists = "SELECT COUNT(1) FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
        using var cmdCheck = new SqlCommand(sqlExists, conn);
        cmdCheck.Parameters.AddWithValue("@MaHD", maHD);
        cmdCheck.Parameters.AddWithValue("@MaDV", maDV);
        bool exists = (int)cmdCheck.ExecuteScalar()! > 0;

        if (exists)
        {
            const string sqlUpd = @"
                UPDATE dbo.ChiTietHoaDon
                SET SoLuong = SoLuong + @SoLuong
                WHERE MaHD = @MaHD AND MaDV = @MaDV";
            using var cmdUpd = new SqlCommand(sqlUpd, conn);
            cmdUpd.Parameters.AddWithValue("@SoLuong", soLuongThem);
            cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
            cmdUpd.Parameters.AddWithValue("@MaDV", maDV);
            cmdUpd.ExecuteNonQuery();
        }
        else
        {
            const string sqlIns = @"
                INSERT INTO dbo.ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia)
                VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)";
            using var cmdIns = new SqlCommand(sqlIns, conn);
            cmdIns.Parameters.AddWithValue("@MaHD", maHD);
            cmdIns.Parameters.AddWithValue("@MaDV", maDV);
            cmdIns.Parameters.AddWithValue("@SoLuong", soLuongThem);
            cmdIns.Parameters.AddWithValue("@DonGia", donGia);
            cmdIns.ExecuteNonQuery();
        }
    }

    public void DecreaseOrRemoveService(int maHD, int maDV, int soLuongGiam)
    {
        int currentQty = GetCurrentQuantityInInvoice(maHD, maDV);
        if (currentQty <= 0) return;

        using var conn = DBConnection.GetConnection();
        conn.Open();

        if (currentQty - soLuongGiam <= 0)
        {
            const string sqlDel = "DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
            using var cmdDel = new SqlCommand(sqlDel, conn);
            cmdDel.Parameters.AddWithValue("@MaHD", maHD);
            cmdDel.Parameters.AddWithValue("@MaDV", maDV);
            cmdDel.ExecuteNonQuery();
        }
        else
        {
            const string sqlUpd = @"
                UPDATE dbo.ChiTietHoaDon
                SET SoLuong = SoLuong - @SoLuongGiam
                WHERE MaHD = @MaHD AND MaDV = @MaDV";
            using var cmdUpd = new SqlCommand(sqlUpd, conn);
            cmdUpd.Parameters.AddWithValue("@SoLuongGiam", soLuongGiam);
            cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
            cmdUpd.Parameters.AddWithValue("@MaDV", maDV);
            cmdUpd.ExecuteNonQuery();
        }
    }

    public void DeleteServiceItem(int maHD, int maDV)
    {
        const string sql = "DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaHD", maHD);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();
        cmd.ExecuteNonQuery();
    }

    /// <summary>
    /// Thanh toán hóa đơn đảm bảo toàn vẹn dữ liệu bằng SqlTransaction:
    /// 1. Cập nhật HoaDon (GioKetThuc = GETDATE(), TienGioChoi, TienDichVu, GiamGia, TrangThai = 1).
    /// 2. Duyệt ChiTietHoaDon trừ TonKho trong MenuDichVu (BỎ QUA nhóm N'Phụ kiện').
    /// 3. Cập nhật BanBida về N'Trống'.
    /// 4. Commit nếu thành công; Rollback nếu có bất kỳ lỗi nào.
    /// </summary>
    public void ThanhToanHoaDon(int maHD, int maBan, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
    {
        using var conn = DBConnection.GetConnection();
        conn.Open();
        using var transaction = conn.BeginTransaction();
        try
        {
            // Bước 1: Cập nhật Hóa đơn
            const string sqlUpdHoaDon = @"
                UPDATE dbo.HoaDon
                SET GioKetThuc = GETDATE(),
                    TienGioChoi = @TienGioChoi,
                    TienDichVu = @TienDichVu,
                    GiamGia = @GiamGia,
                    TrangThai = 1
                WHERE MaHD = @MaHD AND TrangThai = 0";

            using (var cmdHd = new SqlCommand(sqlUpdHoaDon, conn, transaction))
            {
                cmdHd.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                cmdHd.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                cmdHd.Parameters.AddWithValue("@GiamGia", giamGia);
                cmdHd.Parameters.AddWithValue("@MaHD", maHD);
                if (cmdHd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã được thanh toán.");
            }

            // Bước 2: Đọc ChiTietHoaDon kèm LoaiDV và trừ TonKho (bỏ qua Phụ kiện)
            var itemsToDeduct = new List<(int MaDV, string TenDV, string LoaiDV, int SoLuong, int TonKho)>();
            const string sqlItems = @"
                SELECT ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, dv.TonKho
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.MenuDichVu dv ON ct.MaDV = dv.MaDV
                WHERE ct.MaHD = @MaHD";

            using (var cmdItems = new SqlCommand(sqlItems, conn, transaction))
            {
                cmdItems.Parameters.AddWithValue("@MaHD", maHD);
                using var reader = cmdItems.ExecuteReader();
                while (reader.Read())
                {
                    itemsToDeduct.Add((
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        reader.GetInt32(3),
                        reader.GetInt32(4)
                    ));
                }
            }

            const string sqlDeduct = @"
                UPDATE dbo.MenuDichVu
                SET TonKho = TonKho - @SoLuong
                WHERE MaDV = @MaDV AND TonKho >= @SoLuong";

            foreach (var item in itemsToDeduct)
            {
                // Bỏ qua trừ kho nếu là Phụ kiện (thuê gậy, phấn...)
                if (string.Equals(item.LoaiDV, "Phụ kiện", StringComparison.OrdinalIgnoreCase))
                    continue;

                if (item.TonKho < item.SoLuong)
                    throw new InvalidOperationException(
                        $"Mặt hàng '{item.TenDV}' không đủ tồn kho (Tồn: {item.TonKho}, Cần: {item.SoLuong}).");

                using var cmdDeduct = new SqlCommand(sqlDeduct, conn, transaction);
                cmdDeduct.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                cmdDeduct.Parameters.AddWithValue("@MaDV", item.MaDV);
                if (cmdDeduct.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException($"Không thể trừ tồn kho cho mặt hàng '{item.TenDV}'.");
            }

            // Bước 3: Cập nhật trạng thái bàn về Trống
            const string sqlBan = "UPDATE dbo.BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
            using (var cmdBan = new SqlCommand(sqlBan, conn, transaction))
            {
                cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                cmdBan.ExecuteNonQuery();
            }

            // Bước 4: Commit
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
