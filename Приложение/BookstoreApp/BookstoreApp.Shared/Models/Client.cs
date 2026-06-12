namespace BookstoreApp.Shared.Models;
public class Client
{
    public int ClientId { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string Password { get; set; } = "";
    public string? DeliveryAddress { get; set; }
}
