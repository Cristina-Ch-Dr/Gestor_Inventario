using Gestor_Inventario.Lib;
using Gestor_Inventario.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Gestor_Inventario.DAO {
    public class DAOProducto : IDAOProducto {

        private readonly IConfiguration _config;
        private readonly IDbManager _db;

        public DAOProducto(IConfiguration config, IDbManager db) {
            _config = config;
            _db = db;
        }

        private string ConnString => _config.GetConnectionString("DefaultConnection");

        // ---------------------------------------------------------
        //      SELECT * FROM Productos
        // ---------------------------------------------------------
        public async Task<List<Producto>> GetAllAsync() {

            List<Producto> lista = new();

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                @"SELECT p.Id, p.Nombre, p.Descripcion, p.Precio, p.StockActual, p.StockMinimo, p.CategoriaId, 
                c.Nombre AS CategoriaNombre, 
                p.ProveedorId, pr.Nombre AS ProveedorNombre FROM Producto 
                p JOIN Categoria c ON p.CategoriaId = c.Id JOIN Proveedor pr ON p.ProveedorId = pr.Id",
                null,
                reader => {

                    Producto p = new() {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Descripcion")),
                        Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                        StockActual = reader.GetInt32(reader.GetOrdinal("StockActual")),
                        StockMinimo = reader.GetInt32(reader.GetOrdinal("StockMinimo")),
                        CategoriaId = reader.GetInt32(reader.GetOrdinal("CategoriaId")),
                        ProveedorId = reader.GetInt32(reader.GetOrdinal("ProveedorId")),

                        Categoria = new Categoria {
                            Id = reader.GetInt32(reader.GetOrdinal("CategoriaId")),
                            Nombre = reader.GetString(reader.GetOrdinal("CategoriaNombre"))
                        },

                        Proveedor = new Proveedor {
                            Id = reader.GetInt32(reader.GetOrdinal("ProveedorId")),
                            Nombre = reader.GetString(reader.GetOrdinal("ProveedorNombre"))
                        }
                    };


                    lista.Add(p);
                }
            );

            return lista;
        }

        // ---------------------------------------------------------
        //      SELECT por ID
        // ---------------------------------------------------------
        public async Task<Producto?> GetByIdAsync(int id) {

            Producto? producto = null;

            var parametros = new List<SqlParameter> {
                new SqlParameter("@Id", id)
            };

            await _db.ExecuteQueryAsync(
                ConnString,
                CommandType.Text,
                "SELECT Id, Nombre, Descripcion, Precio, StockActual, StockMinimo, CategoriaId, ProveedorId FROM Producto WHERE Id = @Id",
                parametros,
                reader => {

                    producto = new Producto {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                        Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                                        ? null
                                        : reader.GetString(reader.GetOrdinal("Descripcion")),
                        Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
                        StockActual = reader.GetInt32(reader.GetOrdinal("StockActual")),
                        StockMinimo = reader.GetInt32(reader.GetOrdinal("StockMinimo")),
                        CategoriaId = reader.GetInt32(reader.GetOrdinal("CategoriaId")),
                        ProveedorId = reader.GetInt32(reader.GetOrdinal("ProveedorId"))
                    };
                }
            );

            return producto;
        }

        // ---------------------------------------------------------
        //      INSERT
        // ---------------------------------------------------------
        public async Task<int> InsertAsync(Producto p) {

            var parametros = new List<SqlParameter> {
                new SqlParameter("@Nombre", p.Nombre),
                new SqlParameter("@Descripcion", (object?)p.Descripcion ?? DBNull.Value),
                new SqlParameter("@Precio", p.Precio),
                new SqlParameter("@StockActual", p.StockActual),
                new SqlParameter("@StockMinimo", p.StockMinimo),
                new SqlParameter("@CategoriaId", p.CategoriaId),
                new SqlParameter("@ProveedorId", p.ProveedorId)
            };

            return await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                @"INSERT INTO Producto (Nombre, Descripcion, Precio, StockActual, StockMinimo, CategoriaId, ProveedorId)
                  VALUES (@Nombre, @Descripcion, @Precio, @StockActual, @StockMinimo, @CategoriaId, @ProveedorId)",
                parametros
            );
        }

        // ---------------------------------------------------------
        //      UPDATE
        // ---------------------------------------------------------
        public async Task<int> UpdateAsync(Producto p) {

            var parametros = new List<SqlParameter> {
                new SqlParameter("@Id", p.Id),
                new SqlParameter("@Nombre", p.Nombre),
                new SqlParameter("@Descripcion", (object?)p.Descripcion ?? DBNull.Value),
                new SqlParameter("@Precio", p.Precio),
                new SqlParameter("@StockActual", p.StockActual),
                new SqlParameter("@StockMinimo", p.StockMinimo),
                new SqlParameter("@CategoriaId", p.CategoriaId),
                new SqlParameter("@ProveedorId", p.ProveedorId)
            };

            return await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                @"UPDATE Producto SET
                    Nombre = @Nombre,
                    Descripcion = @Descripcion,
                    Precio = @Precio,
                    StockActual = @StockActual,
                    StockMinimo = @StockMinimo,
                    CategoriaId = @CategoriaId,
                    ProveedorId = @ProveedorId
                  WHERE Id = @Id",
                parametros
            );
        }

        // ---------------------------------------------------------
        //      DELETE
        // ---------------------------------------------------------
        public async Task<int> DeleteAsync(int id) {

            var parametros = new List<SqlParameter> {
                new SqlParameter("@Id", id)
            };

            return await _db.ExecuteNonQueryAsync(
                ConnString,
                CommandType.Text,
                "DELETE FROM Producto WHERE Id = @Id",
                parametros
            );
        }
    }
}
