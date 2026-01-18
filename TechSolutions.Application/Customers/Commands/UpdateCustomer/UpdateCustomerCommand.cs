using MediatR;
using TechSolutions.Application.Customers.DTOs;

namespace TechSolutions.Application.Customers.Commands.UpdateCustomer;

public record UpdateCustomerCommand(Guid Id, UpdateCustomerDto Customer) : IRequest<CustomerDto>;

