using api_safi_sura_login.Modelos.Modulo;
using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Seccion
{
    public class mSeccion
    {
        public int id_empresa{ get; set; }
        public int id_seccion { get; set; }
        public string descripcion { get; set; }
        public string estatus { get; set; }
        public List<mModulo> modulo { get; set; }
    }
}
