using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class ClientRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Clients\" ORDER BY \"FullName\"");
    }

    public DataTable GetById(int clientId)
    {
        var param = new NpgsqlParameter("@id", clientId);
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Clients\" WHERE \"ClientId\" = @id", new[] { param });
    }

    public DataTable GetByEmail(string email)
    {
        var param = new NpgsqlParameter("@email", email.ToLower());
        return DatabaseHelper.ExecuteQuery("SELECT * FROM \"Clients\" WHERE LOWER(\"Email\") = @email", new[] { param });
    }

    public int Insert(Client client)
    {
        var query = @"INSERT INTO ""Clients"" (""FullName"", ""Phone"", ""Email"", ""Password"", ""DeliveryAddress"")
                      VALUES (@name, @phone, @email, @password, @address) RETURNING ""ClientId""";
        var param = new NpgsqlParameter[]
        {
            new("@name", client.FullName),
            new("@phone", (object?)client.Phone ?? DBNull.Value),
            new("@email", (object?)client.Email ?? DBNull.Value),
            new("@password", client.Password),
            new("@address", (object?)client.DeliveryAddress ?? DBNull.Value),
        };
        var result = DatabaseHelper.ExecuteScalar(query, param);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public int Update(Client client)
    {
        var query = @"UPDATE ""Clients"" SET ""FullName"" = @name, ""Phone"" = @phone, ""Email"" = @email,
                      ""Password"" = @password, ""DeliveryAddress"" = @address WHERE ""ClientId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", client.ClientId),
            new("@name", client.FullName),
            new("@phone", (object?)client.Phone ?? DBNull.Value),
            new("@email", (object?)client.Email ?? DBNull.Value),
            new("@password", client.Password),
            new("@address", (object?)client.DeliveryAddress ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Delete(int clientId)
    {
        var param = new NpgsqlParameter("@id", clientId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"Clients\" WHERE \"ClientId\" = @id", new[] { param });
    }
}
