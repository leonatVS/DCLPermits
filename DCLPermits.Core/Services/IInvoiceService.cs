using System.Collections.Generic;
using System.Threading.Tasks;

namespace DCLData.Services
{
    public interface IInvoiceService
    {
        Task<List<DCLData.InvoiceData>> GetAllAsync();
        Task<DCLData.InvoiceData?> GetByIdAsync(int id);
        Task<int> CreateAsync(DCLData.InvoiceData invoice);
        Task UpdateAsync(DCLData.InvoiceData invoice);
        Task DeleteAsync(int id);
    }
}
