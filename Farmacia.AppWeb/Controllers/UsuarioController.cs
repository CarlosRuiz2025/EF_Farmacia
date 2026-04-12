using Farmacia.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Farmacia.AppWeb.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Usuario usuarioLogin)
        {
            if (string.IsNullOrEmpty(usuarioLogin.Username) || string.IsNullOrEmpty(usuarioLogin.Contrasena))
            {
                return View();
            }

            if (usuarioLogin.Username == "admin" && usuarioLogin.Contrasena == "admin")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
    }
}
