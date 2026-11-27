Para que tu repositorio de GitHub se vea como el de un profesional (y el profe te ponga el 10), he diseñado este **README** estructurado. 

Sobre las credenciales de correo: En el README **NO debes poner tu contraseña real**. Debes dejar los textos de ejemplo (`tu_correo@gmail.com` y `tu_contraseña_de_aplicacion`) para que el profesor (o quien descargue el proyecto) sepa que debe configurar sus propios secretos. Si pones tus datos reales, te expones a que usen tu cuenta.

Copia todo el bloque de abajo y pégalo en tu `README.md` en GitHub:

***

```markdown
# 🛡️ AA01 - Módulo Integral de Autenticación y Seguridad

Este proyecto es un módulo de identidad desarrollado en **ASP.NET Core MVC** con **SQL Server** y **Entity Framework Core**. Implementa de forma segura el registro, autenticación, recuperación de cuenta vía correo electrónico real, y control de acceso basado en roles (Cliente y Administrador).

## 🛠️ Tecnologías Utilizadas
*   **Backend:** C# / ASP.NET Core MVC (.NET 10)
*   **Base de Datos:** SQL Server / Entity Framework Core
*   **Seguridad:** ASP.NET Core Identity (PasswordHasher, Cookies HttpOnly)
*   **Correo:** SMTP de Gmail (System.Net.Mail)
*   **Frontend:** Razor Views, Bootstrap 5, jQuery Validation

## 🚀 Guía de Instalación y Ejecución

Sigue estos pasos para ejecutar el proyecto en un entorno local:

### 1. Preparar la Base de Datos
1. Abre la solución en **Visual Studio**.
2. Asegúrate de que la cadena de conexión en `appsettings.json` apunte a tu instancia de SQL Server (`Server=TU_SERVIDOR;Database=AutenticacionSeguraDB...`).
3. Abre la **Consola del Administrador de paquetes** (Herramientas > Administrador de paquetes NuGet > Consola) y ejecuta:
   ```powershell
   Update-Database
   ```
   *(Esto creará la base de datos y las tablas necesarias usando las migraciones).*

### 2. Configurar el Servicio de Correo (Obligatorio)
Por políticas de seguridad, **las credenciales de correo no se suben al repositorio**. Debes configurarlas usando User Secrets. Abre una terminal en la carpeta del proyecto y ejecuta:
```powershell
dotnet user-secrets set "EmailSettings:SmtpUser" "tu_correo@gmail.com"
dotnet user-secrets set "EmailSettings:SmtpPass" "tu_contraseña_de_aplicacion_de_gmail"
dotnet user-secrets set "EmailSettings:SenderEmail" "tu_correo@gmail.com"
```
*(Nota: Para Gmail, debes generar una "Contraseña de aplicación" de 16 letras en la configuración de seguridad de tu cuenta, no usar tu contraseña normal).*

### 3. Ejecutar la Aplicación
*   Presiona **F5** en Visual Studio.
*   La aplicación se abrirá en `http://localhost:5123` y te redirigirá automáticamente a la pantalla de Login.

## 👥 Usuarios de Prueba (Seeding)
El sistema cuenta con una inicialización controlada que crea automáticamente los roles base y un usuario administrador al arrancar por primera vez.

| Rol | Correo Electrónico | Contraseña |
| :--- | :--- | :--- |
| **Administrador** | `admin@mantenimientoautomotriz.com` | `Admin123!` |
| **Cliente** | *(Regístrate desde la interfaz web)* | *(Crea tu propia contraseña segura)* |

## 🔒 Características de Seguridad Implementadas
*   **Hash de Contraseñas:** Uso de `PasswordHasher` de Identity (PBKDF2 con sal).
*   **Bloqueo de Cuentas:** Máximo 5 intentos fallidos, bloqueo temporal de 5 minutos.
*   **Protección CSRF:** Uso de `@Html.AntiForgeryToken()` en formularios POST.
*   **Cookies Seguras:** Configuradas con `HttpOnly`, `SameSite=Lax` y política de expiración.
*   **Roles y Permisos:** Protección de rutas con `[Authorize]` y `[Authorize(Roles = "Administrador")]`.
*   **Validación de Último Admin:** El sistema impide que se deshabilite o degrade al único administrador activo.
*   **Correo Real:** Recuperación de cuenta mediante envío de enlace con token firmado y expiración.
```

***

### ⚠️ Sobre las credenciales en el README:
*   El correo y contraseña que ves en la tabla (`admin@mantenimientoautomotriz.com` / `Admin123!`) **son los de tu sistema**, no los de tu correo personal. Estos sí déjalos, ya que el profe necesita entrar a probar tu app.
*   **Ojo:** Revisa en tu archivo `Data/SeedData.cs` si el correo que pusiste fue `admin@mantenimientoautomotriz.com` o `admin@taller.com`. Pon el que realmente esté en tu código para que el profe pueda entrar.

Con este README, el repositorio se verá impecable, seguro y profesional. ¡Pégalo en GitHub y dale Commit! 🚀
