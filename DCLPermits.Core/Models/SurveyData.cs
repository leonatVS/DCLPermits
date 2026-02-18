using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class SurveyData
    {
        private string TableName = "tblSurvey";
        private string KeyName = "SurveyKey";
        private int vSurveyKey = -1;
        private int vSurveyYear = 0;
        private int vPermitKey = -1;
        private string vSurveyItem = "";
        private int vItemCount = 0;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;
        private int ObjKey { get => SurveyKey; set => SurveyKey = value; }

        public SurveyData() { Initialize(); }
        public SurveyData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vSurveyKey = -1;
            vSurveyYear = 0;
            vPermitKey = -1;
            vSurveyItem = "";
            vItemCount = 0;
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public bool LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {TableName} WHERE {KeyName} = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return false; }
            reader.Read();
            SurveyKey = reader.GetInt32(reader.GetOrdinal("SurveyKey"));
            SurveyYear = reader.GetOrdinal("SurveyYear") >= 0 && !Convert.IsDBNull(reader["SurveyYear"]) ? Convert.ToInt32(reader["SurveyYear"]) : 0;
            PermitKey = reader.GetOrdinal("PermitKey") >= 0 && !Convert.IsDBNull(reader["PermitKey"]) ? Convert.ToInt32(reader["PermitKey"]) : -1;
            SurveyItem = reader["SurveyItem"].ToString();
            ItemCount = reader.GetOrdinal("ItemCount") >= 0 && !Convert.IsDBNull(reader["ItemCount"]) ? Convert.ToInt32(reader["ItemCount"]) : 0;
            UserID = reader["UserID"].ToString();
            LastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateID = reader["CreateID"].ToString();
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            HasData = true;
            return HasData;
        }

        public void SaveRecord(int intKey) { ObjKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM {TableName} WHERE {KeyName} = {ObjKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, TableName);
            var row = ds.Tables[TableName].Rows[0];
            row["SurveyKey"] = SurveyKey;
            row["SurveyYear"] = SurveyYear;
            row["PermitKey"] = PermitKey;
            row["SurveyItem"] = SurveyItem;
            row["ItemCount"] = ItemCount;
            row["UserID"] = UserID;
            row["LastModified"] = LastModified;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            da.Update(ds, TableName);
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO {TableName} (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            SurveyKey = Convert.ToInt32(idObj);
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return ObjKey;
        }

        public int SurveyKey { get => vSurveyKey; set => vSurveyKey = value; }
        public int SurveyYear { get => vSurveyYear; set => vSurveyYear = value; }
        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public string SurveyItem { get => vSurveyItem; set => vSurveyItem = value; }
        public int ItemCount { get => vItemCount; set => vItemCount = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
