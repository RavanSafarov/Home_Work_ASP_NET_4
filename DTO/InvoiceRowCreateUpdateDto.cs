namespace Home_Work_3_ASPNET.DTO;

public class InvoiceRowCreateUpdateDto
{
    public string Service { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal Rate { get; set; }
    public int InvoiceId { get; set; }
}
