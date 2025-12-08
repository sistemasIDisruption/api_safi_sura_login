using api_safi_sura_login.DAO;
using api_safi_sura_login.Modelos.Empresa;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.DAO.Empresa;
using System.Linq;
using api_safi_sura_login.Modelos.Mailer;
using api_safi_sura_login.Utileria;

namespace api_safi_sura_login.Negocio.Empresa
{
    public class EmpresaNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly EmpresaInterface _empresaInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();

        private Mailer _mailer = new Mailer();

        public EmpresaNegocio(EmpresaInterface empresaInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _empresaInterface = empresaInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresasRespuesta> EmpresaLista(string uid, string descripcion, string estatus)
        {
            _log.Add(uid + " Descripcion: " + descripcion + " Estatus: " + estatus + " - Ingresa clase EmpresaNegocio metodo EmpresaLista");
            mEmpresasRespuesta vRespuesta = new mEmpresasRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase EmpresaNegocio método EmpresaLista");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase EmpresaNegocio método EmpresaLista");

                vRespuesta.empresa = (await _empresaInterface.EmpresaLista(uid, descripcion, estatus, _session)).ToList();

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase EmpresaNegocio método EmpresaLista");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaLista");

                if (vRespuesta.empresa != null)
                {
                    if (vRespuesta.empresa.Count > 0)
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
                vRespuesta.empresa = new List<mEmpresa>();
                _log.Add(uid + " - Excepcion en clase EmpresaNegocio metodo EmpresaLista: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase EmpresaNegocio método EmpresaLista");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaLista");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase EmpresaNegocio método EmpresaLista");
                }
            }

            return vRespuesta;
        }

        public async Task<mEmpresaRespuesta> EmpresaUnico(string uid, int id_empresa)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " - Ingresa clase EmpresaNegocio metodo EmpresaUnico");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase EmpresaNegocio método EmpresaUnico");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase EmpresaNegocio método EmpresaUnico");

                vRespuesta.empresa = await _empresaInterface.EmpresaUnico(uid, id_empresa, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase EmpresaNegocio método EmpresaUnico");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaUnico");

                if (vRespuesta.empresa != null)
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
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = ex.ToString();
                vRespuesta.empresa = new mEmpresa();
                _log.Add(uid + " - Excepcion en clase EmpresaNegocio metodo EmpresaUnico: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase EmpresaNegocio método EmpresaUnico");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaUnico");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase EmpresaNegocio método EmpresaUnico");
                }
            }

            return vRespuesta;
        }

        public async Task<mEmpresaRespuesta> EmpresaAccion(string uid, int id_usuario, int operacion, [FromBody] mEmpresa empresa)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase EmpresaNegocio metodo EmpresaAccion");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase EmpresaNegocio método EmpresaAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase EmpresaNegocio método EmpresaAccion");

                string resultado = (await _empresaInterface.EmpresaAccion(uid, id_usuario, operacion, empresa, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    _transaction.Commit();
                    _log.Add(uid + " - Commit clase EmpresaNegocio método EmpresaAccion");
                    vRespuesta.respuesta = true;
                    vRespuesta.descripcion = "Proceso realizado exitosamente.";
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase EmpresaNegocio método EmpresaAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.empresa = new mEmpresa();
                _log.Add(uid + " - Excepcion en clase EmpresaNegocio metodo EmpresaAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase EmpresaNegocio método EmpresaAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase EmpresaNegocio método EmpresaAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase EmpresaNegocio método EmpresaAccion");
                }
            }

            return vRespuesta;
        }
    }
}
