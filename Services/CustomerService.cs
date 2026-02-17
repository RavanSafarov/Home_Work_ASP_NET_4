using AutoMapper;
using Home_Work_3_ASPNET.Common;
using Home_Work_3_ASPNET.Data;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.DTO.Customer_DTOs;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using static Home_Work_3_ASPNET.Models.Invoice;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Home_Work_3_ASPNET.Services;

public class CustomerService : ICustomerService
{
    private readonly InvoiceFlowDbContext _context;
    private readonly IMapper _maper;
    public CustomerService(InvoiceFlowDbContext context, IMapper mapper)
    {
        _context = context;
        _maper = mapper;
    }
    public async Task<CustomerReadDto> CreateAsync(CustomerCreateUpdateDto customerCreateUpdate)
    {
        Customer customer = _maper.Map<Customer>(customerCreateUpdate);
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        await _context.Entry(customer).Collection(c => c.Invoices).LoadAsync();
        return _maper.Map<CustomerReadDto>(customer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await _context.Customers.Include(c => c.Invoices).FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null)
        {
            return false;
        }
        if (customer.Invoices.Any(i => i.Status != InvoiceStatus.Created))
        {
            return false;
        }
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<CustomerReadDto>> GetAllAsync()
    {
        var customers = await _context.Customers.Where(c => c.DeletedAt == null).Include(c => c.Invoices).ToListAsync();
        return _maper.Map<IEnumerable<CustomerReadDto>>(customers);
    }

    public async Task<CustomerReadDto> GetByIdAsync(int id)
    {
        var customer = await _context.Customers.Include(c => c.Invoices).FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null);
        return _maper.Map<CustomerReadDto>(customer);
    }

    public async Task<CustomerReadDto> UpdateAsync(int id, CustomerCreateUpdateDto customerCreateUpdate)
    {
        var updateCustomer = await _context.Customers.Include(c => c.Invoices).FirstOrDefaultAsync(c => c.Id == id);
        if (updateCustomer is null)
        {
            return null;
        }
        _maper.Map(customerCreateUpdate, updateCustomer);
        updateCustomer.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return _maper.Map<CustomerReadDto>(updateCustomer);
    }
    public async Task<bool> ArchiveAsync(int id)
    {
        var customer = await _context.Customers
            .Include(c => c.Invoices)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null)
        {
            return false;
        }
           

        customer.DeletedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<PagedResult<CustomerReadDto>> GetPagedAsync(CustomerQueryParams customerQueryParams)
    {
        
        var query = _context.Customers.Include(c => c.Invoices).AsQueryable();
        if(customerQueryParams.IncludeArchived != true)
        {
            query = query.Where(c => c.DeletedAt == null);
        }
        if (!string.IsNullOrWhiteSpace(customerQueryParams.SearchByName))
        {
            var searchTerm = customerQueryParams.SearchByName.ToLower();
            query = query.Where(t => t.Name.ToLower().Contains(searchTerm));
        }
        if (!string.IsNullOrWhiteSpace(customerQueryParams.Sort))
        {
            var isAsc = customerQueryParams.SortDirection?.ToLower() == "asc";
            query = customerQueryParams.Sort.ToLower() switch
            {
                "name" => isAsc ? query.OrderBy(c => c.Name) : query.OrderByDescending(c => c.Name),
                "createdAt" => isAsc ? query.OrderBy(c => c.CreatedAt) : query.OrderByDescending(c => c.CreatedAt),
                "address" => isAsc ? query.OrderBy(c => c.Address) : query.OrderByDescending(c => c.Address),
                "email" => isAsc ? query.OrderBy(c => c.Email) : query.OrderByDescending(c => c.Email),
                "phoneNumber" => isAsc ? query.OrderBy(c => c.PhoneNumber) : query.OrderByDescending(c => c.PhoneNumber),
                "updatedAt" => isAsc ? query.OrderBy(c => c.UpdatedAt) : query.OrderByDescending(c => c.UpdatedAt),
                "deletedAt" => isAsc ? query.OrderBy(c => c.DeletedAt) : query.OrderByDescending(c => c.DeletedAt),
                _ => query
            };
        }
        else
        {
            query = query.OrderBy(c => c.Id);
        }
        var totalCount = await query.CountAsync();
        var customers = await query.Skip((customerQueryParams.Page - 1) * customerQueryParams.PageSize).Take(customerQueryParams.PageSize).ToListAsync();

        var dtoItems = _maper.Map<IEnumerable<CustomerReadDto>>(customers);
        return PagedResult<CustomerReadDto>.Create(dtoItems, customerQueryParams.Page, customerQueryParams.PageSize, totalCount);
    }
}
