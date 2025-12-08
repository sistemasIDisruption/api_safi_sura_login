using Microsoft.AspNetCore.Mvc;
using api_safi_sura_login.Modelos.Empresa;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO;
using api_safi_sura_login.Negocio.Login;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.DAO.PerfilModulo;
using api_safi_sura_login.DAO.Login;

namespace api_safi_sura_login.Controllers
{
    [Route("api_safi_sura_login/login")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private readonly LoginInterface _loginInterface;
        private readonly LoginNegocio _loginNegocio;
        private Log _log = new Log();
        private string _uid;

        public LoginController(UsuarioPerfilInterface usuarioPerfilInterface, PerfilModuloInterface perfilModuloInterface
            , LoginInterface loginInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _postgreSQLInterface = postgreSQLInterface;
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _perfilModuloInterface = perfilModuloInterface;
            _loginInterface = loginInterface;
            
            _loginNegocio = new LoginNegocio(_usuarioPerfilInterface, _perfilModuloInterface, loginInterface, _postgreSQLInterface);
            _uid = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();
        }

        [HttpGet("{id_empresa:int}/{usuario}/{password}")]
        public async Task<mEmpresaRespuesta> Login(int id_empresa, string usuario, string password)
        {
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = _uid;

            try
            {
                vRespuesta = await _loginNegocio.Login(_uid, id_empresa, usuario, password);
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
