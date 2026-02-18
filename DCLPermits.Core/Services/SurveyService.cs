using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace DCLData.Services
{
    public class SurveyService : ISurveyService
    {
        public Task<List<DCLData.SurveyData>> GetAllAsync()
        {
            var list = new List<DCLData.SurveyData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblSurvey ORDER BY SurveyKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var s = new DCLData.SurveyData();
                s.SurveyKey = row.Field<int>("SurveyKey");
                s.SurveyYear = row.Field<int>("SurveyYear");
                list.Add(s);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.SurveyData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblSurvey WHERE SurveyKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.SurveyData?>(null);
            var row = ds.Tables[0].Rows[0];
            var s = new DCLData.SurveyData();
            s.SurveyKey = row.Field<int>("SurveyKey");
            s.SurveyYear = row.Field<int>("SurveyYear");
            return Task.FromResult<DCLData.SurveyData?>(s);
        }

        public Task<int> CreateAsync(DCLData.SurveyData survey)
        {
            var s = new DCLData.SurveyData();
            s.SurveyYear = survey.SurveyYear;
            var id = s.SaveNewRec();
            return Task.FromResult(id);
        }

        public Task UpdateAsync(DCLData.SurveyData survey)
        {
            var s = new DCLData.SurveyData(survey.SurveyKey);
            s.SurveyYear = survey.SurveyYear;
            s.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            DNRUtil.GetDataset($"DELETE FROM tblSurvey WHERE SurveyKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}
