using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class RegularPermitDetailService : IRegularPermitDetailService
    {
        public Task<List<DCLData.RegularPermitDetailData>> GetAllAsync()
        {
            var list = new List<DCLData.RegularPermitDetailData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblRegularPermitDetail ORDER BY RegularPermitDetailKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var d = new DCLData.RegularPermitDetailData();
                d.RegularPermitDetailKey = row.Field<int>("RegularPermitDetailKey");
                d.RegularPermitKey = row.Field<int>("RegularPermitKey");
                list.Add(d);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.RegularPermitDetailData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblRegularPermitDetail WHERE RegularPermitDetailKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.RegularPermitDetailData?>(null);
            var row = ds.Tables[0].Rows[0];
            var d = new DCLData.RegularPermitDetailData();
            d.RegularPermitDetailKey = row.Field<int>("RegularPermitDetailKey");
            d.RegularPermitKey = row.Field<int>("RegularPermitKey");
            return Task.FromResult<DCLData.RegularPermitDetailData?>(d);
        }

        public Task<int> CreateAsync(DCLData.RegularPermitDetailData detail)
        {
            var d = new DCLData.RegularPermitDetailData();
            d.RegularPermitKey = detail.RegularPermitKey;
            var id = d.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.RegularPermitDetailData detail)
        {
            var d = new DCLData.RegularPermitDetailData(detail.RegularPermitDetailKey);
            d.RegularPermitKey = detail.RegularPermitKey;
            d.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblRegularPermitDetail WHERE RegularPermitDetailKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
