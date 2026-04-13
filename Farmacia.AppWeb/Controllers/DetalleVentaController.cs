using Farmacia.AppWeb.Models;
using Farmacia.AppWeb.Models.Extensions;
using Farmacia.BusinessLogic;
using Farmacia.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Farmacia.AppWeb.Controllers
{
    public class DetalleVentaController : Controller
    {
        private readonly MedicamentoServices service;
        public DetalleVentaController(MedicamentoServices medicamentoServices)
        {
            service = medicamentoServices;
        }
        public IActionResult Index()
        {
            var detalleVentas = service.ListarDetallesVentas().Select(x => x.ToViewModel()).ToList();
            foreach ( var item in detalleVentas)
            {
                item.Medicamento = service.ObtenerMedicamentoPorID(item.MedicamentoID).Nombre;
            }
            return View(detalleVentas);
        }

        public IActionResult Create()
        {
            var listadoVentas = service.ListarVentas();
            var listadoMedicamentos = service.ListarMedicamentos();
            ViewBag.ventas = new SelectList(listadoVentas, "ID", "ID");
            ViewBag.medicamentos = new SelectList(listadoMedicamentos, "ID", "Nombre");
            return View(new DetalleVentaVM());
        }

        [HttpPost]
        public IActionResult Create(DetalleVentaVM nuevoDetalleVenta)
        {
            DetalleVenta detalleVenta = service.CrearDetalleVenta(nuevoDetalleVenta.ToEntity());
            return RedirectToAction("Details", new { id = detalleVenta.ID });
        }

        public IActionResult Details(int id)
        {
            var detalleVenta = service.ObtenerDetalleVentaPorID(id).ToViewModel();
            return View(detalleVenta);
        }

        public IActionResult Edit(int id)
        {
            var detalleVenta = service.ObtenerDetalleVentaPorID(id).ToViewModel();
            var listadoVentas = service.ListarVentas();
            var listadoMedicamentos = service.ListarMedicamentos();
            ViewBag.ventas = new SelectList(listadoVentas, "ID", "ID");
            ViewBag.medicamentos = new SelectList(listadoMedicamentos, "ID", "Nombre");
            return View(detalleVenta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DetalleVentaVM detalleVentaModificado)
        {
            if (ModelState.IsValid)
            {
                var entidad = detalleVentaModificado.ToEntity();
                bool exito = service.ModificarDetalleVenta(entidad);
            }

            return RedirectToAction("Details", new { id = detalleVentaModificado.ID });
        }

        public IActionResult Delete(int id)
        {
            var detalleVenta = service.ObtenerDetalleVentaPorID(id);
            if (detalleVenta == null) return NotFound();
            return View(detalleVenta.ToViewModel());
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            bool eliminado = service.EliminarDetalleVenta(id);

            if (eliminado)
            {
                TempData["Mensaje"] = "Detalle de Venta eliminado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
