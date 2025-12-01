using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PLZ.Data;
using PLZ.Models;
using PLZ.Services;
using System.Data;

namespace PLZ.Controllers
{
    public class MetasController : Controller
    {
        private readonly PLZContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public MetasController(PLZContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
            _emailService = emailService;
        }

        private int ObtenerUsuarioId()
        {
            return HttpContext.Session.GetInt32("UsuarioId") ?? 0;
        }

        private bool VerificarSesion()
        {
            return ObtenerUsuarioId() != 0;
        }

        public IActionResult Index()
        {
            if (!VerificarSesion())
                return RedirectToAction("Login", "Auth");

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            var usuarioId = ObtenerUsuarioId();

            // Actualizar progreso de metas
            ActualizarProgresoMetas(usuarioId);

            // Obtener metas
            var metas = ObtenerMetasUsuario(usuarioId);

            return View(metas);
        }

        [HttpPost]
        public IActionResult Crear(string titulo, string descripcion, int metaValor, string tipoMeta, DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                var usuarioId = ObtenerUsuarioId();
                if (usuarioId == 0)
                    return Json(new { success = false, message = "Usuario no autenticado" });

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("CrearMeta", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        command.Parameters.AddWithValue("@Titulo", titulo);
                        command.Parameters.AddWithValue("@Descripcion", descripcion);
                        command.Parameters.AddWithValue("@MetaValor", metaValor);
                        command.Parameters.AddWithValue("@TipoMeta", tipoMeta);
                        command.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                        command.Parameters.AddWithValue("@FechaFin", fechaFin);
                        command.ExecuteNonQuery();
                    }
                }

                return Json(new { success = true, message = "Meta creada exitosamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult Eliminar(int id)
        {
            try
            {
                var usuarioId = ObtenerUsuarioId();
                var meta = _context.Metas.FirstOrDefault(m => m.MetaId == id && m.UsuarioId == usuarioId);

                if (meta == null)
                    return Json(new { success = false, message = "Meta no encontrada" });

                _context.Metas.Remove(meta);
                _context.SaveChanges();

                return Json(new { success = true, message = "Meta eliminada" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private void ActualizarProgresoMetas(int usuarioId)
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("ActualizarProgresoMeta", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar progreso: {ex.Message}");
            }
        }

        private List<Meta> ObtenerMetasUsuario(int usuarioId)
        {
            var metas = new List<Meta>();

            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("ObtenerMetasUsuario", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var meta = new Meta
                                {
                                    MetaId = reader.GetInt32(0),
                                    Titulo = reader.GetString(1),
                                    Descripcion = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    MetaValor = reader.GetInt32(3),
                                    ValorActual = reader.GetInt32(4),
                                    TipoMeta = reader.GetString(5),
                                    FechaInicio = reader.GetDateTime(6),
                                    FechaFin = reader.GetDateTime(7),
                                    Completada = reader.GetBoolean(8),
                                    Porcentaje = reader.GetDecimal(9)
                                };
                                metas.Add(meta);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener metas: {ex.Message}");
            }

            return metas;
        }
    }
}