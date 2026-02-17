namespace Home_Work_3_ASPNET.DTO.Invoice_DTOs;

public class InvoiceQueryParams
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public string? Sort { get; set; }
    public string? SortDirection { get; set; }
    public DateTimeOffset? StartDateFrom { get; set; }
    public DateTimeOffset? StartDateTo { get; set; }
    public int? CustomerId { get; set; }

    
}
