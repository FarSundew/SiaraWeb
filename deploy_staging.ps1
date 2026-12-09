# ==============================================================================
# Script de Despliegue en Entorno de Pruebas (Staging / Pre-Producción)
# Proyecto: SIARAWEB (.NET 9.0 MVC / EF Core 9 / SQL Server)
# Destinatario: Ing. Cristian (Administrador de Infraestructura y TI)
# ==============================================================================

param(
    [string]$Configuration = "Release",
    [string]$OutputDir = "./publish_staging",
    [switch]$SkipTests = $false,
    [switch]$SkipMigrations = $false
)

$ErrorActionPreference = "Stop"
Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " [SIARAWEB] Iniciando Pipeline de Despliegue a Staging    " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

# 1. Verificación de Entorno y Herramientas
Write-Host "`n[Paso 1/5] Verificando SDK de .NET..." -ForegroundColor Yellow
$dotnetVersion = & dotnet --version
Write-Host "  -> Versión instalada de .NET: $dotnetVersion" -ForegroundColor Green
if (-not ($dotnetVersion -like "9.*")) {
    Write-Warning "Se recomienda utilizar .NET SDK 9.0 para garantizar paridad de runtime."
}

# 2. Ejecución de Pruebas Automatizadas (Regresión y Reglas de Negocio)
if (-not $SkipTests) {
    Write-Host "`n[Paso 2/5] Ejecutando Suite de Pruebas Unitarias y de Integración..." -ForegroundColor Yellow
    & dotnet test SIARAWEB.Tests/SIARAWEB.Tests.csproj -c $Configuration --verbosity normal
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Fallo en la suite de pruebas. El despliegue ha sido cancelado por seguridad."
        exit 1
    }
    Write-Host "  -> Todas las pruebas pasaron satisfactoriamente (100% Green)." -ForegroundColor Green
} else {
    Write-Host "`n[Paso 2/5] Pruebas omitidas por bandera (-SkipTests)." -ForegroundColor DarkGray
}

# 3. Aplicación de Migraciones de Base de Datos (Code-First)
if (-not $SkipMigrations) {
    Write-Host "`n[Paso 3/5] Aplicando Migraciones Pendientes en SQL Server..." -ForegroundColor Yellow
    & dotnet ef database update --project SIARAWEB --context ApplicationDbContext
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Error al aplicar migraciones de Entity Framework Core. Verifica la cadena de conexión."
        exit 1
    }
    Write-Host "  -> Base de datos sincronizada con el esquema actual." -ForegroundColor Green
} else {
    Write-Host "`n[Paso 3/5] Migraciones omitidas por bandera (-SkipMigrations)." -ForegroundColor DarkGray
}

# 4. Compilación y Publicación de Artefactos
Write-Host "`n[Paso 4/5] Compilando y Publicando Artefactos en: $OutputDir..." -ForegroundColor Yellow
if (Test-Path $OutputDir) {
    Remove-Item -Recurse -Force $OutputDir
}
& dotnet publish SIARAWEB/SIARAWEB.csproj -c $Configuration -o $OutputDir
if ($LASTEXITCODE -ne 0) {
    Write-Error "Error en el proceso de compilación y publicación."
    exit 1
}
Write-Host "  -> Artefactos compilados exitosamente en $OutputDir." -ForegroundColor Green

# 5. Estructura de Almacenamiento Seguro (Fuera de wwwroot)
Write-Host "`n[Paso 5/5] Verificando directorio protegido de almacenamiento de evidencias..." -ForegroundColor Yellow
$uploadsPath = Join-Path $OutputDir "App_Data\uploads\documentos"
if (-not (Test-Path $uploadsPath)) {
    New-Item -ItemType Directory -Path $uploadsPath -Force | Out-Null
    Write-Host "  -> Carpeta App_Data\uploads\documentos creada en el directorio de publicación." -ForegroundColor Green
} else {
    Write-Host "  -> Carpeta App_Data\uploads\documentos confirmada." -ForegroundColor Green
}

Write-Host "`n==========================================================" -ForegroundColor Green
Write-Host " [ÉXITO] Despliegue preparado correctamente para el Ing. Cristian" -ForegroundColor Green
Write-Host " Pasos siguientes en IIS / Kestrel:" -ForegroundColor White
Write-Host " 1. Apuntar el sitio web o virtual directory a la carpeta: $OutputDir" -ForegroundColor White
Write-Host " 2. Asegurar permisos de Escritura/Modificación para 'IIS_IUSRS' o 'IUSR' en $uploadsPath" -ForegroundColor White
Write-Host " 3. Validar variables de entorno ASPNETCORE_ENVIRONMENT = 'Production'" -ForegroundColor White
Write-Host "==========================================================" -ForegroundColor Green
