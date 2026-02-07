using Home_Work_3_ASPNET.DTO;

namespace Home_Work_3_ASPNET.Services.Interfaces;

public interface IInvoiceRowService
{
    Task<InvoiceRowReadDto?> CreateAsync(InvoiceRowCreateUpdateDto dto);
    Task<InvoiceRowReadDto?> UpdateAsync(int id, InvoiceRowCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
    Task<InvoiceRowReadDto?> GetByIdAsync(int id);
    Task<IEnumerable<InvoiceRowReadDto>> GetAllAsync();
}