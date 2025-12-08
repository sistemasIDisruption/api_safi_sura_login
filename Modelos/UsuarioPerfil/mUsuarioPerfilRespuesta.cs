using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.UsuarioPerfil
{
    public class mUsuarioPerfilRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mUsuarioPerfil> usuarioPerfil { get; set; }
        public string uid { get; set; }
    }
}
