using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.demo.dotnet.DTOs;
using backend.demo.dotnet.Entities;

namespace backend.demo.dotnet.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDTO>> GetCustomersAllAsync();
        Task<CustomerDTO?> GetCustomerByIdAsync(Guid customerId);
        Task<CustomerDTO> AddCustomerAsync(CreateCustomerDTO createCustomerDTO);
        Task<int> UpdateCustomerAsync(CustomerDTO customerDto);
        Task<int> DeleteCustomerAsync(Guid customerId);
    }
}