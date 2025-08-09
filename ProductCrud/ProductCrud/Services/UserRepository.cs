using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Extensions.Configuration;
using ProductCrud.Domain.Entities;

namespace ProductCrud.Services
{
    public class UserRepository
    {
        private readonly string _connectionString;

        public UserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        private IDbConnection Connection => new SqlConnection(_connectionString);

        public async Task<User?> GetByUsernameAsync(string username)
        {
            using var db = Connection;
            var sql = "SELECT * FROM Users WHERE Username = @Username";
            return await db.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
        }

        public async Task<int> AddAsync(User user)
        {
            using var db = Connection;
            var sql = @"INSERT INTO Users (Username, PasswordHash, Role) VALUES (@Username, @PasswordHash, @Role); SELECT CAST(SCOPE_IDENTITY() as int);";
            return await db.ExecuteScalarAsync<int>(sql, user);
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using var db = Connection;
            var sql = "SELECT * FROM Users";
            return await db.QueryAsync<User>(sql);
        }

        public async Task ChangeRoleAsync(int id, string role)
        {
            using var db = Connection;
            var sql = "UPDATE Users SET Role = @Role WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id, Role = role });
        }

        public async Task DeleteAsync(int id)
        {
            using var db = Connection;
            var sql = "DELETE FROM Users WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }
    }
} 