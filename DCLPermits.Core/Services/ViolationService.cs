using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class ViolationService : IViolationService
    {
        public Task<List<DCLData.ViolationData>> GetAllAsync()
        {
            var list = new List<DCLData.ViolationData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblViolation ORDER BY ViolationKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var v = new DCLData.ViolationData();
                v.ViolationKey = row.Field<int>("ViolationKey");
                v.ViolationCode = row["ViolationCode"].ToString();
                list.Add(v);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.ViolationData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblViolation WHERE ViolationKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.ViolationData?>(null);
            var row = ds.Tables[0].Rows[0];
            var v = new DCLData.ViolationData();
            v.ViolationKey = row.Field<int>("ViolationKey");
            v.ViolationCode = row["ViolationCode"].ToString();
            return Task.FromResult<DCLData.ViolationData?>(v);
        }

        public Task<int> CreateAsync(DCLData.ViolationData violation)
        {
            var v = new DCLData.ViolationData();
            v.ViolationCode = violation.ViolationCode;
            var id = v.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.ViolationData violation)
        {
            var v = new DCLData.ViolationData(violation.ViolationKey);
            v.ViolationCode = violation.ViolationCode;
            v.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblViolation WHERE ViolationKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
