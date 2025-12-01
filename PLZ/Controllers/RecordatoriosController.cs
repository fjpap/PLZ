using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PLZ.Data;
using PLZ.Models;
using PLZ.Services;

namespace PLZ.Controllers
{
    public class RecordatoriosController : Controller
    {
        private readonly PLZContext _context;
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public RecordatoriosController(PLZContext context, IConfiguration configuration, IEmailService emailService)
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

            var recordatorios = _context.Recordatorios
                .Where(r => r.UsuarioId == usuarioId)
                .OrderByDescending(r => r.FechaCreacion)
                .ToList();

            return View(recordatorios);
        }

        [HttpPost]
        public IActionResult Crear(string tipoRecordatorio, string horaEnvio, string diasSemana, string mensaje)
        {
            try
            {
                var usuarioId = ObtenerUsuarioId();
                if (usuarioId == 0)
                    return Json(new { success = false, message = "Usuario no autenticado" });

                var recordatorio = new Recordatorio
                {
                    UsuarioId = usuarioId,
                    TipoRecordatorio = tipoRecordatorio,
                    HoraEnvio = TimeSpan.Parse(horaEnvio),
                    DiasSemana = diasSemana,
                    Mensaje = mensaje,
                    Activo = true,
                    FechaCreacion = DateTime.Now
                };

                _context.Recordatorios.Add(recordatorio);
                _context.SaveChanges();

                return Json(new { success = true, message = "Recordatorio creado exitosamente" });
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
                var recordatorio = _context.Recordatorios
                    .FirstOrDefault(r => r.RecordatorioId == id && r.UsuarioId == usuarioId);

                if (recordatorio == null)
                    return Json(new { success = false, message = "Recordatorio no encontrado" });

                _context.Recordatorios.Remove(recordatorio);
                _context.SaveChanges();

                return Json(new { success = true, message = "Recordatorio eliminado" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult CambiarEstado(int id)
        {
            try
            {
                var usuarioId = ObtenerUsuarioId();
                var recordatorio = _context.Recordatorios
                    .FirstOrDefault(r => r.RecordatorioId == id && r.UsuarioId == usuarioId);

                if (recordatorio == null)
                    return Json(new { success = false, message = "Recordatorio no encontrado" });

                recordatorio.Activo = !recordatorio.Activo;
                _context.SaveChanges();

                return Json(new { success = true, message = "Estado actualizado", activo = recordatorio.Activo });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> EnviarPrueba(int id)
        {
            try
            {
                var usuarioId = ObtenerUsuarioId();
                var recordatorio = _context.Recordatorios
                    .FirstOrDefault(r => r.RecordatorioId == id && r.UsuarioId == usuarioId);

                if (recordatorio == null)
                    return Json(new { success = false, message = "Recordatorio no encontrado" });

                var usuario = _context.Usuarios.FirstOrDefault(u => u.UsuarioId == usuarioId);
                if (usuario == null)
                    return Json(new { success = false, message = "Usuario no encontrado" });

                await _emailService.EnviarRecordatorio(
                    usuario.Email!,
                    recordatorio.Mensaje ?? "Recordatorio de actividad",
                    usuario.Nombre + " " + usuario.Apellido
                );

                return Json(new { success = true, message = "Email de prueba enviado correctamente" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
    }
}