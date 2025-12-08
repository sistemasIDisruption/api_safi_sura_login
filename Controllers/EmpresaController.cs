using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.Empresa;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Negocio.Empresa;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/empresa")]
    [ApiController]
    public class EmpresaController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly EmpresaInterface _empresaInterface;
        private readonly EmpresaNegocio _empresaNegocio;
        private Log _log = new Log();
        private string _uid;

        public EmpresaController(EmpresaInterface empresaInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _empresaInterface = empresaInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _empresaNegocio = new EmpresaNegocio(_empresaInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{descripcion}/{estatus}")]
        public async Task<mEmpresasRespuesta> EmpresaLista(string descripcion, string estatus)
        {
            mEmpresasRespuesta vRespuesta = new mEmpresasRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _empresaNegocio.EmpresaLista(_uid, descripcion, estatus);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new List<mEmpresa>();
            }

            return vRespuesta;
        }

        [HttpGet("{id_empresa:int}")]
        public async Task<mEmpresaRespuesta> EmpresaUnico(int id_empresa)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _empresaNegocio.EmpresaUnico(_uid, id_empresa);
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
        [Route("EmpresaAccion")]
        public async Task<mEmpresaRespuesta> EmpresaAccion(int id_usuario, int operacion, [FromBody] mEmpresa empresa)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _empresaNegocio.EmpresaAccion(_uid, id_usuario, operacion, empresa);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new mEmpresa();
            }

            return vRespuesta;
        }
    }
}
