using FluentValidation;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Customer_DTOs;

namespace Home_Work_3_ASPNET.Validators;

public class CustomerQueryParamsValidator : AbstractValidator<CustomerQueryParams>
{
    public CustomerQueryParamsValidator()
    {
        RuleFor(c => c.Page).GreaterThan(0).WithMessage("Page must be greater than 0");
        RuleFor(c => c.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0").LessThanOrEqualTo(100).WithMessage("PageSize must not exceed 100");
        RuleFor(c => c.SearchByName).MinimumLength(2).When(c => !string.IsNullOrWhiteSpace(c.SearchByName)).WithMessage("SearchByName must be at least 2 characters long");
        RuleFor(c => c.SortDirection).Must(sd => string.IsNullOrWhiteSpace(sd)|| sd.ToLower() == "asc" || sd.ToLower() == "desc").WithMessage("SortDirection must be 'asc' or 'desc'");
        RuleFor(c => c.Sort).Must(s => string.IsNullOrWhiteSpace(s)|| s.ToLower() == "name"|| s.ToLower() == "createdat").WithMessage("Sort must be 'name' or 'createdAt'");
    }
   
}
