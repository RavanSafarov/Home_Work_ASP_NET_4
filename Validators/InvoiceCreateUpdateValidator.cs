using FluentValidation;
using Home_Work_3_ASPNET.DTO;

namespace Home_Work_3_ASPNET.Validators;

public class InvoiceCreateUpdateValidator : AbstractValidator<InvoiceCreateUpdateDto>
{
    public InvoiceCreateUpdateValidator()
    {
        RuleFor(i => i.CustomerId).NotEmpty().WithMessage("CustomerId is required").GreaterThan(0).WithMessage("CustomerId must be greater than 0");
        RuleFor(i => i.StartDate).NotEmpty().WithMessage("Invoice Start Date is required");
        RuleFor(i => i.EndDate).NotEmpty().WithMessage("Invoice Ende Date is required");
        RuleFor(i => i.Comment).NotEmpty().WithMessage("Invoice Comment is required").MinimumLength(5).WithMessage("Invoice Comment must be at least 5 characters long");
        RuleFor(i => i.Rows).NotEmpty().WithMessage("Invoice must contain at least one row");
    }
    
}
