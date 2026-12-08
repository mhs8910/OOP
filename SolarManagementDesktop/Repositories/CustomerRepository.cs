using System;
using System.Collections.Generic;
using System.IO;

namespace SolarManagement
{
    // DATA ACCESS LAYER: customer records (SQL Server dbo.Customers + TXT export).
    public class CustomerRepository : BaseRepository
    {
        public void Save(Customer customer)
        {
            const string sql = @"
INSERT INTO dbo.Customers
    (Name, Phone, Email, Address, SystemType, InverterCapacity, SolarPanels, SystemCapacity, ProjectPrice)
VALUES
    (@Name, @Phone, @Email, @Address, @SystemType, @InverterCapacity, @SolarPanels, @SystemCapacity, @ProjectPrice);";

            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Name", customer.Name);
                cmd.Parameters.AddWithValue("@Phone", customer.Phone);
                cmd.Parameters.AddWithValue("@Email", customer.Email);
                cmd.Parameters.AddWithValue("@Address", customer.Address);
                cmd.Parameters.AddWithValue("@SystemType", customer.SystemType);
                cmd.Parameters.AddWithValue("@InverterCapacity", customer.InverterCapacity);
                cmd.Parameters.AddWithValue("@SolarPanels", customer.SolarPanels);
                cmd.Parameters.AddWithValue("@SystemCapacity", customer.SystemCapacity);
                cmd.Parameters.AddWithValue("@ProjectPrice", customer.ProjectPrice);
            });
        }

        public bool DeleteByPhone(string phone)
        {
            const string sql = "DELETE FROM dbo.Customers WHERE Phone = @Phone;";
            int rows = ExecuteNonQuery(sql, cmd => cmd.Parameters.AddWithValue("@Phone", phone));
            return rows > 0;
        }

        public List<Customer> GetAll()
        {
            const string sql = @"
SELECT Name, Phone, Email, Address, SystemType, InverterCapacity, SolarPanels, SystemCapacity, ProjectPrice
FROM dbo.Customers
ORDER BY Id;";

            return ExecuteQuery(sql, reader => new Customer(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetInt32(7),
                reader.GetInt32(8)));
        }

        // Writes a nicely formatted report to Customer_List.txt or a custom path.
        public void ExportToTxt(List<Customer> customers)
        {
            ExportToTxt(customers, "Customer_List.txt");
        }

        public void ExportToTxt(List<Customer> customers, string outputPath)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    writer.WriteLine("==========================================================");
                    writer.WriteLine("              SOLAR BUSINESS CUSTOMER LIST                ");
                    writer.WriteLine("==========================================================");
                    writer.WriteLine();

                    for (int i = 0; i < customers.Count; i++)
                    {
                        Customer c = customers[i];
                        writer.WriteLine("Customer #" + (i + 1));
                        writer.WriteLine("Name            : " + c.Name);
                        writer.WriteLine("Phone           : " + c.Phone);
                        writer.WriteLine("Email           : " + c.Email);
                        writer.WriteLine("Address         : " + c.Address);
                        writer.WriteLine("System Type     : " + c.SystemType);
                        writer.WriteLine("System Capacity : " + c.SystemCapacity + " KW");
                        writer.WriteLine("Inverter        : " + c.InverterCapacity);
                        writer.WriteLine("Solar Panels    : " + c.SolarPanels);
                        writer.WriteLine("Project Price   : " + c.ProjectPrice + " PKR");
                        writer.WriteLine("----------------------------------------------------------");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                throw;
            }
        }
    }
}
