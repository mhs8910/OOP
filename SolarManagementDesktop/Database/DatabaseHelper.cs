using System;
using System.IO;
using Microsoft.Data.SqlClient;

namespace SolarManagement
{
    // Central SQL Server connection & idempotent schema/seed initializer.
    public static class DatabaseHelper
    {
        public const string ServerName = "localhost";
        public const string DatabaseName = "SolarManagementDB";

        private const string DefaultConnectionString =
            "Server=localhost;Database=SolarManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        public static string ConnectionString
        {
            get
            {
                try
                {
                    string overridePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "connection.txt");
                    if (File.Exists(overridePath))
                    {
                        string custom = File.ReadAllText(overridePath).Trim();
                        if (!string.IsNullOrEmpty(custom))
                        {
                            return custom;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Log(ex);
                }

                return DefaultConnectionString;
            }
        }

        private static string MasterConnectionString
        {
            get
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(ConnectionString)
                {
                    InitialCatalog = "master"
                };
                return builder.ConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection(out string errorMessage)
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT 1", conn))
                    {
                        cmd.ExecuteScalar();
                    }
                }
                errorMessage = "";
                return true;
            }
            catch (Exception ex)
            {
                Logger.Log(ex);
                errorMessage = ex.Message;
                return false;
            }
        }

        public static void InitializeDatabase()
        {
            try
            {
                // 1. Ensure target database exists
                SqlConnectionStringBuilder targetBuilder = new SqlConnectionStringBuilder(ConnectionString);
                string dbName = string.IsNullOrWhiteSpace(targetBuilder.InitialCatalog)
                    ? DatabaseName
                    : targetBuilder.InitialCatalog;

                using (SqlConnection masterConn = new SqlConnection(MasterConnectionString))
                {
                    masterConn.Open();
                    string safeDb = dbName.Replace("]", "]]");
                    string createDbSql =
                        $"IF DB_ID(@DbName) IS NULL EXEC(N'CREATE DATABASE [{safeDb}]');";

                    using (SqlCommand cmd = new SqlCommand(createDbSql, masterConn))
                    {
                        cmd.Parameters.AddWithValue("@DbName", dbName);
                        cmd.ExecuteNonQuery();
                    }
                }

                // 2. Ensure tables and default seed records exist
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    string schemaSql = @"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Name     NVARCHAR(100) NOT NULL,
        Phone    NVARCHAR(20)  NOT NULL,
        Email    NVARCHAR(150) NOT NULL,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        Role     NVARCHAR(30)  NOT NULL
    );
END

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id               INT IDENTITY(1,1) PRIMARY KEY,
        Name             NVARCHAR(100) NOT NULL,
        Phone            NVARCHAR(20)  NOT NULL UNIQUE,
        Email            NVARCHAR(150) NOT NULL,
        Address          NVARCHAR(250) NOT NULL,
        SystemType       NVARCHAR(50)  NOT NULL,
        InverterCapacity NVARCHAR(50)  NOT NULL,
        SolarPanels      NVARCHAR(150) NOT NULL,
        SystemCapacity   INT           NOT NULL,
        ProjectPrice     INT           NOT NULL
    );
END

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(150) NOT NULL UNIQUE,
        Description NVARCHAR(500) NOT NULL,
        Quantity    INT           NOT NULL,
        Price       INT           NOT NULL
    );
END

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        CustomerName  NVARCHAR(100) NOT NULL,
        CustomerPhone NVARCHAR(20)  NOT NULL,
        ProductName   NVARCHAR(150) NOT NULL,
        Quantity      INT           NOT NULL,
        TotalPrice    INT           NOT NULL,
        Status        NVARCHAR(50)  NOT NULL,
        CreatedAt     DATETIME2     NOT NULL DEFAULT GETDATE()
    );
END

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Name, Phone, Email, Username, Password, Role)
    VALUES (N'Administrator', N'03000000000', N'admin@solar.com', N'admin', N'123', N'Admin');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT INTO dbo.Customers (Name, Phone, Email, Address, SystemType, InverterCapacity, SolarPanels, SystemCapacity, ProjectPrice)
    VALUES
        (N'Ali Khan',    N'03001234567', N'ali.khan@gmail.com',    N'Lahore, Johar Town',       N'Residential', N'5KW',  N'Longi Solar Panel 550W', 5,  60500),
        (N'Usman Tariq', N'03114567890', N'usman.tariq@yahoo.com', N'Faisalabad, Madina Town',  N'Commercial',  N'10KW', N'Trina Solar Panel 450W', 10, 120450),
        (N'Hassan Raza', N'03331234567', N'hassan.raza@gmail.com', N'Sheikhupura, City Center', N'Industrial',  N'20kw', N'Jinko Solar Panel 400W', 20, 240350);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (Name, Description, Quantity, Price)
    VALUES
        (N'Longi Solar Panel 550W',  N'High efficiency mono-crystalline solar panel', 50,  550),
        (N'Huawei Inverter 5KW',     N'Hybrid inverter for residential system',        10,  5000),
        (N'Lithium Battery 100Ah',   N'Deep cycle energy storage battery',             20,  10000),
        (N'Mounting Structure Kit',  N'Aluminum rooftop mounting system',              100, 15000),
        (N'DC Solar Cable 6mm',      N'UV resistant solar cable',                      25,  200);
END
";

                    using (SqlCommand cmd = new SqlCommand(schemaSql, conn))
                    {
                        cmd.ExecuteNonQuery();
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
