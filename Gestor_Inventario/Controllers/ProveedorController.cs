using Microsoft.AspNetCore.Mvc;
using Gestor_Inventario.Models;
using Gestor_Inventario.DAO;

namespace Gestor_Inventario.Controllers {
    public class ProveedorController : Controller {
        private readonly IDAOProveedor _daoProveedor;

        public ProveedorController(IDAOProveedor daoProveedor) {
            _daoProveedor = daoProveedor;
        }

        // ============================
        // INDEX
        // ============================
        public async Task<IActionResult> Index() {
            var proveedores = await _daoProveedor.GetAllAsync();
            return View(proveedores);
        }

        // ============================
        // CREATE (GET)
        // ============================
        [HttpGet]
        public IActionResult Create() {
            return View();
        }

        // ============================
        // CREATE (POST)
        // ============================
        [HttpPost]
        public async Task<IActionResult> Create(Proveedor proveedor) {
            if (!ModelState.IsValid)
                return View(proveedor);

            await _daoProveedor.InsertAsync(proveedor);
            return RedirectToAction(nameof(Index));
        }

        // ============================
        // EDIT (GET)
        // ============================
        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var proveedor = await _daoProveedor.GetByIdAsync(id);

            if (proveedor == null)
                return NotFound();

            return View(proveedor);
        }

        // ============================
        // EDIT (POST)
        // ============================
        [HttpPost]
        public async Task<IActionResult> Edit(Proveedor proveedor) {
            if (!ModelState.IsValid)
                return View(proveedor);

            await _daoProveedor.UpdateAsync(proveedor);
            return RedirectToAction(nameof(Index));
        }

        // ============================
        // DELETE (GET) — Confirmación
        // ============================
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {
            var proveedor = await _daoProveedor.GetByIdAsync(id);
            if (proveedor == null)
                return NotFound();

            bool enUso = await _daoProveedor.TieneProductosAsync(id);

            if (enUso) {
                ViewBag.EnUso = true;
                return View("Delete", proveedor);
            }

            return View(proveedor);
        }


        // ============================
        // DELETE (POST)
        // ============================
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id) {
            if (await _daoProveedor.TieneProductosAsync(id))
                return RedirectToAction(nameof(Index));

            await _daoProveedor.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}
