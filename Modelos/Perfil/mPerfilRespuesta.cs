using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Perfil
{
    public class mPerfilRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public List<mPerfil> perfil { get; set; }
        public string uid { get; set; }
    }
}
