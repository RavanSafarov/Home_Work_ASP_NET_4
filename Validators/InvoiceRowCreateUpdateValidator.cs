using FluentValidation;
using Home_Work_3_ASPNET.DTO;

namespace Home_Work_3_ASPNET.Validators;

public class InvoiceRowCreateUpdateValidator : AbstractValidator<InvoiceRowCreateUpdateDto>
{
    public InvoiceRowCreateUpdateValidator()
    {
        RuleFor(ir => ir.Service).NotEmpty().WithMessage("Invoice Service is required").MinimumLength(4).WithMessage("Invoice Service must be at least 4 characters long");
        RuleFor(ir => ir.Quantity).NotEmpty().WithMessage("Invoice Quantity is required").GreaterThan(0).WithMessage("Invoice Quantity must be greater than 0");
        RuleFor(ir => ir.Rate).NotEmpty().WithMessage("Invoice Rate is required").GreaterThan(0).WithMessage("Invoice Rate must be greater than 0");
        RuleFor(ir => ir.InvoiceId).NotEmpty().WithMessage("InvoiceId is required").GreaterThan(0).WithMessage("InvoiceId must be greater than 0");
    }

}
