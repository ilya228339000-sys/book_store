namespace BookstoreApp.Shared.Models;
public class Employee
{
    public int EmployeeId { get; set; }
    public int PositionId { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string? PositionName { get; set; }
}
