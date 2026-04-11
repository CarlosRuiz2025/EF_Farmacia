using Microsoft.AspNetCore.Mvc;

namespace Farmacia.AppWeb.Controllers
{
    public class MedicamentoController : Controller
    {
        private readonly MedicamentoServices services;
        public IActionResult Index()
        {
            return View();
        }
    }
}
