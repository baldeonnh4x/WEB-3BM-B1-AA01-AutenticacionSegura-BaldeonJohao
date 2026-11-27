using System.Threading.Tasks;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Services
{
    /// <summary>
    /// Interfaz para el servicio de envío de correos electrónicos.
    /// La capa de negocio dependerá de esta abstracción, no de la implementación concreta.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Envía un correo electrónico de forma asíncrona.
        /// </summary>
        /// <param name="toEmail">Correo del destinatario.</param>
        /// <param name="subject">Asunto del correo.</param>
        /// <param name="htmlMessage">Cuerpo del correo en formato HTML.</param>
        Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
    }
}