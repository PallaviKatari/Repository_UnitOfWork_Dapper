using Repository_UnitOfWork_Dapper.Models;

namespace Repository_UnitOfWork_Dapper.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<int> AddAsync(Product product);
        Task<int> DeleteAsync(int id);
    }
}
