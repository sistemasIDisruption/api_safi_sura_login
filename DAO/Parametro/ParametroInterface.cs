using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Parametro
{
    public interface ParametroInterface
    {
        Task<mEmpresa> ParametroConsulta(string uid, int id_empresa, int id_parametro, string estatus, NpgsqlConnection session);
    }
}
