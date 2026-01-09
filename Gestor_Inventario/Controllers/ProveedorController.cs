using Microsoft.AspNetCore.Mvc;
using Gestor_Inventario.Models;

namespace Gestor_Inventario.Controllers {
    public class ProveedorController : Controller {
        // GET: /Proveedor
        public IActionResult Index() {
            // De momento no hay datos reales
            var proveedores = new List<Proveedor>();
            return View(proveedores);
        }

        // GET: /Proveedor/Create
        public IActionResult Create() {
            return View();
        }

        // POST: /Proveedor/Create
        [HttpPost]
        public IActionResult Create(Proveedor proveedor) {
            // Más adelante guardarás en la BD

            // TempData["Mensaje"] = "Proveedor agregado correctamente";

            return RedirectToAction("Index");
        }

        // GET: /Proveedor/Edit/5
        public IActionResult Edit(int id) {
            // De momento devolvemos un proveedor vacío
            var proveedor = new Proveedor { Id = id };
            return View(proveedor);
        }

        // POST: /Proveedor/Edit
        [HttpPost]
        public IActionResult Edit(Proveedor proveedor) {
            // Más adelante actualizarás en la BD

            // TempData["Mensaje"] = "Proveedor actualizado correctamente";

            return RedirectToAction("Index");
        }

        // GET: /Proveedor/Delete/5
        public IActionResult Delete(int id) {
            // Más adelante borrarás en la BD

            // TempData["Mensaje"] = "Proveedor eliminado correctamente";

            return RedirectToAction("Index");
        }
    }
}
