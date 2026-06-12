using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class OrderRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.*, c.""FullName"" AS ""ClientName"", e.""FullName"" AS ""EmployeeName""
              FROM ""CustomerOrders"" o
              LEFT JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              LEFT JOIN ""Employees"" e ON o.""EmployeeId"" = e.""EmployeeId""
              ORDER BY o.""OrderDate"" DESC");
    }

    public DataTable GetById(int orderId)
    {
        var param = new NpgsqlParameter("@id", orderId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.*, c.""FullName"" AS ""ClientName"", e.""FullName"" AS ""EmployeeName""
              FROM ""CustomerOrders"" o
              LEFT JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              LEFT JOIN ""Employees"" e ON o.""EmployeeId"" = e.""EmployeeId""
              WHERE o.""OrderId"" = @id", new[] { param });
    }

    public DataTable GetByClient(int clientId)
    {
        var param = new NpgsqlParameter("@clientId", clientId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.*, c.""FullName"" AS ""ClientName"", e.""FullName"" AS ""EmployeeName""
              FROM ""CustomerOrders"" o
              LEFT JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              LEFT JOIN ""Employees"" e ON o.""EmployeeId"" = e.""EmployeeId""
              WHERE o.""ClientId"" = @clientId ORDER BY o.""OrderDate"" DESC", new[] { param });
    }

    public DataTable GetByDateRange(DateOnly from, DateOnly to)
    {
        var param = new NpgsqlParameter[]
        {
            new("@from", from.ToDateTime(TimeOnly.MinValue)),
            new("@to", to.ToDateTime(TimeOnly.MaxValue)),
        };
        return DatabaseHelper.ExecuteQuery(
            @"SELECT o.*, c.""FullName"" AS ""ClientName"", e.""FullName"" AS ""EmployeeName""
              FROM ""CustomerOrders"" o
              LEFT JOIN ""Clients"" c ON o.""ClientId"" = c.""ClientId""
              LEFT JOIN ""Employees"" e ON o.""EmployeeId"" = e.""EmployeeId""
              WHERE o.""OrderDate"" BETWEEN @from AND @to ORDER BY o.""OrderDate"" DESC", param);
    }

    public int Insert(CustomerOrder order)
    {
        var query = @"INSERT INTO ""CustomerOrders"" (""ClientId"", ""EmployeeId"", ""OrderDate"", ""TotalAmount"", ""Status"")
                      VALUES (@clientId, @empId, @date, @amount, @status) RETURNING ""OrderId""";
        var param = new NpgsqlParameter[]
        {
            new("@clientId", order.ClientId),
            new("@empId", order.EmployeeId),
            new("@date", order.OrderDate.ToDateTime(TimeOnly.MinValue)),
            new("@amount", order.TotalAmount),
            new("@status", order.Status),
        };
        var result = DatabaseHelper.ExecuteScalar(query, param);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public int Update(CustomerOrder order)
    {
        var query = @"UPDATE ""CustomerOrders"" SET ""ClientId"" = @clientId, ""EmployeeId"" = @empId,
                      ""OrderDate"" = @date, ""TotalAmount"" = @amount, ""Status"" = @status WHERE ""OrderId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", order.OrderId),
            new("@clientId", order.ClientId),
            new("@empId", order.EmployeeId),
            new("@date", order.OrderDate.ToDateTime(TimeOnly.MinValue)),
            new("@amount", order.TotalAmount),
            new("@status", order.Status),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int Delete(int orderId)
    {
        DatabaseHelper.ExecuteNonQuery("DELETE FROM \"OrderItems\" WHERE \"OrderId\" = @id", new[] { new NpgsqlParameter("@id", orderId) });
        var param = new NpgsqlParameter("@id", orderId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"CustomerOrders\" WHERE \"OrderId\" = @id", new[] { param });
    }

    public DataTable GetItems(int orderId)
    {
        var param = new NpgsqlParameter("@orderId", orderId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT oi.*, b.""Title"" AS ""BookTitle""
              FROM ""OrderItems"" oi
              LEFT JOIN ""Books"" b ON oi.""BookId"" = b.""BookId""
              WHERE oi.""OrderId"" = @orderId", new[] { param });
    }

    public int AddItem(OrderItem item)
    {
        var query = @"INSERT INTO ""OrderItems"" (""OrderId"", ""BookId"", ""Quantity"", ""Price"", ""Amount"")
                      VALUES (@orderId, @bookId, @qty, @price, @amount)";
        var param = new NpgsqlParameter[]
        {
            new("@orderId", item.OrderId),
            new("@bookId", item.BookId),
            new("@qty", item.Quantity),
            new("@price", item.Price),
            new("@amount", item.Amount),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int RemoveItem(int orderItemId)
    {
        var param = new NpgsqlParameter("@id", orderItemId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"OrderItems\" WHERE \"OrderItemId\" = @id", new[] { param });
    }
}
