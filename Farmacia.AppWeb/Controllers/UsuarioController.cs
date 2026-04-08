using Microsoft.AspNetCore.Mvc;

namespace Farmacia.AppWeb.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
