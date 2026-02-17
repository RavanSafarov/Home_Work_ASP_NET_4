using FluentValidation;
using Home_Work_3_ASPNET.DTO;

namespace Home_Work_3_ASPNET.Validators;

public class CustomerCreateUpdateValidator : AbstractValidator<CustomerCreateUpdateDto>
{
    public CustomerCreateUpdateValidator()
    {
        
       RuleFor(c => c.Name).NotEmpty().WithMessage("Customer Name is required").MinimumLength(4).WithMessage("Customer Name must be at least 4 characters long");
       RuleFor(c => c.Address).NotEmpty().WithMessage("Customer Address is required").MinimumLength(5).WithMessage("Customer Address must be at least 5 characters long");
       RuleFor(c => c.Email).NotEmpty().WithMessage("Customer Email is required").MinimumLength(4).WithMessage("Customer Email must be at least 4 characters long");
       RuleFor(c => c.PhoneNumber).NotEmpty().WithMessage("Customer Phone Number is required").MinimumLength(7).WithMessage("Customer Phone Number must be at least 7 characters long");
    }
}
