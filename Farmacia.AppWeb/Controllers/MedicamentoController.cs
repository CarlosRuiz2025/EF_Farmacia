using Microsoft.AspNetCore.Mvc;

namespace Farmacia.AppWeb.Controllers
{
    public class ProductoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
