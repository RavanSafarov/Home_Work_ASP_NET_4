using FluentValidation;
using Home_Work_3_ASPNET.DTO.Customer_DTOs;
using Home_Work_3_ASPNET.DTO.Invoice_DTOs;

namespace Home_Work_3_ASPNET.Validators;

public class InvoiceQueryParamsValidator : AbstractValidator<InvoiceQueryParams>
{
    public InvoiceQueryParamsValidator()
    {
        RuleFor(c => c.Page).GreaterThan(0).WithMessage("Page must be greater than 0");
        RuleFor(c => c.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0").LessThanOrEqualTo(100).WithMessage("PageSize must not exceed 100");
        RuleFor(c => c.Sort).Must(s => string.IsNullOrWhiteSpace(s) ||s.ToLower() == "startdate" || s.ToLower() == "enddate" || s.ToLower() == "createdat").WithMessage("Sort must be 'startDate', 'endDate' or 'createdAt'");
        RuleFor(c => c.SortDirection).Must(sd => string.IsNullOrWhiteSpace(sd) ||sd.ToLower() == "asc" ||sd.ToLower() == "desc").WithMessage("SortDirection must be 'asc' or 'desc'");
        RuleFor(c => c.CustomerId).GreaterThan(0).When(c => c.CustomerId.HasValue).WithMessage("CustomerId must be greater than 0");
        RuleFor(c => c).Must(c => c.StartDateFrom == default ||c.StartDateTo == default ||c.StartDateFrom <= c.StartDateTo).WithMessage("StartDateFrom must be earlier than or equal to StartDateTo");
    }
}
