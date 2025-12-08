using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Seccion
{
    public class mSeccionRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mSeccion> seccion { get; set; }
        public string uid { get; set; }
    }
}
