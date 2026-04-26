namespace CustomerManagement.Api.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Type { get; set; } = "";
    public int JoinYear { get; set; }
    public double TotalSpent { get; set; }
}
