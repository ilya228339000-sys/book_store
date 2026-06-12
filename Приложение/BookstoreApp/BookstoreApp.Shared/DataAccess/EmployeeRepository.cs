using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class EmployeeRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT e.*, p.""Name"" AS ""PositionName"" FROM ""Employees"" e
              LEFT JOIN ""Positions"" p ON e.""PositionId"" = p.""PositionId""
              ORDER BY e.""FullName""");
    }

    public DataTable GetById(int employeeId)
    {
        var param = new NpgsqlParameter("@id", employeeId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT e.*, p.""Name"" AS ""PositionName"" FROM ""Employees"" e
              LEFT JOIN ""Positions"" p ON e.""PositionId"" = p.""PositionId""
              WHERE e.""EmployeeId"" = @id", new[] { param });
    }

    public DataTable GetByLogin(string login)
    {
        var param = new NpgsqlParameter("@login", login);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT e.*, p.""Name"" AS ""PositionName"" FROM ""Employees"" e
              LEFT JOIN ""Positions"" p ON e.""PositionId"" = p.""PositionId""
              WHERE e.""Login"" = @login", new[] { param });
    }

    public int Insert(Employee employee)
    {
        var query = @"INSERT INTO ""Employees"" (""PositionId"", ""FullName"", ""Phone"", ""Email"", ""Login"", ""Password"")
                      VALUES (@posId, @name, @phone, @email, @login, @password)";
        var param = new NpgsqlParameter[]
        {
            new("@posId", employee.PositionId),
            new("@name", employee.FullName),
            new("@phone", (object?)employee.Phone ?? DBNull.Value),
            new("@email", (object?)employee.Email ?? DBNull.Value),
            new("@login", employee.Login),
            new("@password", employee.Password),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Update(Employee employee)
    {
        var query = @"UPDATE ""Employees"" SET ""PositionId"" = @posId, ""FullName"" = @name, ""Phone"" = @phone,
                      ""Email"" = @email, ""Login"" = @login, ""Password"" = @password WHERE ""EmployeeId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", employee.EmployeeId),
            new("@posId", employee.PositionId),
            new("@name", employee.FullName),
            new("@phone", (object?)employee.Phone ?? DBNull.Value),
            new("@email", (object?)employee.Email ?? DBNull.Value),
            new("@login", employee.Login),
            new("@password", employee.Password),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Delete(int employeeId)
    {
        var param = new NpgsqlParameter("@id", employeeId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"Employees\" WHERE \"EmployeeId\" = @id", new[] { param });
    }

    public Employee? GetByEmail(string email)
    {
        var param = new NpgsqlParameter("@e", email);
        var dt = DatabaseHelper.ExecuteQuery(
            @"SELECT e.*, p.""Name"" AS ""PositionName"" FROM ""Employees"" e
              LEFT JOIN ""Positions"" p ON e.""PositionId"" = p.""PositionId""
              WHERE e.""Email"" = @e", new[] { param });
        return dt.Rows.Count > 0 ? Map(dt.Rows[0]) : null;
    }

    public DataTable GetPositions()
    {
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Positions\" ORDER BY \"Name\"");
    }

    private static Employee Map(DataRow row)
    {
        return new Employee
        {
            EmployeeId = Convert.ToInt32(row["EmployeeId"]),
            PositionId = Convert.ToInt32(row["PositionId"]),
            FullName = row["FullName"].ToString() ?? "",
            Phone = row["Phone"]?.ToString(),
            Email = row["Email"]?.ToString(),
            Login = row["Login"].ToString() ?? "",
            Password = row["Password"].ToString() ?? "",
            PositionName = row["PositionName"]?.ToString()
        };
    }
}
