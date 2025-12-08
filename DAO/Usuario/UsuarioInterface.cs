using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Usuario;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Usuario
{
    public interface UsuarioInterface
    {
        Task<mEmpresa> UsuarioConsulta(string uid, int id_empresa, int id_usuario, string usuario, string nombre, string token, string estatus, NpgsqlConnection session);
        Task<string> UsuarioAccion(string uid, int id_usuario, int operacion, mUsuario usuario, NpgsqlConnection session);
    }
}
