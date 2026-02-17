using AutoMapper;
using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.Data;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Customer_DTOs;
using Home_Work_3_ASPNET.DTO.Invoice_DTOs;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Home_Work_3_ASPNET.Models.Invoice;

namespace Home_Work_3_ASPNET.Services;

public class InvoiceService : IInvoiceService
{
    private readonly InvoiceFlowDbContext _context;
    private readonly IMapper _maper;
    public InvoiceService(InvoiceFlowDbContext context, IMapper maper)
    {
        _context = context;
        _maper = maper;
    }
    public async Task<bool> ArchiveAsync(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice is null)
        {
            return false;
        }
        invoice.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<InvoiceReadDto?> ChangeStatusAsync(int id, InvoiceStatus newStatus)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.InvoiceRows)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice is null)
        {
            return null;
        }
        if (invoice.Status != InvoiceStatus.Created)
        {
            return null;
        }
        invoice.Status = newStatus;

        await _context.SaveChangesAsync();

        return _maper.Map<InvoiceReadDto>(invoice);
    }

    public async Task<InvoiceReadDto> CreateAsync(InvoiceCreateUpdateDto dto)
    {
        
        var invoice = _maper.Map<Invoice>(dto);
        invoice.TotalSum = 0;

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync(); 

        
        if (dto.Rows != null && dto.Rows.Any())
        {
            var invoiceRows = dto.Rows.Select(r =>
            {
                var row = _maper.Map<InvoiceRow>(r);
                row.InvoiceId = invoice.Id;
                row.Sum = r.Quantity * r.Rate;
                return row;
            }).ToList();

            _context.InvoiceRows.AddRange(invoiceRows);

            
            invoice.TotalSum = invoiceRows.Sum(r => r.Sum);

            await _context.SaveChangesAsync();
        }

        
        await _context.Entry(invoice)
            .Reference(i => i.Customer)
            .LoadAsync();

        await _context.Entry(invoice)
            .Collection(i => i.InvoiceRows)
            .LoadAsync();

        return _maper.Map<InvoiceReadDto>(invoice);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice is null) 
        {
            return false;
        }
        if (invoice.Status != InvoiceStatus.Created)
        {
            return false;
        }
        _context.Invoices.Remove(invoice);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<IEnumerable<InvoiceReadDto>> GetAllAsync(bool includeArchived)
    {
        var query = _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.InvoiceRows)
            .AsQueryable();

        if (!includeArchived)
        {
            query = query.Where(i =>
                i.DeletedAt == null &&
                i.Customer != null &&
                i.Customer.DeletedAt == null
            );
        }

        var invoices = await query.ToListAsync();
        return _maper.Map<IEnumerable<InvoiceReadDto>>(invoices);
    }

    public async Task<InvoiceReadDto?> GetByIdAsync(int id)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.InvoiceRows) 
            .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);

        return _maper.Map<InvoiceReadDto>(invoice);
    }

    public async Task<PagedResult<InvoiceReadDto>> GetPagedAsync(InvoiceQueryParams invoiceQueryParams)
    {
        var query = _context.Invoices.Include(i => i.Customer).Include(i => i.InvoiceRows).AsQueryable();
        if (!string.IsNullOrWhiteSpace(invoiceQueryParams.Sort))
        {
            var isAsc = invoiceQueryParams.SortDirection?.ToLower() == "asc";
            query = invoiceQueryParams.Sort.ToLower() switch
            {
                "createdat" => isAsc ? query.OrderBy(i => i.CreatedAt) : query.OrderByDescending(i => i.CreatedAt),
                "updatedAt" => isAsc ? query.OrderBy(i => i.UpdatedAt) : query.OrderByDescending(i => i.UpdatedAt),
                "deletedAt" => isAsc ? query.OrderBy(i => i.DeletedAt) : query.OrderByDescending(i => i.DeletedAt),
                "startDate" => isAsc ? query.OrderBy(i => i.StartDate) : query.OrderByDescending(i => i.StartDate),
                "endDate" => isAsc ? query.OrderBy(i => i.EndDate) : query.OrderByDescending(i => i.EndDate),
                "status" => isAsc ? query.OrderBy(i => i.Status) : query.OrderByDescending(i => i.Status),
                _ => query
            };
        }
        else
        {
            query = query.OrderBy(i => i.CustomerId);
        }
        var totalCount = await query.CountAsync();
        var invoices = await query.Skip((invoiceQueryParams.Page - 1) * invoiceQueryParams.PageSize).Take(invoiceQueryParams.PageSize).ToListAsync();
        var dtoItems = _maper.Map<IEnumerable<InvoiceReadDto>>(invoices);
        return PagedResult<InvoiceReadDto>.Create(dtoItems, invoiceQueryParams.Page, invoiceQueryParams.PageSize, totalCount);
    }

    public async Task<InvoiceReadDto?> UpdateAsync(int id, InvoiceCreateUpdateDto dto)
    {
        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .Include(i => i.InvoiceRows)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (invoice is null)
        {
            return null;
        }
        if (invoice.Status != InvoiceStatus.Created)
        {
            return null;
        }

        _maper.Map(dto, invoice);
        invoice.UpdatedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return _maper.Map<InvoiceReadDto>(invoice);
    }
}
