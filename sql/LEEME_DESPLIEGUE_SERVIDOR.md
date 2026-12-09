# Guía Rápida de Pruebas en Servidor — SIARAWEB

## 1. Base de Datos (Microsoft SQL Server)
Ejecuta los dos scripts en orden desde **SQL Server Management Studio (SSMS)** o con `sqlcmd`:

```powershell
sqlcmd -S localhost -E -f 65001 -i "sql\01_Esquema_SiaraDB.sql"
sqlcmd -S localhost -E -f 65001 -i "sql\02_Datos_Prueba_SiaraDB.sql"
```

- `01_Esquema_SiaraDB.sql`: Crea la base de datos `SiaraDB` (si no existe) y aplica todas las tablas, llaves foráneas, índices y tablas de Identity/DataProtection.
- `02_Datos_Prueba_SiaraDB.sql`: Inserta roles, 3 departamentos, 6 cuentas de prueba, 2 periodos escolares (vigente e histórico), 5 materias, préstamo interdepartamental, buzones (incluyendo fase `Extra`), evidencias PDF, seguimientos (incluyendo caso crítico `45% >= 40%` con Plan Remedial) y notificaciones.

## 2. Credenciales de Prueba
Contraseña única para todas las cuentas de prueba: **`Siara2026!`**

| Rol | Correo Electrónico | Propósito de Prueba |
| :--- | :--- | :--- |
| **Administrador (TI)** | `admin@campeche.tecnm.mx` | Usuarios, departamentos, periodos escolares y vista global |
| **Subdirector Académico** (`JefeGeneral`) | `subdirector@campeche.tecnm.mx` | Supervisión institucional de solo lectura (KPIs, Semáforo, Sábana, PDF/Excel) |
| **Jefe de Carrera DSC** (`JefeCarrera` + `Docente`) | `jefe.sistemas@campeche.tecnm.mx` | Buzones, prórrogas, dictamen de entregas y plan remedial >=40%, préstamo docente |
| **Jefe de Carrera DII** (`JefeCarrera` + `Docente`) | `jefe.industrial@campeche.tecnm.mx` | Aislamiento entre carreras (Multi-Tenant) |
| **Docente DSC** (`Docente`) | `docente1@campeche.tecnm.mx` | Carga de PDFs, reenvío de documento rechazado, captura de seguimiento, buzón Extra |
| **Docente en Préstamo** (`Docente`) | `docente2@campeche.tecnm.mx` | Préstamo interdepartamental (DCB -> DSC) y navegación de periodo histórico |

## 3. Despliegue del Compilado (`publish_staging/`)
1. Copia la carpeta completa `publish_staging/` al servidor (por ejemplo `C:\inetpub\wwwroot\SIARAWEB`).
2. Edita `appsettings.Production.json` dentro de `publish_staging/` si el servidor SQL usa otro nombre de instancia o usuario SQL (`Server=...;Database=SiaraDB;...`).
   - En pruebas internas por HTTP sin certificado SSL, deja `"RequireHttps": false`.
   - Al activar certificado HTTPS en IIS, cambia `"RequireHttps": true`.
3. Asigna permisos de **Escritura/Modificación** al Application Pool (`IIS_IUSRS` o `IIS AppPool\SIARAWEB`) sobre `App_Data\uploads\documentos`.
4. **Prueba rápida con Kestrel** (sin IIS):
   ```powershell
   cd publish_staging
   $env:ASPNETCORE_ENVIRONMENT = "Production"
   dotnet SIARAWEB.dll --urls "http://0.0.0.0:5050"
   ```
   Luego abre en el navegador: `http://<IP-DEL-SERVIDOR>:5050`
