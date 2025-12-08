using api_safi_sura_login.Modelos.Empresa;
using Npgsql;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace api_safi_sura_login.DAO.Empresa
{
    public interface EmpresaInterface
    {
        Task<IEnumerable<mEmpresa>> EmpresaLista(string uid, string descripcion, string estatus, NpgsqlConnection session);
        Task<mEmpresa> EmpresaUnico(string uid, int id_empresa, NpgsqlConnection session);
        Task<string> EmpresaAccion(string uid, int id_usuario, int operacion, mEmpresa empresa, NpgsqlConnection session);
    }
}
