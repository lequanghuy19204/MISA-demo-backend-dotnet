using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using backend.demo.dotnet.DTOs;
using backend.demo.dotnet.Services;
using backend.demo.dotnet.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace backend.demo.dotnet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        // Lấy danh sách tất cả khách hàng GET: api/customer
        [HttpGet]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await _customerService.GetCustomersAllAsync();
            return Ok(customers);
        }

        // Lấy thông tin khách hàng theo ID GET: api/customer/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(Guid id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return Ok(customer);
        }

        // Thêm khách hàng mới POST: api/customer
        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] CreateCustomerDTO createCustomerDTO)
        {
            var result = await _customerService.AddCustomerAsync(createCustomerDTO);
            return CreatedAtAction(nameof(GetCustomerById), new { id = result.CustomerId  }, result);
        }

        // Cập nhật thông tin khách hàng PUT: api/customer/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(Guid id, [FromBody] CustomerDTO customer_Dto)
        {
            if (id != customer_Dto.CustomerId)
            {
                return BadRequest();
            }

            var result = await _customerService.UpdateCustomerAsync(customer_Dto);
            if (result > 0)
            {
                return NoContent();
            }
            return NotFound();
        }

        // Xóa khách hàng DELETE: api/customer/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(Guid id)
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            if (result > 0)
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}