using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class SupplierRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Suppliers\" ORDER BY \"Name\"");
    }

    public DataTable GetById(int supplierId)
    {
        var param = new NpgsqlParameter("@id", supplierId);
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Suppliers\" WHERE \"SupplierId\" = @id", new[] { param });
    }

    public int Insert(Supplier supplier)
    {
        var query = @"INSERT INTO ""Suppliers"" (""Name"", ""Phone"", ""Email"", ""Address"")
                      VALUES (@name, @phone, @email, @address)";
        var param = new NpgsqlParameter[]
        {
            new("@name", supplier.Name),
            new("@phone", (object?)supplier.Phone ?? DBNull.Value),
            new("@email", (object?)supplier.Email ?? DBNull.Value),
            new("@address", (object?)supplier.Address ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Update(Supplier supplier)
    {
        var query = @"UPDATE ""Suppliers"" SET ""Name"" = @name, ""Phone"" = @phone, ""Email"" = @email,
                      ""Address"" = @address WHERE ""SupplierId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", supplier.SupplierId),
            new("@name", supplier.Name),
            new("@phone", (object?)supplier.Phone ?? DBNull.Value),
            new("@email", (object?)supplier.Email ?? DBNull.Value),
            new("@address", (object?)supplier.Address ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Delete(int supplierId)
    {
        var param = new NpgsqlParameter("@id", supplierId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"Suppliers\" WHERE \"SupplierId\" = @id", new[] { param });
    }
}
