using AutoMapper;
using Home_Work_3_ASPNET.Data;
using Home_Work_3_ASPNET.DTO;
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
