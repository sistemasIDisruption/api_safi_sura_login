using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using api_safi_sura_login.DAO.Modulo;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.Negocio.Modulo
{
    public class ModuloNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly ModuloInterface _moduloInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();
        public ModuloNegocio(ModuloInterface ModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _moduloInterface = ModuloInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> ModuloConsulta(string uid, int id_empresa, int id_seccion, int id_perfil, string descripcion, string estatus)
        {
            _log.Add(uid + " - Empresa: " + id_empresa + " Seccion:" + id_seccion + " Perfil: " + id_perfil + " Descripcion: " + descripcion + " Estatus: " + estatus + " - Ingresa clase ModuloNegocio metodo ModuloConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase ModuloNegocio método ModuloConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase ModuloNegocio método ModuloConsulta");

                vRespuesta.empresa = await _moduloInterface.ModuloConsulta(uid, id_empresa, id_seccion, id_perfil, descripcion, estatus, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase ModuloNegocio método ModuloConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase ModuloNegocio método ModuloConsulta");

                if (vRespuesta.empresa.id_empresa > 0)
                {
                    if (vRespuesta.empresa.seccion.Count > 0)
                    {
                        if (vRespuesta.empresa.seccion[0].modulo.Count > 0)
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
                _log.Add(uid + " - Excepcion en clase ModuloNegocio metodo ModuloConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase ModuloNegocio método ModuloConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase ModuloNegocio método ModuloConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase ModuloNegocio método ModuloConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mModuloRespuesta> ModuloAccion(string uid, int id_usuario, int operacion, [FromBody] mModulo modulo)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase ModuloNegocio metodo ModuloAccion");
            mModuloRespuesta vRespuesta = new mModuloRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase ModuloNegocio método ModuloAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase ModuloNegocio método ModuloAccion");

                string resultado = (await _moduloInterface.ModuloAccion(uid, id_usuario, operacion, modulo, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    _transaction.Commit();
                    _log.Add(uid + " - Commit clase ModuloNegocio método ModuloAccion");
                    vRespuesta.respuesta = true;
                    vRespuesta.descripcion = "Proceso realizado exitosamente.";
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase ModuloNegocio método ModuloAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase ModuloNegocio método ModuloAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.modulo = new List<mModulo>();
                _log.Add(uid + " - Excepcion en clase ModuloNegocio metodo ModuloAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase ModuloNegocio método ModuloAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase ModuloNegocio método ModuloAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase ModuloNegocio método ModuloAccion");
                }
            }

            return vRespuesta;
        }
    }
}
