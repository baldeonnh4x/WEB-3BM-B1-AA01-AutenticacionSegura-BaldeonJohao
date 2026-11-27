using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace WEB_3AM_B1_AA01_AutenticacionSegura_PerezJuan.Data
{
    /// <summary>
    /// DbContext de Identity. La cadena de conexión se obtiene de appsettings.json.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Opcional: renombrar tablas de Identity si se desea.
            // builder.Entity<IdentityUser>().ToTable("Usuarios");
            // builder.Entity<IdentityRole>().ToTable("Roles");
        }
    }
}