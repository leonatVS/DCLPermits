using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class PermitData
    {
        private int vPermitKey = -1;
        private int vOwnKey = -1;
        private string vDockID = "";
        public int vDockNumber = -1;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public PermitData() { Initialize(); }
        public PermitData(int key) { LoadData(key); }
        public void Initialize()
        {
            HasData = false;
            vPermitKey = -1;
            vOwnKey = -1;
            vDockID = "";
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblPermit WHERE PermitKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            PermitKey = reader.GetInt32(reader.GetOrdinal("PermitKey"));
            OwnKey = reader.GetInt32(reader.GetOrdinal("OwnKey"));
            DockID = reader["DockID"].ToString();
            UserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateID = reader["CreateID"].ToString();
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.Now;
            HasData = true;
        }

        public void LoadData(string strDockID)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblPermit WHERE DockID = @dock";
            cmd.Parameters.AddWithValue("@dock", strDockID.Trim());
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            PermitKey = reader.GetInt32(reader.GetOrdinal("PermitKey"));
            OwnKey = reader.GetInt32(reader.GetOrdinal("OwnKey"));
            DockID = reader["DockID"].ToString();
            UserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateID = reader["CreateID"].ToString();
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.Now;
            HasData = true;
        }

        public void SaveRecord(int intKey) { PermitKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter("SELECT * FROM tblPermit WHERE PermitKey = " + PermitKey, conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblPermit");
            var row = ds.Tables["tblPermit"].Rows[0];
            row["PermitKey"] = PermitKey;
            row["OwnKey"] = OwnKey;
            row["DockID"] = DockID;
            row["DockIDNumber"] = GetDockNumber(DockID);
            row["UserID"] = DNRUtil.UserID;
            row["LastModified"] = DateTime.Now;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            da.Update(ds, "tblPermit");
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblPermit (UserID, OwnKey) VALUES ('{strRnd}', {OwnKey}); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            PermitKey = Convert.ToInt32(idObj);
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return PermitKey;
        }

        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public int OwnKey { get => vOwnKey; set => vOwnKey = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string DockID { get => vDockID?.Trim(); set { vDockID = value; vDockNumber = GetDockNumber(value); } }
        public int GetDockNumber(string strDockID)
        {
            if (string.IsNullOrEmpty(strDockID)) return -1;
            if (!strDockID.Contains("-")) strDockID = strDockID.Trim() + "-" + strDockID.Trim();
            var parts = strDockID.Split('-');
            if (parts.Length < 2) return -1;
            int.TryParse(parts[0], out var d1);
            int.TryParse(parts[1], out var d2);
            return d1 * 1000 + d2;
        }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
