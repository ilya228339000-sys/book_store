namespace BookstoreApp.Shared.Models;
public class CustomerOrder
{
    public int OrderId { get; set; }
    public int ClientId { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "новый";
    public string? ClientName { get; set; }
    public string? EmployeeName { get; set; }
}
