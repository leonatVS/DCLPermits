using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface ISurveyService
    {
        Task<List<DCLData.SurveyData>> GetAllAsync();
        Task<DCLData.SurveyData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.SurveyData survey);
        Task UpdateAsync(DCLData.SurveyData survey);
        Task DeleteAsync(int id);
    }
}
