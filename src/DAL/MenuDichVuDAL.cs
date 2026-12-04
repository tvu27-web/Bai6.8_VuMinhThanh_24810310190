using System.Data;
using DTO;
using Microsoft.Data.SqlClient;

namespace DAL;

public class MenuDichVuDAL
{
    public List<MenuDichVuDTO> GetAll()
    {
        var list = new List<MenuDichVuDTO>();
        const string sql = @"
            SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
            FROM dbo.MenuDichVu
            ORDER BY LoaiDV, TenDV";

        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MenuDichVuDTO
            {
                MaDV = reader.GetInt32(0),
                TenDV = reader.GetString(1),
                LoaiDV = reader.GetString(2),
                DonGia = reader.GetDecimal(3),
                TonKho = reader.GetInt32(4)
            });
        }
        return list;
    }

    public DataTable GetAllAsDataTable()
    {
        const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM dbo.MenuDichVu ORDER BY MaDV";
        using var conn = DBConnection.GetConnection();
        using var adapter = new SqlDataAdapter(sql, conn);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public MenuDichVuDTO? GetById(int maDV)
    {
        const string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM dbo.MenuDichVu WHERE MaDV = @MaDV";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return null;

        return new MenuDichVuDTO
        {
            MaDV = reader.GetInt32(0),
            TenDV = reader.GetString(1),
            LoaiDV = reader.GetString(2),
            DonGia = reader.GetDecimal(3),
            TonKho = reader.GetInt32(4)
        };
    }

    public bool Insert(MenuDichVuDTO item)
    {
        const string sql = @"
            INSERT INTO dbo.MenuDichVu (TenDV, LoaiDV, DonGia, TonKho)
            VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
        cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
        cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Update(MenuDichVuDTO item)
    {
        const string sql = @"
            UPDATE dbo.MenuDichVu
            SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho
            WHERE MaDV = @MaDV";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", item.MaDV);
        cmd.Parameters.AddWithValue("@TenDV", item.TenDV);
        cmd.Parameters.AddWithValue("@LoaiDV", item.LoaiDV);
        cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
        cmd.Parameters.AddWithValue("@TonKho", item.TonKho);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Delete(int maDV)
    {
        const string sql = "DELETE FROM dbo.MenuDichVu WHERE MaDV = @MaDV";
        using var conn = DBConnection.GetConnection();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@MaDV", maDV);
        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }
}
