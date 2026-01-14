using Microsoft.AspNetCore.Mvc;
using Gestor_Inventario.Models;
using Gestor_Inventario.DAO;

namespace Gestor_Inventario.Controllers {
    public class ProductoController : Controller {

        private readonly IDAOProducto _daoProducto;
        private readonly IDAOCategoria _daoCategoria; 
        private readonly IDAOProveedor _daoProveedor;

        public ProductoController(IDAOProducto daoProducto, IDAOCategoria daoCategoria, IDAOProveedor daoProveedor) { 
            _daoProducto = daoProducto; 
            _daoCategoria = daoCategoria; 
            _daoProveedor = daoProveedor; }

        // GET: /Producto
        public async Task<IActionResult> Index(string? search) {
            var productos = await _daoProducto.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(search)) {
                productos = productos
                    .Where(p => p.Nombre.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return View(productos);
        }


        // GET: /Producto/Create        
        public async Task<IActionResult> Create() {
            ViewBag.Categorias = await _daoCategoria.GetAllAsync(); 
            ViewBag.Proveedores = await _daoProveedor.GetAllAsync();

            return View();
        }

        // POST: /Producto/Create
        [HttpPost]
        public async Task<IActionResult> Create(Producto producto) {
            if (!ModelState.IsValid) {
                ViewBag.Categorias = await _daoCategoria.GetAllAsync();
                ViewBag.Proveedores = await _daoProveedor.GetAllAsync();
                return View(producto);
            }
            await _daoProducto.InsertAsync(producto);

            return RedirectToAction("Index");
        }


        // GET: /Producto/Edit/5
        public async Task<IActionResult> Edit(int id) {
            Producto? producto = await _daoProducto.GetByIdAsync(id);

            if (producto == null)
                return NotFound();

            ViewBag.Categorias = await _daoCategoria.GetAllAsync();
            ViewBag.Proveedores = await _daoProveedor.GetAllAsync();

            return View(producto);
        }


        // POST: /Producto/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Producto producto) {
            if (!ModelState.IsValid) {
                ViewBag.Categorias = await _daoCategoria.GetAllAsync();
                ViewBag.Proveedores = await _daoProveedor.GetAllAsync();
                return View(producto);
            }

            await _daoProducto.UpdateAsync(producto);
            return RedirectToAction(nameof(Index));
        }


        // GET: /Producto/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {
            var producto = await _daoProducto.GetByIdAsync(id);
            if (producto == null)
                return NotFound();
            return View(producto);
        }

        // POST: /Producto/Delete
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id) {
            await _daoProducto.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }


    }
}
