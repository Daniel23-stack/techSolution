using MediatR;
using TechSolutions.Application.Customers.DTOs;

namespace TechSolutions.Application.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(CreateCustomerDto Customer) : IRequest<CustomerDto>;

