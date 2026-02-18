using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class SpecialPermitDetailService : ISpecialPermitDetailService
    {
        public Task<List<DCLData.SpecialPermitDetailData>> GetAllAsync()
        {
            var list = new List<DCLData.SpecialPermitDetailData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblSpecialPermitDetail ORDER BY SpecialPermitDetailKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var d = new DCLData.SpecialPermitDetailData();
                d.SpecialPermitDetailKey = row.Field<int>("SpecialPermitDetailKey");
                d.SpecialPermitKey = row.Field<int>("SpecialPermitKey");
                list.Add(d);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.SpecialPermitDetailData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblSpecialPermitDetail WHERE SpecialPermitDetailKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.SpecialPermitDetailData?>(null);
            var row = ds.Tables[0].Rows[0];
            var d = new DCLData.SpecialPermitDetailData();
            d.SpecialPermitDetailKey = row.Field<int>("SpecialPermitDetailKey");
            d.SpecialPermitKey = row.Field<int>("SpecialPermitKey");
            return Task.FromResult<DCLData.SpecialPermitDetailData?>(d);
        }

        public Task<int> CreateAsync(DCLData.SpecialPermitDetailData detail)
        {
            var d = new DCLData.SpecialPermitDetailData();
            d.SpecialPermitKey = detail.SpecialPermitKey;
            var id = d.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.SpecialPermitDetailData detail)
        {
            var d = new DCLData.SpecialPermitDetailData(detail.SpecialPermitDetailKey);
            d.SpecialPermitKey = detail.SpecialPermitKey;
            d.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblSpecialPermitDetail WHERE SpecialPermitDetailKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
