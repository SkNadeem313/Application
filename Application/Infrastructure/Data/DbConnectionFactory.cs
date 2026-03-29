using Microsoft.Data.SqlClient;
namespace Application.Infrastructure.Data

{

    public class DbConnectionFactory
    {
        private readonly string _connection;

        public DbConnectionFactory(IConfiguration config)
        {
            _connection = config.GetConnectionString("DefaultConnection");
        }

        public SqlConnection CreateConnection()
            => new SqlConnection(_connection);
    }
}
