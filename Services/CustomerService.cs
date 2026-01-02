using AutoMapper;
using backend.demo.dotnet.DTOs;
using backend.demo.dotnet.Entities;
using backend.demo.dotnet.Services.Interfaces;
using backend.demo.dotnet.Repositories.Interfaces;

namespace backend.demo.dotnet.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CustomerDTO>> GetCustomersAllAsync()
        {
            var customers = await _customerRepository.GetCustomersAllAsync();
            return _mapper.Map<IEnumerable<CustomerDTO>>(customers);
        }

        public async Task<CustomerDTO?> GetCustomerByIdAsync(Guid customerId)
        {
            var customer = await _customerRepository.GetCustomerByIdAsync(customerId);
            return customer == null ? null : _mapper.Map<CustomerDTO>(customer);
        }

        public async Task<CustomerDTO> AddCustomerAsync(CreateCustomerDTO createCustomerDTO)
        {
            var customer = _mapper.Map<Customer>(createCustomerDTO);
            customer.CustomerId = Guid.NewGuid();
            
            var result = await _customerRepository.AddCustomerAsync(customer);
            return _mapper.Map<CustomerDTO>(result);
        }

        public async Task<int> UpdateCustomerAsync(CustomerDTO customerDto)
        {
            var customer = _mapper.Map<Customer>(customerDto);
            return await _customerRepository.UpdateCustomerAsync(customer);
        }

        public async Task<int> DeleteCustomerAsync(Guid customerId)
        {
            return await _customerRepository.DeleteCustomerAsync(customerId);
        }
    }
}
