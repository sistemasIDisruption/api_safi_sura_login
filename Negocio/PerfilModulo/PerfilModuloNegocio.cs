using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using api_safi_sura_login.DAO.PerfilModulo;
using api_safi_sura_login.Modelos.PerfilModulo;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.Negocio.PerfilModulo
{
    public class PerfilModuloNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();
        public PerfilModuloNegocio(PerfilModuloInterface PerfilModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _perfilModuloInterface = PerfilModuloInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> PerfilModuloConsulta(string uid, int id_empresa, int id_perfil, int id_seccion, int id_modulo)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " Perfil: " + id_perfil + " - Ingresa clase PerfilModuloNegocio metodo PerfilModuloConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase PerfilModuloNegocio método PerfilModuloConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase PerfilModuloNegocio método PerfilModuloConsulta");

                vRespuesta.empresa = await _perfilModuloInterface.PerfilModuloConsulta(uid, id_empresa, id_perfil, id_seccion, id_modulo, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase PerfilModuloNegocio método PerfilModuloConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase PerfilModuloNegocio método PerfilModuloConsulta");

                if (vRespuesta.empresa.id_empresa > 0)
                {
                    if (vRespuesta.empresa.perfil.Count > 0)
                    {
                        if (vRespuesta.empresa.perfil[0].seccion.Count > 0)
                        {
                            if (vRespuesta.empresa.perfil[0].seccion[0].modulo.Count > 0)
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
                _log.Add(uid + " - Excepcion en clase PerfilModuloNegocio metodo PerfilModuloConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilModuloNegocio método PerfilModuloConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase PerfilModuloNegocio método PerfilModuloConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase PerfilModuloNegocio método PerfilModuloConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mPerfilModuloRespuesta> PerfilModuloAccion(string uid, int id_usuario, int operacion, [FromBody] mPerfilModulo perfilModulo)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase PerfilModuloNegocio metodo PerfilModuloAccion");
            mPerfilModuloRespuesta vRespuesta = new mPerfilModuloRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase PerfilModuloNegocio método PerfilModuloAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase PerfilModuloNegocio método PerfilModuloAccion");

                string resultado = (await _perfilModuloInterface.PerfilModuloAccion(uid, operacion, perfilModulo, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    _transaction.Commit();
                    _log.Add(uid + " - Commit clase PerfilModuloNegocio método PerfilModuloAccion");
                    vRespuesta.respuesta = true;
                    vRespuesta.descripcion = "Proceso realizado exitosamente.";
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilModuloNegocio método PerfilModuloAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase PerfilModuloNegocio método PerfilModuloAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.perfilModulo = new List<mPerfilModulo>();
                _log.Add(uid + " - Excepcion en clase PerfilModuloNegocio metodo PerfilModuloAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilModuloNegocio método PerfilModuloAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase PerfilModuloNegocio método PerfilModuloAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase PerfilModuloNegocio método PerfilModuloAccion");
                }
            }

            return vRespuesta;
        }
    }
}
