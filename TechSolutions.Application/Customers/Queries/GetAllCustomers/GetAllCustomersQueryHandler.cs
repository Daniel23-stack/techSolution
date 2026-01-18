using AutoMapper;
using MediatR;
using TechSolutions.Application.Common.Models;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Queries.GetAllCustomers;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, PaginatedResult<CustomerDto>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public GetAllCustomersQueryHandler(
        ICustomerRepository customerRepository, 
        IMapper mapper,
        ICacheService cacheService)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<PaginatedResult<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"customers:page:{request.PageNumber}:size:{request.PageSize}:search:{request.SearchTerm ?? "all"}";
        
        var cachedResult = await _cacheService.GetAsync<PaginatedResult<CustomerDto>>(cacheKey, cancellationToken);
        if (cachedResult != null)
        {
            return cachedResult;
        }

        var (items, totalCount) = await _customerRepository.GetPagedAsync(
            request.PageNumber, 
            request.PageSize, 
            request.SearchTerm,
            cancellationToken);

        var customerDtos = _mapper.Map<IReadOnlyList<CustomerDto>>(items);
        
        var result = new PaginatedResult<CustomerDto>(customerDtos, totalCount, request.PageNumber, request.PageSize);
        
        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

        return result;
    }
}

