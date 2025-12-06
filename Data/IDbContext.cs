using System.Data;

namespace Repository_UnitOfWork_Dapper.Data
{
    public interface IDbContext
    {
        IDbConnection Connection { get; }
    }
}
