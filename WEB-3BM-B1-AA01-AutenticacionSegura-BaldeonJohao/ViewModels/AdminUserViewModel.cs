using System.Collections.Generic;

namespace WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.ViewModels
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public bool EsUltimoAdmin { get; set; }
        public bool EsUsuarioActual { get; set; }
    }

    public class AdminUserListViewModel
    {
        public List<AdminUserViewModel> Usuarios { get; set; } = new();
        public List<string> RolesDisponibles { get; set; } = new();
    }
}
