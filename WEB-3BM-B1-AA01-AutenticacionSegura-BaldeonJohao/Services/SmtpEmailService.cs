using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Services
{
    public class SmtpEmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<SmtpEmailService> _logger;

        public SmtpEmailService(IConfiguration config, ILogger<SmtpEmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            try
            {
                // Leemos exactamente las variables que guardaste en User Secrets
                var host = _config["EmailSettings:SmtpHost"] ?? "smtp.gmail.com";
                var port = int.Parse(_config["EmailSettings:SmtpPort"] ?? "587");
                var senderEmail = _config["EmailSettings:SenderEmail"] ?? _config["EmailSettings:SmtpUser"];
                var senderName = _config["EmailSettings:SenderName"] ?? "Soporte Taller";
                var password = _config["EmailSettings:SmtpPass"];
                var user = _config["EmailSettings:SmtpUser"];

                if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(password))
                {
                    throw new Exception("Las credenciales del correo (SmtpUser o SmtpPass) están vacías. Revisa los User Secrets.");
                }

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(senderEmail, senderName),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient(host, port)
                {
                    Credentials = new NetworkCredential(user, password),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al enviar correo a {Email}", toEmail);
                throw; // Lanzamos el error para que el controlador lo atrape
            }
        }
    }
}