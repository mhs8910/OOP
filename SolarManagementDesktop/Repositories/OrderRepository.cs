using System.Collections.Generic;

namespace SolarManagement
{
    // DATA ACCESS LAYER: orders (SQL Server dbo.Orders).
    public class OrderRepository : BaseRepository
    {
        public void Save(Order order)
        {
            const string sql = @"
INSERT INTO dbo.Orders (CustomerName, CustomerPhone, ProductName, Quantity, TotalPrice, Status)
VALUES (@CustomerName, @CustomerPhone, @ProductName, @Quantity, @TotalPrice, @Status);";

            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@CustomerName", order.CustomerName);
                cmd.Parameters.AddWithValue("@CustomerPhone", order.CustomerPhone);
                cmd.Parameters.AddWithValue("@ProductName", order.ProductName);
                cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                cmd.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
                cmd.Parameters.AddWithValue("@Status", order.Status);
            });
        }

        public List<Order> GetAll()
        {
            const string sql = @"
SELECT CustomerName, CustomerPhone, ProductName, Quantity, TotalPrice, Status
FROM dbo.Orders
ORDER BY Id;";

            return ExecuteQuery(sql, reader => new Order(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt32(3),
                reader.GetInt32(4),
                reader.GetString(5)));
        }
    }
}
