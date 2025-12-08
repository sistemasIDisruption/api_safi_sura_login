using api_safi_sura_login.DAO;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using api_safi_sura_login.DAO.Perfil;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.PerfilModulo;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Usuario;
using api_safi_sura_login.DAO.PerfilModulo;

namespace api_safi_sura_login.Negocio.Perfil
{
    public class PerfilNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly PerfilInterface _perfilInterface;
        private readonly PerfilModuloInterface _perfilModuloInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();
        public PerfilNegocio(PerfilInterface PerfilInterface, PerfilModuloInterface perfilModuloInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _perfilInterface = PerfilInterface;
            _perfilModuloInterface = perfilModuloInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }

        public async Task<mEmpresaRespuesta> PerfilConsulta(string uid, int id_empresa, int id_perfil, string descripcion, string estatus)
        {
            _log.Add(uid + " Empresa: " + id_empresa + " Perfil: " + id_perfil + " Descripcion: " + descripcion + " Estatus: " + estatus + " - Ingresa clase PerfilNegocio metodo PerfilConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase PerfilNegocio método PerfilConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase PerfilNegocio método PerfilConsulta");

                vRespuesta.empresa = await _perfilInterface.PerfilConsulta(uid, id_empresa, id_perfil, descripcion, estatus, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase PerfilNegocio método PerfilConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase PerfilNegocio método PerfilConsulta");

                if (vRespuesta.empresa.id_empresa > 0)
                {
                    if (vRespuesta.empresa.perfil.Count > 0)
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
                _log.Add(uid + " - Excepcion en clase PerfilNegocio metodo PerfilConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilNegocio método PerfilConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase PerfilNegocio método PerfilConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase PerfilNegocio método PerfilConsulta");
                }
            }

            return vRespuesta;
        }

        public async Task<mPerfilRespuesta> PerfilAccion(string uid, int id_usuario, int operacion, [FromBody] mPerfil perfil)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa clase PerfilNegocio metodo PerfilAccion");
            mPerfilRespuesta vRespuesta = new mPerfilRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase PerfilNegocio método PerfilAccion");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase PerfilNegocio método PerfilAccion");

                string resultado = (await _perfilInterface.PerfilAccion(uid, id_usuario, operacion, perfil, _session));

                if (resultado.Substring(0, 1) == "1")
                {
                    if (operacion == 3)
                    {
                        _transaction.Commit();
                        _log.Add(uid + " - Commit clase PerfilNegocio método PerfilAccion");
                        vRespuesta.respuesta = true;
                        vRespuesta.descripcion = "Proceso realizado exitosamente.";
                    }
                    else 
                    { 
                        if (operacion == 1)
                        {
                            perfil.id_perfil = Int32.Parse(resultado.Split('|')[1].ToString());
                        }

                        List<mModulo> lModulo = new List<mModulo>();

                        foreach (var iSeccion in perfil.seccion)
                        {
                            foreach (var iModulo in iSeccion.modulo)
                            {
                                lModulo.Add(iModulo);
                            }
                        }

                        mPerfilModulo perfilModulo = new mPerfilModulo();
                        int[] modulo = new int[lModulo.Count];
                        int index = 0;
                        foreach (var item in lModulo)
                        {
                            modulo[index] = item.id_modulo;
                            index++;
                        }

                        perfilModulo.id_empresa = perfil.id_empresa;
                        perfilModulo.id_perfil = perfil.id_perfil;
                        perfilModulo.id_modulo = modulo;

                        resultado = await _perfilModuloInterface.PerfilModuloAccion(uid, operacion, perfilModulo, _session);

                        if (resultado.Substring(0, 1) == "1")
                        {
                            _transaction.Commit();
                            _log.Add(uid + " - Commit clase PerfilNegocio método PerfilAccion");
                            vRespuesta.respuesta = true;
                            vRespuesta.descripcion = "Proceso realizado exitosamente.";
                        }
                        else
                        {
                            vRespuesta.respuesta = false;
                            vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                            _transaction.Rollback();
                            _log.Add(uid + " - Rollback clase PerfilNegocio método PerfilAccion");
                        }
                    }
                }
                else
                {
                    vRespuesta.respuesta = false;
                    vRespuesta.descripcion = "Ocurrio un error en el proceso: " + resultado.Substring(2, resultado.Length - 2);
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilNegocio método PerfilAccion");
                }

                _transaction.Dispose();
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase PerfilNegocio método PerfilAccion");
            }
            catch (Exception ex)
            {
                vRespuesta.respuesta = false;
                vRespuesta.descripcion = "Ocurrio una excepción en el proceso: " + ex.ToString();
                vRespuesta.perfil = new List<mPerfil>();
                _log.Add(uid + " - Excepcion en clase PerfilNegocio metodo PerfilAccion: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase PerfilNegocio método PerfilAccion");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase PerfilNegocio método PerfilAccion");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase PerfilNegocio método PerfilAccion");
                }
            }

            return vRespuesta;
        }
    }
}
