using Farmacia.AppWeb.Models;
using Farmacia.AppWeb.Models.Extensions;
using Farmacia.BusinessLogic;
using Farmacia.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Farmacia.AppWeb.Controllers
{
    public class VentaController : Controller
    {
        private readonly MedicamentoServices service;
        public VentaController(MedicamentoServices medicamentoServices)
        {
            service = medicamentoServices;
        }
        public IActionResult Index()
        {
            var ventas = service.ListarVentas().Select(x => x.ToViewModel()).ToList();
            foreach (var item in ventas)
            {
                item.Usuario = service.ObtenerUsuarioPorID(item.UsuarioID).Nombre;
            }
            return View(ventas);
        }

        public IActionResult Create()
        {
            var listadoUsuario = service.ListarUsuarios();
            ViewBag.usuarios = new SelectList(listadoUsuario, "ID", "Nombre");
            return View(new VentaVM());
        }

        [HttpPost]
        public IActionResult Create(VentaVM nuevaVenta)
        {
            Venta venta = service.CrearVenta(nuevaVenta.ToEntity());
            return RedirectToAction("Details", new { id = venta.ID });
        }

        public IActionResult Details(int id)
        {
            var venta = service.ObtenerVentaPorID(id).ToViewModel();
            return View(venta);
        }

        public IActionResult Edit(int id)
        {
            var venta = service.ObtenerVentaPorID(id).ToViewModel();
            var listadoUsuarios = service.ListarUsuarios();
            ViewBag.usuarios = new SelectList(listadoUsuarios, "ID", "Nombre");
            return View(venta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(VentaVM ventaModificada)
        {
            if (ModelState.IsValid)
            {
                var entidad = ventaModificada.ToEntity();
                bool exito = service.ModificarVenta(entidad);
            }

            return RedirectToAction("Details", new { id = ventaModificada.ID });
        }

        public IActionResult Delete(int id)
        {
            var venta = service.ObtenerVentaPorID(id);
            if (venta == null) return NotFound();
            return View(venta.ToViewModel());
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            bool eliminado = service.EliminarVenta(id);

            if (eliminado)
            {
                TempData["Mensaje"] = "Venta elimnada correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
