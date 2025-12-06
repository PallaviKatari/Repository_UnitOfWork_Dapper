using Microsoft.Data.SqlClient;
using System.Data;

namespace Repository_UnitOfWork_Dapper.Data
{
    public class DapperDbContext : IDbContext
    {
        private readonly IConfiguration _config;

        public DapperDbContext(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection Connection =>
            new SqlConnection(_config.GetConnectionString("DefaultConnection"));
    }
}
