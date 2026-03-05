using FirebirdSql.Data.FirebirdClient;
using HanaPOS.Models;

namespace HanaPOS.Services;

public class VendorService : IVendorService
{
    private readonly IDatabaseService _db;

    public VendorService(IDatabaseService db) => _db = db;

    public async Task<List<Vendor>> GetVendorsAsync()
    {
        var list = new List<Vendor>();
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT id, code, name, tel, manager, tel2, address, boss, business_no, business_name, corner, pct, option1, option2 FROM vendors ORDER BY code", conn);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
            list.Add(ReadVendor(rd));
        return list;
    }

    public async Task<int> SaveVendorAsync(Vendor v)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        if (v.Id == 0)
        {
            var id = await GetNextId(conn, "gen_vendors_id");
            await using var cmd = new FbCommand(@"INSERT INTO vendors (id, code, name, tel, manager, tel2, address, boss, business_no, business_name, corner, pct, option1, option2)
                VALUES (@id, @code, @name, @tel, @manager, @tel2, @address, @boss, @bno, @bname, @corner, @pct, @opt1, @opt2)", conn);
            AddVendorParams(cmd, v);
            cmd.Parameters.AddWithValue("@id", id);
            await cmd.ExecuteNonQueryAsync();
            return id;
        }
        await using var up = new FbCommand(@"UPDATE vendors SET code=@code, name=@name, tel=@tel, manager=@manager, tel2=@tel2, address=@address, boss=@boss, business_no=@bno, business_name=@bname, corner=@corner, pct=@pct, option1=@opt1, option2=@opt2 WHERE id=@id", conn);
        AddVendorParams(up, v);
        up.Parameters.AddWithValue("@id", v.Id);
        await up.ExecuteNonQueryAsync();
        return v.Id;
    }

    public async Task DeleteVendorAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("DELETE FROM vendors WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private static void AddVendorParams(FbCommand cmd, Vendor v)
    {
        cmd.Parameters.AddWithValue("@code", v.Code);
        cmd.Parameters.AddWithValue("@name", v.Name);
        cmd.Parameters.AddWithValue("@tel", (object?)v.Tel ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@manager", (object?)v.Manager ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@tel2", (object?)v.Tel2 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@address", (object?)v.Address ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@boss", (object?)v.Boss ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@bno", (object?)v.BusinessNo ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@bname", (object?)v.BusinessName ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@corner", (object?)v.Corner ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@pct", (object?)v.Pct ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@opt1", (object?)v.Option1 ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@opt2", (object?)v.Option2 ?? DBNull.Value);
    }

    private static Vendor ReadVendor(FbDataReader rd) => new()
    {
        Id = rd.GetInt32(0),
        Code = rd.GetString(1),
        Name = rd.GetString(2),
        Tel = rd.IsDBNull(3) ? null : rd.GetString(3),
        Manager = rd.IsDBNull(4) ? null : rd.GetString(4),
        Tel2 = rd.IsDBNull(5) ? null : rd.GetString(5),
        Address = rd.IsDBNull(6) ? null : rd.GetString(6),
        Boss = rd.IsDBNull(7) ? null : rd.GetString(7),
        BusinessNo = rd.IsDBNull(8) ? null : rd.GetString(8),
        BusinessName = rd.IsDBNull(9) ? null : rd.GetString(9),
        Corner = rd.IsDBNull(10) ? null : rd.GetString(10),
        Pct = rd.IsDBNull(11) ? null : rd.GetDecimal(11),
        Option1 = rd.IsDBNull(12) ? null : rd.GetString(12),
        Option2 = rd.IsDBNull(13) ? null : rd.GetString(13)
    };

    public async Task<List<Class1Item>> GetClass1Async()
    {
        return await GetClassLevelAsync<Class1Item>("class1", "id, code, name", rd => new Class1Item { Id = rd.GetInt32(0), Code = rd.GetString(1), Name = rd.GetString(2) });
    }

    public async Task<int> SaveClass1Async(Class1Item c) => await SaveClassLevelAsync(conn => GetNextId(conn, "gen_class1_id"), "class1", c.Id, "code,name", c.Code, c.Name);

    public async Task DeleteClass1Async(int id) => await DeleteClassAsync("class1", id);

    public async Task<List<Class2Item>> GetClass2ByClass1Async(int class1Id)
    {
        var list = new List<Class2Item>();
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT id, code, name, class1_id FROM class2 WHERE class1_id=@id ORDER BY code", conn);
        cmd.Parameters.AddWithValue("@id", class1Id);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
            list.Add(new Class2Item { Id = rd.GetInt32(0), Code = rd.GetString(1), Name = rd.GetString(2), Class1Id = rd.GetInt32(3) });
        return list;
    }

    public async Task<int> SaveClass2Async(Class2Item c) => await SaveClassLevelAsync(conn => GetNextId(conn, "gen_class2_id"), "class2", c.Id, "code,name,class1_id", c.Code, c.Name, c.Class1Id);

    public async Task DeleteClass2Async(int id) => await DeleteClassAsync("class2", id);

    public async Task<List<Class3Item>> GetClass3ByClass2Async(int class2Id)
    {
        var list = new List<Class3Item>();
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT id, code, name, class2_id FROM class3 WHERE class2_id=@id ORDER BY code", conn);
        cmd.Parameters.AddWithValue("@id", class2Id);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
            list.Add(new Class3Item { Id = rd.GetInt32(0), Code = rd.GetString(1), Name = rd.GetString(2), Class2Id = rd.GetInt32(3) });
        return list;
    }

    public async Task<int> SaveClass3Async(Class3Item c) => await SaveClassLevelAsync(conn => GetNextId(conn, "gen_class3_id"), "class3", c.Id, "code,name,class2_id", c.Code, c.Name, c.Class2Id);

    public async Task DeleteClass3Async(int id) => await DeleteClassAsync("class3", id);

    private async Task<List<T>> GetClassLevelAsync<T>(string table, string cols, Func<FbDataReader, T> map)
    {
        var list = new List<T>();
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand($"SELECT {cols} FROM {table} ORDER BY code", conn);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync()) list.Add(map(rd));
        return list;
    }

    private async Task<int> SaveClassLevelAsync(Func<FbConnection, Task<int>> getNextId, string table, int id, string colList, params object[] vals)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        if (id == 0)
        {
            var nextId = await getNextId(conn);
            var placeholders = string.Join(",", vals.Select((_, i) => "@p" + i));
            await using var cmd = new FbCommand($"INSERT INTO {table} (id, {colList}) VALUES ({nextId}, {placeholders})", conn);
            for (var i = 0; i < vals.Length; i++) cmd.Parameters.AddWithValue("@p" + i, vals[i]);
            await cmd.ExecuteNonQueryAsync();
            return nextId;
        }
        var sets = colList.Split(',').Select((c, i) => $"{c}=@p{i}").ToArray();
        await using var up = new FbCommand($"UPDATE {table} SET {string.Join(",", sets)} WHERE id=@id", conn);
        for (var i = 0; i < vals.Length; i++) up.Parameters.AddWithValue("@p" + i, vals[i]);
        up.Parameters.AddWithValue("@id", id);
        await up.ExecuteNonQueryAsync();
        return id;
    }

    private async Task DeleteClassAsync(string table, int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand($"DELETE FROM {table} WHERE id=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    private static async Task<int> GetNextId(FbConnection conn, string gen)
    {
        await using var cmd = new FbCommand($"SELECT GEN_ID({gen}, 1) FROM RDB$DATABASE", conn);
        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }
}
