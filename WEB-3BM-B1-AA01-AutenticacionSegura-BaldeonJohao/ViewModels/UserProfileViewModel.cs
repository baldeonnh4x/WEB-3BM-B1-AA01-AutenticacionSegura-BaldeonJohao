namespace WEB_3BM_B1_AA01_AutenticacionSegura_BaldeonJohao.ViewModels
{
    public class UserProfileViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public bool EmailConfirmed { get; set; }
    }
}
