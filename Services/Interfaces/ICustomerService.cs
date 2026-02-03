using Home_Work_3_ASPNET.DTO;
using System.Numerics;

namespace Home_Work_3_ASPNET.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerReadDto> CreateAsync(CustomerCreateUpdateDto customerCreateUpdate);
    Task<bool> DeleteAsync(int  id);
    Task<IEnumerable<CustomerReadDto>> GetAllAsync();
    Task<CustomerReadDto> GetByIdAsync(int id);
    Task<CustomerCreateUpdateDto> UpdateAsync(int id,  CustomerCreateUpdateDto customerCreateUpdate);
}
