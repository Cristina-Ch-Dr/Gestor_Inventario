using Gestor_Inventario.Models;

namespace Gestor_Inventario.DAO {
    public interface IDAOProveedor {
        Task<List<Proveedor>> GetAllAsync();
    }
}