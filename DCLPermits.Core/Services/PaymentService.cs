using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class PaymentService : IPaymentService
    {
        public Task<List<DCLData.PaymentData>> GetAllAsync()
        {
            var list = new List<DCLData.PaymentData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblPayment ORDER BY PaymentKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var p = new DCLData.PaymentData();
                p.PaymentKey = row.Field<int>("PaymentKey");
                p.AmountPaid = row.Field<int>("AmountPaid");
                list.Add(p);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.PaymentData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblPayment WHERE PaymentKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.PaymentData?>(null);
            var row = ds.Tables[0].Rows[0];
            var p = new DCLData.PaymentData();
            p.PaymentKey = row.Field<int>("PaymentKey");
            p.AmountPaid = row.Field<int>("AmountPaid");
            return Task.FromResult<DCLData.PaymentData?>(p);
        }

        public Task<int> CreateAsync(DCLData.PaymentData payment)
        {
            var p = new DCLData.PaymentData();
            p.AmountPaid = payment.AmountPaid;
            var id = p.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.PaymentData payment)
        {
            var p = new DCLData.PaymentData(payment.PaymentKey);
            p.AmountPaid = payment.AmountPaid;
            p.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblPayment WHERE PaymentKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
