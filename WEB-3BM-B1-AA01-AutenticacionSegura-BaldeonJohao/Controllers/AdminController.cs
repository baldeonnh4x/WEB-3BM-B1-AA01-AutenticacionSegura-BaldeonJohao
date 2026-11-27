using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.ViewModels;

namespace WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        // GET: /Admin/Index
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var rolesDisponibles = await _roleManager.Roles
                .OrderBy(r => r.Name)
                .Select(r => r.Name!)
                .ToListAsync();

            var admins = await _userManager.GetUsersInRoleAsync("Administrador");
            var activeAdminIds = admins
                .Where(IsUserActive)
                .Select(a => a.Id)
                .ToHashSet();

            var currentUserId = _userManager.GetUserId(User);

            var model = new AdminUserListViewModel
            {
                RolesDisponibles = rolesDisponibles
            };

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var claims = await _userManager.GetClaimsAsync(user);
                var nombreClaim = claims.FirstOrDefault(c => c.Type == "NombreCompleto")?.Value;

                model.Usuarios.Add(new AdminUserViewModel
                {
                    Id = user.Id,
                    Nombre = !string.IsNullOrWhiteSpace(nombreClaim) ? nombreClaim : (user.UserName ?? string.Empty),
                    Email = user.Email ?? string.Empty,
                    Rol = roles.FirstOrDefault() ?? "Sin rol",
                    Activo = IsUserActive(user),
                    EsUltimoAdmin = activeAdminIds.Count <= 1 && activeAdminIds.Contains(user.Id),
                    EsUsuarioActual = user.Id == currentUserId
                });
            }

            return View(model);
        }

        // POST: /Admin/CambiarRol
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarRol(string userId, string nuevoRol)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(nuevoRol))
            {
                TempData["ErrorMessage"] = "Debe especificar el usuario y el nuevo rol.";
                return RedirectToAction(nameof(Index));
            }

            if (!await _roleManager.RoleExistsAsync(nuevoRol))
            {
                TempData["ErrorMessage"] = "El rol seleccionado no existe.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "El usuario especificado no existe.";
                return RedirectToAction(nameof(Index));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Count == 1 && currentRoles[0] == nuevoRol)
            {
                TempData["InfoMessage"] = $"El usuario {user.Email} ya tiene asignado el rol {nuevoRol}.";
                return RedirectToAction(nameof(Index));
            }

            if (currentRoles.Contains("Administrador") && !string.Equals(nuevoRol, "Administrador", StringComparison.Ordinal))
            {
                if (await IsLastActiveAdminAsync(user))
                {
                    TempData["ErrorMessage"] = "No se puede quitar el rol al último Administrador activo del sistema.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                TempData["ErrorMessage"] = "No se pudieron remover los roles actuales del usuario.";
                return RedirectToAction(nameof(Index));
            }

            var addResult = await _userManager.AddToRoleAsync(user, nuevoRol);
            if (!addResult.Succeeded)
            {
                if (currentRoles.Count > 0)
                {
                    await _userManager.AddToRolesAsync(user, currentRoles);
                }
                TempData["ErrorMessage"] = "No se pudo asignar el nuevo rol al usuario.";
                return RedirectToAction(nameof(Index));
            }

            await _userManager.UpdateSecurityStampAsync(user);
            _logger.LogInformation("Rol del usuario {Email} cambiado a {Rol}.", user.Email, nuevoRol);
            TempData["SuccessMessage"] = $"Se actualizó el rol de {user.Email} a {nuevoRol}.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Admin/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                TempData["ErrorMessage"] = "Usuario no especificado.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "El usuario especificado no existe.";
                return RedirectToAction(nameof(Index));
            }

            var estaActivo = IsUserActive(user);
            if (estaActivo)
            {
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Administrador") && await IsLastActiveAdminAsync(user))
                {
                    TempData["ErrorMessage"] = "No se puede deshabilitar al último Administrador activo del sistema.";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.SetLockoutEnabledAsync(user, true);
                var lockResult = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
                if (!lockResult.Succeeded)
                {
                    TempData["ErrorMessage"] = "Ocurrió un error al deshabilitar la cuenta.";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.UpdateSecurityStampAsync(user);
                _logger.LogInformation("Cuenta {Email} deshabilitada por un administrador.", user.Email);
                TempData["SuccessMessage"] = $"La cuenta {user.Email} ha sido deshabilitada.";
            }
            else
            {
                var unlockResult = await _userManager.SetLockoutEndDateAsync(user, null);
                if (!unlockResult.Succeeded)
                {
                    TempData["ErrorMessage"] = "Ocurrió un error al habilitar la cuenta.";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.ResetAccessFailedCountAsync(user);
                _logger.LogInformation("Cuenta {Email} habilitada por un administrador.", user.Email);
                TempData["SuccessMessage"] = $"La cuenta {user.Email} ha sido habilitada.";
            }

            return RedirectToAction(nameof(Index));
        }

        private static bool IsUserActive(IdentityUser user)
        {
            return !user.LockoutEnd.HasValue || user.LockoutEnd <= DateTimeOffset.UtcNow;
        }

        private async Task<bool> IsLastActiveAdminAsync(IdentityUser targetUser)
        {
            var admins = await _userManager.GetUsersInRoleAsync("Administrador");
            var activeAdmins = admins.Where(IsUserActive).ToList();
            return activeAdmins.Count <= 1 && activeAdmins.Any(a => a.Id == targetUser.Id);
        }
    }
}
