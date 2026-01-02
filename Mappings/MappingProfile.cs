using AutoMapper;
using backend.demo.dotnet.DTOs;
using backend.demo.dotnet.Entities;

namespace backend.demo.dotnet.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Customer, CustomerDTO>();
            CreateMap<CustomerDTO, Customer>();
            CreateMap<CreateCustomerDTO, Customer>();
        }
    }
}
