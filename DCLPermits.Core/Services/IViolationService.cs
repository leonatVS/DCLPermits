using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IViolationService
    {
        Task<List<DCLData.ViolationData>> GetAllAsync();
        Task<DCLData.ViolationData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.ViolationData violation);
        Task UpdateAsync(DCLData.ViolationData violation);
        Task DeleteAsync(int id);
    }
}
