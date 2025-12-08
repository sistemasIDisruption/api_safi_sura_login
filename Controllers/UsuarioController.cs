using api_safi_sura_login.DAO.Usuario;
using api_safi_sura_login.Modelos.Usuario;
using api_safi_sura_login.Negocio.Usuario;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using api_safi_sura_login.DAO;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.DAO.Parametro;
using api_safi_sura_login.DAO.UsuarioPerfil;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/usuario")]
    [ApiController]
    public class UsuarioController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioInterface _usuarioInterface;
        private readonly ParametroInterface _parametroInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private readonly UsuarioNegocio _usuarioNegocio;
        private Log _log = new Log();
        private string _uid;

        public UsuarioController(UsuarioInterface usuarioInterface, ParametroInterface parametroInterface, 
            UsuarioPerfilInterface usuarioPerfilInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _usuarioInterface = usuarioInterface;
            _parametroInterface = parametroInterface;
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _usuarioNegocio = new UsuarioNegocio(_usuarioInterface, _parametroInterface, _usuarioPerfilInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_usuario:int}/{usuario}/{nombre}/{token}/{estatus}")]
        public async Task<mEmpresaRespuesta> UsuarioConsulta(int id_empresa, int id_usuario, string usuario, string nombre, string token, string estatus)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _usuarioNegocio.UsuarioConsulta(_uid, id_empresa, id_usuario, usuario, nombre, token, estatus);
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
        [Route("UsuarioAccion")]
        public async Task<mUsuarioRespuesta> UsuarioAccion(int id_usuario, int operacion, [FromBody] mUsuario usuario)
        {
            mUsuarioRespuesta vRespuesta = new mUsuarioRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _usuarioNegocio.UsuarioAccion(_uid, id_usuario, operacion, usuario);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.usuario = new List<mUsuario>();
            }

            return vRespuesta;
        }
    }
}
