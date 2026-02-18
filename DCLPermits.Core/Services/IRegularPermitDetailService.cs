using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IRegularPermitDetailService
    {
        Task<List<DCLData.RegularPermitDetailData>> GetAllAsync();
        Task<DCLData.RegularPermitDetailData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.RegularPermitDetailData detail);
        Task UpdateAsync(DCLData.RegularPermitDetailData detail);
        Task DeleteAsync(int id);
    }
}
