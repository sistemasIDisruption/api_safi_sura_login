using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using api_safi_sura_login.Modelos.UsuarioPerfil;

namespace api_safi_sura_login.Negocio.UsuarioPerfil
{
    public class UsuarioPerfilNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();

        public UsuarioPerfilNegocio(UsuarioPerfilInterface usuarioPerfilInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> UsuarioPerfilConsulta(string uid, int id_empresa, int id_usuario, int id_perfil)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " - Usuario: " + id_usuario + " - Perfil " + id_perfil+ " - Ingresa clase UsuarioPerfilNegocio metodo UsuarioPerfilConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");

                vRespuesta.empresa = await _usuarioPerfilInterface.UsuarioPerfilConsulta(uid, id_empresa, id_usuario, id_perfil, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");

                if (vRespuesta.empresa.id_empresa > 0)
                {
                    if (vRespuesta.empresa.usuario.Count > 0)
                    {
                        vRespuesta.respuesta = true;
                        vRespuesta.descripcion = "Consulta correcta";
                    }
                    else
                    {
                        vRespuesta.respuesta = false;
                        vRespuesta.descripcion = "La consulta no encontro registros";
                    }
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "La consulta no encontro registros";
                }
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new mEmpresa();
                _log.Add(uid + " - Excepcion en clase UsuarioPerfilNegocio metodo UsuarioPerfilConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mUsuarioPerfilRespuesta> UsuarioPerfilAccion(string uid, int id_usuario, int operacion, [FromBody] mUsuarioPerfil usuarioPerfil)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase UsuarioPerfilNegocio metodo UsuarioPerfilAccion");
            mUsuarioPerfilRespuesta vRespuesta = new mUsuarioPerfilRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase UsuarioPerfilNegocio método UsuarioPerfilAccion");

                string resultado = (await _usuarioPerfilInterface.UsuarioPerfilAccion(uid, operacion, usuarioPerfil, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    _transaction.Commit();
                    _log.Add(uid + " - Commit clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                    vRespuesta.respuesta = true;
                    vRespuesta.descripcion = "Proceso realizado exitosamente.";
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.usuarioPerfil = new List<mUsuarioPerfil>();
                _log.Add(uid + " - Excepcion en clase UsuarioPerfilNegocio metodo UsuarioPerfilAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase UsuarioPerfilNegocio método UsuarioPerfilAccion");
                }
            }

            return vRespuesta;
        }
    }
}
