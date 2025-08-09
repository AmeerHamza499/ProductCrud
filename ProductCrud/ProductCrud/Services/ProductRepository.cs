using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using ProductCrud.Domain.Entities;

namespace ProductCrud.Services
{
    public class ProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var db = Connection;
            var sql = @"
                SELECT p.*, c.Name as CategoryName 
                FROM Products p 
                LEFT JOIN Categories c ON p.CategoryId = c.Id 
                ORDER BY p.CreatedDate DESC";
            return await db.QueryAsync<Product>(sql);
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var db = Connection;
            var sql = @"
                SELECT p.*, c.Name as CategoryName 
                FROM Products p 
                LEFT JOIN Categories c ON p.CategoryId = c.Id 
                WHERE p.Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Product product)
        {
            using var db = Connection;
            var sql = @"
                INSERT INTO Products (ProductName, SKU, Price, CategoryId, Status, Photo, CreatedDate, LastModified)
                VALUES (@ProductName, @SKU, @Price, @CategoryId, @Status, @Photo, @CreatedDate, @LastModified);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            return await db.ExecuteScalarAsync<int>(sql, product);
        }

        public async Task UpdateAsync(Product product)
        {
            using var db = Connection;
            var sql = @"
                UPDATE Products 
                SET ProductName = @ProductName, SKU = @SKU, Price = @Price, 
                    CategoryId = @CategoryId, Status = @Status, Photo = @Photo, 
                    LastModified = @LastModified 
                WHERE Id = @Id";
            await db.ExecuteAsync(sql, product);
        }

        public async Task DeleteAsync(int id)
        {
            using var db = Connection;
            var sql = "DELETE FROM Products WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }

        public async Task<IEnumerable<Product>> GetFilteredAsync(string? searchTerm, int? categoryFilter, int page, int pageSize)
        {
            using var db = Connection;
            var whereClause = "WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                whereClause += " AND (p.ProductName LIKE @SearchTerm OR p.SKU LIKE @SearchTerm)";
                parameters.Add("@SearchTerm", $"%{searchTerm}%");
            }

            if (categoryFilter.HasValue && categoryFilter.Value > 0)
            {
                whereClause += " AND p.CategoryId = @CategoryId";
                parameters.Add("@CategoryId", categoryFilter.Value);
            }

            var sql = $@"
                SELECT p.*, c.Name as CategoryName 
                FROM Products p 
                LEFT JOIN Categories c ON p.CategoryId = c.Id 
                {whereClause}
                ORDER BY p.CreatedDate DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            parameters.Add("@Offset", (page - 1) * pageSize);
            parameters.Add("@PageSize", pageSize);

            return await db.QueryAsync<Product>(sql, parameters);
        }

        public async Task<int> GetTotalCountAsync(string? searchTerm, int? categoryFilter)
        {
            using var db = Connection;
            var whereClause = "WHERE 1=1";
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                whereClause += " AND (ProductName LIKE @SearchTerm OR SKU LIKE @SearchTerm)";
                parameters.Add("@SearchTerm", $"%{searchTerm}%");
            }

            if (categoryFilter.HasValue && categoryFilter.Value > 0)
            {
                whereClause += " AND CategoryId = @CategoryId";
                parameters.Add("@CategoryId", categoryFilter.Value);
            }

            var sql = $"SELECT COUNT(*) FROM Products {whereClause}";
            return await db.ExecuteScalarAsync<int>(sql, parameters);
        }

        public async Task<bool> IsSkuUniqueAsync(string sku, int excludeId = 0)
        {
            using var db = Connection;
            var sql = "SELECT COUNT(*) FROM Products WHERE SKU = @Sku AND Id != @ExcludeId";
            var count = await db.ExecuteScalarAsync<int>(sql, new { Sku = sku, ExcludeId = excludeId });
            return count == 0;
        }
    }
} 