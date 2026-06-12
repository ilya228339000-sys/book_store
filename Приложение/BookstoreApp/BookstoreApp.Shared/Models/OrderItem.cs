namespace BookstoreApp.Shared.Models;
public class OrderItem
{
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Amount { get; set; }
    public string? BookTitle { get; set; }
}
