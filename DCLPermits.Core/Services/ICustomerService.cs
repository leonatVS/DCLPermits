using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface ICustomerService
    {
        Task<List<DCLData.CustomerData>> GetAllAsync();
        Task<DCLData.CustomerData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.CustomerData customer);
        Task UpdateAsync(DCLData.CustomerData customer);
        Task DeleteAsync(int id);
    }
}