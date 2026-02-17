namespace Home_Work_3_ASPNET.DTO.Customer_DTOs;

public class CustomerQueryParams
{
    public int Page { get; set; } 
    public int PageSize { get; set; } 
    public string? Sort { get; set; }
    public string? SortDirection { get; set; }
    public string? SearchByName { get; set; }
    public bool? IncludeArchived { get; set; }

}
