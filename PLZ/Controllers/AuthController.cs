using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PLZ.Data;
using PLZ.Models;

namespace PLZ.Controllers
{
    public class AuthController : Controller
    {
        private readonly PLZContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(PLZContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == email && u.Contrasena == password);

            if (usuario != null)
            {
                HttpContext.Session.SetInt32("UsuarioId", usuario.UsuarioId);
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre + " " + usuario.Apellido);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Correo o contraseña incorrectos";
            return View();
        }

        [HttpPost]
        public IActionResult Register(string nombre, string apellido, string email, string password)
        {
            try
            {
                var usuarioExistente = _context.Usuarios.FirstOrDefault(u => u.Email == email);
                if (usuarioExistente != null)
                {
                    return Json(new { success = false, message = "El correo electrónico ya está registrado" });
                }

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand(@"
                        INSERT INTO USUARIOS (NOMBRE, APELLIDO, EMAIL, CONTRASENA, FECHA_REGISTRO)
                        VALUES (@Nombre, @Apellido, @Email, @Contrasena, GETDATE())", connection))
                    {
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Apellido", apellido);
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@Contrasena", password);
                        command.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Usuario registrado exitosamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al registrar usuario: " + ex.Message });
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
