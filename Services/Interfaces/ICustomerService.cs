using Home_Work_3_ASPNET.DTO;


namespace Home_Work_3_ASPNET.Services.Interfaces;

public interface ICustomerService
{
    Task<CustomerReadDto> CreateAsync(CustomerCreateUpdateDto customerCreateUpdate);
    Task<bool> DeleteAsync(int id);
    Task<IEnumerable<CustomerReadDto>> GetAllAsync();
    Task<CustomerReadDto> GetByIdAsync(int id);
    Task<CustomerReadDto?> UpdateAsync(int id, CustomerCreateUpdateDto customerCreateUpdate);
    Task<bool> ArchiveAsync(int id);
}
