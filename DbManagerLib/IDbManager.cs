using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestor_Inventario.Lib {
    public interface IDbManager {
        int ExecuteNonQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters);
        Task<int> ExecuteNonQueryAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters);
        void ExecuteQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters, Action<SqlDataReader> readAction);
        Task ExecuteQueryAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters, Action<SqlDataReader> readAction);
        object ExecuteScalar(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters);
        Task<object?> ExecuteScalarAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters);
    }
}