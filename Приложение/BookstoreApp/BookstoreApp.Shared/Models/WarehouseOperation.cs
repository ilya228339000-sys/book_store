namespace BookstoreApp.Shared.Models;
public class WarehouseOperation
{
    public int OperationId { get; set; }
    public int BookId { get; set; }
    public int EmployeeId { get; set; }
    public int OperationTypeId { get; set; }
    public int Quantity { get; set; }
    public DateOnly OperationDate { get; set; }
    public string? Comment { get; set; }
    public string? BookTitle { get; set; }
    public string? OperationTypeName { get; set; }
    public string? EmployeeName { get; set; }
}
