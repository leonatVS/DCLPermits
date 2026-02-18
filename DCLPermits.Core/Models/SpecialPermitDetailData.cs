using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class SpecialPermitDetailData
    {
        private int vSpecialPermitDetailKey = -1;
        private int vSpecialPermitKey = -1;
        private string vSpecialItemCode = "";
        private string vItemDescription = "";
        private int vFeeDue = 0;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public SpecialPermitDetailData() { Initialize(); }
        public SpecialPermitDetailData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vSpecialPermitDetailKey = -1;
            vSpecialPermitKey = -1;
            vFeeDue = 0;
            vSpecialItemCode = "";
            vItemDescription = "";
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblSpecialPermitDetail WHERE SpecialPermitDetailKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            SpecialPermitDetailKey = reader.GetInt32(reader.GetOrdinal("SpecialPermitDetailKey"));
            SpecialPermitKey = reader.GetOrdinal("SpecialPermitKey") >= 0 && !Convert.IsDBNull(reader["SpecialPermitKey"]) ? Convert.ToInt32(reader["SpecialPermitKey"]) : -1;
            SpecialItemCode = reader["SpecialItemCode"].ToString();
            ItemDescription = reader["ItemDescription"].ToString();
            FeeDue = reader.GetOrdinal("FeeDue") >= 0 && !Convert.IsDBNull(reader["FeeDue"]) ? Convert.ToInt32(reader["FeeDue"]) : 0;
            UserID = reader["UserID"].ToString();
            LastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            CreateID = reader["CreateID"].ToString();
            HasData = true;
        }

        public void SaveRecord(int intKey) { SpecialPermitDetailKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM tblSpecialPermitDetail WHERE SpecialPermitDetailKey = {SpecialPermitDetailKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblSpecialPermitDetail");
            var row = ds.Tables["tblSpecialPermitDetail"].Rows[0];
            row["SpecialPermitDetailKey"] = SpecialPermitDetailKey;
            row["SpecialPermitKey"] = SpecialPermitKey;
            row["SpecialItemCode"] = SpecialItemCode;
            row["ItemDescription"] = ItemDescription;
            row["FeeDue"] = FeeDue;
            row["UserID"] = DNRUtil.UserID;
            row["LastModified"] = DateTime.Now;
            row["CreateDate"] = CreateDate;
            row["CreateID"] = CreateID;
            da.Update(ds, "tblSpecialPermitDetail");
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblSpecialPermitDetail (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            SpecialPermitDetailKey = Convert.ToInt32(idObj);
            CreateDate = DateTime.Now;
            CreateID = DNRUtil.UserID ?? "";
            SaveRecord();
            return SpecialPermitDetailKey;
        }

        public int SpecialPermitDetailKey { get => vSpecialPermitDetailKey; set => vSpecialPermitDetailKey = value; }
        public int SpecialPermitKey { get => vSpecialPermitKey; set => vSpecialPermitKey = value; }
        public string SpecialItemCode { get => vSpecialItemCode; set => vSpecialItemCode = value?.Trim().Length > 1 ? value.Trim().Substring(0,1) : value?.Trim(); }
        public string ItemDescription { get => vItemDescription; set => vItemDescription = value?.Trim(); }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
        public int FeeDue { get => vFeeDue; set => vFeeDue = value; }
    }
}
