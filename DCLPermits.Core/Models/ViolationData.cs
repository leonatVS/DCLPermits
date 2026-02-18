using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class ViolationData
    {
        private string TableName = "tblViolation";
        private string KeyName = "ViolationKey";
        private int vViolationKey = -1;
        private int vPermitKey = -1;
        private string vViolationCode = "";
        private string vViolationDescription = "";
        private DateTime vViolationDate = DateTime.MinValue;
        private DateTime vReviewDate = DateTime.MinValue;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;
        private int ObjKey { get => ViolationKey; set => ViolationKey = value; }

        public ViolationData() { Initialize(); }
        public ViolationData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vViolationKey = -1;
            vPermitKey = -1;
            vViolationCode = "";
            vViolationDescription = "";
            vViolationDate = DateTime.MinValue;
            vReviewDate = DateTime.MinValue;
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
            ViolationKey = reader.GetInt32(reader.GetOrdinal("ViolationKey"));
            PermitKey = reader.GetOrdinal("PermitKey") >= 0 && !Convert.IsDBNull(reader["PermitKey"]) ? Convert.ToInt32(reader["PermitKey"]) : -1;
            ViolationCode = reader["ViolationCode"].ToString();
            ViolationDescription = reader["ViolationDescription"].ToString();
            ViolationDate = reader.GetOrdinal("ViolationDate") >= 0 && !Convert.IsDBNull(reader["ViolationDate"]) ? Convert.ToDateTime(reader["ViolationDate"]) : DateTime.MinValue;
            ReviewDate = reader.GetOrdinal("ReviewDate") >= 0 && !Convert.IsDBNull(reader["ReviewDate"]) ? Convert.ToDateTime(reader["ReviewDate"]) : DateTime.MinValue;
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
            row["ViolationKey"] = ViolationKey;
            row["PermitKey"] = PermitKey;
            row["ViolationCode"] = ViolationCode;
            row["ViolationDescription"] = ViolationDescription;
            row["ViolationDate"] = ViolationDate;
            row["ReviewDate"] = ReviewDate;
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
            ViolationKey = Convert.ToInt32(idObj);
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return ObjKey;
        }

        public int ViolationKey { get => vViolationKey; set => vViolationKey = value; }
        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public string ViolationCode { get => vViolationCode; set => vViolationCode = value; }
        public string ViolationDescription { get => vViolationDescription; set => vViolationDescription = value; }
        public DateTime ViolationDate { get => vViolationDate; set => vViolationDate = value; }
        public DateTime ReviewDate { get => vReviewDate; set => vReviewDate = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
