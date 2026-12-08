using System.Collections.Generic;

namespace SolarManagement
{
    // DATA ACCESS LAYER: inventory (SQL Server dbo.Products).
    public class ProductRepository : BaseRepository
    {
        public void Save(Product product)
        {
            const string sql = @"
INSERT INTO dbo.Products (Name, Description, Quantity, Price)
VALUES (@Name, @Description, @Quantity, @Price);";

            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Name", product.Name);
                cmd.Parameters.AddWithValue("@Description", product.Description);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@Price", product.Price);
            });
        }

        public bool ReduceStock(string productName, int quantity)
        {
            const string sql = @"
UPDATE dbo.Products
SET Quantity = Quantity - @Qty
WHERE LOWER(Name) = LOWER(@Name) AND Quantity >= @Qty;";

            int rows = ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Name", productName);
                cmd.Parameters.AddWithValue("@Qty", quantity);
            });
            return rows > 0;
        }

        public List<Product> GetAll()
        {
            const string sql = @"
SELECT Name, Description, Quantity, Price
FROM dbo.Products
ORDER BY Id;";

            return ExecuteQuery(sql, reader => new Product(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetInt32(3)));
        }
    }
}
