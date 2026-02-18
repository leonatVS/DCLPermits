using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IPaymentService
    {
        Task<List<DCLData.PaymentData>> GetAllAsync();
        Task<DCLData.PaymentData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.PaymentData payment);
        Task UpdateAsync(DCLData.PaymentData payment);
        Task DeleteAsync(int id);
    }
}
