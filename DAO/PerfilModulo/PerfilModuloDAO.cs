using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.PerfilModulo;
using Dapper;
using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Perfil;
using api_safi_sura_login.Modelos.Modulo;
using api_safi_sura_login.Modelos.Seccion;
using System.Linq;

namespace api_safi_sura_login.DAO.PerfilModulo
{
    public class PerfilModuloDAO : PerfilModuloInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();
        public PerfilModuloDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }

        public async Task<mEmpresa> PerfilModuloConsulta(string uid, int id_empresa, int id_perfil, int id_seccion, int id_modulo, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase PerfilModuloDAO método PerfilModuloConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qPerfil = string.Empty;
            string qSeccion = string.Empty;
            string qModulo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase PerfilModuloDAO método PerfilModuloConsulta");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase PerfilModuloDAO método PerfilModuloConsulta");
                    bandera = true;
                }

                if (id_perfil > 0)
                    qPerfil = " AND pm.id_perfil = " + id_perfil;

                if (id_seccion > 0)
                    qSeccion = " AND pm.id_seccion = " + id_seccion;

                if (id_modulo > 0)
                    qModulo = " AND pm.id_modulo = " + id_modulo;

                var sql = " SELECT em.id_empresa " +
                    "   		 , em.descripcion " +
                    "            , em.estatus " +
                    "            , pe.id_empresa " +
                    "            , pe.id_perfil " +
                    "            , pe.descripcion " +
                    "            , pe.estatus " +
                    "            , se.id_seccion " +
                    "            , se.descripcion " +
                    "            , se.estatus " +
                    "            , mo.id_modulo " +
                    "            , mo.descripcion " +
                    "            , mo.estatus " +
                    "            , mo.orden " +
                    "         FROM empresa em " +
                    "         JOIN perfil_modulo pm ON em.id_empresa = pm.id_empresa " +
                    "         JOIN perfil pe ON pm.id_empresa = pe.id_empresa AND pm.id_perfil = pe.id_perfil " +
                    "         JOIN seccion se ON pm.id_empresa = se.id_empresa AND pm.id_seccion = se.id_seccion " +
                    "         JOIN modulo mo ON pm.id_empresa = mo.id_empresa AND pm.id_modulo = mo.id_modulo AND mo.visible = 'S' " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qPerfil +
                    "            " + qSeccion +
                    "            " + qModulo +
                    "     ORDER BY pe.id_perfil, se.id_seccion, mo.id_modulo ";

                mEmpresa vEmpresa = new mEmpresa();
                List<mPerfil> lPerfil = new List<mPerfil>();
                List<mSeccion> lSeccion = new List<mSeccion>();

                var result = await session.QueryAsync<mEmpresa, mPerfil, mSeccion, mModulo, mEmpresa>(sql,
                    (empresa, perfil, seccion, modulo) =>
                    {
                        if (modulo != null)
                        {
                            modulo.id_empresa = empresa.id_empresa;
                            modulo.id_seccion = seccion.id_seccion;
                        }

                        if (seccion != null)
                            seccion.id_empresa = empresa.id_empresa;

                        if (perfil != null)
                            perfil.id_empresa = empresa.id_empresa;

                        if (vEmpresa.id_empresa == 0)
                        {
                            seccion.modulo = new List<mModulo> { modulo };
                            perfil.seccion = new List<mSeccion> { seccion };
                            empresa.perfil = new List<mPerfil> { perfil };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.perfil.Any(x => x.id_perfil == perfil.id_perfil))
                            {
                                seccion.modulo = new List<mModulo> { modulo };
                                perfil.seccion = new List<mSeccion> { seccion };
                                vEmpresa.perfil.Add(perfil);
                            }
                            else
                            {
                                int indexPer = vEmpresa.perfil.FindIndex(x => x.id_perfil == perfil.id_perfil);
                                if (!vEmpresa.perfil[indexPer].seccion.Any(x => x.id_seccion == seccion.id_seccion))
                                {
                                    seccion.modulo = new List<mModulo> { modulo };
                                    vEmpresa.perfil[indexPer].seccion.Add(seccion);
                                }
                                else
                                {
                                    int indexSec = vEmpresa.perfil[indexPer].seccion.FindIndex(x => x.id_seccion == seccion.id_seccion);
                                    if (!vEmpresa.perfil[indexPer].seccion[indexSec].modulo.Any(x => x.id_modulo == modulo.id_modulo))
                                    {
                                        vEmpresa.perfil[indexPer].seccion[indexSec].modulo.Add(modulo);
                                    }
                                }
                            }
                        }
                        return null;
                    }, null, null, true, "id_empresa, id_perfil, id_seccion, id_modulo");

                resultado = vEmpresa;

                if (bandera)
                {

                    if (session != null)
                    {
                        transaction.Commit();
                        transaction.Dispose();
                        _log.Add(uid + " - Commit clase PerfilModuloDAO método PerfilModuloConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilModuloDAO método PerfilModuloConsulta");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase PerfilModuloDAO método PerfilModuloConsulta: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase PerfilModuloDAO método PerfilModuloConsulta");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilModuloDAO método PerfilModuloConsulta");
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
                        _log.Add(uid + " - Finally Cierra conexión clase PerfilModuloDAO método PerfilModuloConsulta");
                    }
                }
            }

            return resultado;

        }

        public async Task<string> PerfilModuloAccion(string uid, int operacion, mPerfilModulo perfilModulo, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase PerfilModuloDAO método PerfilModuloAccion");
            bool bandera = false;
            NpgsqlTransaction transaction = null;
            string resutaldo = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase PerfilModuloDAO método PerfilModuloAccion");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase PerfilModuloDAO método PerfilModuloAccion");
                    bandera = true;
                }

                IDbCommand command = session.CreateCommand();
                command.CommandText = "sp_perfil_modulo";
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add(new NpgsqlParameter("@p_id_empresa", perfilModulo.id_empresa));
                command.Parameters.Add(new NpgsqlParameter("@p_id_perfil", perfilModulo.id_perfil));
                command.Parameters.Add(new NpgsqlParameter("@p_id_modulo", perfilModulo.id_modulo));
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
                        _log.Add(uid + " - Commit clase PerfilModuloDAO método PerfilModuloAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilModuloDAO método PerfilModuloAccion");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase PerfilModuloDAO método PerfilModuloAccion: " + ex.Message);
                resutaldo = "0 " + ex.Message;

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase PerfilModuloDAO método PerfilModuloAccion");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase PerfilModuloDAO método PerfilModuloAccion");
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
                        _log.Add(uid + " - Finally Cierra conexión clase PerfilModuloDAO método PerfilModuloAccion");
                    }
                }
            }

            return resutaldo;

        }

    }
}
