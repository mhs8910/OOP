using System.Collections.Generic;

namespace SolarManagement
{
    // DATA ACCESS LAYER: login accounts (SQL Server dbo.Users).
    public class UserRepository : BaseRepository
    {
        public void Save(User user)
        {
            const string sql = @"
INSERT INTO dbo.Users (Name, Phone, Email, Username, Password, Role)
VALUES (@Name, @Phone, @Email, @Username, @Password, @Role);";

            ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.AddWithValue("@Name", user.Name);
                cmd.Parameters.AddWithValue("@Phone", user.Phone);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);
            });
        }

        public List<User> GetAll()
        {
            const string sql = @"
SELECT Name, Phone, Email, Username, Password, Role
FROM dbo.Users
ORDER BY Id;";

            return ExecuteQuery(sql, reader => new User(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5)));
        }
    }
}
