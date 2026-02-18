using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class CustomerData
    {
        private string TableName = "tblCustomer";
        private string KeyName = "CustKey";
        private int vCustKey = -1;
        private string vCustOrganization = "";
        private string vCustFName = "";
        private string vCustLName = "";
        private string vCustType = "";
        private string vCustAddress1 = "";
        private string vCustAddress2 = "";
        private string vCustCity = "";
        private string vCustState = "";
        private string vCustZip = "";
        private string vCustPhone = "";
        private string vCustEmail = "";
        private string vUserID = ""; // replace DNRUtil.UserID later
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public CustomerData()
        {
            Initialize();
        }

        public CustomerData(int customerKey)
        {
            LoadData(customerKey);
        }

        public void Initialize()
        {
            HasData = false;
            vCustKey = -1;
            vCustOrganization = "";
            vCustFName = "";
            vCustLName = "";
            vCustType = "";
            vCustAddress1 = "";
            vCustAddress2 = "";
            vCustCity = "";
            vCustState = "";
            vCustZip = "";
            vCustPhone = "";
            vUserID = "";
            vLastModified = DateTime.Now;
        }

        // TODO: supply connection string from configuration
        private string GetConnectionString() => "";

        public bool LoadData(int intKey)
        {
            using var conn = new SqlConnection(GetConnectionString());
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {TableName} WHERE {KeyName} = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows)
            {
                Initialize();
                return false;
            }
            reader.Read();
            vCustKey = reader.GetInt32(reader.GetOrdinal("CustKey"));
            vCustOrganization = reader["CustOrganization"].ToString();
            vCustFName = reader["CustFName"].ToString();
            vCustLName = reader["CustLName"].ToString();
            vCustType = reader["CustType"].ToString();
            vCustAddress1 = reader["CustAddress1"].ToString();
            vCustAddress2 = reader["CustAddress2"].ToString();
            vCustCity = reader["CustCity"].ToString();
            vCustState = reader["CustState"].ToString();
            vCustZip = reader["CustZip"].ToString();
            vCustPhone = reader["CustPhone"].ToString();
            vCustEmail = reader["CustEmail"].ToString();
            vUserID = ""; // TODO
            vLastModified = DateTime.Now;
            vCreateDate = reader.GetDateTime(reader.GetOrdinal("CreateDate"));
            vCreateID = reader["CreateID"].ToString();
            HasData = true;
            return HasData;
        }

        public void SaveRecord(int intKey)
        {
            ObjKey = intKey;
            SaveRecord();
        }

        private int ObjKey
        {
            get => CustKey;
            set => CustKey = value;
        }

        public void SaveRecord()
        {
            if (ObjKey == -1)
            {
                ObjKey = SaveNewRec();
            }

            using var conn = new SqlConnection(GetConnectionString());
            var da = new SqlDataAdapter($"SELECT * FROM {TableName} WHERE {KeyName} = {ObjKey}", conn);
            var ds = new DataSet();
            var builder = new SqlCommandBuilder(da);
            da.Fill(ds, TableName);
            var row = ds.Tables[TableName].Rows[0];
            row["CustOrganization"] = CustOrganization;
            row["CustFName"] = CustFName;
            row["CustLName"] = CustLName;
            row["CustType"] = CustType;
            row["CustAddress1"] = CustAddress1;
            row["CustAddress2"] = CustAddress2;
            row["CustCity"] = CustCity;
            row["CustState"] = CustState;
            row["CustZip"] = CustZip;
            row["CustPhone"] = CustPhone;
            row["CustEmail"] = CustEmail;
            row["UserID"] = vUserID;
            row["LastModified"] = DateTime.Now;
            row["CreateID"] = vCreateID;
            row["CreateDate"] = vCreateDate;
            da.Update(ds, TableName);
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(GetConnectionString());
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO {TableName} (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            int newId = Convert.ToInt32(idObj);
            vCreateID = vUserID;
            vCreateDate = DateTime.Now;
            ObjKey = newId;
            SaveRecord();
            return ObjKey;
        }

        public int CustKey { get => vCustKey; set => vCustKey = value; }
        public string CustOrganization { get => vCustOrganization; set => vCustOrganization = value?.Trim().Length > 30 ? value.Trim().Substring(0, 30) : value?.Trim(); }
        public string CustFName { get => vCustFName; set => vCustFName = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public string CustLName { get => vCustLName; set => vCustLName = value?.Trim().Length > 30 ? value.Trim().Substring(0, 30) : value?.Trim(); }
        public string CustType { get => vCustType; set => vCustType = value?.Trim().Length > 0 ? value.Trim().Substring(0, 1) : ""; }
        public string CustAddress1 { get => vCustAddress1; set => vCustAddress1 = value?.Trim().Length > 30 ? value.Trim().Substring(0, 30) : value?.Trim(); }
        public string CustAddress2 { get => vCustAddress2; set => vCustAddress2 = value?.Trim().Length > 30 ? value.Trim().Substring(0, 30) : value?.Trim(); }
        public string CustCity { get => vCustCity; set => vCustCity = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public string CustState { get => vCustState; set => vCustState = value?.Trim().Length > 2 ? value.Trim().Substring(0, 2).ToUpper() : value?.Trim().ToUpper(); }
        public string CustZip { get => vCustZip; set => vCustZip = value?.Trim().Length > 10 ? value.Trim().Substring(0, 10) : value?.Trim(); }
        public string CustPhone { get => vCustPhone; set => vCustPhone = value?.Trim().Length > 10 ? value.Trim().Substring(0, 10) : value?.Trim(); }
        public string CustEmail { get => vCustEmail; set => vCustEmail = value?.Trim(); }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
