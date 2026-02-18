using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DCLData.Services
{
    public class CustomerService : ICustomerService
    {
        public Task<List<DCLData.CustomerData>> GetAllAsync()
        {
            var list = new List<DCLData.CustomerData>();
            var ds = DNRUtil.GetDataset("SELECT TOP 100 * FROM tblCustomer ORDER BY CustKey", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0) return Task.FromResult(list);
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                var c = new DCLData.CustomerData();
                c.CustKey = row.Field<int>("CustKey");
                c.CustOrganization = row["CustOrganization"].ToString();
                c.CustFName = row["CustFName"].ToString();
                c.CustLName = row["CustLName"].ToString();
                list.Add(c);
            }
            return Task.FromResult(list);
        }

        public Task<DCLData.CustomerData?> GetByIdAsync(int id)
        {
            var ds = DNRUtil.GetDataset($"SELECT * FROM tblCustomer WHERE CustKey = {id}", DNRUtil.DNRConn);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0) return Task.FromResult<DCLData.CustomerData?>(null);
            var row = ds.Tables[0].Rows[0];
            var c = new DCLData.CustomerData();
            c.CustKey = row.Field<int>("CustKey");
            c.CustOrganization = row["CustOrganization"].ToString();
            c.CustFName = row["CustFName"].ToString();
            c.CustLName = row["CustLName"].ToString();
            return Task.FromResult<DCLData.CustomerData?>(c);
        }

        public Task<int> CreateAsync(DCLData.CustomerData customer)
        {
            var c = new DCLData.CustomerData();
            c.CustOrganization = customer.CustOrganization;
            c.CustFName = customer.CustFName;
            c.CustLName = customer.CustLName;
            var newId = c.SaveNewRec();
            return Task.FromResult(newId);
        }

        public Task UpdateAsync(DCLData.CustomerData customer)
        {
            var c = new DCLData.CustomerData(customer.CustKey);
            c.CustOrganization = customer.CustOrganization;
            c.CustFName = customer.CustFName;
            c.CustLName = customer.CustLName;
            c.SaveRecord();
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            // Soft-delete not implemented; perform direct SQL delete
            var ds = DNRUtil.GetDataset($"DELETE FROM tblCustomer WHERE CustKey = {id}", DNRUtil.DNRConn);
            return Task.CompletedTask;
        }
    }
}