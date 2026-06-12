namespace BookstoreApp.Shared.Models;
public class Book
{
    public int BookId { get; set; }
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public string Publisher { get; set; } = "";
    public string Title { get; set; } = "";
    public int? PublicationYear { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public int StockQuantity { get; set; }
    public string? Description { get; set; }
}
