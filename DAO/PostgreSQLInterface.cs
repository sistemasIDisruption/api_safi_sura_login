using Npgsql;

namespace api_safi_sura_login.DAO
{
    public interface PostgreSQLInterface
    {
        NpgsqlConnection dbConnection();
    }
}
