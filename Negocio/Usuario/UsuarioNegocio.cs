using api_safi_sura_login.DAO;
using api_safi_sura_login.DAO.Modulo;
using api_safi_sura_login.DAO.Parametro;
using api_safi_sura_login.DAO.Usuario;
using api_safi_sura_login.DAO.UsuarioPerfil;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Mailer;
using api_safi_sura_login.Modelos.Usuario;
using api_safi_sura_login.Modelos.UsuarioPerfil;
using api_safi_sura_login.Negocio.Parametro;
using api_safi_sura_login.Utileria;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Transactions;

namespace api_safi_sura_login.Negocio.Usuario
{
    public class UsuarioNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly UsuarioInterface _usuarioInterface;
        private readonly ParametroInterface _parametroInterface;
        private readonly UsuarioPerfilInterface _usuarioPerfilInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();
        private Mailer _mailer = new Mailer();
        
        public UsuarioNegocio(UsuarioInterface usuarioInterface, ParametroInterface parametroInterface, 
            UsuarioPerfilInterface usuarioPerfilInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _usuarioInterface = usuarioInterface;
            _parametroInterface = parametroInterface;
            _usuarioPerfilInterface = usuarioPerfilInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> UsuarioConsulta(string uid, int id_empresa, int id_usuario, string usuario, string nombre, string token, string estatus)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " - Id usuario: " + id_usuario + " Usuario: " + usuario + " Nombre: " + nombre + 
                " Token: " + token + " Estatus: " + estatus + " - Ingresa clase ModuloNegocio metodo UsuarioConsulta");

            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase UsuarioNegocio método UsuarioConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase UsuarioNegocio método UsuarioConsulta");

                vRespuesta.empresa = await _usuarioInterface.UsuarioConsulta(uid, id_empresa, id_usuario, usuario, nombre, token, estatus, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase UsuarioNegocio método UsuarioConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase UsuarioNegocio método UsuarioConsulta");

                if(vRespuesta.empresa != null)
                {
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
                _log.Add(uid + " - Excepcion en clase UsuarioNegocio metodo UsuarioConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase UsuarioNegocio método UsuarioConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase UsuarioNegocio método UsuarioConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mUsuarioRespuesta> UsuarioAccion(string uid, int id_usuario, int operacion, [FromBody] mUsuario usuario)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase UsuarioNegocio metodo UsuarioAccion");
            mUsuarioRespuesta vRespuesta = new mUsuarioRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase UsuarioNegocio método UsuarioAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase UsuarioNegocio método UsuarioAccion");

                string resultado = await _usuarioInterface.UsuarioAccion(uid, id_usuario, operacion, usuario, _session);

                if (operacion == 1 || operacion == 2) // 1 - Alta | 2 - Actualización
                {
                    if (resultado.Substring(0, 1) == "1")
                    {
                        if (operacion == 1)
                        {
                            usuario.id_usuario = Int32.Parse(resultado.Split('|')[1].ToString());
                            usuario.token = resultado.Split('|')[2];
                        }

                        mUsuarioPerfil usuarioPerfil = new mUsuarioPerfil();
                        int[] perfil = new int[usuario.perfil.Count];
                        int index = 0;
                        foreach (var item in usuario.perfil)
                        {
                            perfil[index] = item.id_perfil;
                            index++;
                        }

                        usuarioPerfil.id_empresa = usuario.id_empresa;
                        usuarioPerfil.id_usuario = usuario.id_usuario;
                        usuarioPerfil.id_perfil = perfil;

                        resultado = await _usuarioPerfilInterface.UsuarioPerfilAccion(uid, operacion, usuarioPerfil, _session);

                        if (resultado.Substring(0, 1) == "1")
                        {
                            if (operacion == 1)
                            {
                                mEmpresa vParametros = await _parametroInterface.ParametroConsulta(uid, usuario.id_empresa, 1, "A", _session);
                                if (vParametros != null)
                                {
                                    mMailerRespuesta vMailer = _mailer.MailerBienvenido(uid, usuario.id_empresa, usuario, vParametros.parametro[0]);
                                }
                            }

                            _transaction.Commit();
                            _log.Add(uid + " - Commit clase UsuarioNegocio método UsuarioAccion");
                            vRespuesta.respuesta = true;
                            vRespuesta.descripcion = "Proceso realizado exitosamente.";
                        }
                        else
                        {
                            vRespuesta.respuesta = false;
                            vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                            _transaction.Rollback();
                            _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                        }
                    }
                    else
                    {
                        vRespuesta.respuesta = false;
                        vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                        _transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                    }
                }
                else if (operacion == 3 || operacion == 4) // 3 - Eliminación | 4 - Generación de password
                {
                    if (resultado.Substring(0, 1) == "1")
                    {
                        _transaction.Commit();
                        _log.Add(uid + " - Commit clase UsuarioNegocio método UsuarioAccion");
                        vRespuesta.respuesta = true;
                        vRespuesta.descripcion = "Proceso realizado exitosamente.";
                    }
                    else
                    {
                        vRespuesta.respuesta = false;
                        vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                        _transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                    }
                }
                else if (operacion == 5) // 5 - Generación de token para recuperar password
                {
                    if (resultado.Substring(0, 1) == "1")
                    {
                        usuario.token = resultado.Split('|')[1];

                        mEmpresa vParametros = await _parametroInterface.ParametroConsulta(uid, usuario.id_empresa, 1, "A", _session);
                        if (vParametros != null)
                        {
                            mMailerRespuesta vMailer = _mailer.MailerPassword(uid, usuario.id_empresa, usuario, vParametros.parametro[0]);

                            if (vMailer.respuesta)
                            {
                                _transaction.Commit();
                                _log.Add(uid + " - Commit clase UsuarioNegocio método UsuarioAccion");
                                vRespuesta.respuesta = true;
                                vRespuesta.descripcion = "Proceso realizado exitosamente.";
                            }
                            else
                            {
                                _transaction.Rollback();
                                _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                                vRespuesta.respuesta = vMailer.respuesta;
                                vRespuesta.descripcion = vMailer.descripcion;
                            }

                        }
                        else
                        {
                            _transaction.Rollback();
                            _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                            vRespuesta.respuesta = true;
                            vRespuesta.descripcion = "No se encontraron parametros para el envio del mail.";
                        }
                    }
                    else
                    {
                        vRespuesta.respuesta = false;
                        vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                        _transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                    }
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase UsuarioNegocio método UsuarioAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.usuario = new List<mUsuario>();
                _log.Add(uid + " - Excepcion en clase UsuarioNegocio metodo UsuarioAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase UsuarioNegocio método UsuarioAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase UsuarioNegocio método UsuarioAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase UsuarioNegocio método UsuarioAccion");
                }
            }

            return vRespuesta;
        }
    }
}
