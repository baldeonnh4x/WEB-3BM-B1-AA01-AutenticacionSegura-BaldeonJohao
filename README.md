<div align="center">
  <h1>🛡️ Módulo de Autenticación y Seguridad (AA01)</h1>
  <p><i>Implementación de identidad segura con ASP.NET Core MVC, Identity y SQL Server</i></p>
  
  ![.NET](https://img.shields.io/badge/.NET-10.0-blueviolet?style=for-the-badge&logo=.net)
  ![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
  ![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
  ![Bootstrap](https://img.shields.io/badge/Bootstrap-563D7C?style=for-the-badge&logo=bootstrap&logoColor=white)
</div>

---

## 📖 Descripción del Proyecto

Este proyecto es un **módulo integral de autenticación** desarrollado para la actividad autónoma AA01. Implementa las mejores prácticas de seguridad para la gestión de usuarios, manejo de sesiones con cookies seguras, recuperación de cuentas mediante correo real y un sistema de permisos basado en roles (Cliente y Administrador).

## ✨ Características Principales

| Característica | Implementación |
| :--- | :--- |
| 🔐 **Hash de Contraseñas** | PBKDF2 con sal mediante `PasswordHasher` de Identity. |
| 🚫 **Bloqueo de Cuentas** | Máximo 5 intentos fallidos y bloqueo temporal de 5 min. |
| 📧 **Correo Real (SMTP)** | Recuperación de contraseña con tokens de expiración vía Gmail. |
| 🍪 **Cookies Seguras** | Configuradas con `HttpOnly`, `SameSite` y vigencia controlada. |
| 🛡️ **Protección CSRF** | Uso obligatorio de `@Html.AntiForgeryToken()` en cada formulario. |
| 👑 **Control de Roles** | Rutas protegidas con `[Authorize(Roles = "Administrador")]`. |
| ⚖️ **Regla de Negocio** | Evita que se deshabilite o degrade al último administrador activo. |

---

## 🚀 Guía de Instalación Rápida

Sigue estos pasos para clonar y ejecutar el proyecto en tu máquina local:

### 1️⃣ Preparar la Base de Datos
1. Abre el proyecto en **Visual Studio**.
2. Verifica tu cadena de conexión en `appsettings.json`.
3. Abre la **Consola del Administrador de paquetes** y ejecuta:
   ```powershell
   Update-Database
2️⃣ Configurar el Correo (SMTP)
Por seguridad, las credenciales están fuera del repositorio (User Secrets).

Ejecuta en la consola de tu proyecto:

powershell
dotnet user-secrets set "EmailSettings:SmtpUser" "tu_correo@gmail.com"
dotnet user-secrets set "EmailSettings:SmtpPass" "tu_contraseña_de_aplicacion"
dotnet user-secrets set "EmailSettings:SenderEmail" "tu_correo@gmail.com"
💡 Nota: Para Gmail, debes generar una "Contraseña de Aplicación" de 16 caracteres desde la configuración de seguridad de tu cuenta.

3️⃣ Ejecutar la Aplicación
Presiona F5 en Visual Studio. Se abrirá automáticamente en http://localhost:5123 redirigiendo al Login.

👥 Usuarios de Prueba (Seeding)
El sistema crea automáticamente los roles y el administrador inicial al ejecutarse por primera vez:

Rol	Correo Electrónico	Contraseña
👑 Administrador	admin@mantenimientoautomotriz.com	Admin123!
👤 Cliente	(Usa la pantalla de Registro)	(Crea tu propia contraseña)
<div align="center"> <p><i>Desarrollado como parte del curso de Programación Web I</i></p> </div> ```
