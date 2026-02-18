using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IPermitService
    {
        Task<List<DCLData.PermitData>> GetAllAsync();
        Task<DCLData.PermitData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.PermitData permit);
        Task UpdateAsync(DCLData.PermitData permit);
        Task DeleteAsync(int id);
    }
}
