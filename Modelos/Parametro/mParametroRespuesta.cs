using api_safi_sura_login.Modelos.Perfil;
using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Parametro
{
    public class mParametroRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mParametro> parametro{ get; set; }
        public string uid { get; set; }
    }
}
