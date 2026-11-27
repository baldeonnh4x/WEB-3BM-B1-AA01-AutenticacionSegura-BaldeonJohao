using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Data;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Services
{
    /// <summary>
    /// Servicio de negocio para autenticación, registro y recuperación de cuenta.
    /// Centraliza las reglas de negocio y delega la persistencia a Identity.
    /// </summary>
    public class AuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IEmailService emailService,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _logger = logger;
        }

        /// <summary>
        /// Registra un nuevo usuario con rol Cliente.
        /// </summary>
        public async Task<IdentityResult> RegisterUserAsync(string nombre, string email, string password)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "DuplicateEmail",
                    Description = "El correo electrónico ya está registrado."
                });
            }

            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true // En este alcance se asume correo válido; se puede requerir confirmación si se desea.
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                return result;
            }

            // Asignar rol Cliente por defecto
            var roleResult = await _userManager.AddToRoleAsync(user, "Cliente");
            if (!roleResult.Succeeded)
            {
                // Si falla la asignación de rol, eliminar el usuario para mantener consistencia
                await _userManager.DeleteAsync(user);
                return roleResult;
            }

            _logger.LogInformation("Usuario {Email} registrado con rol Cliente.", email);
            return IdentityResult.Success;
        }

        /// <summary>
        /// Inicia sesión con correo y contraseña.
        /// </summary>
        public async Task<SignInResult> LoginAsync(string email, string password, bool rememberMe)
        {
            var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: true);
            return result;
        }

        /// <summary>
        /// Cierra la sesión del usuario actual.
        /// </summary>
        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        /// <summary>
        /// Genera un token de recuperación y envía un correo real con el enlace.
        /// </summary>
        public async Task<bool> SendPasswordResetEmailAsync(string email, string resetLinkBase)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                // Por seguridad, no revelar si el correo existe o no.
                _logger.LogWarning("Solicitud de recuperación para correo no registrado: {Email}", email);
                return true;
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var encodedToken = Uri.EscapeDataString(token);
            var resetLink = $"{resetLinkBase}?email={Uri.EscapeDataString(email)}&token={encodedToken}";

            var subject = "Recuperación de contraseña - Mantenimiento Automotriz";
            var htmlMessage = $@"
                <h2>Recuperación de contraseña</h2>
                <p>Hemos recibido una solicitud para restablecer su contraseña.</p>
                <p>Haga clic en el siguiente enlace para crear una nueva contraseña:</p>
                <p><a href='{resetLink}'>Restablecer contraseña</a></p>
                <p>Si no solicitó este cambio, ignore este mensaje.</p>
                <p>Este enlace expirará en 24 horas.</p>";

            await _emailService.SendEmailAsync(email, subject, htmlMessage);
            _logger.LogInformation("Correo de recuperación enviado a {Email}.", email);
            return true;
        }

        /// <summary>
        /// Restablece la contraseña utilizando el token generado.
        /// </summary>
        public async Task<IdentityResult> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserNotFound",
                    Description = "El usuario no existe."
                });
            }

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (result.Succeeded)
            {
                _logger.LogInformation("Contraseña restablecida para {Email}.", email);
            }
            return result;
        }

        /// <summary>
        /// Cambia la contraseña del usuario autenticado verificando la contraseña actual.
        /// </summary>
        public async Task<IdentityResult> ChangePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "UserNotFound",
                    Description = "El usuario no existe."
                });
            }

            return await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        }

        /// <summary>
        /// Obtiene los datos del usuario actual.
        /// </summary>
        public async Task<IdentityUser?> GetUserAsync(string userId)
        {
            return await _userManager.FindByIdAsync(userId);
        }
    }
}