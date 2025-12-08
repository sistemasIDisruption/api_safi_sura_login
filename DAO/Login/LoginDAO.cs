using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using NpgsqlTypes;
using System.Data;
using System.Threading.Tasks;
using System;

namespace api_safi_sura_login.DAO.Login
{
    public class LoginDAO : LoginInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();

        public LoginDAO(PostgreSQLConfiguracion connectionString) {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<string> LoginValidacion(string uid, int id_empresa, string usuario, string password, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase LoginDAO método LoginValidacion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase LoginDAO método LoginValidacion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase LoginDAO método LoginValidacion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_login";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_usuario", usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_password", password));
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
                        _log.Add(uid + " - Commit clase LoginDAO método LoginValidacion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase LoginDAO método LoginValidacion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase LoginDAO método LoginValidacion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase LoginDAO método LoginValidacion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase LoginDAO método LoginValidacion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase LoginDAO método LoginValidacion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
