using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class OwnershipService : IOwnershipService
    {
        public Task<List<DCLData.OwnershipData>> GetAllAsync()
        {
            var list = new List<DCLData.OwnershipData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblOwnership ORDER BY OwnKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var o = new DCLData.OwnershipData();
                o.OwnKey = row.Field<int>("OwnKey");
                list.Add(o);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.OwnershipData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblOwnership WHERE OwnKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.OwnershipData?>(null);
            var row = ds.Tables[0].Rows[0];
            var o = new DCLData.OwnershipData();
            o.OwnKey = row.Field<int>("OwnKey");
            return Task.FromResult<DCLData.OwnershipData?>(o);
        }

        public Task<int> CreateAsync(DCLData.OwnershipData ownership)
        {
            var o = new DCLData.OwnershipData();
            o.PropKey = ownership.PropKey;
            var id = o.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.OwnershipData ownership)
        {
            var o = new DCLData.OwnershipData(ownership.OwnKey);
            o.PropKey = ownership.PropKey;
            o.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblOwnership WHERE OwnKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
