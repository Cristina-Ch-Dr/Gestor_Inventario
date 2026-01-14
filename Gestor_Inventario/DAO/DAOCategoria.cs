using Gestor_Inventario.Lib;
using Gestor_Inventario.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestor_Inventario.DAO {
    public class DAOCategoria : IDAOCategoria {
        private readonly IConfiguration _config;
        private readonly IDbManager _db;

        public DAOCategoria(IConfiguration config, IDbManager db) {
            _config = config;
            _db = db;
        }

        private string ConnString => _config.GetConnectionString("DefaultConnection");

        // ============================
        // GET ALL
        // ============================
        public async Task<List<Categoria>> GetAllAsync() {
            List<Categoria> lista = new();

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre, Descripcion FROM Categoria",
                null,
                reader => {
                    Categoria c = new() {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("Descripcion"))
                    };
                    lista.Add(c);
                }
            );

            return lista;
        }

        // ============================
        // GET BY ID
        // ============================
        public async Task<Categoria?> GetByIdAsync(int id) {
            Categoria? categoria = null;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", id)
            };

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre, Descripcion FROM Categoria WHERE Id = @Id",
                parameters,
                reader => {
                    categoria = new Categoria {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                            ? null
                            : reader.GetString(reader.GetOrdinal("Descripcion"))
                    };
                }
            );

            return categoria;
        }

        // ============================
        // INSERT
        // ============================
        public async Task InsertAsync(Categoria categoria) {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Nombre", categoria.Nombre),
                new SqlParameter("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value)
            };

            await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "INSERT INTO Categoria (Nombre, Descripcion) VALUES (@Nombre, @Descripcion)",
                parameters
            );
        }

        // ============================
        // UPDATE
        // ============================
        public async Task UpdateAsync(Categoria categoria) {
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", categoria.Id),
                new SqlParameter("@Nombre", categoria.Nombre),
                new SqlParameter("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value)
            };

            await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "UPDATE Categoria SET Nombre = @Nombre, Descripcion = @Descripcion WHERE Id = @Id",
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
                "DELETE FROM Categoria WHERE Id = @Id",
                parameters
            );
        }
        // ============================
        // COMPROBAR USO EN PRODUCTOS
        // ============================
        public async Task<bool> TieneProductosAsync(int categoriaId) {
            bool enUso = false;

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@Id", categoriaId)
            };

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT TOP 1 1 FROM Producto WHERE CategoriaId = @Id",
                parameters,
                reader => { enUso = true; }
            );

            return enUso;
        }

    }
}
