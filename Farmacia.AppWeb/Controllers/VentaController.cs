using Microsoft.AspNetCore.Mvc;

namespace Farmacia.AppWeb.Controllers
{
    public class VentaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
