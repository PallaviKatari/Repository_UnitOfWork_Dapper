using Repository_UnitOfWork_Dapper.Repositories.Interfaces;

namespace Repository_UnitOfWork_Dapper.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        public IProductRepository Products { get; }

        public UnitOfWork(IProductRepository products)
        {
            Products = products;
        }
    }
}
