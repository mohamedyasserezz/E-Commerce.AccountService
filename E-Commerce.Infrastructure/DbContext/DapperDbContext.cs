using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace E_Commerce.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;

        private readonly IDbConnection _connection;

        public DapperDbContext(IConfiguration configuration)
        {
            _configuration = configuration;
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");


            _connection = new NpgsqlConnection(connectionString);
        }

        public IDbConnection Connection => _connection;
    }
}
