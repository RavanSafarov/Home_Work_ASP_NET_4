using Home_Work_3_ASPNET.Models;

namespace Home_Work_3_ASPNET.DTO;

public class InvoiceReadDto
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public CustomerReadDto Customer { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset EndDate { get; set; }
    public List<InvoiceRowReadDto> Rows { get; set; } = new List<InvoiceRowReadDto>();
    public decimal TotalSum { get; set; }
    public string? Comment { get; set; }
    public DateTimeOffset CreatedAt { get; set; } 
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
    public Invoice.InvoiceStatus Status { get; set; }
}
