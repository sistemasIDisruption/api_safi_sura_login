using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Perfil;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Perfil
{
    public interface PerfilInterface
    {
        Task<mEmpresa> PerfilConsulta(string uid, int id_empresa, int id_perfil, string descripcion, string estatus, NpgsqlConnection session);
        Task<string> PerfilAccion(string uid, int id_usuario, int operacion, mPerfil perfil, NpgsqlConnection session);
    }
}
