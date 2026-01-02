using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace backend.demo.dotnet.DTOs
{
    public class CustomerDTO
    {
        public Guid CustomerId { get; set; }
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerAddr { get; set; }
    }

    public class CreateCustomerDTO
    {
        public string? CustomerCode { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerAddr { get; set; }
    }
}