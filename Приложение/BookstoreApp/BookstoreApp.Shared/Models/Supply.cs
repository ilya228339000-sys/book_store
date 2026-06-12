namespace BookstoreApp.Shared.Models;
public class Supply
{
    public int SupplyId { get; set; }
    public int SupplierId { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly SupplyDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "заказан";
    public string? SupplierName { get; set; }
    public string? EmployeeName { get; set; }
}
