using api_safi_sura_login.Modelos.Empresa;
using api_safi_sura_login.Modelos.Perfil;
using Npgsql;
using System.Threading.Tasks;
using System;
using api_safi_sura_login.Modelos.Parametro;
using Dapper;
using System.Collections.Generic;
using System.Linq;

namespace api_safi_sura_login.DAO.Parametro
{
    public class ParametroDAO : ParametroInterface
    {
        private PostgreSQLConfiguracion _connectionString;
        private Log _log = new Log();

        public ParametroDAO(PostgreSQLConfiguracion connectionString)
        {
            _connectionString = connectionString;
        }

        protected NpgsqlConnection dbConnection()
        {
            return new NpgsqlConnection(_connectionString.ConnectionString);
        }
        public async Task<mEmpresa> ParametroConsulta(string uid, int id_empresa, int id_parametro, string estatus, NpgsqlConnection session)
        {
            _log.Add(uid + " - Ingresa a clase ParametroDAO método ParametroConsulta");
            bool bandera = false;
            mEmpresa resultado = null;
            NpgsqlTransaction transaction = null;
            string qParametro = string.Empty;
            string qEstatus = string.Empty;

            try
            {
                if (session == null)
                {
                    session = dbConnection();
                    session.Open();
                    _log.Add(uid + " - Crea conexión clase ParametroDAO método ParametroConsulta");
                    transaction = session.BeginTransaction();
                    _log.Add(uid + " - Crea transaccion clase ParametroDAO método ParametroConsulta");
                    bandera = true;
                }

                if (id_parametro > 0)
                    qParametro = " AND pa.id_parametro = '" + id_parametro + "' ";

                if (estatus != "T")
                    qEstatus = " AND pa.estatus = '" + estatus + "' ";

                var sql = " SELECT em.id_empresa " +
                    "            , em.descripcion " +
                    "            , em.estatus " +
                    "            , pa.id_empresa " +
                    "            , pa.id_parametro " +
                    "            , pa.descripcion " +
                    "            , pa.valor " +
                    "            , pa.password " +
                    "            , CASE WHEN pa.estatus = 'A' THEN 'ACTIVO' WHEN pa.estatus = 'I' THEN 'INACTIVO' END estatus " +
                    "         FROM empresa em " +
                    "         JOIN parametro pa ON em.id_empresa = pa.id_empresa " +
                    "        WHERE em.id_empresa = " + id_empresa +
                    "            " + qParametro +
                    "            " + qEstatus +
                    "     ORDER BY pa.id_parametro ";

                mEmpresa vEmpresa = new mEmpresa();
                var result = await session.QueryAsync<mEmpresa, mParametro, mEmpresa>(sql,
                    (empresa, parametro) =>
                    {
                        if (vEmpresa.id_empresa == 0)
                        {
                            empresa.parametro = new List<mParametro> { parametro };
                            vEmpresa = empresa;
                        }
                        else
                        {
                            if (!vEmpresa.parametro.Any(x => x.id_parametro == parametro.id_parametro))
                            {
                                vEmpresa.parametro.Add(parametro);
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
                        _log.Add(uid + " - Commit clase ParametroDAO método PerfilLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ParametroDAO método PerfilLista");
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Add(uid + " - Excepcion en clase ParametroDAO método PerfilLista: " + ex.Message);

                if (bandera)
                {
                    if (session != null)
                    {
                        transaction.Rollback();
                        _log.Add(uid + " - Rollback clase ParametroDAO método PerfilLista");
                        session.Close();
                        _log.Add(uid + " - Cierra conexión clase ParametroDAO método PerfilLista");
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
                        _log.Add(uid + " - Finally Cierra conexión clase PerfilDAO método PerfilLista");
                    }
                }
            }

            return resultado;

        }
    }
}
