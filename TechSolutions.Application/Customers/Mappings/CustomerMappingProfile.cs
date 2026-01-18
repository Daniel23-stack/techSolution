using AutoMapper;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Domain.Entities;

namespace TechSolutions.Application.Customers.Mappings;

public class CustomerMappingProfile : Profile
{
    public CustomerMappingProfile()
    {
        CreateMap<Customer, CustomerDto>();
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();
    }
}

