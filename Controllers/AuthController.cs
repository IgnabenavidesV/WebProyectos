using Microsoft.AspNetCore.Mvc;

namespace LoginCloudApp.Controllers
{
    public class AuthController : Controller
    {
        // Credenciales hardcodeadas
        private readonly string _username = "admin";
        private readonly string _password = "12345";

        // GET: /Auth/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (username == _username && password == _password)
            {
                TempData["Message"] = $"Bienvenido, {username}";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View();
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
