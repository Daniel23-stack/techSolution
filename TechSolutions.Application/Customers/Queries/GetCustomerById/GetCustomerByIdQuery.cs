using MediatR;
using TechSolutions.Application.Customers.DTOs;

namespace TechSolutions.Application.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(Guid Id) : IRequest<CustomerDto?>;

