using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class PermitService : IPermitService
    {
        public Task<List<DCLData.PermitData>> GetAllAsync()
        {
            var list = new List<DCLData.PermitData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblPermit ORDER BY PermitKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var p = new DCLData.PermitData();
                p.PermitKey = row.Field<int>("PermitKey");
                p.DockID = row["DockID"].ToString();
                list.Add(p);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.PermitData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblPermit WHERE PermitKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.PermitData?>(null);
            var row = ds.Tables[0].Rows[0];
            var p = new DCLData.PermitData();
            p.PermitKey = row.Field<int>("PermitKey");
            p.DockID = row["DockID"].ToString();
            return Task.FromResult<DCLData.PermitData?>(p);
        }

        public Task<int> CreateAsync(DCLData.PermitData permit)
        {
            var p = new DCLData.PermitData();
            p.DockID = permit.DockID;
            var id = p.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.PermitData permit)
        {
            var p = new DCLData.PermitData(permit.PermitKey);
            p.DockID = permit.DockID;
            p.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            // simple delete via SQL
            DNRUtil.GetDataset($"DELETE FROM tblPermit WHERE PermitKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
