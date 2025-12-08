using api_safi_sura_login.Modelos.Seccion;
using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Perfil
{
    public class mPerfil
    {
        public int id_empresa { get; set; }
        public int id_perfil { get; set; }
        public string descripcion { get; set; }
        public string estatus { get; set; }
        public List<mSeccion> seccion { get; set; }
    }
}
