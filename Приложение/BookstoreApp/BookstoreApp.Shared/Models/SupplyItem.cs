namespace BookstoreApp.Shared.Models;
public class SupplyItem
{
    public int SupplyItemId { get; set; }
    public int SupplyId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Amount { get; set; }
    public string? BookTitle { get; set; }
}
