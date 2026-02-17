using AutoMapper;
using Home_Work_3_ASPNET.Data;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Home_Work_3_ASPNET.Models.Invoice;

namespace Home_Work_3_ASPNET.Services;


public class InvoiceRowService : IInvoiceRowService
{
    private readonly InvoiceFlowDbContext _context;
    private readonly IMapper _mapper;

    public InvoiceRowService(InvoiceFlowDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<InvoiceRowReadDto?> CreateAsync(InvoiceRowCreateUpdateDto dto)
    {
        var invoice = await _context.Invoices
            .FirstOrDefaultAsync(i => i.Id == dto.InvoiceId);

        if (invoice is null)
        {
            return null;
        }    
        if (invoice.Status != InvoiceStatus.Created)
        {
            return null;
        }
        var invoiceRow = _mapper.Map<InvoiceRow>(dto);
        invoiceRow.Sum = dto.Quantity * dto.Rate;
        invoiceRow.InvoiceId = dto.InvoiceId;
        _context.InvoiceRows.Add(invoiceRow);
        await _context.SaveChangesAsync();

        invoice.TotalSum = await _context.InvoiceRows.Where(r => r.InvoiceId == invoice.Id).SumAsync(r => r.Sum);
        await _context.SaveChangesAsync();

        
        await _context.Entry(invoice).Collection(i => i.InvoiceRows).LoadAsync();
        return _mapper.Map<InvoiceRowReadDto>(invoiceRow);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var invoiceRow = await _context.InvoiceRows.FindAsync(id);
        if (invoiceRow is null)
        {
            return false;
        }

        _context.InvoiceRows.Remove(invoiceRow);
        await _context.SaveChangesAsync();

        var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == invoiceRow.InvoiceId);
        if (invoice != null)
        {
            invoice.TotalSum = await _context.InvoiceRows
                .Where(r => r.InvoiceId == invoice.Id)
                .SumAsync(r => r.Sum);
            await _context.SaveChangesAsync();
        }
        return true;
    }

    public async Task<IEnumerable<InvoiceRowReadDto>> GetAllAsync()
    {
        var invoiceRow = await _context.InvoiceRows.ToListAsync();
        return _mapper.Map<IEnumerable<InvoiceRowReadDto>>(invoiceRow);
    }

    public async Task<InvoiceRowReadDto?> GetByIdAsync(int id)
    {
        var invoiceRow = await _context.InvoiceRows.FirstOrDefaultAsync(r => r.Id == id);
        return _mapper.Map<InvoiceRowReadDto?>(invoiceRow);
    }

    public async Task<InvoiceRowReadDto?> UpdateAsync(int id, InvoiceRowCreateUpdateDto invoiceRowCreateUpdateDto)
    {
        var invoiceRow = await _context.InvoiceRows.FirstOrDefaultAsync(r => r.Id == id);
        if (invoiceRow is null)
        {
            return null;
        }
        var invoice = await _context.Invoices.FirstOrDefaultAsync(i => i.Id == invoiceRow.InvoiceId);
        if (invoice is null) 
        {
            return null;
        }
        if (invoice.Status != InvoiceStatus.Created)
        {
            return null;
        }
            
        _mapper.Map(invoiceRowCreateUpdateDto, invoiceRow);
        invoiceRow.Sum = invoiceRowCreateUpdateDto.Quantity * invoiceRowCreateUpdateDto.Rate;
        await _context.SaveChangesAsync();



        invoice.TotalSum = await _context.InvoiceRows.Where(r => r.InvoiceId == invoice.Id).SumAsync(r => r.Sum);

        await _context.SaveChangesAsync();

        return _mapper.Map<InvoiceRowReadDto>(invoiceRow);
    }
}
