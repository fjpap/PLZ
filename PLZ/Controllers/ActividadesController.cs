using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PLZ.Data;
using PLZ.Models;
using Microsoft.EntityFrameworkCore;

namespace PLZ.Controllers
{
    public class ActividadesController : Controller
    {
        private readonly PLZContext _context;
        private readonly IConfiguration _configuration;

        public ActividadesController(PLZContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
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

           
            var actividades = ListarActividadesPorUsuario(usuarioId);
            var actividadesCatalogo = _context.Actividad.ToList();
            var tiposActividad = _context.TipoActividad.ToList();

            ViewBag.Actividades = actividades;
            ViewBag.ActividadesCatalogo = actividadesCatalogo;
            ViewBag.TiposActividad = tiposActividad;

            return View();
        }

        
        public IActionResult Crear()
        {
            if (!VerificarSesion())
                return RedirectToAction("Login", "Auth");

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            ViewBag.ActividadesCatalogo = _context.Actividad.ToList();
            ViewBag.TiposActividad = _context.TipoActividad.ToList();

            return View();
        }

       
        [HttpPost]
        public IActionResult CrearActividadCatalogo(string descripcion)
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("RegistrarActividad", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Descripcion", descripcion);
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Actividad registrada" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

       
        [HttpPost]
        public IActionResult CrearTipoActividad(string descripcion)
        {
            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("RegistrarTipoActividad", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Descripcion", descripcion);
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Tipo de actividad registrado" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

       
        [HttpPost]
        public IActionResult AsignarActividad(int nombreActividad, int tipoActividad, DateTime fechaActividad, int duracionMin)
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
                    using (var command = new SqlCommand("AsignarActividadUsuario", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@NombreActividad", nombreActividad);
                        command.Parameters.AddWithValue("@TipoActividad", tipoActividad);
                        command.Parameters.AddWithValue("@FechaActividad", fechaActividad);
                        command.Parameters.AddWithValue("@DuracionMin", duracionMin);
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Actividad asignada correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

      
        public IActionResult Editar(int id)
        {
            if (!VerificarSesion())
                return RedirectToAction("Login", "Auth");

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            var usuarioId = ObtenerUsuarioId();

            
            var actividad = _context.Actividades
                .FirstOrDefault(a => a.ActividadesId == id && a.UsuarioId == usuarioId);

            if (actividad == null)
                return NotFound();

            ViewBag.ActividadesCatalogo = _context.Actividad.ToList();
            ViewBag.TiposActividad = _context.TipoActividad.ToList();

            return View(actividad);
        }

        
        [HttpPost]
        public IActionResult EditarActividad(int actividadesId, int nombreActividad, int tipoActividad, DateTime fechaActividad, int duracionMin)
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
                    using (var command = new SqlCommand("ActualizarActividadUsuario", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@ActividadesId", actividadesId);
                        command.Parameters.AddWithValue("@NombreActividad", nombreActividad);
                        command.Parameters.AddWithValue("@TipoActividad", tipoActividad);
                        command.Parameters.AddWithValue("@FechaActividad", fechaActividad);
                        command.Parameters.AddWithValue("@DuracionMin", duracionMin);
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Actividad actualizada" });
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
                if (usuarioId == 0)
                    return Json(new { success = false, message = "Usuario no autenticado" });

                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("EliminarActividadUsuario", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@ActividadesId", id);
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);
                        command.ExecuteNonQuery();
                    }
                }
                return Json(new { success = true, message = "Actividad eliminada" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

       
        private List<Actividades> ListarActividadesPorUsuario(int usuarioId)
        {
            var actividades = new List<Actividades>();

            try
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new SqlCommand("ListarActividadesPorUsuario", connection))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@UsuarioId", usuarioId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var actividad = new Actividades
                                {
                                    ActividadesId = reader.GetInt32(0),
                                    ActividadNombre = reader.GetString(1),
                                    TipoNombre = reader.GetString(2),
                                    FechaActividad = reader.GetDateTime(3),
                                    DuracionMin = reader.GetInt32(4)
                                };
                                actividades.Add(actividad);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error al listar actividades: {ex.Message}");
            }

            return actividades;
        }
    }
}