using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IOwnershipService
    {
        Task<List<DCLData.OwnershipData>> GetAllAsync();
        Task<DCLData.OwnershipData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.OwnershipData ownership);
        Task UpdateAsync(DCLData.OwnershipData ownership);
        Task DeleteAsync(int id);
    }
}
