using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL;

public class ThongKeDAL
{
    public KpiTongQuanDTO GetKpiTongQuan(DateTime tuNgay, DateTime denNgay, string? loaiBan)
    {
        const string sql = @"
            SELECT
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongDoanhThu,
                ISNULL(SUM(hd.TienGioChoi), 0) AS TongTienGio,
                ISNULL(SUM(hd.TienDichVu), 0) AS TongTienDichVu,
                ISNULL(SUM(hd.GiamGia), 0) AS TongGiamGia,
                COUNT(hd.MaHD) AS TongLuotKhach
            FROM dbo.HoaDon hd
            INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        conn.Open();
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return new KpiTongQuanDTO();

        return new KpiTongQuanDTO
        {
            TongDoanhThu = r.GetDecimal(0),
            TongTienGio = r.GetDecimal(1),
            TongTienDichVu = r.GetDecimal(2),
            TongGiamGia = r.GetDecimal(3),
            TongLuotKhach = r.GetInt32(4)
        };
    }

    public List<DoanhThuNgayDTO> GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string? loaiBan)
    {
        var list = new List<DoanhThuNgayDTO>();
        const string sql = @"
            SELECT
                CAST(hd.GioKetThuc AS DATE) AS Ngay,
                ISNULL(SUM(hd.TienGioChoi), 0) AS TienGio,
                ISNULL(SUM(hd.TienDichVu), 0) AS TienDichVu,
                ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongCong
            FROM dbo.HoaDon hd
            INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
              AND (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY CAST(hd.GioKetThuc AS DATE)
            ORDER BY Ngay";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DoanhThuNgayDTO
            {
                Ngay = r.GetDateTime(0),
                TienGio = r.GetDecimal(1),
                TienDichVu = r.GetDecimal(2),
                TongCong = r.GetDecimal(3)
            });
        }
        return list;
    }

    public List<TyTrongLoaiBanDTO> GetTyTrongLoaiBan(DateTime tuNgay, DateTime denNgay)
    {
        var list = new List<TyTrongLoaiBanDTO>();
        const string sql = @"
            SELECT b.LoaiBan,
                   ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS DoanhThu,
                   COUNT(hd.MaHD) AS SoLuot
            FROM dbo.HoaDon hd
            INNER JOIN dbo.BanBida b ON hd.MaBan = b.MaBan
            WHERE hd.TrangThai = 1
              AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
            GROUP BY b.LoaiBan
            ORDER BY DoanhThu DESC";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new TyTrongLoaiBanDTO
            {
                LoaiBan = r.GetString(0),
                DoanhThu = r.GetDecimal(1),
                SoLuot = r.GetInt32(2)
            });
        }
        return list;
    }

    public List<HieuSuatBanDTO> GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string? loaiBan)
    {
        var list = new List<HieuSuatBanDTO>();
        const string sql = @"
            SELECT b.MaBan, b.TenBan, b.LoaiBan,
                   COUNT(hd.MaHD) AS SoLuotMo,
                   ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc)) / 60.0, 0) AS TongGioChoi,
                   ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                   ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                   ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongCong
            FROM dbo.BanBida b
            LEFT JOIN dbo.HoaDon hd
                   ON b.MaBan = hd.MaBan
                  AND hd.TrangThai = 1
                  AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
            WHERE (@LoaiBan IS NULL OR b.LoaiBan = @LoaiBan)
            GROUP BY b.MaBan, b.TenBan, b.LoaiBan
            ORDER BY TongCong DESC, b.MaBan";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        cmd.Parameters.AddWithValue("@LoaiBan", string.IsNullOrWhiteSpace(loaiBan) ? DBNull.Value : loaiBan);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new HieuSuatBanDTO
            {
                MaBan = r.GetInt32(0),
                TenBan = r.GetString(1),
                LoaiBan = r.GetString(2),
                SoLuotMo = r.GetInt32(3),
                TongGioChoi = Math.Round(Convert.ToDouble(r.GetValue(4)), 2),
                DoanhThuGio = r.GetDecimal(5),
                DoanhThuDichVu = r.GetDecimal(6),
                TongCong = r.GetDecimal(7)
            });
        }
        return list;
    }

    public List<TopDichVuDTO> GetTop5DichVu(DateTime tuNgay, DateTime denNgay)
    {
        var list = new List<TopDichVuDTO>();
        const string sql = @"
            SELECT TOP 5
                dv.MaDV, dv.TenDV, dv.LoaiDV,
                SUM(ct.SoLuong) AS TongSoLuong,
                SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
            FROM dbo.ChiTietHoaDon ct
            INNER JOIN dbo.HoaDon hd ON ct.MaHD = hd.MaHD
            INNER JOIN dbo.MenuDichVu dv ON ct.MaDV = dv.MaDV
            WHERE hd.TrangThai = 1
              AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
            GROUP BY dv.MaDV, dv.TenDV, dv.LoaiDV
            ORDER BY TongSoLuong DESC, TongDoanhThu DESC";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new TopDichVuDTO
            {
                MaDV = r.GetInt32(0),
                TenDV = r.GetString(1),
                LoaiDV = r.GetString(2),
                TongSoLuong = r.GetInt32(3),
                TongDoanhThu = r.GetDecimal(4)
            });
        }
        return list;
    }

    public List<KhungGioDTO> GetThongKeKhungGio(DateTime tuNgay, DateTime denNgay)
    {
        var result = new Dictionary<string, int>
        {
            ["Sáng (08h-12h)"] = 0,
            ["Chiều (12h-18h)"] = 0,
            ["Tối (18h-24h)"] = 0
        };

        const string sql = @"
            SELECT
                CASE
                    WHEN DATEPART(HOUR, GioBatDau) >= 8  AND DATEPART(HOUR, GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                    WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                    ELSE N'Tối (18h-24h)'
                END AS KhungGio,
                COUNT(MaHD) AS SoLuotMo
            FROM dbo.HoaDon
            WHERE TrangThai = 1
              AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
            GROUP BY
                CASE
                    WHEN DATEPART(HOUR, GioBatDau) >= 8  AND DATEPART(HOUR, GioBatDau) < 12 THEN N'Sáng (08h-12h)'
                    WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'Chiều (12h-18h)'
                    ELSE N'Tối (18h-24h)'
                END";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
        cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string key = r.GetString(0);
            int val = r.GetInt32(1);
            if (result.ContainsKey(key))
                result[key] = val;
        }

        return result.Select(kv => new KhungGioDTO { KhungGio = kv.Key, SoLuotMo = kv.Value }).ToList();
    }

    public List<CanhBaoTonKhoDTO> GetDanhSachCanhBaoTonKho(int nguongTon = 10)
    {
        var list = new List<CanhBaoTonKhoDTO>();
        const string sql = @"
            SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
            FROM dbo.MenuDichVu
            WHERE (LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= @NguongTon)
               OR LoaiDV = N'Phụ kiện'
            ORDER BY
                CASE WHEN LoaiDV = N'Phụ kiện' THEN 1 ELSE 0 END,
                TonKho ASC";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@NguongTon", nguongTon);
        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string loai = r.GetString(2);
            int ton = r.GetInt32(4);
            string trangThai = loai == "Phụ kiện"
                ? "An toàn (Không trừ kho)"
                : (ton <= 5 ? "NGUY HIỂM - CẦN NHẬP GẤP" : "SẮP HẾT HÀNG");

            list.Add(new CanhBaoTonKhoDTO
            {
                MaDV = r.GetInt32(0),
                TenDV = r.GetString(1),
                LoaiDV = loai,
                DonGia = r.GetDecimal(3),
                TonKho = ton,
                DinhMucToiThieu = loai == "Phụ kiện" ? 0 : nguongTon,
                TrangThaiCanhBao = trangThai
            });
        }
        return list;
    }
}
