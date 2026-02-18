using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class InvoiceService : IInvoiceService
    {
        public Task<List<DCLData.InvoiceData>> GetAllAsync()
        {
            var list = new List<DCLData.InvoiceData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblInvoice ORDER BY InvoiceKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var i = new DCLData.InvoiceData();
                i.InvoiceKey = row.Field<int>("InvoiceKey");
                i.InvoiceNumber = row["InvoiceNumber"].ToString();
                list.Add(i);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.InvoiceData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblInvoice WHERE InvoiceKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.InvoiceData?>(null);
            var row = ds.Tables[0].Rows[0];
            var i = new DCLData.InvoiceData();
            i.InvoiceKey = row.Field<int>("InvoiceKey");
            i.InvoiceNumber = row["InvoiceNumber"].ToString();
            return Task.FromResult<DCLData.InvoiceData?>(i);
        }

        public Task<int> CreateAsync(DCLData.InvoiceData invoice)
        {
            var i = new DCLData.InvoiceData();
            i.InvoiceNumber = invoice.InvoiceNumber;
            var id = i.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.InvoiceData invoice)
        {
            var i = new DCLData.InvoiceData(invoice.InvoiceKey);
            i.InvoiceNumber = invoice.InvoiceNumber;
            i.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblInvoice WHERE InvoiceKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
