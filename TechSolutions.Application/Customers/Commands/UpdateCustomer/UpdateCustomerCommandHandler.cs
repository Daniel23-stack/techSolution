using AutoMapper;
using MediatR;
using TechSolutions.Application.Common.Exceptions;
using TechSolutions.Application.Common.Interfaces;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Domain.Entities;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Commands.UpdateCustomer;

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, CustomerDto>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUserService;
    private readonly ICacheService _cacheService;

    public UpdateCustomerCommandHandler(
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

    public async Task<CustomerDto> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (customer == null)
        {
            throw new NotFoundException(nameof(Customer), request.Id);
        }

        customer.Update(
            request.Customer.Name,
            request.Customer.Email,
            request.Customer.Phone,
            request.Customer.Address,
            request.Customer.DateOfBirth,
            request.Customer.Company,
            request.Customer.Notes,
            request.Customer.Status,
            _currentUserService.UserId ?? string.Empty
        );

        await _customerRepository.UpdateAsync(customer, cancellationToken);
        
        // Invalidate cache
        await _cacheService.RemoveByPatternAsync("customers:*", cancellationToken);

        return _mapper.Map<CustomerDto>(customer);
    }
}

