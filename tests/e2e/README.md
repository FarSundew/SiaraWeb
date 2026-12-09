# Suite de Pruebas End-to-End (E2E) con Playwright — SIARAWEB

Suite automatizada de pruebas End-to-End diseñada para validar los flujos críticos de la plataforma SIARAWEB (Sistema Integral de Análisis y Reportes Académicos) bajo el patrón **Page Object Model (POM)** y conforme a las mejores prácticas de la guía `e2e-testing`.

---

## 📁 Estructura del Proyecto

```
tests/e2e/
├── fixtures/
│   ├── html-templates.ts      # Plantillas HTML idénticas a las vistas Razor de SIARAWEB
│   └── test-fixtures.ts       # Fixture extendido con inyección de POMs y mocking de red
├── helpers/
│   └── test-data.ts           # Credenciales de prueba, materias de muestra y casos de prueba
├── pages/                     # Page Object Models (POM)
│   ├── index.ts
│   ├── LoginPage.ts           # Acceso a /Identity/Account/Login, inputs, validación y logout
│   ├── DashboardPage.ts       # Tablero /Home/Index, KPIs directivos/docentes, notificaciones
│   ├── DocenteTasksPage.ts    # Bandeja /DocumentTasks/DocenteTasks, fases y buzones
│   ├── AcademicTrackingPage.ts# Formulario /AcademicTrackings/Capture y regla del 40%
│   └── ReportsPage.ts         # Panel /Reports/Index, pestañas, Chart.js y sábanas
├── specs/                     # Journeys / Especificaciones de Prueba
│   ├── auth.spec.ts           # Login exitoso, error de credenciales, protección de rutas, logout
│   ├── docente-flow.spec.ts   # Bandeja docente, evidencias, calificaciones, bloqueo secuencial
│   ├── academic-tracking.spec.ts # Captura por unidad, regla del 40%, coherencia de alumnos
│   └── reports.spec.ts        # KPIs, cambio de tabs, gráficas Chart.js, semáforo y sábana
├── package.json               # Dependencias (@playwright/test, typescript) y scripts npm
├── playwright.config.ts       # Configuración global de Playwright (reporters, timeouts, headless)
├── run-tests.ps1              # Runner automatizado en PowerShell
└── tsconfig.json              # Configuración de TypeScript con alias de módulos
```

---

## 🚀 Requisitos Previos

- **Node.js** v18 o superior (v20+ recomendado)
- **npm** v9 o superior

---

## 🛠️ Instalación

Desde la raíz del repositorio o dentro de `tests/e2e`:

```powershell
cd "tests/e2e"
npm install
npx playwright install chromium
```

---

## 🧪 Ejecución de Pruebas

### 1. Ejecución Rápida con el Script PowerShell
```powershell
.\run-tests.ps1
```
Opciones adicionales:
```powershell
.\run-tests.ps1 -Headed                 # Ver navegador en pantalla
.\run-tests.ps1 -Ui                     # Interfaz visual interactiva de Playwright
.\run-tests.ps1 -BaseUrl "http://localhost:5000" -MockMode $false  # Contra backend en vivo
```

### 2. Comandos NPM directos
```powershell
# Ejecutar todas las pruebas en Chromium (modo headless)
npm run test:chromium

# Ejecutar con interfaz interactiva (UI Mode)
npm run test:ui

# Ejecutar con navegador visible (Headed)
npm run test:headed

# Ver el último reporte HTML generado
npm run report
```

### 3. Ejecutar Specs Individuales
```powershell
npx playwright test specs/auth.spec.ts
npx playwright test specs/docente-flow.spec.ts
npx playwright test specs/academic-tracking.spec.ts
npx playwright test specs/reports.spec.ts
```

---

## ⚙️ Modos de Ejecución

1. **Modo Aislado / Mock (Por defecto en CI/CD sin BD):**
   Las pruebas interceptan las rutas correspondientes y validan la renderización DOM exacta, los comportamientos de JavaScript del cliente (como el cálculo del 40% de reprobación y el despliegue del modal de acción correctiva) y la navegación entre vistas.
   ```powershell
   $env:MOCK_MODE="true"; npx playwright test
   ```

2. **Modo Conectado / Staging:**
   Las pruebas se ejecutan directamente contra una instancia de SIARAWEB en ejecución (local o en la nube):
   ```powershell
   $env:BASE_URL="http://localhost:5000"; $env:MOCK_MODE="false"; npx playwright test
   ```

---

## 📊 Reportes y Artefactos

Al finalizar la ejecución, Playwright genera:
- **Reporte HTML interactivo:** `playwright-report/index.html` (gráficos, pasos, duración y capturas).
- **Resultados JUnit XML:** `playwright-results.xml` (para integración nativa en CI/CD).
- **Capturas de pantalla en fallos:** `test-results/**/test-failed-*.png`.
- **Trazas de ejecución (Traces):** Guardadas en reintentos para inspección post-mortem con `npx playwright show-trace`.

---

## 🔄 Integración Continua (CI/CD)

El pipeline de GitHub Actions se encuentra configurado en `.github/workflows/e2e.yml` y ejecuta la suite automáticamente en cada `push` o `pull_request` a `main` / `master`, cargando los reportes HTML y JUnit como artefactos de la ejecución.
