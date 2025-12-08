using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.PerfilModulo;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.PerfilModulo
{
    public interface PerfilModuloInterface
    {
        Task<mEmpresa> PerfilModuloConsulta(string uid, int id_empresa, int id_perfil, int id_seccion, int id_modulo, NpgsqlConnection session);
        Task<string> PerfilModuloAccion(string uid, int operacion, mPerfilModulo perfil, NpgsqlConnection session);
    }
}
