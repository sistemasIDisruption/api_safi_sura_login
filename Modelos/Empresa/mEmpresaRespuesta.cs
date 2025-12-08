using System.Collections.Generic;

namespace api_safi_sura_login.Modelos.Empresa
{
    public class mEmpresaRespuesta
    {
        public bool respuesta { get; set; }
        public string descripcion { get; set; }
        public mEmpresa empresa { get; set; }
        public string uid { get; set; }
    }
}
