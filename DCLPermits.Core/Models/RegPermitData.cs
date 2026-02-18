using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class RegPermitData
    {
        private int vRegularPermitKey = -1;
        private int vRegularPermitYear = 0;
        private DateTime vDateIssued = DateTime.MinValue;
        private int vPermitKey = -1;
        private string vRegularClassCode = "";
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        private bool vVoidPermit = false;
        private bool vIsActive = true;
        public bool HasData = false;

        public RegPermitData() { InitRegPerm(); }
        public RegPermitData(int key) { LoadData(key); }

        public void InitRegPerm()
        {
            vRegularPermitKey = -1;
            vRegularPermitYear = 0;
            vDateIssued = DateTime.MinValue;
            vPermitKey = -1;
            vRegularClassCode = "";
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
            vVoidPermit = false;
            vIsActive = true;
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblRegularPermit WHERE RegularPermitKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows)
            {
                InitRegPerm();
                return;
            }
            reader.Read();
            RegularPermitKey = reader.GetInt32(reader.GetOrdinal("RegularPermitKey"));
            RegularPermitYear = reader.GetOrdinal("RegularPermitYear") >= 0 && !Convert.IsDBNull(reader["RegularPermitYear"]) ? Convert.ToInt32(reader["RegularPermitYear"]) : 0;
            DateIssued = reader.GetOrdinal("DateIssued") >= 0 && !Convert.IsDBNull(reader["DateIssued"]) ? Convert.ToDateTime(reader["DateIssued"]) : DateTime.MinValue;
            PermitKey = reader.GetOrdinal("PermitKey") >= 0 && !Convert.IsDBNull(reader["PermitKey"]) ? Convert.ToInt32(reader["PermitKey"]) : -1;
            RegularClassCode = reader["RegularClassCode"].ToString();
            UserID = reader["UserID"].ToString();
            LastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            CreateID = reader["CreateID"].ToString();
            IsVoid = reader.GetOrdinal("IsVoid") >= 0 && !Convert.IsDBNull(reader["IsVoid"]) ? Convert.ToBoolean(reader["IsVoid"]) : false;
            IsActive = reader.GetOrdinal("IsActive") >= 0 && !Convert.IsDBNull(reader["IsActive"]) ? Convert.ToBoolean(reader["IsActive"]) : true;
            HasData = true;
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblRegularPermit (UserID, PermitKey) VALUES ('{strRnd}', {PermitKey}); SELECT SCOPE_IDENTITY();";
            try { var idObj = cmd.ExecuteScalar(); RegularPermitKey = Convert.ToInt32(idObj); }
            catch (Exception ex) { DNRUtil.ErrorLogger(ex, true); }
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return RegularPermitKey;
        }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM tblRegularPermit WHERE RegularPermitKey = {RegularPermitKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblRegularPermit");
            var row = ds.Tables["tblRegularPermit"].Rows[0];
            row["RegularPermitKey"] = RegularPermitKey;
            row["RegularPermitYear"] = RegularPermitYear;
            row["DateIssued"] = DateIssued;
            row["PermitKey"] = PermitKey;
            row["RegularClassCode"] = RegularClassCode;
            row["UserID"] = UserID;
            row["LastModified"] = DateTime.Now;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            row["IsVoid"] = IsVoid;
            row["IsActive"] = IsActive;
            try { da.Update(ds.Tables[0]); } catch (Exception ex) { DNRUtil.ErrorLogger(ex, true); }
        }

        public int RegularPermitKey { get => vRegularPermitKey; set => vRegularPermitKey = value; }
        public int RegularPermitYear { get => vRegularPermitYear; set => vRegularPermitYear = value; }
        public DateTime DateIssued { get => vDateIssued; set => vDateIssued = value; }
        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public string RegularClassCode { get => vRegularClassCode; set => vRegularClassCode = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0,20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
        public bool IsVoid { get => vVoidPermit; set => vVoidPermit = value; }
        public bool IsActive { get => vIsActive; set => vIsActive = value; }
    }
}
