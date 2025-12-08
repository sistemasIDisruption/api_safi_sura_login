using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO.Modulo;
using api_safi_sura_login.Negocio.Modulo;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/modulo")]
    [ApiController]
    public class ModuloController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly ModuloInterface _moduloInterface;
        private readonly ModuloNegocio _moduloNegocio;
        private Log _log = new Log();
        private string _uid;

        public ModuloController(ModuloInterface ModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _moduloInterface = ModuloInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _moduloNegocio = new ModuloNegocio(_moduloInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_seccion:int}/{id_modulo:int}/{descripcion}/{estatus}")]
        public async Task<mEmpresaRespuesta> ModuloConsulta(int id_empresa, int id_seccion, int id_modulo, string descripcion, string estatus)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _moduloNegocio.ModuloConsulta(_uid, id_empresa, id_seccion, id_modulo, descripcion, estatus);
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
        [Route("ModuloAccion")]
        public async Task<mModuloRespuesta> ModuloAccion( int id_usuario, int operacion, [FromBody] mModulo modulo)
        {
            mModuloRespuesta vRespuesta = new mModuloRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _moduloNegocio.ModuloAccion(_uid, id_usuario, operacion, modulo);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.modulo = new List<mModulo>();
            }

            return vRespuesta;
        }
    }
}
