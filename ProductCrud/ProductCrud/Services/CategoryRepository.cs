using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using ProductCrud.Domain.Entities;

namespace ProductCrud.Services
{
    public class CategoryRepository
    {
        private readonly string _connectionString;

        public CategoryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            using var db = Connection;
            var sql = "SELECT * FROM Categories ORDER BY Name";
            return await db.QueryAsync<Category>(sql);
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            using var db = Connection;
            var sql = "SELECT * FROM Categories WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Category category)
        {
            using var db = Connection;
            var sql = @"
                INSERT INTO Categories (Name) 
                VALUES (@Name);
                SELECT CAST(SCOPE_IDENTITY() as int);";
            return await db.ExecuteScalarAsync<int>(sql, category);
        }

        public async Task UpdateAsync(Category category)
        {
            using var db = Connection;
            var sql = "UPDATE Categories SET Name = @Name WHERE Id = @Id";
            await db.ExecuteAsync(sql, category);
        }

        public async Task DeleteAsync(int id)
        {
            using var db = Connection;
            var sql = "DELETE FROM Categories WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }
    }
} 