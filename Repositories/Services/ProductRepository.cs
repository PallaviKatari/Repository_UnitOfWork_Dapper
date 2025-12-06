using Dapper;
using Repository_UnitOfWork_Dapper.Data;
using Repository_UnitOfWork_Dapper.Models;
using Repository_UnitOfWork_Dapper.Repositories.Interfaces;

namespace Repository_UnitOfWork_Dapper.Repositories.Services
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbContext _db;

        public ProductRepository(IDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using var conn = _db.Connection;
            return await conn.QueryAsync<Product>("SELECT * FROM Products");
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            using var conn = _db.Connection;
            return await conn.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> AddAsync(Product product)
        {
            using var conn = _db.Connection;
            string sql = "INSERT INTO Products (Name, Price) VALUES (@Name, @Price)";
            return await conn.ExecuteAsync(sql, product);
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var conn = _db.Connection;
            return await conn.ExecuteAsync("DELETE FROM Products WHERE Id = @Id", new { Id = id });
        }
    }
}
