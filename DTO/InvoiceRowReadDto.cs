using Home_Work_3_ASPNET.Models;

namespace Home_Work_3_ASPNET.DTO;

public class InvoiceRowReadDto
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string Service { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public decimal Sum { get; set; }
}
