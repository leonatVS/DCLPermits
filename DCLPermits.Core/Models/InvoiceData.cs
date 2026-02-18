using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class InvoiceData
    {
        private int vInvoiceKey = -1;
        private string vInvoiceNumber = "";
        private int vPermitKey = -1;
        private int vSpecialPermitKey = -1;
        private int vRegularPermitKey = -1;
        private DateTime vInvoiceDate = DateTime.MinValue;
        private int vInvoiceAmount = 0;
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.Now;
        private string vDescription = "";
        public bool HasData = false;
        private string vPermitType = "";

        public InvoiceData() { Initialize(); }
        public InvoiceData(int key) { LoadData(key); }
        public InvoiceData(int permitKey, string type) { LoadData(permitKey, type); }
        public InvoiceData(string invoiceNumber) { LoadData(invoiceNumber); }

        public void Initialize()
        {
            HasData = false;
            vInvoiceKey = -1;
            vInvoiceNumber = "";
            vPermitKey = -1;
            vSpecialPermitKey = -1;
            vRegularPermitKey = -1;
            vInvoiceDate = DateTime.MinValue;
            vInvoiceAmount = 0;
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
            vDescription = "";
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblInvoice WHERE InvoiceKey = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows)
            {
                Initialize();
                return;
            }
            reader.Read();
            vInvoiceKey = reader.GetInt32(reader.GetOrdinal("InvoiceKey"));
            vInvoiceNumber = reader["InvoiceNumber"].ToString();
            vPermitKey = reader.GetInt32(reader.GetOrdinal("PermitKey"));
            vSpecialPermitKey = reader.GetOrdinal("SpecialPermitKey") >= 0 && !Convert.IsDBNull(reader["SpecialPermitKey"]) ? Convert.ToInt32(reader["SpecialPermitKey"]) : -1;
            vRegularPermitKey = reader.GetOrdinal("RegularPermitKey") >= 0 && !Convert.IsDBNull(reader["RegularPermitKey"]) ? Convert.ToInt32(reader["RegularPermitKey"]) : -1;
            vInvoiceDate = reader.GetOrdinal("InvoiceDate") >= 0 && !Convert.IsDBNull(reader["InvoiceDate"]) ? Convert.ToDateTime(reader["InvoiceDate"]) : DateTime.Now;
            vInvoiceAmount = reader.GetOrdinal("InvoiceAmount") >= 0 && !Convert.IsDBNull(reader["InvoiceAmount"]) ? Convert.ToInt32(reader["InvoiceAmount"]) : 0;
            vUserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.Now;
            vCreateID = reader["CreateID"].ToString();
            vDescription = reader["Description"].ToString();
            vPermitType = reader["PermitType"].ToString();
            HasData = true;
        }

        public void LoadData(string strInvNumber)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblInvoice WHERE InvoiceNumber = @inv";
            cmd.Parameters.AddWithValue("@inv", strInvNumber.Trim());
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            vInvoiceKey = reader.GetInt32(reader.GetOrdinal("InvoiceKey"));
            vInvoiceNumber = reader["InvoiceNumber"].ToString();
            vPermitKey = reader.GetInt32(reader.GetOrdinal("PermitKey"));
            vSpecialPermitKey = reader.GetOrdinal("SpecialPermitKey") >= 0 && !Convert.IsDBNull(reader["SpecialPermitKey"]) ? Convert.ToInt32(reader["SpecialPermitKey"]) : -1;
            vRegularPermitKey = reader.GetOrdinal("RegularPermitKey") >= 0 && !Convert.IsDBNull(reader["RegularPermitKey"]) ? Convert.ToInt32(reader["RegularPermitKey"]) : -1;
            vInvoiceDate = reader.GetOrdinal("InvoiceDate") >= 0 && !Convert.IsDBNull(reader["InvoiceDate"]) ? Convert.ToDateTime(reader["InvoiceDate"]) : DateTime.Now;
            vInvoiceAmount = reader.GetOrdinal("InvoiceAmount") >= 0 && !Convert.IsDBNull(reader["InvoiceAmount"]) ? Convert.ToInt32(reader["InvoiceAmount"]) : 0;
            vUserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.Now;
            vCreateID = reader["CreateID"].ToString();
            vDescription = reader["Description"].ToString();
            vPermitType = reader["PermitType"].ToString();
            HasData = true;
        }

        public void LoadData(int PermitKey, string PermitType)
        {
            PermitType = PermitType.Length > 0 ? PermitType.Substring(0, 1).ToUpper().Trim() : "";
            if (PermitType != "S" && PermitType != "R") { LoadData(PermitKey); return; }
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            if (PermitType == "S") cmd.CommandText = "SELECT * FROM tblInvoice WHERE SpecialPermitKey = @pkey";
            else cmd.CommandText = "SELECT * FROM tblInvoice WHERE RegularPermitKey = @pkey";
            cmd.Parameters.AddWithValue("@pkey", PermitKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            vInvoiceKey = reader.GetInt32(reader.GetOrdinal("InvoiceKey"));
            vInvoiceNumber = reader["InvoiceNumber"].ToString();
            vPermitKey = reader.GetInt32(reader.GetOrdinal("PermitKey"));
            vSpecialPermitKey = reader.GetOrdinal("SpecialPermitKey") >= 0 && !Convert.IsDBNull(reader["SpecialPermitKey"]) ? Convert.ToInt32(reader["SpecialPermitKey"]) : -1;
            vRegularPermitKey = reader.GetOrdinal("RegularPermitKey") >= 0 && !Convert.IsDBNull(reader["RegularPermitKey"]) ? Convert.ToInt32(reader["RegularPermitKey"]) : -1;
            vInvoiceDate = reader.GetOrdinal("InvoiceDate") >= 0 && !Convert.IsDBNull(reader["InvoiceDate"]) ? Convert.ToDateTime(reader["InvoiceDate"]) : DateTime.Now;
            vInvoiceAmount = reader.GetOrdinal("InvoiceAmount") >= 0 && !Convert.IsDBNull(reader["InvoiceAmount"]) ? Convert.ToInt32(reader["InvoiceAmount"]) : 0;
            vUserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.Now;
            vCreateID = reader["CreateID"].ToString();
            vDescription = reader["Description"].ToString();
            vPermitType = reader["PermitType"].ToString();
            HasData = true;
        }

        public void SaveRecord(int intKey)
        {
            InvoiceKey = intKey;
            SaveRecord();
        }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter("SELECT * FROM tblInvoice WHERE InvoiceKey = " + InvoiceKey, conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblInvoice");
            var row = ds.Tables["tblInvoice"].Rows[0];
            row["InvoiceKey"] = InvoiceKey;
            row["InvoiceNumber"] = InvoiceNumber;
            row["PermitKey"] = PermitKey;
            row["SpecialPermitKey"] = SpecialPermitKey;
            row["RegularPermitKey"] = RegularPermitKey;
            row["InvoiceDate"] = InvoiceDate;
            row["InvoiceAmount"] = InvoiceAmount;
            row["UserID"] = UserID;
            row["LastModified"] = LastModified;
            row["CreateDate"] = CreateDate;
            row["CreateID"] = CreateID;
            row["Description"] = Description;
            row["PermitType"] = PermitType;
            try { da.Update(ds, "tblInvoice"); } catch (Exception ex) { DNRUtil.ErrorLogger(ex, true); }
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblInvoice (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            InvoiceKey = Convert.ToInt32(idObj);
            CreateDate = DateTime.Now;
            CreateID = DNRUtil.UserID ?? "";
            SaveRecord();
            return InvoiceKey;
        }

        public int InvoiceKey { get => vInvoiceKey; set => vInvoiceKey = value; }
        public string InvoiceNumber { get => vInvoiceNumber; set => vInvoiceNumber = value?.Trim().Length > 10 ? value.Trim().Substring(0, 10) : value?.Trim(); }
        public int PermitKey { get => vPermitKey; set => vPermitKey = value; }
        public int SpecialPermitKey { get => vSpecialPermitKey; set => vSpecialPermitKey = value; }
        public int RegularPermitKey { get => vRegularPermitKey; set => vRegularPermitKey = value; }
        public DateTime InvoiceDate { get => vInvoiceDate; set => vInvoiceDate = value; }
        public int InvoiceAmount { get => vInvoiceAmount; set => vInvoiceAmount = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
        public string PermitType { get => vPermitType; set => vPermitType = value?.Trim().Length > 0 ? value.Trim().Substring(0, 1) : ""; }
        public string Description { get => vDescription; set => vDescription = value?.Trim(); }
    }
}
