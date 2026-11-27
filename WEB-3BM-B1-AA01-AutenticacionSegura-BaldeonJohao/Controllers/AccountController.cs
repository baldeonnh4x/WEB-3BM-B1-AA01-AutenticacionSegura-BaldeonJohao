using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Services;
using WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.ViewModels;

namespace WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly AuthService _authService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            AuthService authService,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authService = authService;
            _logger = logger;
        }

        // GET: /Account/Login
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectByUserRoleAsync();
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                _logger.LogInformation("Inicio de sesión exitoso para {Email}.", model.Email);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && await _userManager.IsInRoleAsync(user, "Administrador"))
                {
                    return RedirectToAction("Index", "Admin");
                }

                return RedirectToAction("Index", "Profile");
            }

            if (result.IsLockedOut)
            {
                _logger.LogWarning("Intento de acceso a cuenta bloqueada/deshabilitada: {Email}.", model.Email);
                ModelState.AddModelError(string.Empty, "La cuenta se encuentra bloqueada temporalmente o deshabilitada. Intente más tarde.");
                return View(model);
            }

            ModelState.AddModelError(string.Empty, "Credenciales inválidas. Verifique su correo y contraseña.");
            return View(model);
        }

        // GET: /Account/Register
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return await RedirectByUserRoleAsync();
            }

            return View(new RegisterViewModel());
        }

        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.RegisterUserAsync(model.NombreCompleto, model.Email, model.Password);
            if (result.Succeeded)
            {
                var createdUser = await _userManager.FindByEmailAsync(model.Email);
                if (createdUser != null && !string.IsNullOrWhiteSpace(model.NombreCompleto))
                {
                    await _userManager.AddClaimAsync(createdUser, new Claim("NombreCompleto", model.NombreCompleto.Trim()));
                }

                TempData["SuccessMessage"] = "Registro completado exitosamente. Ya puedes iniciar sesión.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("El usuario cerró sesión.");
            TempData["InfoMessage"] = "Has cerrado sesión correctamente.";
            return RedirectToAction(nameof(Login));
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        // GET: /Account/ForgotPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resetLinkBase = Url.Action("ResetPassword", "Account", null, Request.Scheme, Request.Host.ToString());
            if (string.IsNullOrEmpty(resetLinkBase))
            {
                ModelState.AddModelError(string.Empty, "No se pudo construir el enlace de recuperación.");
                return View(model);
            }

            try
            {
                await _authService.SendPasswordResetEmailAsync(model.Email, resetLinkBase);
                TempData["InfoMessage"] = "Si el correo electrónico está registrado, recibirás un enlace para restablecer tu contraseña.";
                return RedirectToAction(nameof(Login));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al procesar la solicitud de recuperación para {Email}.", model.Email);
                ModelState.AddModelError(string.Empty, "No fue posible enviar el correo de recuperación en este momento. Intenta nuevamente más tarde.");
                return View(model);
            }
        }

        // GET: /Account/ResetPassword
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string? email = null, string? token = null)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            {
                TempData["ErrorMessage"] = "El enlace de restablecimiento no es válido o está incompleto.";
                return RedirectToAction(nameof(ForgotPassword));
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };

            return View(model);
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.ResetPasswordAsync(model.Email, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Tu contraseña se ha restablecido correctamente. Inicia sesión con tu nueva contraseña.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        private async Task<IActionResult> RedirectByUserRoleAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null && await _userManager.IsInRoleAsync(user, "Administrador"))
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Profile");
        }
    }
}
