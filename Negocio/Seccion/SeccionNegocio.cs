using api_safi_sura_login.DAO;
using api_safi_sura_login.Modelos.Seccion;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO.Seccion;
using System.Linq;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.Negocio.Seccion
{
    public class SeccionNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly SeccionInterface _seccionInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();
        public SeccionNegocio(SeccionInterface SeccionInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _seccionInterface = SeccionInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> SeccionConsulta(string uid, int id_empresa, int id_seccion, string descripcion, string estatus)
        {
            _log.Add(uid + " Empresa: " + id_empresa + " Seccion: " + id_seccion + " Descripcion: " + descripcion + " Estatus: " + estatus + " - Ingresa clase SeccionNegocio metodo SeccionConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase SeccionNegocio método SeccionConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase SeccionNegocio método SeccionConsulta");

                vRespuesta.empresa = await _seccionInterface.SeccionConsulta(uid, id_empresa, id_seccion, descripcion, estatus, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase SeccionNegocio método SeccionConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase SeccionNegocio método SeccionConsulta");

                if (vRespuesta.empresa.id_empresa > 0)
                {
                    if (vRespuesta.empresa.seccion.Count > 0)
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
                _log.Add(uid + " - Excepcion en clase SeccionNegocio metodo SeccionConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase SeccionNegocio método SeccionConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase SeccionNegocio método SeccionConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase SeccionNegocio método SeccionConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mSeccionRespuesta> SeccionAccion(string uid, int id_usuario, int operacion, [FromBody] mSeccion seccion)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase SeccionNegocio metodo SeccionAccion");
            mSeccionRespuesta vRespuesta = new mSeccionRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase SeccionNegocio método SeccionAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase SeccionNegocio método SeccionAccion");

                string resultado = (await _seccionInterface.SeccionAccion(uid, id_usuario, operacion, seccion, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    _transaction.Commit();
                    _log.Add(uid + " - Commit clase SeccionNegocio método SeccionAccion");
                    vRespuesta.respuesta = true;
                    vRespuesta.descripcion = "Proceso realizado exitosamente.";
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase SeccionNegocio método SeccionAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase SeccionNegocio método SeccionAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.seccion = new List<mSeccion>();
                _log.Add(uid + " - Excepcion en clase SeccionNegocio metodo SeccionAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase SeccionNegocio método SeccionAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase SeccionNegocio método SeccionAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase SeccionNegocio método SeccionAccion");
                }
            }

            return vRespuesta;
        }
    }
}
