using api_safi_sura_login.Modelos.Perfil;
using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Usuario
{
    public class mUsuario
    {
        public int id_empresa { get; set; }
        public int id_usuario { get; set; }
        public string nombre_1 { get; set; }
        public string nombre_2 { get; set; }
        public string apellido_paterno { get; set; }
        public string apellido_materno { get; set; }
        public string nombre_completo { get; set; }
        public string usuario { get; set; }
        public string password { get; set; }
        public string token { get; set; }
        public string email { get; set; }
        public int intento { get; set; }
        public string estatus { get; set; }
        public List<mPerfil> perfil { get; set; }
    }
}
