using api_safi_sura_login.DAO.Parametro;
using api_safi_sura_login.DAO;
using api_safi_sura_login.Modelos.Empresa;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System;
using Npgsql;

namespace api_safi_sura_login.Negocio.Parametro
{
    public class ParametroNegocio
    {
        private readonly PostgreSQLInterface _postgreSQLInterface;
        private readonly ParametroInterface _parametroInterface;
        private NpgsqlConnection _session;
        NpgsqlTransaction _transaction = null;
        private Log _log = new Log();

        public ParametroNegocio(ParametroInterface ParametroInterface, PostgreSQLInterface postgreSQLInterface)
        {
            _parametroInterface = ParametroInterface;
            _postgreSQLInterface = postgreSQLInterface;
        }
        public async Task<mEmpresaRespuesta> ParametroConsulta(string uid, int id_empresa, int id_parametro, string estatus)
        {
            _log.Add(uid + " Empresa: " + id_empresa + " Parametro: " + id_parametro+ " Estatus: " + estatus + " - Ingresa clase ParametroNegocio metodo ParametroConsulta");
            mEmpresaRespuesta vRespuesta = new mEmpresaRespuesta();
            vRespuesta.uid = uid;

            try
            {
                _session = _postgreSQLInterface.dbConnection();
                _session.Open();
                _log.Add(uid + " - Crea conexión clase ParametroNegocio método ParametroConsulta");
                _transaction = _session.BeginTransaction();
                _log.Add(uid + " - Crea transaccion clase ParametroNegocio método ParametroConsulta");

                vRespuesta.empresa = await _parametroInterface.ParametroConsulta(uid, id_empresa, id_parametro, estatus, _session);

                _transaction.Commit();
                _transaction.Dispose();
                _log.Add(uid + " - Commit clase ParametroNegocio método ParametroConsulta");
                _session.Close();
                _log.Add(uid + " - Cierra conexión clase ParametroNegocio método ParametroConsulta");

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
                _log.Add(uid + " - Excepcion en clase ParametroNegocio metodo ParametroConsulta: " + ex.ToString());

                if (_session != null)
                {
                    _transaction.Rollback();
                    _log.Add(uid + " - Rollback clase ParametroNegocio método ParametroConsulta");
                    _session.Close();
                    _log.Add(uid + " - Cierra conexión clase ParametroNegocio método ParametroConsulta");
                }
            }
            finally
            {
                if (_session != null)
                {
                    _session.Dispose();
                    _session.Close();
                    _log.Add(uid + " - Finally Cierra conexión clase ParametroNegocio método ParametroConsulta");
                }
            }

            return vRespuesta;
        }
    }
}
