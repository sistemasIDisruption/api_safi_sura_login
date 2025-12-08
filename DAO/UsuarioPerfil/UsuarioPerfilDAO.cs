using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.Modelos.Seccion;
using Dapper;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.UsuarioPerfil;
using api_safi_sura_login.Modelos.Usuario;
using System.Linq;

namespace api_safi_sura_login.DAO.UsuarioPerfil
{
    public class UsuarioPerfilDAO : UsuarioPerfilInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();
        public UsuarioPerfilDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> UsuarioPerfilConsulta(string uid, int id_empresa, int id_usuario, int id_perfil, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase UsuarioPerfilDAO método UsuarioPerfilConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qUsuario = string.Empty;
            string qPerfil = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase UsuarioPerfilDAO método ModuloLista");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase UsuarioPerfilDAO método ModuloLista");
                    bandera = true;
                }

                if (id_usuario > 0)
                    qUsuario = " AND up.id_usuario = " + id_usuario;

                if (id_perfil > 0)
                    qPerfil = " AND up.id_perfil = " + id_perfil;

                var sql = " SELECT em.id_empresa " +
                    "    		 , em.descripcion " +
                    "            , CASE WHEN em.estatus = 'A' THEN 'ACTIVO' WHEN em.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "            , us.id_empresa " +
                    "            , us.id_usuario " +
                    "            , us.nombre_1 " +
                    "            , us.nombre_2 " +
                    "            , us.apellido_paterno " +
                    "            , us.apellido_materno " +
                    "            , concat ( case when us.apellido_paterno = null then '' else us.apellido_paterno end " +
                    "                     , case when us.apellido_materno = null then '' else ' ' || us.apellido_materno end " +
			 	    "                     , case when us.nombre_1 = null then '' else ' ' || us.nombre_1 end " +
			 	    "                     , case when us.nombre_2 = null then '' else ' ' || us.nombre_2 end) nombre_completo " +
                    "            , us.usuario " +
                    "            , us.password " +
                    "            , us.token " +
                    "            , us.email " +
                    "            , us.intento " +
                    "            , CASE WHEN us.estatus = 'A' THEN 'ACTIVO' WHEN us.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "            , up.id_perfil " +
                    "            , pe.descripcion " +
                    "            , CASE WHEN pe.estatus = 'A' THEN 'ACTIVO' WHEN pe.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "         FROM empresa em " +
                    "         JOIN usuario_perfil up ON em.id_empresa = up.id_empresa " +
                    "         JOIN usuario us ON up.id_empresa = us.id_empresa AND up.id_usuario = us.id_usuario " +
                    "         JOIN perfil pe ON up.id_empresa = us.id_empresa AND up.id_perfil = pe.id_perfil " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qUsuario +
                    "            " + qPerfil +
                    "     ORDER BY em.id_empresa ";

                mEmpresa vEmpresa = new mEmpresa();
                List<mUsuario> lUsuario = new List<mUsuario>();

                var result = await session.QueryAsync<mEmpresa, mUsuario, mPerfil, mEmpresa>(sql,
                    (empresa, usuario, perfil) =>
                    {
                        if (perfil != null)
                            perfil.id_empresa = empresa.id_empresa;

                        if (usuario != null)
                            usuario.id_empresa = empresa.id_empresa;

                        if (vEmpresa.id_empresa == 0)
                        {
                            usuario.perfil = new List<mPerfil> { perfil };
                            empresa.usuario = new List<mUsuario> { usuario };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.usuario.Any(x => x.id_usuario == usuario.id_usuario))
                            {
                                usuario.perfil = new List<mPerfil> { perfil };
                                vEmpresa.usuario.Add(usuario);
                            }
                            else
                            {
                                int indexUsu = vEmpresa.usuario.FindIndex(x => x.id_usuario == usuario.id_usuario);
                                if (!vEmpresa.usuario[indexUsu].perfil.Any(x => x.id_perfil == perfil.id_perfil))
                                {
                                    vEmpresa.usuario[indexUsu].perfil.Add(perfil);
                                }
                            }
                        }
                        return null;
                    }, null, null, true, "id_empresa, id_usuario, id_perfil");

                resultado = vEmpresa;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase UsuarioPerfilDAO método ModuloLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioPerfilDAO método ModuloLista");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase UsuarioPerfilDAO método UsuarioPerfilConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioPerfilDAO método UsuarioPerfilConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioPerfilDAO método UsuarioPerfilConsulta");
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
                        _log.Add(uid + " - Finally Cierra conexión clase UsuarioPerfilDAO método UsuarioPerfilConsulta");
                    }
                }
            }

            return resultado;
        }

        public async Task<string> UsuarioPerfilAccion(string uid, int operacion, mUsuarioPerfil perfilModulo, NpgsqlConnection session)
        {
             _log.Add(uid + " - Ingresa a clase UsuarioPerfilDAO método UsuarioPerfilAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_usuario_perfil";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", perfilModulo.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_usuario", perfilModulo.id_usuario));
                command.Parameters.Add(new NpgsqlParameter("@p_id_perfil", perfilModulo.id_perfil));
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
                        _log.Add(uid + " - Commit clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase UsuarioPerfilDAO método UsuarioPerfilAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase UsuarioPerfilDAO método UsuarioPerfilAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase UsuarioPerfilDAO método UsuarioPerfilAccion");
                    }
                }
            }

            return resutaldo;

        }
    }
}
