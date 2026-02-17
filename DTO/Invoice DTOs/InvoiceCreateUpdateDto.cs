using Home_Work_3_ASPNET.Models;

namespace Home_Work_3_ASPNET.DTO;

public class InvoiceCreateUpdateDto
{
    public int CustomerId { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public string? Comment { get; set; }
    public List<InvoiceRowCreateUpdateDto> Rows { get; set; } = new();
}
