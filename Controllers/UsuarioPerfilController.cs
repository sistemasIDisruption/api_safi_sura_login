using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.UsuarioPerfil;
using api_safi_sura_login.Negocio.Modulo;
using api_safi_sura_login.Negocio.UsuarioPerfil;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/usuarioPerfil")]
    [ApiController]
    public class UsuarioPerfilController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private readonly UsuarioPerfilNegocio _usuarioPerfilNegocio;
        private Log _log = new Log();
        private string _uid;

        public UsuarioPerfilController(UsuarioPerfilInterface usuarioPerfilInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _postgreSQLInterface = postgreSQLInterface;
            _usuarioPerfilNegocio = new UsuarioPerfilNegocio(_usuarioPerfilInterface, postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{id_usuario:int}/{id_perfil:int}")]
        public async Task<mEmpresaRespuesta> UsuarioPerfilConsulta(int id_empresa, int id_usuario, int id_perfil)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _usuarioPerfilNegocio.UsuarioPerfilConsulta(_uid, id_empresa, id_usuario, id_perfil);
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
        [Route("UsuarioPerfilAccion")]
        public async Task<mUsuarioPerfilRespuesta> UsuarioPerfilAccion(int id_usuario, int operacion, [FromBody] mUsuarioPerfil usuarioPerfil)
        {
            mUsuarioPerfilRespuesta vRespuesta = new mUsuarioPerfilRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _usuarioPerfilNegocio.UsuarioPerfilAccion(_uid, id_usuario, operacion, usuarioPerfil);
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.usuarioPerfil = new List<mUsuarioPerfil>();
            }

            return vRespuesta;
        }
    }
}
