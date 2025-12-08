namespace api_safi_sura_login.DAO
{
    public class PostgreSQLConfiguracion
    {
        public PostgreSQLConfiguracion(string connectionString) => ConnectionString = connectionString;

        public string ConnectionString { get; set; }
    }
}
