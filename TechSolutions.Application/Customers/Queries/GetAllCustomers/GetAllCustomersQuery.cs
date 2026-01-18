using MediatR;
using TechSolutions.Application.Common.Models;
using TechSolutions.Application.Customers.DTOs;

namespace TechSolutions.Application.Customers.Queries.GetAllCustomers;

public record GetAllCustomersQuery(int PageNumber = 1, int PageSize = 10, string? SearchTerm = null) 
    : IRequest<PaginatedResult<CustomerDto>>;

