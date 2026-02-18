using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class SpecialPermitData
    {
        private int vSpecialPermitKey = -1;
        private string vSpecialPermitNumber = "";
        private DateTime vDateIssued = DateTime.MinValue;
        private DateTime vDateExpires = DateTime.MinValue;
        private int vPermitKey = -1;
        private bool vBelow2462Indicator = false;
        private bool vExclusiveIndicator = false;
        private bool vZoningIndicator = false;
        private string vDescription = "";
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public SpecialPermitData() { Initialize(); }
        public SpecialPermitData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vSpecialPermitKey = -1;
            vSpecialPermitNumber = "";
            vDateIssued = DateTime.MinValue;
            vDateExpires = DateTime.MinValue;
            vPermitKey = -1;
            vBelow2462Indicator = false;
            vExclusiveIndicator = false;
            vZoningIndicator = false;
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
            vDescription = "";
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblSpecialPermit WHERE SpecialPermitKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            SpecialPermitKey = reader.GetInt32(reader.GetOrdinal("SpecialPermitKey"));
            SpecialPermitNumber = reader["SpecialPermitNumber"].ToString();
            DateIssued = reader.GetOrdinal("DateIssued") >= 0 && !Convert.IsDBNull(reader["DateIssued"]) ? Convert.ToDateTime(reader["DateIssued"]) : DateTime.MinValue;
            DateExpires = reader.GetOrdinal("DateExpires") >= 0 && !Convert.IsDBNull(reader["DateExpires"]) ? Convert.ToDateTime(reader["DateExpires"]) : DateTime.MinValue;
            PermitKey = reader.GetOrdinal("PermitKey") >= 0 && !Convert.IsDBNull(reader["PermitKey"]) ? Convert.ToInt32(reader["PermitKey"]) : -1;
            Below2462Indicator = reader["Below2462Indicator"] != DBNull.Value && Convert.ToBoolean(reader["Below2462Indicator"]);
            ExclusiveIndicator = reader["ExclusiveIndicator"] != DBNull.Value && Convert.ToBoolean(reader["ExclusiveIndicator"]);
            ZoningIndicator = reader["ZoningIndicator"] != DBNull.Value && Convert.ToBoolean(reader["ZoningIndicator"]);
            UserID = reader["UserID"].ToString();
            LastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            Description = reader["Description"].ToString();
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            CreateID = reader["CreateID"].ToString();
            HasData = true;
        }

        public void SaveRecord(int intKey) { SpecialPermitKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM tblSpecialPermit WHERE SpecialPermitKey = {SpecialPermitKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblSpecialPermit");
            var row = ds.Tables["tblSpecialPermit"].Rows[0];
            row["SpecialPermitKey"] = SpecialPermitKey;
            row["SpecialPermitNumber"] = SpecialPermitNumber;
            row["DateIssued"] = DateIssued;
            row["DateExpires"] = DateExpires;
            row["PermitKey"] = PermitKey;
            row["Below2462Indicator"] = Below2462Indicator;
            row["ExclusiveIndicator"] = ExclusiveIndicator;
            row["ZoningIndicator"] = ZoningIndicator;
            row["UserID"] = DNRUtil.UserID;
            row["LastModified"] = DateTime.Now;
            row["Description"] = Description;
            row["CreateDate"] = CreateDate;
            row["CreateID"] = CreateID;
            da.Update(ds, "tblSpecialPermit");
        }

        public int SaveNewRec()
        {
            if (PermitKey == -1) throw new InvalidOperationException("Please select a regular permit before continuing.");
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblSpecialPermit (UserID, PermitKey, SpecialPermitNumber) VALUES ('{strRnd}', {PermitKey}, 'NewRec'); SELECT SCOPE_IDENTITY();";
            try { var idObj = cmd.ExecuteScalar(); SpecialPermitKey = Convert.ToInt32(idObj); }
            catch (Exception ex) { DNRUtil.ErrorLogger(ex, true); }
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return SpecialPermitKey;
        }

        public int SpecialPermitKey { get => vSpecialPermitKey; set => vSpecialPermitKey = value; }
        public string SpecialPermitNumber { get => vSpecialPermitNumber; set => vSpecialPermitNumber = value?.Trim().Length > 10 ? value.Trim().Substring(0,10) : value?.Trim(); }
        public DateTime DateIssued { get => vDateIssued; set => vDateIssued = value; }
        public DateTime DateExpires { get => vDateExpires; set => vDateExpires = value; }
        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public bool Below2462Indicator { get => vBelow2462Indicator; set => vBelow2462Indicator = value; }
        public bool ExclusiveIndicator { get => vExclusiveIndicator; set => vExclusiveIndicator = value; }
        public bool ZoningIndicator { get => vZoningIndicator; set => vZoningIndicator = value; }
        public string Description { get => vDescription; set => vDescription = value?.Trim(); }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
