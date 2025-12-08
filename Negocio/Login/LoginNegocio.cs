using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.PerfilModulo;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.DAO.Login;

namespace api_safi_sura_login.Negocio.Login
{
    public class LoginNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private readonly LoginInterface _loginInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();

        public LoginNegocio(UsuarioPerfilInterface usuarioPerfilInterface, PerfilModuloInterface perfilModuloInterface
                , LoginInterface loginInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _postgreSQLInterface = postgreSQLInterface;
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _perfilModuloInterface = perfilModuloInterface;
            _loginInterface = loginInterface;
        }

        public async Task<mEmpresaRespuesta> Login(string uid, int id_empresa, string usuario, string password)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " Usuario: " + usuario + " - Ingresa clase LoginNegocio metodo Login");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase LoginNegocio método Login");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase LoginNegocio método Login");

                string resultado = await _loginInterface.LoginValidacion(uid, id_empresa, usuario, password, _session);

                if (resultado.Substring(0, 1) == "1")
                {
                    int idUsuario = int.Parse(resultado.Split('|')[1].ToString());
                    mEmpresa vUsuario = await _usuarioPerfilInterface.UsuarioPerfilConsulta(uid, id_empresa, idUsuario, 0, _session);
                    vRespuesta.empresa = vUsuario; // Se crea una copia para no afectar la iteración del foreach

                    _transaction.Commit();
                    _transaction.Dispose();
                    _log.Add(uid + " - Commit clase LoginNegocio método Login");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase LoginNegocio método Login");

                    if (vUsuario.id_empresa > 0)
                    {
                        if (vUsuario.usuario[0].perfil.Count > 0)
                        {
                            foreach (mPerfil item in vUsuario.usuario[0].perfil)
                            {
                                mEmpresa vPerfil = await _perfilModuloInterface.PerfilModuloConsulta(uid, id_empresa, item.id_perfil, 0, 0, _session);

                                if (vPerfil.id_empresa > 0)
                                {
                                    if (vPerfil.perfil.Count > 0)
                                    {
                                        int indexPer = vUsuario.usuario[0].perfil.FindIndex(x => x.id_perfil == item.id_perfil);
                                        vRespuesta.empresa.usuario[0].perfil[indexPer].seccion = vPerfil.perfil[0].seccion;
                                    }
                                    else
                                    {
                                        vRespuesta.respuesta = false;
                                        vRespuesta.descripcion = "La consulta no encontro registros";
                                        return vRespuesta;
                                    }
                                }
                                else
                                {
                                    vRespuesta.respuesta = false;
                                    vRespuesta.descripcion = "El perfil no tiene módulos asignados";
                                    return vRespuesta;
                                }
                            }

                            vRespuesta.respuesta = true;
                            vRespuesta.descripcion = "Consulta correcta";
                        }
                        else
                        {
                            vRespuesta.respuesta = false;
                            vRespuesta.descripcion = "El usuario no tiene perfiles asignados";
                        }
                    }
                    else
                    {
                        vRespuesta.respuesta = false;
                        vRespuesta.descripcion = "La consulta no encontro registros";
                    }
                }
                else 
                {
                    _transaction.Commit();
                    _transaction.Dispose();
                    _log.Add(uid + " - Commit clase LoginNegocio método Login");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase LoginNegocio método Login");

                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = resultado.Substring(2, resultado.Length - 2);
                }
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new mEmpresa();
                _log.Add(uid + " - Excepcion en clase LoginNegocio metodo Login: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase LoginNegocio método Login");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase LoginNegocio método Login");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase LoginNegocio método UsuarioPerfil");
                }
            }

            return vRespuesta;
        }
    }
}
