using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.demo.dotnet.Entities;

namespace backend.demo.dotnet.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetCustomersAllAsync();
        Task<Customer?> GetCustomerByIdAsync(Guid customerId);
        Task<Customer> AddCustomerAsync(Customer customer);
        Task<int> UpdateCustomerAsync(Customer customer);
        Task<int> DeleteCustomerAsync(Guid customerId);
    }
}