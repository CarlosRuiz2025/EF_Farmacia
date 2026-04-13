using Microsoft.AspNetCore.Mvc;
using Farmacia.Entities;
using Farmacia.BusinessLogic;
using Farmacia.AppWeb.Models;
using Farmacia.AppWeb.Models.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Farmacia.AppWeb.Controllers
{
    public class UsuarioController : Controller
    {
        public readonly MedicamentoServices service;
        public UsuarioController(MedicamentoServices medicamentoServices)
        {
            service = medicamentoServices;
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(Usuario usuarioLogin)
        {
            var userValido = service.ValidarUsuario(usuarioLogin.Username, usuarioLogin.Contrasena);

            if (userValido != null)
            {
                HttpContext.Session.SetString("UsuarioNombre", userValido.NombreCompleto);
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
