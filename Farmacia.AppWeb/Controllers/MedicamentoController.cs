using Microsoft.AspNetCore.Mvc;
using Farmacia.Entities;
using Farmacia.BusinessLogic;
using Farmacia.AppWeb.Models;
using Farmacia.AppWeb.Models.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Farmacia.AppWeb.Controllers
{
    public class MedicamentoController : Controller
    {
        private readonly MedicamentoServices service;
        public MedicamentoController(MedicamentoServices medicamentoServices)
        {
            service = medicamentoServices;
        }
        public IActionResult Index()
        {
            var listado = service.ListarMedicamentos().Select(x => x.ToViewModel()).ToList();
            return View(listado);
        }

        public IActionResult Create()
        {
            var listadoCategorias = service.ListarCategorias();
            ViewBag.categorias = new SelectList(listadoCategorias, "ID", "Nombre");
            return View(new MedicamentoVM());
        }

        [HttpPost]
        public IActionResult Create(MedicamentoVM nuevoMedicamento)
        {
            Medicamento medicamento = service.CrearMedicamento(nuevoMedicamento.ToEntity());
            return RedirectToAction("Details", new { id = medicamento.ID });
        }

        public IActionResult Details(int id)
        {
            var medicamento = service.ObtenerMedicamentoPorID(id).ToViewModel();
            return View(medicamento);
        }

        public ActionResult Edit(int id)
        {
            var medicamento = service.ObtenerMedicamentoPorID(id).ToViewModel().ToEntity();
            return View(medicamento);
        }
    }
}
