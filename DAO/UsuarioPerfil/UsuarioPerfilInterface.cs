using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.UsuarioPerfil;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.UsuarioPerfil
{
    public interface UsuarioPerfilInterface
    {
        Task<mEmpresa> UsuarioPerfilConsulta(string uid, int id_empresa, int id_usuario, int id_perfil, NpgsqlConnection session);
        Task<string> UsuarioPerfilAccion(string uid, int operacion, mUsuarioPerfil usuarioPerfil, NpgsqlConnection session);
    }
}
