using api_safi_sura_login.Modelos.Seccion;
using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Seccion
{
    public interface SeccionInterface
    {
        Task<mEmpresa> SeccionConsulta(string uid, int id_empresa, int id_seccion, string descripcion, string estatus, NpgsqlConnection session);
        Task<string> SeccionAccion(string uid, int id_usuario, int operacion, mSeccion seccion, NpgsqlConnection session);
    }
}
