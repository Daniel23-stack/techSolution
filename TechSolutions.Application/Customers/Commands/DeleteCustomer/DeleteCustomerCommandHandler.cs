using MediatR;
using TechSolutions.Application.Common.Exceptions;
using TechSolutions.Domain.Entities;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, bool>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ICacheService _cacheService;

    public DeleteCustomerCommandHandler(ICustomerRepository customerRepository, ICacheService cacheService)
    {
        _customerRepository = customerRepository;
        _cacheService = cacheService;
    }

    public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (customer == null)
        {
            throw new NotFoundException(nameof(Customer), request.Id);
        }

        await _customerRepository.DeleteAsync(customer, cancellationToken);
        
        // Invalidate cache
        await _cacheService.RemoveByPatternAsync("customers:*", cancellationToken);

        return true;
    }
}

