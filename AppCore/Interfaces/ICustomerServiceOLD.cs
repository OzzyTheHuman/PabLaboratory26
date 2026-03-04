using AppCore.Models;

namespace AppCore.Interfaces;

public interface ICustomerServiceOLD
{
    public IEnumerable<CustomerOLD> GetCustomers();
    public Task<IEnumerable<CustomerOLD>> GetCustomersAsync();
}