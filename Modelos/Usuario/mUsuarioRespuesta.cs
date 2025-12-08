using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Usuario
{
    public class mUsuarioRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mUsuario> usuario { get; set; }
        public string uid { get; set; }
    }
}
