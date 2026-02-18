using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface ISpecialPermitDetailService
    {
        Task<List<DCLData.SpecialPermitDetailData>> GetAllAsync();
        Task<DCLData.SpecialPermitDetailData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.SpecialPermitDetailData detail);
        Task UpdateAsync(DCLData.SpecialPermitDetailData detail);
        Task DeleteAsync(int id);
    }
}
