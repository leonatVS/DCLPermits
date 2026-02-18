using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class RegularPermitDetailData
    {
        private int vRegularPermitDetailKey = -1;
        private int vRegularPermitKey = -1;
        private int vItemCount = 0;
        private string vRegularItemCode = "";
        private string vItemDescription = "";
        private int vUnitPrice = 0;
        private int vFeeDue = 0;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public RegularPermitDetailData() { Initialize(); }
        public RegularPermitDetailData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vRegularPermitDetailKey = -1;
            vRegularPermitKey = -1;
            vRegularItemCode = "";
            vItemCount = 0;
            vItemDescription = "";
            vUnitPrice = 0;
            vFeeDue = 0;
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblRegularPermitDetail WHERE RegularPermitDetailKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            RegularPermitDetailKey = reader.GetInt32(reader.GetOrdinal("RegularPermitDetailKey"));
            RegularPermitKey = reader.GetOrdinal("RegularPermitKey") >= 0 && !Convert.IsDBNull(reader["RegularPermitKey"]) ? Convert.ToInt32(reader["RegularPermitKey"]) : -1;
            ItemCount = reader.GetOrdinal("ItemCount") >= 0 && !Convert.IsDBNull(reader["ItemCount"]) ? Convert.ToInt32(reader["ItemCount"]) : 0;
            RegularItemCode = reader["RegularItemCode"].ToString();
            ItemDescription = reader["ItemDescription"].ToString();
            UnitPrice = reader.GetOrdinal("UnitPrice") >= 0 && !Convert.IsDBNull(reader["UnitPrice"]) ? Convert.ToInt32(reader["UnitPrice"]) : 0;
            FeeDue = reader.GetOrdinal("FeeDue") >= 0 && !Convert.IsDBNull(reader["FeeDue"]) ? Convert.ToInt32(reader["FeeDue"]) : 0;
            UserID = reader["UserID"].ToString();
            LastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            CreateID = reader["CreateID"].ToString();
            HasData = true;
        }

        public void SaveRecord(int intKey) { RegularPermitDetailKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM tblRegularPermitDetail WHERE RegularPermitDetailKey = {RegularPermitDetailKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblRegularPermitDetail");
            var row = ds.Tables["tblRegularPermitDetail"].Rows[0];
            row["RegularPermitDetailKey"] = RegularPermitDetailKey;
            row["RegularPermitKey"] = RegularPermitKey;
            row["ItemCount"] = ItemCount;
            row["RegularItemCode"] = RegularItemCode;
            row["ItemDescription"] = ItemDescription;
            row["UnitPrice"] = UnitPrice;
            row["FeeDue"] = FeeDue;
            row["UserID"] = DNRUtil.UserID;
            row["LastModified"] = DateTime.Now;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            da.Update(ds, "tblRegularPermitDetail");
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblRegularPermitDetail (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            RegularPermitDetailKey = Convert.ToInt32(idObj);
            CreateDate = DateTime.Now;
            CreateID = DNRUtil.UserID ?? "";
            SaveRecord();
            return RegularPermitDetailKey;
        }

        public int RegularPermitDetailKey { get => vRegularPermitDetailKey; set => vRegularPermitDetailKey = value; }
        public int RegularPermitKey { get => vRegularPermitKey; set => vRegularPermitKey = value; }
        public int ItemCount { get => vItemCount; set => vItemCount = value; }
        public string RegularItemCode { get => vRegularItemCode; set => vRegularItemCode = value?.Trim().Length > 1 ? value.Trim().Substring(0,1) : value?.Trim(); }
        public string ItemDescription { get => vItemDescription; set => vItemDescription = DNRUtil.CleanUpString(value); }
        public int UnitPrice { get => vUnitPrice; set => vUnitPrice = value; }
        public int FeeDue { get => vFeeDue; set => vFeeDue = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
