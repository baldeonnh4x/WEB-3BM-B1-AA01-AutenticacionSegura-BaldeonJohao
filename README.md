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
