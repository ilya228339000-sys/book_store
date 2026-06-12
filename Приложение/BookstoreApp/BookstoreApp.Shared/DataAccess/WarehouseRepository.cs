using Npgsql;

namespace BookstoreApp.Shared.DataAccess;
public class WarehouseRepository
{
    public DataTable GetAll()
    {
        return DatabaseHelper.ExecuteQuery(
            @"SELECT wo.*, b.""Title"" AS ""BookTitle"", ot.""Name"" AS ""OperationTypeName"", e.""FullName"" AS ""EmployeeName""
              FROM ""WarehouseOperations"" wo
              LEFT JOIN ""Books"" b ON wo.""BookId"" = b.""BookId""
              LEFT JOIN ""OperationTypes"" ot ON wo.""OperationTypeId"" = ot.""OperationTypeId""
              LEFT JOIN ""Employees"" e ON wo.""EmployeeId"" = e.""EmployeeId""
              ORDER BY wo.""OperationDate"" DESC");
    }

    public int Insert(Models.WarehouseOperation op)
    {
        var query = @"INSERT INTO ""WarehouseOperations"" (""BookId"", ""EmployeeId"", ""OperationTypeId"", ""Quantity"", ""OperationDate"", ""Comment"")
                      VALUES (@bookId, @empId, @opTypeId, @qty, @date, @comment)";
        var param = new NpgsqlParameter[]
        {
            new("@bookId", op.BookId),
            new("@empId", op.EmployeeId),
            new("@opTypeId", op.OperationTypeId),
            new("@qty", op.Quantity),
            new("@date", op.OperationDate.ToDateTime(TimeOnly.MinValue)),
            new("@comment", (object?)op.Comment ?? DBNull.Value),
        };
        return DatabaseHelper.ExecuteNonQuery(query, param);
    }
}
