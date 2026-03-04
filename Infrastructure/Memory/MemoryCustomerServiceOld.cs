using AppCore.Interfaces;
using AppCore.Models;

namespace Infrastructure.Memory;

public class MemoryCustomerServiceOld : ICustomerServiceOLD
{
    public IEnumerable<CustomerOLD> GetCustomers()
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<CustomerOLD>> GetCustomersAsync()
    {
        throw new NotImplementedException();
    }
}