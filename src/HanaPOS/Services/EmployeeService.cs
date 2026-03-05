using FirebirdSql.Data.FirebirdClient;
using HanaPOS.Models;
using HanaPOS.Services;

namespace HanaPOS.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IDatabaseService _db;

    public EmployeeService(IDatabaseService db) => _db = db;

    public async Task<List<Employee>> GetAllAsync()
    {
        var list = new List<Employee>();
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT id, code, name, \"password\", grade, tel, email, working, option_col FROM employees ORDER BY id", conn);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            list.Add(new Employee
            {
                Id = rd.GetInt32(0),
                Code = rd.GetString(1),
                Name = rd.GetString(2),
                Password = rd.IsDBNull(3) ? null : rd.GetString(3),
                Grade = rd.IsDBNull(4) ? "STAFF" : rd.GetString(4),
                Tel = rd.IsDBNull(5) ? null : rd.GetString(5),
                Email = rd.IsDBNull(6) ? null : rd.GetString(6),
                Working = rd.IsDBNull(7) ? (short)1 : rd.GetInt16(7),
                OptionCol = rd.IsDBNull(8) ? null : rd.GetString(8)
            });
        }
        return list;
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT id, code, name, \"password\", grade, tel, email, working, option_col FROM employees WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await using var rd = await cmd.ExecuteReaderAsync();
        if (!await rd.ReadAsync()) return null;
        return new Employee
        {
            Id = rd.GetInt32(0),
            Code = rd.GetString(1),
            Name = rd.GetString(2),
            Password = rd.IsDBNull(3) ? null : rd.GetString(3),
            Grade = rd.IsDBNull(4) ? "STAFF" : rd.GetString(4),
            Tel = rd.IsDBNull(5) ? null : rd.GetString(5),
            Email = rd.IsDBNull(6) ? null : rd.GetString(6),
            Working = rd.IsDBNull(7) ? (short)1 : rd.GetInt16(7),
            OptionCol = rd.IsDBNull(8) ? null : rd.GetString(8)
        };
    }

    public async Task<int> SaveAsync(Employee employee)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        if (employee.Id == 0)
        {
            var nextId = await GetNextIdAsync(conn, "gen_employees_id");
            await using var cmd = new FbCommand(
                "INSERT INTO employees (id, code, name, \"password\", grade, tel, email, working, option_col) VALUES (@id, @code, @name, @password, @grade, @tel, @email, @working, @option_col)", conn);
            cmd.Parameters.AddWithValue("@id", nextId);
            cmd.Parameters.AddWithValue("@code", employee.Code);
            cmd.Parameters.AddWithValue("@name", employee.Name);
            cmd.Parameters.AddWithValue("@password", (object?)employee.Password ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@grade", employee.Grade);
            cmd.Parameters.AddWithValue("@tel", (object?)employee.Tel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?)employee.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@working", employee.Working);
            cmd.Parameters.AddWithValue("@option_col", (object?)employee.OptionCol ?? DBNull.Value);
            await cmd.ExecuteNonQueryAsync();
            return nextId;
        }
        else
        {
            await using var cmd = new FbCommand(
                "UPDATE employees SET code=@code, name=@name, \"password\"=@password, grade=@grade, tel=@tel, email=@email, working=@working, option_col=@option_col WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@code", employee.Code);
            cmd.Parameters.AddWithValue("@name", employee.Name);
            cmd.Parameters.AddWithValue("@password", (object?)employee.Password ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@grade", employee.Grade);
            cmd.Parameters.AddWithValue("@tel", (object?)employee.Tel ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?)employee.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@working", employee.Working);
            cmd.Parameters.AddWithValue("@option_col", (object?)employee.OptionCol ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id", employee.Id);
            await cmd.ExecuteNonQueryAsync();
            return employee.Id;
        }
    }

    public async Task DeleteAsync(int id)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("DELETE FROM employees WHERE id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    public Task<List<string>> GetPermitNamesAsync()
    {
        return Task.FromResult(new List<string>
        {
            "EMPLOYEEGRADE", "POSCONFIG", "MANAGER", "VENDOR", "MASTER PLU", "INVENTORY",
            "CUSTOMER DATA", "CUSTOMER SALE", "SMS SEND", "RECEIVE DATA", "REPORT RECEIVE",
            "PAYMENT", "PURCHASE ORDERS", "REPORT ORDERS", "SALE CLEAR", "Restaurant Config",
            "DAILY REPORT", "REAL DATA", "SETTLE REPORT", "SALE CALENDAR", "SALE REPORT",
            "CASH/CREDIT REPORT", "CHANGE PRICE", "Quick Report", "XREADING", "ZREADING",
            "Register Exit", "Master Manager", "%Discount", "Change Payment"
        });
    }

    public async Task<Dictionary<string, bool>> GetPermitsByGradeAsync(string grade)
    {
        var result = new Dictionary<string, bool>();
        var names = await GetPermitNamesAsync();
        foreach (var n in names) result[n] = false;

        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var cmd = new FbCommand("SELECT permit_name, enabled FROM permissions WHERE grade = @grade", conn);
        cmd.Parameters.AddWithValue("@grade", grade);
        await using var rd = await cmd.ExecuteReaderAsync();
        while (await rd.ReadAsync())
        {
            var name = rd.GetString(0);
            if (result.ContainsKey(name))
                result[name] = rd.GetInt16(1) != 0;
        }
        return result;
    }

    public async Task SavePermitsAsync(string grade, Dictionary<string, bool> permits)
    {
        await using var conn = _db.CreateConnection();
        await conn.OpenAsync();
        await using var del = new FbCommand("DELETE FROM permissions WHERE grade = @grade", conn);
        del.Parameters.AddWithValue("@grade", grade);
        await del.ExecuteNonQueryAsync();

        var nextId = await GetNextIdAsync(conn, "gen_permissions_id");
        foreach (var (name, enabled) in permits)
        {
            await using var cmd = new FbCommand("INSERT INTO permissions (id, grade, permit_name, enabled) VALUES (@id, @grade, @name, @enabled)", conn);
            cmd.Parameters.AddWithValue("@id", nextId++);
            cmd.Parameters.AddWithValue("@grade", grade);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@enabled", enabled ? 1 : 0);
            await cmd.ExecuteNonQueryAsync();
        }
    }

    private static async Task<int> GetNextIdAsync(FbConnection conn, string genName)
    {
        await using var cmd = new FbCommand($"SELECT GEN_ID({genName}, 1) FROM RDB$DATABASE", conn);
        var obj = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(obj);
    }
}
