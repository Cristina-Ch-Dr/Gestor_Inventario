using Gestor_Inventario.Models;
using Gestor_Inventario.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Gestor_Inventario.Controllers
{
    public class HomeController : Controller {
        private readonly DashboardService _dashboard;

        public HomeController(DashboardService dashboard) {
            _dashboard = dashboard;
        }

        public IActionResult Index() {
            var model = new DashboardViewModel {
                TotalProductos = _dashboard.GetTotalProductos(),
                StockBajo = _dashboard.GetStockBajo()
            };

            return View(model);
        }
    }

}
