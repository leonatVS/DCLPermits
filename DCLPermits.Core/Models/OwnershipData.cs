using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class OwnershipData
    {
        private int vOwnKey = -1;
        private int vPropKey = -1;
        private int vCustKey = -1;
        private string vOwnerRoleType = "";
        private bool vMailTo = false;
        private DateTime vOwnStartDate = DateTime.MinValue;
        private DateTime vOwnEndDate = DateTime.MinValue;
        private string vOwnStatus = "";
        private bool vCommercialUseIndicator = false;
        private string vCommercialDescription = "";
        private bool vBuyDownIndicator = false;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = true;

        public OwnershipData() { InitOwnership(); }
        public OwnershipData(int key) { LoadData(key); }

        public void InitOwnership()
        {
            HasData = false;
            vOwnKey = -1;
            vPropKey = -1;
            vOwnerRoleType = "";
            vMailTo = false;
            vOwnStartDate = DateTime.MinValue;
            vOwnEndDate = DateTime.MinValue;
            vOwnStatus = "";
            vCommercialUseIndicator = false;
            vCommercialDescription = "";
            vBuyDownIndicator = false;
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public bool LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblOwnership WHERE OwnKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { InitOwnership(); return false; }
            reader.Read();
            vOwnKey = reader.GetInt32(reader.GetOrdinal("OwnKey"));
            vPropKey = reader.GetInt32(reader.GetOrdinal("PropKey"));
            vCustKey = reader.GetInt32(reader.GetOrdinal("CustKey"));
            vOwnStartDate = reader.GetOrdinal("OwnStartDate") >= 0 && !Convert.IsDBNull(reader["OwnStartDate"]) ? Convert.ToDateTime(reader["OwnStartDate"]) : DateTime.MinValue;
            vOwnEndDate = reader.GetOrdinal("OwnEndDate") >= 0 && !Convert.IsDBNull(reader["OwnEndDate"]) ? Convert.ToDateTime(reader["OwnEndDate"]) : DateTime.MinValue;
            vOwnerRoleType = reader["OwnerRoleType"].ToString();
            vMailTo = reader["MailTo"] != DBNull.Value && Convert.ToBoolean(reader["MailTo"]);
            vOwnStatus = reader["OwnStatus"].ToString();
            vCommercialUseIndicator = reader["CommercialUseIndicator"] != DBNull.Value && Convert.ToBoolean(reader["CommercialUseIndicator"]);
            vCommercialDescription = reader["CommercialDescription"].ToString().Trim();
            vBuyDownIndicator = reader["BuyDownIndicator"] != DBNull.Value && Convert.ToBoolean(reader["BuyDownIndicator"]);
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
            vCreateID = reader["CreateID"].ToString();
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            HasData = true;
            return true;
        }

        public bool LoadData(int intPropKey, int intCustKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblOwnership WHERE PropKey = @pkey AND CustKey = @ckey";
            cmd.Parameters.AddWithValue("@pkey", intPropKey);
            cmd.Parameters.AddWithValue("@ckey", intCustKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { InitOwnership(); return false; }
            reader.Read();
            vOwnKey = reader.GetInt32(reader.GetOrdinal("OwnKey"));
            vPropKey = reader.GetInt32(reader.GetOrdinal("PropKey"));
            vCustKey = reader.GetInt32(reader.GetOrdinal("CustKey"));
            vOwnStartDate = reader.GetOrdinal("OwnStartDate") >= 0 && !Convert.IsDBNull(reader["OwnStartDate"]) ? Convert.ToDateTime(reader["OwnStartDate"]) : DateTime.MinValue;
            vOwnEndDate = reader.GetOrdinal("OwnEndDate") >= 0 && !Convert.IsDBNull(reader["OwnEndDate"]) ? Convert.ToDateTime(reader["OwnEndDate"]) : DateTime.MinValue;
            vOwnerRoleType = reader["OwnerRoleType"].ToString();
            vMailTo = reader["MailTo"] != DBNull.Value && Convert.ToBoolean(reader["MailTo"]);
            vOwnStatus = reader["OwnStatus"].ToString();
            vCommercialUseIndicator = reader["CommercialUseIndicator"] != DBNull.Value && Convert.ToBoolean(reader["CommercialUseIndicator"]);
            vCommercialDescription = reader["CommercialDescription"].ToString().Trim();
            vBuyDownIndicator = reader["BuyDownIndicator"] != DBNull.Value && Convert.ToBoolean(reader["BuyDownIndicator"]);
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
            vCreateID = reader["CreateID"].ToString();
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            HasData = true;
            return true;
        }

        public void SaveRecord(int intKey) { OwnKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter("SELECT * FROM tblOwnership WHERE OwnKey = " + OwnKey, conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblOwnership");
            var row = ds.Tables["tblOwnership"].Rows[0];
            row["OwnKey"] = OwnKey;
            row["PropKey"] = PropKey;
            row["CustKey"] = CustKey;
            row["OwnerRoleType"] = string.IsNullOrEmpty(OwnerRoleType) ? "P" : OwnerRoleType;
            row["MailTo"] = MailTo;
            row["OwnStartDate"] = OwnStartDate;
            row["OwnEndDate"] = OwnEndDate;
            row["CommercialUseIndicator"] = CommercialUseIndicator;
            row["CommercialDescription"] = CommercialDescription;
            row["BuyDownIndicator"] = BuyDownIndicator;
            row["UserID"] = UserID;
            row["LastModified"] = LastModified;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            da.Update(ds, "tblOwnership");
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblOwnership (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            OwnKey = Convert.ToInt32(idObj);
            CreateDate = DateTime.Now;
            CreateID = DNRUtil.UserID ?? "";
            OwnStartDate = DateTime.Now;
            OwnEndDate = DateTime.MinValue;
            SaveRecord();
            return OwnKey;
        }

        public int OwnKey { get => vOwnKey; set => vOwnKey = value; }
        public int PropKey { get => vPropKey; set => vPropKey = value; }
        public int CustKey { get => vCustKey; set => vCustKey = value; }
        public DateTime OwnStartDate { get => vOwnStartDate; set => vOwnStartDate = value; }
        public DateTime OwnEndDate { get => vOwnEndDate; set => vOwnEndDate = value; }
        public string OwnStatus { get => vOwnStatus; set => vOwnStatus = value; }
        public bool CommercialUseIndicator { get => vCommercialUseIndicator; set => vCommercialUseIndicator = value; }
        public string CommercialDescription { get => vCommercialDescription; set => vCommercialDescription = DNRUtil.CleanUpString(value); }
        public bool BuyDownIndicator { get => vBuyDownIndicator; set => vBuyDownIndicator = value; }
        public string UserID { get => vUserID; set => vUserID = value; }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
        public string OwnerRoleType { get => vOwnerRoleType; set => vOwnerRoleType = value?.Substring(0, 1); }
        public bool MailTo { get => vMailTo; set => vMailTo = value; }
    }
}
