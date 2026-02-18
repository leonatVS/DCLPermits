using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class PropertyData
    {
        private string TableName = "tblProperty";
        private string KeyName = "PropKey";
        private int vPropKey = -1;
        private string vPropAddress = "";
        private string vPropPhone = "";
        private string vPropSubDivision = "";
        private string vPropLakeSection = "";
        private string vPropHouseName = "";
        private string vPropLotNumber = "";
        private string vPropLiberFolio = "";
        private bool vPropLakeFrontIndicator = false;
        private double vPropLakeFrontFootage = 0;
        private bool vPropBackLotIndicator = false;
        private string vPropBackLotDescription = "";
        private string vPropMapNumber = "";
        private string vPropParcelNumber = "";
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        public bool HasData = false;

        public PropertyData() { InitProperty(); }
        public PropertyData(int id) { LoadData(id); }

        public void InitProperty()
        {
            HasData = false;
            vPropKey = -1;
            vPropAddress = "";
            vPropPhone = "";
            vPropSubDivision = "";
            vPropLakeSection = "";
            vPropHouseName = "";
            vPropLotNumber = "";
            vPropLiberFolio = "";
            vPropLakeFrontIndicator = false;
            vPropLakeFrontFootage = 0;
            vPropBackLotIndicator = false;
            vPropBackLotDescription = "";
            vPropMapNumber = "";
            vPropParcelNumber = "";
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public void LoadData(int intKey)
        {
            PropKey = intKey;
            LoadData();
        }

        public void LoadData()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM tblProperty WHERE PropKey = @key";
            cmd.Parameters.AddWithValue("@key", PropKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { InitProperty(); return; }
            reader.Read();
            PropKey = reader.GetInt32(reader.GetOrdinal("PropKey"));
            PropAddress = reader["PropAddress"].ToString();
            PropPhone = reader["PropPhone"].ToString();
            PropSubDivision = reader["PropSubDivision"].ToString();
            PropLakeSection = reader["PropLakeSection"].ToString();
            PropHouseName = reader["PropHouseName"].ToString();
            PropLotNumber = reader["PropLotNumber"].ToString();
            PropLiberFolio = reader["PropLiberFolio"].ToString();
            PropLakeFrontIndicator = reader["PropLakeFrontIndicator"] != DBNull.Value && Convert.ToBoolean(reader["PropLakeFrontIndicator"]);
            PropLakeFrontFootage = reader.GetOrdinal("PropLakeFrontFootage") >= 0 && !Convert.IsDBNull(reader["PropLakeFrontFootage"]) ? Convert.ToDouble(reader["PropLakeFrontFootage"]) : 0;
            PropBackLotIndicator = reader["PropBackLotIndicator"] != DBNull.Value && Convert.ToBoolean(reader["PropBackLotIndicator"]);
            PropBackLotDescription = reader["PropBackLotDescription"].ToString();
            PropMapNumber = reader.GetOrdinal("PropMapNumber") >= 0 && !Convert.IsDBNull(reader["PropMapNumber"]) ? reader["PropMapNumber"].ToString() : "";
            PropParcelNumber = reader.GetOrdinal("PropParcelNumber") >= 0 && !Convert.IsDBNull(reader["PropParcelNumber"]) ? reader["PropParcelNumber"].ToString() : "";
            UserID = DNRUtil.UserID ?? "";
            LastModified = DateTime.Now;
            CreateID = reader["CreateID"].ToString();
            CreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            HasData = true;
        }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM tblProperty WHERE PropKey = {PropKey} ORDER BY PropKey", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, "tblProperty");
            var row = ds.Tables["tblProperty"].Rows[0];
            row["PropAddress"] = PropAddress;
            row["PropPhone"] = PropPhone;
            row["PropSubDivision"] = PropSubDivision;
            row["PropLakeSection"] = PropLakeSection;
            row["PropHouseName"] = PropHouseName;
            row["PropLotNumber"] = PropLotNumber;
            row["PropLiberFolio"] = PropLiberFolio;
            row["PropLakeFrontIndicator"] = PropLakeFrontIndicator;
            row["PropLakeFrontFootage"] = PropLakeFrontFootage;
            row["PropBackLotIndicator"] = PropBackLotIndicator;
            row["PropBackLotDescription"] = PropBackLotDescription;
            row["PropMapNumber"] = PropMapNumber;
            row["PropParcelNumber"] = PropParcelNumber;
            row["CreateID"] = CreateID;
            row["CreateDate"] = CreateDate;
            da.Update(ds, "tblProperty");
        }

        public int SaveNewRec()
        {
            var rnd = new Random();
            var strRnd = rnd.NextDouble().ToString();
            using var conDNR = new SqlConnection(DNRUtil.DNRConn);
            conDNR.Open();
            using var cmd = conDNR.CreateCommand();
            cmd.CommandText = $"INSERT INTO tblProperty (UserID) VALUES ('{strRnd}'); SELECT SCOPE_IDENTITY();";
            var idObj = cmd.ExecuteScalar();
            PropKey = Convert.ToInt32(idObj);
            CreateDate = DateTime.Now;
            CreateID = DNRUtil.UserID ?? "";
            SaveRecord();
            return PropKey;
        }

        public int PropKey { get => vPropKey; set => vPropKey = value; }
        public string PropAddress { get => vPropAddress; set => vPropAddress = DNRUtil.ChangeQuote(value); }
        public string PropPhone { get => vPropPhone; set => vPropPhone = DNRUtil.String2Number(value); }
        public string PropSubDivision { get => vPropSubDivision; set => vPropSubDivision = DNRUtil.ChangeQuote(value); }
        public string PropLakeSection { get => vPropLakeSection; set => vPropLakeSection = DNRUtil.ChangeQuote(value); }
        public string PropHouseName { get => vPropHouseName; set => vPropHouseName = DNRUtil.CleanUpString(value); }
        public string PropLotNumber { get => vPropLotNumber; set => vPropLotNumber = value?.Trim(); }
        public string PropLiberFolio { get => vPropLiberFolio; set => vPropLiberFolio = value?.Trim(); }
        public bool PropLakeFrontIndicator { get => vPropLakeFrontIndicator; set => vPropLakeFrontIndicator = value; }
        public double PropLakeFrontFootage { get => vPropLakeFrontFootage; set => vPropLakeFrontFootage = value; }
        public bool PropBackLotIndicator { get => vPropBackLotIndicator; set => vPropBackLotIndicator = value; }
        public string PropBackLotDescription { get => vPropBackLotDescription; set => vPropBackLotDescription = DNRUtil.CleanUpString(value); }
        public string PropMapNumber { get => vPropMapNumber; set => vPropMapNumber = value; }
        public string PropParcelNumber { get => vPropParcelNumber; set => vPropParcelNumber = value; }
        public string UserID { get => vUserID; set => vUserID = value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
