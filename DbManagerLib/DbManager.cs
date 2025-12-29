using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestor_Inventario.Lib {
    public class DbManager : IDbManager {
        // cadena de conexion, tipo de consulta (texto o procedimiento almacenado), consulta o nombre del procedimiento almacenado, lista de parametros
        public int ExecuteNonQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                conn.Open();
                using (SqlCommand query = conn.CreateCommand()) {

                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;
                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }
                    int rowsAffected = query.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
        }

        // en vez de List<> se puede poner params SqlParameter[] parameters
        public async Task<int> ExecuteNonQueryAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                //Task t = conn.OpenAsync();
                // ... aquí no puedo hacer otras tareas no relacionadas con la conexión
                //await t;

                await conn.OpenAsync();
                using (SqlCommand query = conn.CreateCommand()) {

                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;

                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }

                    int rowsAffected = await query.ExecuteNonQueryAsync();
                    return rowsAffected;
                }
            }
        }

        public object ExecuteScalar(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                conn.Open();

                using (SqlCommand query = conn.CreateCommand()) {
                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;

                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }

                    object result = query.ExecuteScalar();
                    return result;
                }
            }
        }

        public async Task<object?> ExecuteScalarAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                await conn.OpenAsync();

                using (SqlCommand query = conn.CreateCommand()) {
                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;

                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }

                    object? result = await query.ExecuteScalarAsync();
                    return result;
                }
            }
        }
        // Aquí paso un metodo que recibe como parametro un SqlDataReader
        public void ExecuteQuery(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter> parameters, Action<SqlDataReader> readAction) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                conn.Open();

                using (SqlCommand query = conn.CreateCommand()) {

                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;

                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }

                    using (SqlDataReader reader = query.ExecuteReader()) {

                        while (reader.Read()) {
                            readAction(reader);
                        }
                    }
                }
            }
        }

        // en vez del Action se puede poner tambien Func<SqlDataReader, Task> readAction
        // y dps en la ultima linea se deberia de poner un await ya que esa funcion sera asincrona tmb
        public async Task ExecuteQueryAsync(string connString, CommandType queryType, string queryOrSPName, List<SqlParameter>? parameters, Action<SqlDataReader> readAction) {
            using (SqlConnection conn = new SqlConnection(connString)) {

                await conn.OpenAsync();

                using (SqlCommand query = conn.CreateCommand()) {

                    query.CommandType = queryType;
                    query.CommandText = queryOrSPName;

                    if (parameters != null) {
                        query.Parameters.AddRange(parameters.ToArray());
                    }

                    using (SqlDataReader reader = await query.ExecuteReaderAsync()) {

                        while (await reader.ReadAsync()) {
                            readAction(reader);
                        }
                    }
                }
            }
        }


    }
}
