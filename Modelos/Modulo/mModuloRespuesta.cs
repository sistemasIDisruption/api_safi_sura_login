using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Modulo
{
    public class mModuloRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mModulo> modulo{ get; set; }
        public string uid { get; set; }
    }
}
