using CustomerManagement.Api.Models;

namespace CustomerManagement.Api.Services;

public class CustomerService
{
    private readonly List<Customer> _customers = new()
    {
        new Customer { Id = 1, Name = "Nguyen Van A", Email="a@gmail.com", Type="Regular", JoinYear=2022, TotalSpent=500 },
        new Customer { Id = 2, Name = "Tran Thi B", Email="b@gmail.com", Type="VIP", JoinYear=2021, TotalSpent=2000 },
        new Customer { Id = 3, Name = "Le Van C", Email="c@gmail.com", Type="Regular", JoinYear=2023, TotalSpent=0 }
    };

    public List<Customer> GetAll() => _customers;

    public string GetStatus(double spent)
    {
        if (spent == 0) return "New";
        if (spent < 1000) return "Regular";
        return "VIP";
    }

    public object GetStats()
    {
        var totalCustomers = _customers.Count;
        var totalRevenue = _customers.Sum(x => x.TotalSpent);
        var vipCustomers = _customers.Count(x => x.TotalSpent >= 1000);

        return new
        {
            TotalCustomers = totalCustomers,
            TotalRevenue = totalRevenue,
            VIPCustomers = vipCustomers
        };
    }
}
