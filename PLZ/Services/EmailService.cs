using System.Net;
using System.Net.Mail;

namespace PLZ.Services
{
    public interface IEmailService
    {
        Task EnviarRecordatorio(string destinatario, string mensaje, string nombreUsuario);
        Task EnviarNotificacionMeta(string destinatario, string tituloMeta, string nombreUsuario);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnviarRecordatorio(string destinatario, string mensaje, string nombreUsuario)
        {
            var subject = "🏃‍♂️ Recordatorio PLZ - Actividad Física";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 30px; text-align: center;'>
                        <h1 style='color: white; margin: 0;'>🏃‍♂️ PLZ</h1>
                        <p style='color: white; margin: 10px 0 0 0;'>Ponte las Zapatillas</p>
                    </div>
                    <div style='padding: 30px; background: #f5f7fa;'>
                        <h2 style='color: #333;'>¡Hola {nombreUsuario}!</h2>
                        <p style='font-size: 16px; color: #666;'>{mensaje}</p>
                        <div style='margin: 30px 0; padding: 20px; background: white; border-radius: 10px;'>
                            <p style='margin: 0; color: #667eea; font-weight: bold;'>💪 Mantén tu rutina activa</p>
                            <p style='margin: 10px 0 0 0; color: #999; font-size: 14px;'>
                                Recuerda que cada paso cuenta para alcanzar tus objetivos.
                            </p>
                        </div>
                        <a href='https://tuapp.com' style='display: inline-block; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 12px 30px; text-decoration: none; border-radius: 25px; font-weight: bold;'>
                            Ver mis actividades
                        </a>
                    </div>
                </div>
            ";

            await EnviarEmail(destinatario, subject, body);
        }

        public async Task EnviarNotificacionMeta(string destinatario, string tituloMeta, string nombreUsuario)
        {
            var subject = "🎯 ¡Meta Completada! - PLZ";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 30px; text-align: center;'>
                        <h1 style='color: white; margin: 0;'>🎉 ¡Felicitaciones!</h1>
                    </div>
                    <div style='padding: 30px; background: #f5f7fa;'>
                        <h2 style='color: #333;'>¡Hola {nombreUsuario}!</h2>
                        <p style='font-size: 16px; color: #666;'>
                            Has completado tu meta: <strong>{tituloMeta}</strong>
                        </p>
                        <div style='margin: 30px 0; padding: 20px; background: #d4edda; border-radius: 10px; text-align: center;'>
                            <p style='font-size: 48px; margin: 0;'>🎯</p>
                            <p style='margin: 10px 0 0 0; color: #155724; font-weight: bold;'>
                                ¡Sigue así! Tu esfuerzo está dando frutos.
                            </p>
                        </div>
                    </div>
                </div>
            ";

            await EnviarEmail(destinatario, subject, body);
        }

        private async Task EnviarEmail(string destinatario, string subject, string body)
        {
            try
            {
                // Configurar credenciales desde appsettings.json
                var smtpHost = _configuration["Email:SmtpHost"] ?? "smtp.gmail.com";
                var smtpPort = int.Parse(_configuration["Email:SmtpPort"] ?? "587");
                var emailFrom = _configuration["Email:From"] ?? "noreply@plzapp.cl";
                var emailPassword = _configuration["Email:Password"] ?? "";

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(emailFrom, emailPassword)
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(emailFrom, "PLZ App"),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(destinatario);
                await client.SendMailAsync(mailMessage);


            }
            catch (Exception ex)
            {
                // Log error - en producción usar ILogger
                Console.WriteLine($"Error al enviar email: {ex.Message}");
            }
        }
    }
}