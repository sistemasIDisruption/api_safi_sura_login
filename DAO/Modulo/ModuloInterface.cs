using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Modulo;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Modulo
{
    public interface ModuloInterface
    {
        Task<mEmpresa> ModuloConsulta(string uid, int id_empresa, int id_seccion, int id_modulo, string descripcion, string estatus, NpgsqlConnection session);
        Task<string> ModuloAccion(string uid, int id_usuario, int operacion, mModulo modulo, NpgsqlConnection session);
    }
}
