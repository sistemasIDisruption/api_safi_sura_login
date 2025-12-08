using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Login
{
    public interface LoginInterface
    {
        Task<string> LoginValidacion(string uid, int id_empresa, string usuario, string password, NpgsqlConnection session);
    }
}
