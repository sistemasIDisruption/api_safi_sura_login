using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.Modulo;
using Dapper;
using api_safi_sura_login.Modelos.Seccion;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Linq;
using System.Xml;

namespace api_safi_sura_login.DAO.Modulo
{
    public class ModuloDAO : ModuloInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();
        public ModuloDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> ModuloConsulta(string uid, int id_empresa, int id_seccion, int id_modulo, string descripcion, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase ModuloDAO método ModuloConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qSeccion = string.Empty; 
            string qModulo = string.Empty; 
            string qDescripcion = string.Empty; 
            string qEstatus = string.Empty;
            
            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase ModuloDAO método ModuloConsulta");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase ModuloDAO método ModuloConsulta");
                    bandera = true;
                }

                if (id_seccion > 0)
                    qSeccion = " AND mo.id_seccion = '" + id_seccion + "' ";

                if (id_modulo > 0)
                    qModulo = " AND mo.id_modulo = '" + id_modulo + "' ";

                if (descripcion != "-")
                    qDescripcion = " AND mo.descripcion LIKE '%" + descripcion + "%' ";

                if (estatus != "T")
                    qEstatus = " AND mo.estatus = '" + estatus + "' ";

                var sql = " SELECT em.id_empresa " +
                    "            , em.descripcion " +
                    "            , em.estatus " +
                    "            , se.id_empresa " +
                    "            , se.id_seccion " + 
                    "            , se.descripcion " +
                    "            , se.estatus " +
                    "            , mo.id_seccion " +
                    "            , mo.id_modulo " +
                    "            , mo.descripcion " +
                    "            , CASE WHEN mo.estatus = 'A' THEN 'ACTIVO' WHEN mo.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "            , mo.visible " +
                    "            , mo.orden " +
                    "         FROM empresa em " +
                    "         JOIN seccion se ON em.id_empresa = se.id_empresa " +
                    "         JOIN modulo mo ON se.id_empresa = mo.id_empresa AND se.id_seccion = mo.id_seccion AND mo.visible = 'S' " +
                    "        WHERE em.id_empresa = " + id_empresa + 
                    "            " + qSeccion + 
                    "            " + qModulo + 
                    "            " + qDescripcion + 
                    "            " + qEstatus + 
                    "     ORDER BY mo.id_modulo ";

                mEmpresa vEmpresa = new mEmpresa();

                var result = await session.QueryAsync<mEmpresa, mSeccion, mModulo, mEmpresa>(sql,
                    (empresa, seccion, modulo) =>
                    {
                        if (modulo != null)
                            modulo.id_empresa = empresa.id_empresa;

                        if (vEmpresa.id_empresa == 0)
                        {
                            seccion.modulo = new List<mModulo> { modulo };
                            empresa.seccion = new List<mSeccion> { seccion };
                            vEmpresa =empresa;
                        }
                        else
                        {
                            if (!vEmpresa.seccion.Any(x => x.id_seccion == seccion.id_seccion))
                            {
                                seccion.modulo = new List<mModulo> { modulo };
                                vEmpresa.seccion.Add(seccion);
                            }
                            else
                            {
                                int indexSec = vEmpresa.seccion.FindIndex(x => x.id_seccion == seccion.id_seccion);
                                if (!vEmpresa.seccion[indexSec].modulo.Any(x => x.id_modulo == modulo.id_modulo))
                                {
                                    vEmpresa.seccion[indexSec].modulo.Add(modulo);
                                }
                            }
                        }
                        return null;
                    }, null, null, true, "id_empresa, id_seccion");

                resultado = vEmpresa;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase ModuloDAO método ModuloConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ModuloDAO método ModuloConsulta");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase ModuloDAO método ModuloConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase ModuloDAO método ModuloConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ModuloDAO método ModuloConsulta");
                    }

                }
            }
            finally
            {
                if (bandera)
                {
                    if (session != null)
                    {
                        session.Dispose();
                        session.Close();
                        _log.Add(uid + " - Finally Cierra conexión clase ModuloDAO método ModuloConsulta");
                    }
                }
            }

            return resultado;

        }

        public async Task<string> ModuloAccion(string uid, int id_usuario, int operacion, mModulo modulo, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase ModuloDAO método ModuloAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase ModuloDAO método ModuloAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase ModuloDAO método ModuloAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_modulo";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", modulo.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_seccion", modulo.id_seccion)); 
                command.Parameters.Add(new NpgsqlParameter("@p_id_modulo", modulo.id_modulo));
                command.Parameters.Add(new NpgsqlParameter("@p_descripcion", modulo.descripcion));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario_log", id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_estatus", modulo.estatus));
                command.Parameters.Add(new NpgsqlParameter("@p_orden", modulo.orden));
                command.Parameters.Add(new NpgsqlParameter("@p_operacion", operacion));
                NpgsqlParameter outParm = new NpgsqlParameter("@o_mensaje", NpgsqlDbType.Varchar) { Direction = ParameterDirection.Output };
                command.Parameters.Add(outParm);

                var res = command.ExecuteNonQuery();
                resutaldo = outParm.Value.ToString();

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase ModuloDAO método ModuloAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ModuloDAO método ModuloAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase ModuloDAO método ModuloAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase ModuloDAO método ModuloAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ModuloDAO método ModuloAccion");
                    }

                }
            }
            finally
            {
                if (bandera)
                {
                    if (session != null)
                    {
                        session.Dispose();
                        session.Close();
                        _log.Add(uid + " - Finally Cierra conexión clase ModuloDAO método ModuloAccion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
