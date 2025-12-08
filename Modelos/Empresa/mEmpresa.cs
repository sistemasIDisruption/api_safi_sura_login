using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.Modelos.Seccion;
using api_safi_sura_login.Modelos.Usuario;
using api_safi_sura_login.Modelos.Parametro;
using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Empresa
{
    public class mEmpresa
    {
        public int id_empresa { get; set; }
        public string descripcion { get; set; }
        public string estatus { get; set; }
        public List<mModulo> modulo { get; set; }
        public List<mPerfil> perfil { get; set; }
        public List<mSeccion> seccion { get; set; }
        public List<mUsuario> usuario { get; set; }
        public List<mParametro> parametro{ get; set; }
    }
}
