using AutoMapper;
using MediatR;
using TechSolutions.Application.Common.Exceptions;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Domain.Entities;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Queries.GetCustomerById;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto?>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public GetCustomerByIdQueryHandler(
        ICustomerRepository customerRepository, 
        IMapper mapper,
        ICacheService cacheService)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<CustomerDto?> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"customers:{request.Id}";
        
        var cachedCustomer = await _cacheService.GetAsync<CustomerDto>(cacheKey, cancellationToken);
        if (cachedCustomer != null)
        {
            return cachedCustomer;
        }

        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (customer == null)
        {
            throw new NotFoundException(nameof(Customer), request.Id);
        }

        var customerDto = _mapper.Map<CustomerDto>(customer);
        
        await _cacheService.SetAsync(cacheKey, customerDto, TimeSpan.FromMinutes(5), cancellationToken);

        return customerDto;
    }
}

