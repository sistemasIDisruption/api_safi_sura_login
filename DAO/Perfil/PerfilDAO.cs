using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.Perfil;
using Dapper;
using api_safi_sura_login.Modelos.Seccion;
using System.Linq;

namespace api_safi_sura_login.DAO.Perfil
{
    public class PerfilDAO : PerfilInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();
        public PerfilDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> PerfilConsulta(string uid, int id_empresa, int id_perfil, string descripcion, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase PerfilDAO método PerfilConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qPerfil = string.Empty;
            string qDescripcion = string.Empty;
            string qEstatus = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase PerfilDAO método PerfilConsulta");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase PerfilDAO método PerfilConsulta");
                    bandera = true;
                }

                if(id_perfil > 0)
                    qPerfil = " AND pe.id_perfil = '" + id_perfil + "' ";
                
                if (descripcion != "-")
                    qDescripcion = " AND pe.descripcion LIKE '%" + descripcion + "%' ";

                if (estatus != "T")
                    qEstatus = " AND pe.estatus = '" + estatus + "' ";               

                var sql = " SELECT em.id_empresa " +
                    "            , em.descripcion " +
                    "            , em.estatus " +
                    "            , pe.id_empresa " +
                    "            , pe.id_perfil " +
                    "            , pe.descripcion " +
                    "            , CASE WHEN pe.estatus = 'A' THEN 'ACTIVO' WHEN pe.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "         FROM empresa em " +
                    "         JOIN perfil pe ON em.id_empresa = pe.id_empresa " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qPerfil +
                    "            " + qDescripcion +
                    "            " + qEstatus +
                    "     ORDER BY pe.id_perfil ";

                mEmpresa vEmpresa = new mEmpresa();
                var result = await session.QueryAsync<mEmpresa, mPerfil, mEmpresa>(sql,
                    (empresa, perfil) =>
                    {
                        if (vEmpresa.id_empresa == 0)
                        {
                            empresa.perfil = new List<mPerfil> { perfil };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.perfil.Any(x => x.id_perfil == perfil.id_perfil))
                            {
                                vEmpresa.perfil.Add(perfil);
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
                        _log.Add(uid + " - Commit clase PerfilDAO método PerfilConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilDAO método PerfilConsulta");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase PerfilDAO método PerfilConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase PerfilDAO método PerfilConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilDAO método PerfilConsulta");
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
                        _log.Add(uid + " - Finally Cierra conexión clase PerfilDAO método PerfilConsulta");
                    }
                }
            }

            return resultado;

        }

        public async Task<string> PerfilAccion(string uid, int id_usuario, int operacion, mPerfil perfil, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase PerfilDAO método PerfilAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase PerfilDAO método PerfilAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase PerfilDAO método PerfilAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_perfil";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", perfil.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_perfil", perfil.id_perfil));
                command.Parameters.Add(new NpgsqlParameter("@p_descripcion", perfil.descripcion));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario_log", id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_estatus", perfil.estatus));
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
                        _log.Add(uid + " - Commit clase PerfilDAO método PerfilAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilDAO método PerfilAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase PerfilDAO método PerfilAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase PerfilDAO método PerfilAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilDAO método PerfilAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase PerfilDAO método PerfilAccion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
