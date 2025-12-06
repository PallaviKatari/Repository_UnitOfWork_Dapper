using Repository_UnitOfWork_Dapper.Repositories.Interfaces;

namespace Repository_UnitOfWork_Dapper.Data
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
    }
}
