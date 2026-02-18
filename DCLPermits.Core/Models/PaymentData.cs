using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DCLData
{
    public class PaymentData
    {
        private string TableName = "tblPayment";
        private string KeyName = "PaymentKey";
        private int objKey = -1;
        private int vPaymentKey = -1;
        private int vInvoiceKey = -1;
        private int vAmountPaid = 0;
        private DateTime vPaymentDate = DateTime.MinValue;
        private string vCD = "";
        private string vUserID = DNRUtil.UserID ?? "";
        private DateTime vLastModified = DateTime.Now;
        private string vCreateID = "";
        private DateTime vCreateDate = DateTime.MinValue;
        private string vPayMethod = "";
        public bool HasData = false;

        public PaymentData() { Initialize(); }
        public PaymentData(int key) { LoadData(key); }

        public void Initialize()
        {
            HasData = false;
            vPaymentKey = -1;
            vInvoiceKey = -1;
            vAmountPaid = 0;
            vPaymentDate = DateTime.MinValue;
            vCD = "";
            vPayMethod = "";
            vUserID = DNRUtil.UserID ?? "";
            vLastModified = DateTime.Now;
        }

        public void LoadData(int intKey)
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT * FROM {TableName} WHERE {KeyName} = @key";
            cmd.Parameters.AddWithValue("@key", intKey);
            using var reader = cmd.ExecuteReader();
            if (!reader.HasRows) { Initialize(); return; }
            reader.Read();
            vPaymentKey = reader.GetInt32(reader.GetOrdinal("PaymentKey"));
            vInvoiceKey = reader.GetInt32(reader.GetOrdinal("InvoiceKey"));
            vAmountPaid = reader.GetOrdinal("AmountPaid") >= 0 && !Convert.IsDBNull(reader["AmountPaid"]) ? Convert.ToInt32(reader["AmountPaid"]) : 0;
            vPaymentDate = reader.GetOrdinal("PaymentDate") >= 0 && !Convert.IsDBNull(reader["PaymentDate"]) ? Convert.ToDateTime(reader["PaymentDate"]) : DateTime.MinValue;
            vCD = reader["CD"].ToString();
            vPayMethod = reader["PayMethod"].ToString();
            vUserID = reader["UserID"].ToString();
            vLastModified = reader.GetOrdinal("LastModified") >= 0 && !Convert.IsDBNull(reader["LastModified"]) ? Convert.ToDateTime(reader["LastModified"]) : DateTime.Now;
            vCreateDate = reader.GetOrdinal("CreateDate") >= 0 && !Convert.IsDBNull(reader["CreateDate"]) ? Convert.ToDateTime(reader["CreateDate"]) : DateTime.MinValue;
            vCreateID = reader["CreateID"].ToString();
            HasData = true;
        }

        public void SaveRecord(int intKey) { objKey = intKey; SaveRecord(); }

        public void SaveRecord()
        {
            using var conn = new SqlConnection(DNRUtil.DNRConn);
            var da = new SqlDataAdapter($"SELECT * FROM {TableName} WHERE {KeyName} = {objKey}", conn);
            var ds = new DataSet();
            var cb = new SqlCommandBuilder(da);
            da.Fill(ds, TableName);
            var row = ds.Tables[TableName].Rows[0];
            row["PaymentKey"] = PaymentKey;
            row["InvoiceKey"] = InvoiceKey;
            row["AmountPaid"] = AmountPaid;
            row["PaymentDate"] = PaymentDate;
            row["CD"] = CD;
            row["PayMethod"] = PayMethod;
            row["UserID"] = DNRUtil.UserID;
            row["LastModified"] = DateTime.Now;
            row["CreateDate"] = CreateDate;
            row["CreateID"] = CreateID;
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
            objKey = Convert.ToInt32(idObj);
            CreateID = DNRUtil.UserID ?? "";
            CreateDate = DateTime.Now;
            SaveRecord();
            return objKey;
        }

        public int PaymentKey { get => vPaymentKey; set => vPaymentKey = value; }
        public int InvoiceKey { get => vInvoiceKey; set => vInvoiceKey = value; }
        public int AmountPaid { get => vAmountPaid; set => vAmountPaid = value; }
        public DateTime PaymentDate { get => vPaymentDate; set => vPaymentDate = value; }
        public string CD { get => vCD; set => vCD = value?.Trim().Length > 10 ? value.Trim().Substring(0, 10) : value?.Trim(); }
        public string PayMethod { get => vPayMethod; set => vPayMethod = value?.Trim().Length > 15 ? value.Trim().Substring(0, 15) : value?.Trim(); }
        public string UserID { get => vUserID; set => vUserID = value?.Trim().Length > 20 ? value.Trim().Substring(0, 20) : value?.Trim(); }
        public DateTime LastModified { get => vLastModified; set => vLastModified = value; }
        public string CreateID { get => vCreateID; set => vCreateID = value; }
        public DateTime CreateDate { get => vCreateDate; set => vCreateDate = value; }
    }
}
