using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.Seccion;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Seccion;
using api_safi_sura_login.Negocio.Seccion;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/seccion")]
    [ApiController]
    public class SeccionController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly SeccionInterface _seccionInterface;
        private readonly SeccionNegocio _seccionNegocio;
        private Log _log = new Log();
        private string _uid;

        public SeccionController(SeccionInterface SeccionInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _seccionInterface = SeccionInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _seccionNegocio = new SeccionNegocio(_seccionInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_seccion:int}/{descripcion}/{estatus}")]
        public async Task<mEmpresaRespuesta> SeccionConsulta(int id_empresa, int id_seccion, string descripcion, string estatus)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _seccionNegocio.SeccionConsulta(_uid, id_empresa, id_seccion, descripcion, estatus);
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
        [Route("SeccionAccion")]
        public async Task<mSeccionRespuesta> SeccionAccion(int id_usuario, int operacion, [FromBody] mSeccion seccion)
        {
            mSeccionRespuesta vRespuesta = new mSeccionRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _seccionNegocio.SeccionAccion(_uid, id_usuario, operacion, seccion);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.seccion = new List<mSeccion>();
            }

            return vRespuesta;
        }
    }
}
