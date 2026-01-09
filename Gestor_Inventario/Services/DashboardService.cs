using Gestor_Inventario.Lib;
using System.Data;

namespace Gestor_Inventario.Services {
    public class DashboardService {
        private readonly IDbManager _db;
        private readonly string _conn;

        public DashboardService(IDbManager db, IConfiguration config) {
            _db = db;
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public int GetTotalProductos() {
            object result = _db.ExecuteScalar(
                _conn,
                CommandType.Text,
                "SELECT COUNT(*) FROM Producto",
                null
            );

            return Convert.ToInt32(result);
        }

        public int GetStockBajo() {
            object result = _db.ExecuteScalar(
                _conn,
                CommandType.Text,
                "SELECT COUNT(*) FROM Producto WHERE StockActual < StockMinimo",
                null
            );

            return Convert.ToInt32(result);
        }
    }
}
