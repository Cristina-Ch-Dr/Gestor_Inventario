using Gestor_Inventario.Lib;
using Gestor_Inventario.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestor_Inventario.DAO {
    public class DAOProveedor : IDAOProveedor {

        private readonly IConfiguration _config;
        private readonly IDbManager _db;

        public DAOProveedor(IConfiguration config, IDbManager db) {
            _config = config;
            _db = db;
        }

        private string ConnString => _config.GetConnectionString("DefaultConnection");

        public async Task<List<Proveedor>> GetAllAsync() {

            List<Proveedor> lista = new();

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre FROM Proveedor",
                null,
                reader => {
                    Proveedor p = new() {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre"))
                    };
                    lista.Add(p);
                }
            );

            return lista;
        }
    }
}
