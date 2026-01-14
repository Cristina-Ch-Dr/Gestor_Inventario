using Microsoft.AspNetCore.Mvc;
using Gestor_Inventario.Models;
using Gestor_Inventario.DAO;
using Gestor_Inventario.Lib;

namespace Gestor_Inventario.Controllers {
    public class CategoriaController : Controller {
        private readonly IDAOCategoria _daoCategoria;

        public CategoriaController(IDAOCategoria daoCategoria) {
            _daoCategoria = daoCategoria;
        }

        // GET: /Categoria
        public async Task<IActionResult> Index() {
            var categorias = await _daoCategoria.GetAllAsync();
            return View(categorias);
        }

        // GET: /Categoria/Create
        [HttpGet]
        public IActionResult Create() {
            return View();
        }

        // POST: /Categoria/Create
        [HttpPost]
        public async Task<IActionResult> Create(Categoria categoria) {
            if (!ModelState.IsValid)
                return View(categoria);

            await _daoCategoria.InsertAsync(categoria);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categoria/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id) {
            var categoria = await _daoCategoria.GetByIdAsync(id);

            if (categoria == null)
                return NotFound();

            return View(categoria);
        }

        // POST: /Categoria/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(Categoria categoria) {
            if (!ModelState.IsValid)
                return View(categoria);

            await _daoCategoria.UpdateAsync(categoria);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Categoria/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {
            var categoria = await _daoCategoria.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();

            bool enUso = await _daoCategoria.TieneProductosAsync(id);

            if (enUso) {
                ViewBag.EnUso = true;
                return View("Delete", categoria);
            }

            return View(categoria);
        }


        // POST: /Categoria/DeleteConfirmed
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id) {
            if (await _daoCategoria.TieneProductosAsync(id))
                return RedirectToAction(nameof(Index));

            await _daoCategoria.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

    }
}

