using Dapper;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.Seccion;
using api_safi_sura_login.Modelos.Empresa;
using System.Linq;

namespace api_safi_sura_login.DAO.Seccion
{
    public class SeccionDAO : SeccionInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();

        public SeccionDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> SeccionConsulta(string uid, int id_empresa, int id_seccion, string descripcion, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase SeccionDAO método SeccionConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qSeccion = string.Empty;
            string qDescripcion = string.Empty;
            string qEstatus = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase SeccionDAO método SeccionLista");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase SeccionDAO método SeccionLista");
                    bandera = true;
                }

                if (id_seccion > 0)
                    qSeccion = " AND se.id_seccion = " + id_seccion;

                if (descripcion != "-")
                    qDescripcion = " AND se.descripcion LIKE '%" + descripcion + "%' ";

                if (estatus != "T")
                    qEstatus = " AND se.estatus = '" + estatus + "' ";

                var sql = " SELECT em.id_empresa " +
                    "            , em.descripcion " +
                    "            , em.estatus " +
                    "            , se.id_empresa " +
                    "            , se.id_seccion" +
                    "            , se.descripcion " +
                    "            , CASE WHEN se.estatus = 'A' THEN 'ACTIVO' WHEN se.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "         FROM empresa em " +
                    "         JOIN seccion se ON se.id_empresa = em.id_empresa AND se.visible = 'S' " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qSeccion +
                    "            " + qDescripcion +
                    "            " + qEstatus +
                    "     ORDER BY se.id_seccion ";

                mEmpresa vEmpresa = new mEmpresa();

                var result = await session.QueryAsync<mEmpresa, mSeccion, mEmpresa>(sql,
                    (empresa, seccion) =>
                    {
                        if (vEmpresa.id_empresa == 0)
                        {
                            empresa.seccion = new List<mSeccion> { seccion };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.seccion.Any(x => x.id_seccion == seccion.id_seccion))
                            {
                                vEmpresa.seccion.Add(seccion);
                            }
                        }

                        return null;
                    }, null, null, true, "id_empresa");

                resultado = vEmpresa;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase SeccionDAO método SeccionLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase SeccionDAO método SeccionLista");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase SeccionDAO método SeccionConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase SeccionDAO método SeccionConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase SeccionDAO método SeccionConsulta");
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
                        _log.Add(uid + " - Finally Cierra conexión clase SeccionDAO método SeccionConsulta");
                    }
                }
            }

            return resultado;
        }

        public async Task<string> SeccionAccion(string uid, int id_usuario, int operacion, mSeccion seccion, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase SeccionDAO método SeccionAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase SeccionDAO método SeccionAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase SeccionDAO método SeccionAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_seccion";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", seccion.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_seccion", seccion.id_seccion));
                command.Parameters.Add(new NpgsqlParameter("@p_descripcion", seccion.descripcion));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario_log", id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_estatus", seccion.estatus));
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
                        _log.Add(uid + " - Commit clase SeccionDAO método SeccionAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase SeccionDAO método SeccionAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase SeccionDAO método SeccionAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase SeccionDAO método SeccionAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase SeccionDAO método SeccionAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase SeccionDAO método SeccionAccion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
