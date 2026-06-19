using Microsoft.AspNetCore.Mvc;
using marcas_blancas.Models;

namespace marcas_blancas.Controllers
{
    public class ProductosController : Controller
    {
        private static List<Producto> productos = new();

        public IActionResult Index()
        {
            return View(productos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Producto producto)
        {
            productos.Add(producto);
            return RedirectToAction("Index");
        }
    }
}