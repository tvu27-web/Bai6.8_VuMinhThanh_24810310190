using DTO;
using Microsoft.Data.SqlClient;

namespace DAL;

public class BanBidaDAL
{
    public List<BanBidaDTO> GetAllTablesWithActiveSession()
    {
        var list = new List<BanBidaDTO>();
        const string sql = @"
            SELECT b.MaBan, b.TenBan, b.LoaiBan, b.GiaTheoGio, b.TrangThai,
                   hd.MaHD, hd.GioBatDau
            FROM dbo.BanBida b
            LEFT JOIN dbo.HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 0
            ORDER BY b.MaBan";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new BanBidaDTO
            {
                MaBan = reader.GetInt32(0),
                TenBan = reader.GetString(1),
                LoaiBan = reader.GetString(2),
                GiaTheoGio = reader.GetDecimal(3),
                TrangThai = reader.GetString(4),
                MaHDHienTai = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                GioBatDauHienTai = reader.IsDBNull(6) ? null : reader.GetDateTime(6)
            });
        }
        return list;
    }

    public List<BanBidaDTO> GetAvailableTables()
    {
        var list = new List<BanBidaDTO>();
        const string sql = @"
            SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai
            FROM dbo.BanBida
            WHERE TrangThai = N'Trống'
            ORDER BY MaBan";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new BanBidaDTO
            {
                MaBan = reader.GetInt32(0),
                TenBan = reader.GetString(1),
                LoaiBan = reader.GetString(2),
                GiaTheoGio = reader.GetDecimal(3),
                TrangThai = reader.GetString(4)
            });
        }
        return list;
    }

    public bool UpdateTableStatus(int maBan, string trangThai)
    {
        const string sql = "UPDATE dbo.BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TrangThai", trangThai);
        cmd.Parameters.AddWithValue("@MaBan", maBan);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
