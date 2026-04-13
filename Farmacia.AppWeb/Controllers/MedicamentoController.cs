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
        public IActionResult Index(int page = 1, string? categoria = null, string? medicamento = null)
        {
            var listadoMedicamentos = service.ListarMedicamentos().Select(x => x.ToViewModel()).ToList();
            if (medicamento != null)
                listadoMedicamentos = listadoMedicamentos.Where(m => m.Nombre.ToLower().Contains(medicamento.ToLower()) || m.Descripcion.ToLower().Contains(medicamento.ToLower())).ToList();
            if (categoria  != null)
                listadoMedicamentos = listadoMedicamentos.Where(m => m.CategoriaID == Convert.ToInt32(categoria)).ToList();
            var listadoCategorias = service.ListarCategorias();
            int registrosPorPagina = 5;
            int totalMedicamentos = listadoMedicamentos.Count;
            int cantidadPaginas = Convert.ToInt32(Math.Ceiling((double)totalMedicamentos / registrosPorPagina));
            
            int registrosOmitir = registrosPorPagina * (page -1);

            ViewBag.busquedaActual = medicamento;
            ViewBag.categorias = new SelectList(listadoCategorias, "ID", "Nombre", categoria);
            ViewBag.paginas = cantidadPaginas;
            ViewBag.paginaActual = page;
            ViewBag.categoriaActual = categoria;

            return View(listadoMedicamentos.Skip(registrosOmitir).Take(registrosPorPagina));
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

            string nombreImagen = "";

            if (nuevoMedicamento.ImagenURL != null)
            {
                nombreImagen = $"{Guid.NewGuid().ToString()}{Path.GetExtension(nuevoMedicamento.ImagenURL.FileName)}";
                var pathImagen = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/medicamentos", nombreImagen);

                using (var stream = new FileStream(pathImagen, FileMode.Create))
                {
                    nuevoMedicamento.ImagenURL.CopyTo(stream);
                }

                medicamento.ImagenURL = $"img/medicamentos/{nombreImagen}";
            }

            return RedirectToAction("Details", new { id = medicamento.ID });
        }

        public IActionResult Details(int id)
        {
            var medicamento = service.ObtenerMedicamentoPorID(id).ToViewModel();
            return View(medicamento);
        }

        public IActionResult Edit(int id)
        {
            var medicamento = service.ObtenerMedicamentoPorID(id).ToViewModel();
            var listadoCategorias = service.ListarCategorias();
            ViewBag.categorias = new SelectList(listadoCategorias, "ID", "Nombre");
            return View(medicamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(MedicamentoVM medicamentoModificado)
        {
            if (ModelState.IsValid)
            {
                var entidad = medicamentoModificado.ToEntity();
                bool exito = service.ModificarMedicamento(entidad);
            }
            
            return RedirectToAction("Details", new { id = medicamentoModificado.ID });
        }

        public IActionResult Delete(int id)
        {
            var medicamento = service.ObtenerMedicamentoPorID(id);
            if (medicamento == null) return NotFound();
            return View(medicamento.ToViewModel());
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            bool eliminado = service.EliminarMedicamento(id);

            if (eliminado)
            {
                TempData["Mensaje"] = "Medicamento elimnado correctamente.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
