using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Usuario;
using System;
using System.Data;
using NpgsqlTypes;
using System.Linq;

namespace api_safi_sura_login.DAO.Usuario
{
    public class UsuarioDAO : UsuarioInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();

        public UsuarioDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }   

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> UsuarioConsulta(string uid, int id_empresa, int id_usuario, string usuario, string nombre, string token, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase UsuarioDAO método UsuarioConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qIdUsuario = string.Empty;
            string qUsuario = string.Empty;
            string qNombre = string.Empty; 
            string qToken = string.Empty;
            string qEstatus = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase UsuarioDAO método UsuarioConsulta");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase UsuarioDAO método UsuarioConsulta");
                    bandera = true;
                }

                if (id_usuario > 0)
                    qIdUsuario = " AND us.id_usuario = " + id_usuario;

                if (usuario != "-")
                    qEstatus = " AND (UPPER(usuario) = UPPER('" + usuario + "')) OR (UPPER(email) = UPPER('" + usuario + "')) ";

                if (nombre != "-")
                    qNombre = " AND nombreCompleto(us.id_empresa, 'A', us.nombre_1, us.nombre_2, us.apellido_paterno, us.apellido_materno) LIKE '%" + nombre + "%' ";

                if (token != "-")
                    qEstatus = " AND us.token = '" + token + "' "; 
                
                if (estatus != "T")
                    qEstatus = " AND us.estatus = '" + estatus + "' ";

                var sql = " SELECT em.id_empresa " +
                    "            , em.descripcion " +
                    "            , CASE WHEN em.estatus = 'A' THEN 'ACTIVO' WHEN em.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "            , us.id_empresa " +
                    "            , us.id_usuario " +
                    "            , us.nombre_1 " +
                    "            , COALESCE(us.nombre_2, '') nombre_2 " +
                    "            , us.apellido_paterno " +
                    "            , COALESCE(us.apellido_materno, '') apellido_materno " +
                    "            , nombreCompleto(us.id_empresa, 'A', us.nombre_1, us.nombre_2, us.apellido_paterno, us.apellido_materno) nombre_completo " +
                    "            , us.usuario " +
                    "            , us.password " +
                    "            , COALESCE(us.token, '') token" +
                    "            , us.email " +
                    "            , us.intento " +
                    "            , CASE WHEN us.estatus = 'A' THEN 'ACTIVO' WHEN us.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "         FROM empresa em " +
                    "         JOIN usuario us ON em.id_empresa = us.id_empresa " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qIdUsuario +
                    "            " + qUsuario +
                    "            " + qNombre +
                    "            " + qToken + 
                    "            " + qEstatus +
                    "     ORDER BY nombreCompleto(us.id_empresa, 'A', us.nombre_1, us.nombre_2, us.apellido_paterno, us.apellido_materno) ";

                mEmpresa vEmpresa = new mEmpresa();
                List<mUsuario> lUsuario = new List<mUsuario>();

                var result = await session.QueryAsync<mEmpresa, mUsuario, mEmpresa>(sql,
                    (empresa, usuario) =>
                    {
                        if (vEmpresa.id_empresa == 0)
                        {
                            empresa.usuario = new List<mUsuario> { usuario };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.usuario.Any(x => x.id_usuario == usuario.id_usuario))
                            {
                                vEmpresa.usuario.Add(usuario);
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
                        _log.Add(uid + " - Commit clase UsuarioDAO método UsuarioConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioDAO método UsuarioConsulta");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase UsuarioDAO método UsuarioConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioDAO método UsuarioConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioDAO método UsuarioConsulta");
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
                        _log.Add(uid + " - Finally Cierra conexión clase UsuarioDAO método UsuarioConsulta");
                    }
                }
            }

            return resultado;
        }

        public async Task<string> UsuarioAccion(string uid, int id_usuario, int operacion, mUsuario usuario, NpgsqlConnection session)
        {
            _log.Add(uid + " - Usuario: " + id_usuario + " - Operacion: " + operacion + " - Ingresa a clase UsuarioDAO método UsuarioAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase UsuarioDAO método UsuarioAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase UsuarioDAO método UsuarioAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_usuario";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", usuario.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario", usuario.id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_nombre_1", usuario.nombre_1));
                command.Parameters.Add(new NpgsqlParameter("@p_nombre_2", usuario.nombre_2));
                command.Parameters.Add(new NpgsqlParameter("@p_apellido_paterno", usuario.apellido_paterno));
                command.Parameters.Add(new NpgsqlParameter("@p_apellido_materno", usuario.apellido_materno));
                command.Parameters.Add(new NpgsqlParameter("@p_usuario", usuario.usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_pasword", usuario.password));
                command.Parameters.Add(new NpgsqlParameter("@p_token", usuario.token));
                command.Parameters.Add(new NpgsqlParameter("@p_email", usuario.email));
                command.Parameters.Add(new NpgsqlParameter("@p_intento", usuario.intento));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario_log", id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_estatus", usuario.estatus));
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
                        _log.Add(uid + " - Commit clase UsuarioDAO método UsuarioAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioDAO método UsuarioAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase UsuarioDAO método UsuarioAccion: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioDAO método UsuarioAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioDAO método UsuarioAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase UsuarioDAO método UsuarioAccion");
                    }
                }
            }

            return resutaldo;

        }
    }
}
