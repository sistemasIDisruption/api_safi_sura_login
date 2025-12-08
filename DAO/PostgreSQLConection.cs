using Npgsql;

namespace api_safi_sura_login.DAO
{
    public class PostgreSQLConection : PostgreSQLInterface
    {
        private PostgreSQLConfiguracion _connectionString;

        public PostgreSQLConection(PostgreSQLConfiguracion connectionString) {
            _connectionString = connectionString;
        }

        public NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }
    }
}
