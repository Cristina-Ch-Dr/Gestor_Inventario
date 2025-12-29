namespace Gestor_Inventario.Models {
    public class Producto {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }

        // Claves foráneas
        public int CategoriaId { get; set; }
        public int ProveedorId { get; set; }

        // Propiedades de navegación (opcionales, pero útiles)
        public Categoria? Categoria { get; set; }
        public Proveedor? Proveedor { get; set; }
    }
}
