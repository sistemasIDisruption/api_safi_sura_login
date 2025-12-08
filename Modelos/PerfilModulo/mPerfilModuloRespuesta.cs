using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.PerfilModulo
{
    public class mPerfilModuloRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mPerfilModulo> perfilModulo { get; set; }
        public string uid { get; set; }
    }
}
