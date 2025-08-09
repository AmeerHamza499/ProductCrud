using System.Data;
using System.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;

namespace ProductCrud.Services
{
    public class DatabaseInitializer
    {
        private readonly string _connectionString;

        public DatabaseInitializer(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task InitializeDatabaseAsync()
        {
            using var db = Connection;
            
            // Create Categories table if it doesn't exist
            var createCategoriesTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categories' AND xtype='U')
                CREATE TABLE Categories (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(50) NOT NULL
                )";

            // Create Products table if it doesn't exist
            var createProductsTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
                CREATE TABLE Products (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    ProductName NVARCHAR(100) NOT NULL,
                    SKU NVARCHAR(20) NOT NULL UNIQUE,
                    Price DECIMAL(18,2) NOT NULL,
                    CategoryId INT NOT NULL,
                    Status NVARCHAR(20) NOT NULL,
                    Photo NVARCHAR(500),
                    CreatedDate DATETIME2 NOT NULL,
                    LastModified DATETIME2,
                    FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
                )";

            // Create Users table if it doesn't exist
            var createUsersTable = @"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                CREATE TABLE Users (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Username NVARCHAR(50) NOT NULL UNIQUE,
                    PasswordHash NVARCHAR(255) NOT NULL,
                    Role NVARCHAR(20) NOT NULL DEFAULT 'User'
                )";

            await db.ExecuteAsync(createCategoriesTable);
            await db.ExecuteAsync(createProductsTable);
            await db.ExecuteAsync(createUsersTable);

            // Insert default categories if they don't exist
            var insertCategories = @"
                IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Electronics')
                    INSERT INTO Categories (Name) VALUES ('Electronics');
                IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Home Appliances')
                    INSERT INTO Categories (Name) VALUES ('Home Appliances');
                IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Furniture')
                    INSERT INTO Categories (Name) VALUES ('Furniture');
                IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Others')
                    INSERT INTO Categories (Name) VALUES ('Others');";

            await db.ExecuteAsync(insertCategories);
        }
    }
}
