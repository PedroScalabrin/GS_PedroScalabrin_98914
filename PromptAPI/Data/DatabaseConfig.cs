using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace PromptAPI.Data
{
    public class DatabaseConfig
    {
        private readonly IConfiguration _config;

        public DatabaseConfig(IConfiguration config)
        {
            _config = config;
        }

        public IDbConnection GetConnection()
        {
            var connectionString = _config.GetConnectionString("OracleConnection");
            return new OracleConnection(connectionString);
        }
    }
}
