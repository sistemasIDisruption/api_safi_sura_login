using Dapper;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.Empresa;

namespace api_safi_sura_login.DAO.Empresa
{
    public class EmpresaDAO : EmpresaInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();

        public EmpresaDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<IEnumerable<mEmpresa>> EmpresaLista(string uid, string descripcion, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase EmpresaDAO método EmpresaLista");
            bool bandera = false;
            IEnumerable<mEmpresa> resultado = null;
            NpgsqlTransaction transaction = null;
            string qDescripcion = string.Empty;
            string qEstatus = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase EmpresaDAO método EmpresaLista");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase EmpresaDAO método EmpresaLista");
                    bandera = true;
                }

                if (descripcion != "-")
                    qDescripcion = " AND descripcion LIKE '%" + descripcion + "%' ";

                if (estatus != "T")
                    qEstatus = " AND estatus = '" + estatus + "' ";

                var sql = " SELECT id_empresa " +
                        "        , descripcion " +
                        "        , CASE WHEN estatus = 'A' THEN 'ACTIVO' WHEN estatus = 'I' THEN 'INACTIVO' END estatus " +
                        "     FROM empresa " +
                        "    WHERE 1 = 1 " +
                        "        " + qDescripcion +
                        "        " + qEstatus +
                        " ORDER BY id_empresa ";

                resultado = await session.QueryAsync<mEmpresa>(sql, new { });

                if (bandera)
                {

                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase EmpresaDAO método EmpresaLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaLista");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase EmpresaDAO método EmpresaLista: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase EmpresaDAO método EmpresaLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaLista");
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
                        _log.Add(uid + " - Finally Cierra conexión clase EmpresaDAO método EmpresaLista");
                    }
                }
            }

            return resultado;

        }

        public async Task<mEmpresa> EmpresaUnico(string uid, int id_empresa, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase EmpresaDAO método EmpresaUnico");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase EmpresaDAO método EmpresaUnico");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase EmpresaDAO método EmpresaUnico");
                    bandera = true;
                }

                var sql = "SELECT id_empresa, descripcion, estatus FROM empresa WHERE id_empresa = @id_empresa";

                resultado = await session.QueryFirstOrDefaultAsync<mEmpresa>(sql, new { id_empresa });

                if (bandera)
                {

                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase EmpresaDAO método EmpresaUnico");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaUnico");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase EmpresaDAO método EmpresaUnico: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase EmpresaDAO método EmpresaUnico");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaUnico");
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
                        _log.Add(uid + " - Finally Cierra conexión clase EmpresaDAO método EmpresaUnico");
                    }
                }
            }

            return resultado;
        }

        public async Task<string> EmpresaAccion(string uid, int id_usuario, int operacion, mEmpresa empresa, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase EmpresaDAO método EmpresaAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase EmpresaDAO método EmpresaAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase EmpresaDAO método EmpresaAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_empresa";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", empresa.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_descripcion", empresa.descripcion));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario_log", id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_estatus", empresa.estatus));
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
                        _log.Add(uid + " - Commit clase EmpresaDAO método EmpresaAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase EmpresaDAO método EmpresaAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase EmpresaDAO método EmpresaAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase EmpresaDAO método EmpresaAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase EmpresaDAO método EmpresaAccion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
