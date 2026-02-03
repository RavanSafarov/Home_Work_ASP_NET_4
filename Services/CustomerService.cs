using AutoMapper;
using Home_Work_3_ASPNET.Data;
using Home_Work_3_ASPNET.DTO;
using Home_Work_3_ASPNET.Models;
using Home_Work_3_ASPNET.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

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
        var customer = await _context.Customers.FindAsync(id);
        if(customer is null)
        {
            return false;
        }
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CustomerReadDto>> GetAllAsync()
    {
        var customers = await _context.Customers.Include(c => c.Invoices).ToListAsync();
        return _maper.Map<IEnumerable<CustomerReadDto>>(customers);
    }

    public async Task<CustomerReadDto> GetByIdAsync(int id)
    {
        var customer = await _context.Customers.Include(c => c.Invoices).FirstOrDefaultAsync(c => c.Id == id);
        return _maper.Map<CustomerReadDto>(customer);
    }

    public async Task<CustomerCreateUpdateDto> UpdateAsync(int id, CustomerCreateUpdateDto customerCreateUpdate)
    {
        var updateCustomer = await _context.Customers.Include(c => c.Invoices).FirstOrDefaultAsync(c => c.Id == id);

        if(updateCustomer is null)
        {
            return null;
        }
        _maper.Map(customerCreateUpdate, updateCustomer);
        await _context.SaveChangesAsync();
        return _maper.Map<CustomerCreateUpdateDto>(updateCustomer);
    }
}
