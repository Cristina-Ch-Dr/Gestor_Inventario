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

        // ============================
        // GET ALL
        // ============================
        public async Task<List<Proveedor>> GetAllAsync() {
            List<Proveedor> lista = new();

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre, Telefono, Email FROM Proveedor",
                null,
                reader => {
                    Proveedor p = new() {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono"))
                            ? string.Empty
                            : reader.GetString(reader.GetOrdinal("Telefono")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                            ? string.Empty
                            : reader.GetString(reader.GetOrdinal("Email"))
                    };
                    lista.Add(p);
                }
            );

            return lista;
        }

        // ============================
        // GET BY ID
        // ============================
        public async Task<Proveedor?> GetByIdAsync(int id) {
            Proveedor? proveedor = null;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id)
            };

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre, Telefono, Email FROM Proveedor WHERE Id = @Id",
                parameters,
                reader => {
                    proveedor = new Proveedor {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Telefono = reader.IsDBNull(reader.GetOrdinal("Telefono"))
                            ? string.Empty
                            : reader.GetString(reader.GetOrdinal("Telefono")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email"))
                            ? string.Empty
                            : reader.GetString(reader.GetOrdinal("Email"))
                    };
                }
            );

            return proveedor;
        }

        // ============================
        // INSERT
        // ============================
        public async Task InsertAsync(Proveedor proveedor) {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", proveedor.Nombre),
                new SqlParameter("@Telefono", (object?)proveedor.Telefono ?? DBNull.Value),
                new SqlParameter("@Email", (object?)proveedor.Email ?? DBNull.Value)
            };

            await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "INSERT INTO Proveedor (Nombre, Telefono, Email) VALUES (@Nombre, @Telefono, @Email)",
                parameters
            );
        }

        // ============================
        // UPDATE
        // ============================
        public async Task UpdateAsync(Proveedor proveedor) {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", proveedor.Id),
                new SqlParameter("@Nombre", proveedor.Nombre),
                new SqlParameter("@Telefono", (object?)proveedor.Telefono ?? DBNull.Value),
                new SqlParameter("@Email", (object?)proveedor.Email ?? DBNull.Value)
            };

            await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "UPDATE Proveedor SET Nombre = @Nombre, Telefono = @Telefono, Email = @Email WHERE Id = @Id",
                parameters
            );
        }

        // ============================
        // DELETE
        // ============================
        public async Task DeleteAsync(int id) {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id)
            };

            await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "DELETE FROM Proveedor WHERE Id = @Id",
                parameters
            );
        }
        // ============================
        // COMPROBAR USO EN PRODUCTOS
        // ============================

        public async Task<bool> TieneProductosAsync(int proveedorId) {
            bool enUso = false;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", proveedorId)
            };

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT TOP 1 1 FROM Producto WHERE ProveedorId = @Id",
                parameters,
                reader => { enUso = true; }
            );

            return enUso;
        }

    }
}
