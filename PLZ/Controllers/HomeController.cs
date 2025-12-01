using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PLZ.Data;
using PLZ.Models;
using System.Data;

namespace PLZ.Controllers
{
    public class HomeController : Controller
    {
        private readonly PLZContext _context;
        private readonly IConfiguration _configuration;

        public HomeController(PLZContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            if (usuarioId == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");

            // Obtener estadísticas reales
            var estadisticas = ObtenerEstadisticasUsuario(usuarioId.Value);
            ViewBag.Estadisticas = estadisticas;

            return View();
        }

        private EstadisticasViewModel ObtenerEstadisticasUsuario(int usuarioId)
        {
            var estadisticas = new EstadisticasViewModel();

            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("ObtenerEstadisticasUsuario", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                estadisticas.TotalActividades = reader.GetInt32(0);
                                estadisticas.TotalMinutos = reader.GetInt32(1);
                                estadisticas.TotalHoras = reader.GetDecimal(2);
                                estadisticas.MetasCompletadas = reader.GetInt32(3);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener estadísticas: {ex.Message}");
            }

            return estadisticas;
        }
    }
}