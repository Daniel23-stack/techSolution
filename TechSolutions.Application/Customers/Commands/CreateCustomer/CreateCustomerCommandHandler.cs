using AutoMapper;
using MediatR;
using TechSolutions.Application.Common.Interfaces;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Domain.Entities;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public CreateCustomerCommandHandler(
        ICustomerRepository customerRepository,
        IMapper mapper,
        ICurrentUserService currentUserService,
        ICacheService cacheService)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<CustomerDto> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = request.Customer.Name,
            Email = request.Customer.Email,
            Phone = request.Customer.Phone,
            Address = request.Customer.Address,
            DateOfBirth = request.Customer.DateOfBirth,
            Company = request.Customer.Company,
            Notes = request.Customer.Notes,
            Status = request.Customer.Status,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUserService.UserId
        };

        await _customerRepository.AddAsync(customer, cancellationToken);
        
        // Invalidate cache
        await _cacheService.RemoveByPatternAsync("customers:*", cancellationToken);

        return _mapper.Map<CustomerDto>(customer);
    }
}

