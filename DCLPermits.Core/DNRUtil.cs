using System;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace DCLData
{
    public static class DNRUtil
    {
        public static string? DNRConn { get; private set; }
        public static string? UserID { get; set; } = "webuser";

        public static void Initialize(IConfiguration configuration)
        {
            DNRConn = configuration.GetConnectionString("DCLPermits") ?? configuration["ConnectionStrings:DCLPermits"];
        }

        public static void ErrorLogger(Exception ex, bool notifyUser = false)
        {
            try
            {
                var msg = $"[ERROR][{DateTime.Now}] {ex.Message}\n{ex.StackTrace}";
                Trace.WriteLine(msg);
                Console.Error.WriteLine(msg);
            }
            catch { }
        }

        public static string CleanUpString(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("'", "`").Replace("\"", "`").Trim();
        }

        public static string ChangeQuote(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("'", "`").Trim();
        }

        public static string String2Number(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            var sb = new System.Text.StringBuilder();
            foreach (var ch in value)
            {
                if (char.IsDigit(ch)) sb.Append(ch);
            }
            return sb.ToString();
        }

        public static DataSet GetDataset(string strViewOrSql, string? strConnection)
        {
            if (string.IsNullOrEmpty(strConnection)) throw new ArgumentNullException(nameof(strConnection));
            if (!strViewOrSql.TrimStart().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
            {
                strViewOrSql = "SELECT * FROM " + strViewOrSql;
            }
            var ds = new DataSet();
            try
            {
                using var da = new SqlDataAdapter(strViewOrSql, strConnection);
                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                da.Fill(ds);
            }
            catch (SqlException ex)
            {
                ErrorLogger(ex, true);
            }
            return ds;
        }

        public static DataRow? GetARow(string sql, string? conn)
        {
            try
            {
                var ds = GetDataset(sql, conn);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return null;
                return ds.Tables[0].Rows[0];
            }
            catch (Exception ex)
            {
                ErrorLogger(ex, true);
                return null;
            }
        }

        public static SqlDataAdapter GetADataAdapter(string sql, string? conn)
        {
            var da = new SqlDataAdapter(sql, conn);
            try
            {
                var cb = new SqlCommandBuilder(da);
                var ds = new DataSet();
                da.Fill(ds);
            }
            catch (Exception ex)
            {
                ErrorLogger(ex, true);
            }
            return da;
        }
    }
}
