using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Invoice_DTOs;
using Home_Work_3_ASPNET.Models;

namespace Home_Work_3_ASPNET.Services.Interfaces;

public interface IInvoiceService
{
    Task<PagedResult<InvoiceReadDto>> GetPagedAsync(InvoiceQueryParams invoiceQueryParams);
    Task<InvoiceReadDto> CreateAsync(InvoiceCreateUpdateDto dto);
    Task<InvoiceReadDto?> UpdateAsync(int id, InvoiceCreateUpdateDto dto);
    Task<InvoiceReadDto?> ChangeStatusAsync(int id, Invoice.InvoiceStatus newStatus);
    Task<bool> DeleteAsync(int id); 
    Task<bool> ArchiveAsync(int id); 
    Task<InvoiceReadDto?> GetByIdAsync(int id);
    Task<IEnumerable<InvoiceReadDto>> GetAllAsync(bool includeArchived = false);
}
