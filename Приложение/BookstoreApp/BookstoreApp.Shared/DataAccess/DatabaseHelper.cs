using System.Configuration;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class DatabaseHelper
{
    private static string? _connectionString;

    public static string GetConnectionString()
    {
        if (!string.IsNullOrEmpty(_connectionString))
            return _connectionString;

        var cs = ConfigurationManager.ConnectionStrings["DefaultConnection"]?.ConnectionString;
        if (string.IsNullOrEmpty(cs))
            cs = ConfigurationManager.ConnectionStrings["BookstoreDB"]?.ConnectionString;
        if (!string.IsNullOrEmpty(cs))
        {
            _connectionString = cs;
            return _connectionString;
        }

        _connectionString = "Host=localhost;Port=5435;Database=ShopBooksNew;Username=postgres;Password=1111";
        return _connectionString;
    }

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(GetConnectionString());
    }

    public static DataTable ExecuteQuery(string query, NpgsqlParameter[]? parameters = null)
    {
        using var connection = GetConnection();
        using var command = new NpgsqlCommand(query, connection);
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        using var adapter = new NpgsqlDataAdapter(command);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }

    public static int ExecuteNonQuery(string query, NpgsqlParameter[]? parameters = null)
    {
        using var connection = GetConnection();
        connection.Open();
        using var command = new NpgsqlCommand(query, connection);
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        return command.ExecuteNonQuery();
    }

    public static object? ExecuteScalar(string query, NpgsqlParameter[]? parameters = null)
    {
        using var connection = GetConnection();
        connection.Open();
        using var command = new NpgsqlCommand(query, connection);
        if (parameters != null)
            command.Parameters.AddRange(parameters);

        return command.ExecuteScalar();
    }
}
