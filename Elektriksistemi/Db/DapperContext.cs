
    // Data/DapperContext.cs
    using System.Data;
    using System.Data.SqlClient;
    using Microsoft.Extensions.Configuration;

    public class DapperContext
    {
        private readonly IConfiguration _configuration;
        private readonly string _connectionString;

        public DapperContext(IConfiguration configuration)
        {
            _configuration = configuration;
            _connectionString = _configuration.GetConnectionString("DbConnection");
        }

        public IDbConnection CreateConnection() => new SqlConnection(_connectionString);
    }


