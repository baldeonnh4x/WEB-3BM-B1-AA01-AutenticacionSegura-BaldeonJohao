namespace WEB_3BM_B1_AA01_AutenticacionSegura.Services
{
    public interface IAuthService
    {
        Task<bool> ForgotPasswordAsync(string email, string resetLinkBase);
    }
}