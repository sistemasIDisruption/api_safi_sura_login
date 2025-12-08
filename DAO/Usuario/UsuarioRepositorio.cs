using api_safi_sura_login.Modelos.Usuario;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Usuario
{
    public interface UsuarioRepositorio
    {
        Task<IEnumerable<mUsuario>> UsuarioLista();
        Task<IEnumerable<mUsuario>> UsuarioUnico(int id_empresa, int id_usuario, string usuario);
        Task<bool> UsuarioInserta(mUsuario usuario);
        Task<bool> UsuarioActualiza(mUsuario usuario);
        Task<bool> UsuarioElimina(mUsuario usuario);
    }
}
