-- Solar Business Management System - Microsoft SQL Server Schema
-- Target Instance: localhost (Default MSSQLSERVER)
-- Authentication : Windows Integrated Security

IF DB_ID(N'SolarManagementDB') IS NULL
BEGIN
    CREATE DATABASE SolarManagementDB;
END
GO

USE SolarManagementDB;
GO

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
GO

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
GO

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
GO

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
GO

-- Seed default Admin account if Users table is empty
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
BEGIN
    INSERT INTO dbo.Users (Name, Phone, Email, Username, Password, Role)
    VALUES (N'Administrator', N'03000000000', N'admin@solar.com', N'admin', N'123', N'Admin');
END
GO

-- Seed default Customers if Customers table is empty
IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT INTO dbo.Customers (Name, Phone, Email, Address, SystemType, InverterCapacity, SolarPanels, SystemCapacity, ProjectPrice)
    VALUES
        (N'Ali Khan',    N'03001234567', N'ali.khan@gmail.com',    N'Lahore, Johar Town',      N'Residential', N'5KW',  N'Longi Solar Panel 550W', 5,  60500),
        (N'Usman Tariq', N'03114567890', N'usman.tariq@yahoo.com', N'Faisalabad, Madina Town', N'Commercial',  N'10KW', N'Trina Solar Panel 450W', 10, 120450),
        (N'Hassan Raza', N'03331234567', N'hassan.raza@gmail.com', N'Sheikhupura, City Center',N'Industrial',  N'20kw', N'Jinko Solar Panel 400W', 20, 240350);
END
GO

-- Seed default Products if Products table is empty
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
GO
