# Script PowerShell para Ejecución Local de Pruebas E2E SIARAWEB

param (
    [string]$BaseUrl = "http://localhost:5000",
    [switch]$Headed = $false,
    [switch]$Ui = $false,
    [switch]$MockMode = $true,
    [string]$Project = "chrome"
)

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host "       SIARAWEB - SUITE DE PRUEBAS END-TO-END (PLAYWRIGHT)" -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

Set-Location -Path $PSScriptRoot

if (-not (Test-Path "node_modules")) {
    Write-Host "[1/3] Instalando dependencias de Node.js..." -ForegroundColor Yellow
    npm install
}

if ($Project -eq "chromium") {
    Write-Host "[2/3] Verificando instalación de navegadores Playwright..." -ForegroundColor Yellow
    npx playwright install chromium
} else {
    Write-Host "[2/3] Usando canal de navegador local: $Project..." -ForegroundColor Green
}

Write-Host "[3/3] Ejecutando pruebas E2E..." -ForegroundColor Green
Write-Host "-> URL Base: $BaseUrl" -ForegroundColor Gray
Write-Host "-> Mock Mode: $MockMode" -ForegroundColor Gray
Write-Host "-> Proyecto: $Project" -ForegroundColor Gray

$env:BASE_URL = $BaseUrl
$env:MOCK_MODE = if ($MockMode) { "true" } else { "false" }

$argsList = @("playwright", "test", "--project=$Project")

if ($Headed) {
    $argsList += "--headed"
}

if ($Ui) {
    $argsList += "--ui"
}

npx @argsList

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ ¡Todas las pruebas E2E pasaron exitosamente!" -ForegroundColor Green
} else {
    Write-Host "`n❌ Se detectaron fallos en la ejecución de pruebas." -ForegroundColor Red
    Write-Host "Para inspeccionar el reporte HTML ejecuta: npx playwright show-report" -ForegroundColor Yellow
}
