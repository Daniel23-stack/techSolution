using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechSolutions.Application.Common.Models;
using TechSolutions.Application.Customers.Commands.CreateCustomer;
using TechSolutions.Application.Customers.Commands.DeleteCustomer;
using TechSolutions.Application.Customers.Commands.UpdateCustomer;
using TechSolutions.Application.Customers.DTOs;
using TechSolutions.Application.Customers.Queries.GetAllCustomers;
using TechSolutions.Application.Customers.Queries.GetCustomerById;

namespace TechSolutions.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(IMediator mediator, ILogger<CustomersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PaginatedResult<CustomerDto>>> GetAll(
        [FromQuery] int pageNumber = 1, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string? searchTerm = null)
    {
        var query = new GetAllCustomersQuery(pageNumber, pageSize, searchTerm);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> GetById(Guid id)
    {
        var query = new GetCustomerByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create([FromBody] CreateCustomerDto dto)
    {
        var command = new CreateCustomerCommand(dto);
        var result = await _mediator.Send(command);
        
        _logger.LogInformation("Customer {CustomerId} created", result.Id);
        
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerDto>> Update(Guid id, [FromBody] UpdateCustomerDto dto)
    {
        var command = new UpdateCustomerCommand(id, dto);
        var result = await _mediator.Send(command);
        
        _logger.LogInformation("Customer {CustomerId} updated", id);
        
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var command = new DeleteCustomerCommand(id);
        await _mediator.Send(command);
        
        _logger.LogInformation("Customer {CustomerId} deleted", id);
        
        return NoContent();
    }
}

