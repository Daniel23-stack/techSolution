using FluentValidation;
using TechSolutions.Domain.Interfaces;

namespace TechSolutions.Application.Customers.Commands.UpdateCustomer;

public class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    private readonly ICustomerRepository _customerRepository;

    public UpdateCustomerCommandValidator(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;

        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Customer Id is required.");

        RuleFor(x => x.Customer.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

        RuleFor(x => x.Customer.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(255).WithMessage("Email must not exceed 255 characters.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MustAsync(async (command, email, cancellationToken) => 
            {
                var existingCustomer = await _customerRepository.GetByEmailAsync(email, cancellationToken);
                return existingCustomer == null || existingCustomer.Id == command.Id;
            }).WithMessage("Email already exists.");

        RuleFor(x => x.Customer.Phone)
            .MaximumLength(20).WithMessage("Phone must not exceed 20 characters.");

        RuleFor(x => x.Customer.Address)
            .MaximumLength(500).WithMessage("Address must not exceed 500 characters.");

        RuleFor(x => x.Customer.Company)
            .MaximumLength(200).WithMessage("Company must not exceed 200 characters.");

        RuleFor(x => x.Customer.DateOfBirth)
            .LessThan(DateTime.UtcNow).WithMessage("Date of birth must be in the past.")
            .When(x => x.Customer.DateOfBirth.HasValue);
    }
}

