using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO.PerfilModulo;
using api_safi_sura_login.Negocio.PerfilModulo;
using api_safi_sura_login.Modelos.PerfilModulo;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/perfilModulo")]
    [ApiController]
    public class PerfilModuloController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private readonly PerfilModuloNegocio _perfilModuloNegocio;
        private Log _log = new Log();
        private string _uid;

        public PerfilModuloController(PerfilModuloInterface PerfilModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _perfilModuloInterface = PerfilModuloInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _perfilModuloNegocio = new PerfilModuloNegocio(_perfilModuloInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_perfil:int}/{id_seccion:int}/{id_modulo:int}")]
        public async Task<mEmpresaRespuesta> PerfilModuloConsulta(int id_empresa, int id_perfil, int id_seccion, int id_modulo)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _perfilModuloNegocio.PerfilModuloConsulta(_uid, id_empresa, id_perfil, id_seccion, id_modulo);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new mEmpresa();
            }

            return vRespuesta;
        }

        [HttpPost]
        [Route("PerfilModuloAccion")]
        public async Task<mPerfilModuloRespuesta> PerfilModuloAccion(int id_usuario, int operacion, [FromBody] mPerfilModulo perfilModulo)
        {
            mPerfilModuloRespuesta vRespuesta = new mPerfilModuloRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _perfilModuloNegocio.PerfilModuloAccion(_uid, id_usuario, operacion, perfilModulo);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.perfilModulo = new List<mPerfilModulo>();
            }

            return vRespuesta;
        }
    }
}
