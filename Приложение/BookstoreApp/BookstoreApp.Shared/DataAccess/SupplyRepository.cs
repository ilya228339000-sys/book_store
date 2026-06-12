using BookstoreApp.Shared.Models;
using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class SupplyRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT s.*, sup.""Name"" AS ""SupplierName"", e.""FullName"" AS ""EmployeeName""
              FROM ""Supplies"" s
              LEFT JOIN ""Suppliers"" sup ON s.""SupplierId"" = sup.""SupplierId""
              LEFT JOIN ""Employees"" e ON s.""EmployeeId"" = e.""EmployeeId""
              ORDER BY s.""SupplyDate"" DESC");
    }

    public DataTable GetById(int supplyId)
    {
        var param = new NpgsqlParameter("@id", supplyId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT s.*, sup.""Name"" AS ""SupplierName"", e.""FullName"" AS ""EmployeeName""
              FROM ""Supplies"" s
              LEFT JOIN ""Suppliers"" sup ON s.""SupplierId"" = sup.""SupplierId""
              LEFT JOIN ""Employees"" e ON s.""EmployeeId"" = e.""EmployeeId""
              WHERE s.""SupplyId"" = @id", new[] { param });
    }

    public int Insert(Supply supply)
    {
        var query = @"INSERT INTO ""Supplies"" (""SupplierId"", ""EmployeeId"", ""SupplyDate"", ""TotalAmount"", ""Status"")
                      VALUES (@supplierId, @empId, @date, @amount, @status) RETURNING ""SupplyId""";
        var param = new NpgsqlParameter[]
        {
            new("@supplierId", supply.SupplierId),
            new("@empId", supply.EmployeeId),
            new("@date", supply.SupplyDate.ToDateTime(TimeOnly.MinValue)),
            new("@amount", supply.TotalAmount),
            new("@status", supply.Status),
        };
        var result = DatabaseHelper.ExecuteScalar(query, param);
        return result != null ? Convert.ToInt32(result) : 0;
    }

    public int Update(Supply supply)
    {
        var query = @"UPDATE ""Supplies"" SET ""SupplierId"" = @supplierId, ""EmployeeId"" = @empId,
                      ""SupplyDate"" = @date, ""TotalAmount"" = @amount, ""Status"" = @status WHERE ""SupplyId"" = @id";
        var param = new NpgsqlParameter[]
        {
            new("@id", supply.SupplyId),
            new("@supplierId", supply.SupplierId),
            new("@empId", supply.EmployeeId),
            new("@date", supply.SupplyDate.ToDateTime(TimeOnly.MinValue)),
            new("@amount", supply.TotalAmount),
            new("@status", supply.Status),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public DataTable GetItems(int supplyId)
    {
        var param = new NpgsqlParameter("@supplyId", supplyId);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT si.*, b.""Title"" AS ""BookTitle""
              FROM ""SupplyItems"" si
              LEFT JOIN ""Books"" b ON si.""BookId"" = b.""BookId""
              WHERE si.""SupplyId"" = @supplyId", new[] { param });
    }

    public int AddItem(SupplyItem item)
    {
        var query = @"INSERT INTO ""SupplyItems"" (""SupplyId"", ""BookId"", ""Quantity"", ""PurchasePrice"", ""Amount"")
                      VALUES (@supplyId, @bookId, @qty, @price, @amount)";
        var param = new NpgsqlParameter[]
        {
            new("@supplyId", item.SupplyId),
            new("@bookId", item.BookId),
            new("@qty", item.Quantity),
            new("@price", item.PurchasePrice),
            new("@amount", item.Amount),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }

    public int RemoveItem(int supplyItemId)
    {
        var param = new NpgsqlParameter("@id", supplyItemId);
        return DatabaseHelper.ExecuteNonQuery("DELETE FROM \"SupplyItems\" WHERE \"SupplyItemId\" = @id", new[] { param });
    }

    public DataTable GetByStatus(string status)
    {
        var param = new NpgsqlParameter("@status", status);
        return DatabaseHelper.ExecuteQuery(
            @"SELECT s.*, sup.""Name"" AS ""SupplierName"", e.""FullName"" AS ""EmployeeName""
              FROM ""Supplies"" s
              LEFT JOIN ""Suppliers"" sup ON s.""SupplierId"" = sup.""SupplierId""
              LEFT JOIN ""Employees"" e ON s.""EmployeeId"" = e.""EmployeeId""
              WHERE s.""Status"" = @status ORDER BY s.""SupplyDate"" DESC", new[] { param });
    }
}
