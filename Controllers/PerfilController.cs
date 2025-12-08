using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO.Perfil;
using api_safi_sura_login.Negocio.Perfil;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.DAO.PerfilModulo;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/perfil")]
    [ApiController]
    public class PerfilController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly PerfilInterface _perfilInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private readonly PerfilNegocio _perfilNegocio;
        private Log _log = new Log();
        private string _uid;

        public PerfilController(PerfilInterface perfilInterface, PerfilModuloInterface perfilModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _perfilInterface = perfilInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _perfilNegocio = new PerfilNegocio(_perfilInterface, perfilModuloInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_perfil:int}/{descripcion}/{estatus}")]
        public async Task<mEmpresaRespuesta> PerfilConsulta(int id_empresa, int id_perfil, string descripcion, string estatus)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _perfilNegocio.PerfilConsulta(_uid, id_empresa, id_perfil, descripcion, estatus);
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
        [Route("PerfilAccion")]
        public async Task<mPerfilRespuesta> PerfilAccion(int id_usuario, int operacion, [FromBody] mPerfil perfil)
        {
            mPerfilRespuesta vRespuesta = new mPerfilRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _perfilNegocio.PerfilAccion(_uid, id_usuario, operacion, perfil);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.perfil = new List<mPerfil>();
            }

            return vRespuesta;
        }
    }
}
