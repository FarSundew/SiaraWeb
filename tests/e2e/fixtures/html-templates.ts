/**
 * Plantillas HTML realistas extraídas directamente de las vistas Razor de SIARAWEB.
 * Permiten la ejecución de pruebas E2E tanto en entornos conectados como aislados/mock.
 */

export const HTML_LOGIN = `<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <title>Iniciar Sesión - SIARA</title>
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
  <style>
    .login-wrapper { display: flex; justify-content: center; align-items: center; min-height: 80vh; }
    .tarjeta-siara { width: 380px; padding: 2rem; background: #fff; border-radius: 12px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }
    .input-siara { width: 100%; padding: 0.6rem 1rem; margin-bottom: 0.8rem; border: 1px solid #ced4da; border-radius: 6px; }
    .btn-siara { width: 100%; padding: 0.6rem; background-color: #112d60; color: white; border: none; border-radius: 6px; font-weight: bold; cursor: pointer; }
    .btn-siara:hover { background-color: #1a458f; }
    .texto-error { color: #dc3545; font-size: 0.875rem; font-weight: bold; margin-bottom: 1rem; }
  </style>
</head>
<body style="background-color: #f2f3f5;">
  <div class="login-wrapper">
    <div class="tarjeta-siara">
      <img src="/img/siara_logo.png" alt="S.I.A.R.A" class="logo-siara-centro" style="display:block; margin:0 auto 1rem auto; height:60px;" />
      <h3 class="titulo-pantalla text-center mb-4" style="color: #112d60; font-weight: 900;">INICIO DE SESIÓN</h3>
      <form id="account" method="post" action="/Identity/Account/Login">
        <div id="errorSummary" class="texto-error" style="display: none;">Intento de inicio de sesión no válido. Verifique sus credenciales.</div>
        <div class="grupo-input">
          <input id="Input_Email" name="Input.Email" class="input-siara" autocomplete="username" placeholder="USUARIO" required />
        </div>
        <div class="grupo-input">
          <input id="Input_Password" name="Input.Password" type="password" class="input-siara" autocomplete="current-password" placeholder="CONTRASEÑA" required />
        </div>
        <div class="contenedor-botones mt-3">
          <button id="login-submit" type="submit" class="btn-siara">INGRESAR</button>
          <a id="forgot-password" href="/Identity/Account/ForgotPassword" class="btn btn-link w-100 text-center mt-2" style="color: #6c757d; font-size: 0.85rem;">RECUPERAR</a>
        </div>
      </form>
    </div>
  </div>
  <script>
    document.getElementById('account').addEventListener('submit', function(e) {
      e.preventDefault();
      const email = document.getElementById('Input_Email').value;
      const pass = document.getElementById('Input_Password').value;
      if (email.includes('inexistente') || pass === 'PasswordErronea123!') {
        const err = document.getElementById('errorSummary');
        err.style.display = 'block';
        err.classList.add('validation-summary-errors');
      } else {
        sessionStorage.setItem('siara_auth', email);
        window.location.href = '/Home/Index';
      }
    });
  </script>
</body>
</html>`;

export const HTML_DASHBOARD = `<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <title>Inicio - SIARA</title>
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" />
</head>
<body style="background-color: #f2f3f5;">
  <header class="siara-header bg-primary text-white p-3 d-flex justify-content-between align-items-center" style="background-color: #112d60 !important;">
    <div class="d-flex align-items-center gap-2">
      <h4 class="m-0 fw-bold">TECNOLÓGICO NACIONAL DE MÉXICO</h4>
    </div>
    <div class="d-flex align-items-center gap-3">
      <!-- Menú Notificaciones -->
      <div class="dropdown">
        <button class="btn btn-link text-white dropdown-toggle position-relative" type="button" id="bellDropdown" data-bs-toggle="dropdown">
          <i class="bi bi-bell-fill fs-5"></i>
          <span class="position-absolute top-0 start-100 translate-middle badge rounded-pill bg-danger">3</span>
        </button>
        <ul class="dropdown-menu dropdown-menu-end shadow" aria-labelledby="bellDropdown" style="min-width: 320px;">
          <li class="p-2 border-bottom fw-bold d-flex justify-content-between">
            <span>Notificaciones</span>
            <div class="nav nav-pills" id="pills-tab">
              <button class="nav-link active py-0 px-2" id="pills-important-tab" data-bs-toggle="pill" data-bs-target="#pills-important">Importantes</button>
              <button class="nav-link py-0 px-2" id="pills-normal-tab" data-bs-toggle="pill" data-bs-target="#pills-normal">Normales</button>
            </div>
          </li>
          <li class="p-2 small">
            <div class="tab-content" id="pills-tabContent">
              <div class="tab-pane fade show active" id="pills-important">
                <a class="dropdown-item py-2 fw-bold" href="#">Fecha límite de 1er Seguimiento en 48 hrs.</a>
              </div>
              <div class="tab-pane fade" id="pills-normal">
                <a class="dropdown-item py-2" href="#">Revisión aprobada por Jefatura.</a>
              </div>
            </div>
          </li>
        </ul>
      </div>

      <!-- Logout Form -->
      <form class="form-inline m-0" action="/Identity/Account/Logout" method="post">
        <button type="button" id="btnLogout" class="btn btn-link text-white fw-bold text-decoration-none">Salir</button>
      </form>
    </div>
  </header>

  <main class="container-fluid p-4">
    <div class="row mb-4">
      <div class="col-12">
        <div class="p-4 text-white shadow-sm rounded-4" style="background: linear-gradient(135deg, #112d60 0%, #1a458f 100%);">
          <span class="badge bg-warning text-dark fw-bold px-3 py-1 rounded-pill"><i class="bi bi-person-workspace me-1"></i> Personal Docente</span>
          <h2 class="fw-bold display-6 mb-2 mt-2">¡Bienvenido, Ing. Carlos Mendoza!</h2>
          <p class="lead mb-0 opacity-75">Sistema Integral de Análisis y Reportes Académicos (SIARA)</p>
          <div class="mt-3">
            <span class="badge bg-white text-dark py-2 px-3 fw-bold shadow-sm">
              <i class="bi bi-calendar3 me-2 text-primary"></i> Periodo Actual: AGOSTO - DICIEMBRE 2026
            </span>
          </div>
        </div>
      </div>
    </div>

    <!-- Accesos Rápidos -->
    <div class="row mb-4">
      <div class="col-md-4 mb-3">
        <a href="/DocumentTasks/DocenteTasks" class="text-decoration-none">
          <div class="card border-0 shadow-sm p-4 h-100 rounded-4" style="border-top: 5px solid #dc3545 !important;">
            <h5 class="fw-bold text-dark mb-1">Mis Tareas / Entregas</h5>
            <p class="text-muted small mb-0">Sube tu instrumentación, evidencias PDF y captura calificaciones por unidad.</p>
          </div>
        </a>
      </div>
      <div class="col-md-4 mb-3">
        <a href="/Reports/Index" class="text-decoration-none">
          <div class="card border-0 shadow-sm p-4 h-100 rounded-4" style="border-top: 5px solid #198754 !important;">
            <h5 class="fw-bold text-dark mb-1">Panel Analítico y Reportes</h5>
            <p class="text-muted small mb-0">Semáforo departamental, sábana de calificaciones y exportación PDF/Excel.</p>
          </div>
        </a>
      </div>
    </div>

    <!-- Indicadores -->
    <div class="row">
      <div class="col-md-4 mb-3">
        <div class="card border-0 shadow-sm p-4 rounded-3">
          <h6 class="text-muted mb-1 text-uppercase fw-bold" style="font-size: 0.75rem;">Grupos Asignados</h6>
          <h2 class="fw-bold m-0 text-dark">5</h2>
        </div>
      </div>
      <div class="col-md-4 mb-3">
        <div class="card border-0 shadow-sm p-4 rounded-3">
          <h6 class="text-muted mb-1 text-uppercase fw-bold" style="font-size: 0.75rem;">Documentos Subidos</h6>
          <h2 class="fw-bold m-0 text-dark">12</h2>
        </div>
      </div>
      <div class="col-md-4 mb-3">
        <div class="card border-0 shadow-sm p-4 rounded-3">
          <h6 class="text-muted mb-1 text-uppercase fw-bold" style="font-size: 0.75rem;">Acreditación Promedio</h6>
          <h2 class="fw-bold m-0 text-success">86.4%</h2>
        </div>
      </div>
    </div>
  </main>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
  <script>
    document.getElementById('btnLogout').addEventListener('click', function() {
      sessionStorage.removeItem('siara_auth');
      window.location.href = '/Identity/Account/Login';
    });
  </script>
</body>
</html>`;

export const HTML_DOCENTE_TASKS = `<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <title>Mis Tareas - SIARA</title>
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" />
</head>
<body style="background-color: #f2f3f5;">
  <div class="container-fluid p-4">
    <div class="mb-4">
      <h3 style="color: #112d60; font-weight: 900; text-transform: uppercase;">
        <i class="bi bi-folder-check me-2"></i> MIS REQUERIMIENTOS Y TAREAS
      </h3>
      <p class="text-muted fw-bold">Consulta tus entregas por cada asignatura y departamento asignado en el ciclo escolar.</p>
    </div>

    <!-- Tarea 1: Fase Inicial -->
    <div class="card shadow-sm border-0 rounded-4 mb-4" style="border-left: 6px solid #112d60 !important;">
      <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
        <div>
          <span class="badge bg-light text-dark border fw-bold">AGOSTO - DICIEMBRE 2026</span>
          <span class="badge bg-primary">Inicial</span>
          <span class="badge bg-success">Abierta</span>
          <h4 class="fw-bold mb-0 mt-1" style="color: #112d60;">Instrumentación Didáctica - Sistemas Computacionales</h4>
        </div>
        <div class="text-end">
          <small class="text-muted d-block fw-bold">FECHA LÍMITE DE ENTREGA:</small>
          <span class="fw-bold text-dark"><i class="bi bi-clock me-1"></i> 30/Sep/2026 23:59 hrs</span>
        </div>
      </div>
      <div class="card-body p-4 bg-light">
        <div class="row g-3">
          <div class="col-md-6">
            <div class="card h-100 shadow-sm border-0 rounded-3">
              <div class="card-body p-3">
                <span class="badge bg-secondary">SCD-1008</span>
                <span class="badge bg-light text-dark border">4A</span>
                <h6 class="fw-bold text-dark mb-1 mt-2">Estructura de Datos</h6>
                <div class="d-flex gap-2 mt-3 pt-2 border-top">
                  <a href="/Documents/Upload/1?taskId=1" class="btn btn-sm btn-outline-primary fw-bold w-100">
                    <i class="bi bi-upload me-1"></i> Evidencias
                  </a>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Tarea 2: Fase Seguimiento 1 -->
    <div class="card shadow-sm border-0 rounded-4 mb-4" style="border-left: 6px solid #112d60 !important;">
      <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
        <div>
          <span class="badge bg-light text-dark border fw-bold">AGOSTO - DICIEMBRE 2026</span>
          <span class="badge bg-primary">Seguimiento1</span>
          <span class="badge bg-success">Abierta</span>
          <h4 class="fw-bold mb-0 mt-1" style="color: #112d60;">1er Reporte Parcial de Rendimiento - Sistemas Computacionales</h4>
        </div>
        <div class="text-end">
          <small class="text-muted d-block fw-bold">FECHA LÍMITE DE ENTREGA:</small>
          <span class="fw-bold text-dark"><i class="bi bi-clock me-1"></i> 15/Oct/2026 23:59 hrs</span>
        </div>
      </div>
      <div class="card-body p-4 bg-light">
        <div class="row g-3">
          <div class="col-md-6">
            <div class="card h-100 shadow-sm border-0 rounded-3">
              <div class="card-body p-3">
                <span class="badge bg-secondary">SCD-1008</span>
                <span class="badge bg-light text-dark border">4A</span>
                <h6 class="fw-bold text-dark mb-1 mt-2">Estructura de Datos</h6>
                <div class="d-flex gap-2 mt-3 pt-2 border-top">
                  <a href="/Documents/Upload/1?taskId=2" class="btn btn-sm btn-outline-primary fw-bold w-100">
                    <i class="bi bi-upload me-1"></i> Evidencias
                  </a>
                  <a href="/AcademicTrackings/Capture/1?taskId=2" class="btn btn-sm btn-outline-success fw-bold w-100">
                    <i class="bi bi-pencil-square me-1"></i> Calificar
                  </a>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Tarea 3: Fase Seguimiento 2 (Bloqueada si no hay Seguimiento 1) -->
    <div class="card shadow-sm border-0 rounded-4 mb-4" style="border-left: 6px solid #112d60 !important;">
      <div class="card-header bg-white py-3 px-4 border-bottom d-flex justify-content-between align-items-center">
        <div>
          <span class="badge bg-light text-dark border fw-bold">AGOSTO - DICIEMBRE 2026</span>
          <span class="badge bg-primary">Seguimiento2</span>
          <span class="badge bg-success">Abierta</span>
          <h4 class="fw-bold mb-0 mt-1" style="color: #112d60;">2do Reporte Parcial de Rendimiento - Sistemas Computacionales</h4>
        </div>
      </div>
      <div class="card-body p-4 bg-light">
        <div class="row g-3">
          <div class="col-md-6">
            <div class="card h-100 shadow-sm border-0 rounded-3">
              <div class="card-body p-3">
                <span class="badge bg-secondary">SCC-1017</span>
                <span class="badge bg-light text-dark border">4B</span>
                <h6 class="fw-bold text-dark mb-1 mt-2">Métodos Numéricos</h6>
                <div class="d-flex gap-2 mt-3 pt-2 border-top">
                  <div class="alert alert-danger py-1 px-2 m-0 w-100 text-center fw-bold" style="font-size: 11px;">
                    <i class="bi bi-lock-fill me-1"></i> Fase Bloqueada: Entrega previa requerida
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</body>
</html>`;

export const HTML_TRACKING_CAPTURE = `<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <title>Captura de Seguimiento - SIARA</title>
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" />
</head>
<body style="background-color: #f2f3f5;">
  <div class="container-fluid p-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 style="color: #112d60; font-weight: 900; text-transform: uppercase;">
          <i class="bi bi-bar-chart-steps me-2"></i> SEGUIMIENTO ACADÉMICO - SCD-1008
        </h3>
        <p class="text-muted fw-bold mb-0">
          Asignatura: <strong class="text-dark">Estructura de Datos</strong> | Fase: <span class="badge bg-primary">Seguimiento1</span>
        </p>
      </div>
      <a href="/DocumentTasks/DocenteTasks" class="btn btn-outline-secondary fw-bold px-4 py-2">
        <i class="bi bi-arrow-left me-1"></i> Regresar a Mis Tareas
      </a>
    </div>

    <div id="feedbackContainer"></div>

    <div class="row g-4">
      <!-- Panel de Captura -->
      <div class="col-lg-4">
        <div class="card shadow-sm border-0 rounded-4 overflow-hidden">
          <div class="card-header text-white py-3 px-4" style="background-color: #112d60;">
            <h6 class="m-0 fw-bold text-uppercase">Nueva Captura por Unidad</h6>
          </div>
          <div class="card-body p-4">
            <form id="trackingForm" method="post" action="/AcademicTrackings/Capture">
              <input type="hidden" name="SubjectId" value="1" />
              <input type="hidden" name="DocumentTaskId" value="2" />

              <div class="mb-3">
                <label class="fw-bold small text-muted">TEMA / UNIDAD</label>
                <input name="UnitNumber" type="number" class="form-control fw-bold text-center bg-light" value="1" readonly />
              </div>

              <div class="row g-2 mb-3">
                <div class="col-6">
                  <label class="fw-bold small text-dark">TOTAL ALUMNOS</label>
                  <input name="TotalStudents" id="txtTotal" type="number" min="1" class="form-control text-center fw-bold" required />
                </div>
                <div class="col-6">
                  <label class="fw-bold small text-success">APROBADOS</label>
                  <input name="ApprovedStudents" id="txtApproved" type="number" min="0" class="form-control text-center text-success fw-bold" required />
                </div>
                <div class="col-6">
                  <label class="fw-bold small text-danger">REPROBADOS</label>
                  <input name="FailedStudents" id="txtFailed" type="number" min="0" class="form-control text-center text-danger fw-bold" required />
                </div>
                <div class="col-6">
                  <label class="fw-bold small text-muted">DESERTORES</label>
                  <input name="DroppedStudents" id="txtDropped" type="number" min="0" class="form-control text-center fw-bold" required />
                </div>
              </div>

              <!-- ALERTA DINÁMICA DE ACCIÓN CORRECTIVA (>= 40% REPROBACIÓN) -->
              <div id="seccionAccionCorrectiva" class="mb-3 d-none">
                <div class="alert alert-warning py-2 px-3 border-start border-4 border-warning mb-2" role="alert">
                  <i class="bi bi-exclamation-triangle-fill me-1"></i>
                  <strong id="lblPorcentajeReprobacion">Reprobación: 0%</strong>
                  <div style="font-size: 12px;" class="mt-1">
                    Por norma institucional, al alcanzar o superar el 40% de reprobación es obligatorio registrar la acción correctiva.
                  </div>
                </div>
                <label class="fw-bold text-danger small">ACCIÓN CORRECTIVA A IMPLEMENTAR</label>
                <textarea name="Observations" id="txtObservations" class="form-control" rows="3"
                          placeholder="Describa la estrategia..."></textarea>
              </div>

              <button type="submit" class="btn w-100 py-2 fw-bold mt-2 shadow-sm" style="background-color: #f4a915; color: #112d60; border-radius: 8px;">
                <i class="bi bi-check-circle-fill me-1"></i> Guardar Rendimiento
              </button>
            </form>
          </div>
        </div>
      </div>

      <!-- Tabla de Resultados -->
      <div class="col-lg-8">
        <div class="card shadow-sm border-0 rounded-4 overflow-hidden">
          <div class="card-header text-white py-3 px-4" style="background-color: #112d60;">
            <h6 class="m-0 fw-bold text-uppercase">Estadísticas de Rendimiento Registradas</h6>
          </div>
          <div class="card-body p-0">
            <table class="table table-hover align-middle text-center mb-0" style="font-size: 13px;">
              <thead class="bg-light fw-bold">
                <tr>
                  <th>FASE</th>
                  <th>TEMA</th>
                  <th class="text-success">ACREDITACIÓN</th>
                  <th class="text-danger">REPROBACIÓN</th>
                  <th class="text-muted">DESERCIÓN</th>
                  <th>ACCIÓN CORRECTIVA</th>
                  <th>JEFATURA</th>
                </tr>
              </thead>
              <tbody id="statsTableBody">
                <tr class="fw-bold">
                  <td class="text-primary">Seguimiento1</td>
                  <td><span class="badge bg-secondary">Tema 1</span></td>
                  <td class="text-success">86.7%</td>
                  <td class="text-danger">13.3%</td>
                  <td class="text-muted">0.0%</td>
                  <td><span class="text-muted fw-normal" style="font-size: 11px;">N/A (&lt; 40%)</span></td>
                  <td><span class="badge bg-success">APROBADO</span></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  </div>

  <script>
    const txtTotal = document.getElementById("txtTotal");
    const txtFailed = document.getElementById("txtFailed");
    const contenedorAccion = document.getElementById("seccionAccionCorrectiva");
    const txtObservations = document.getElementById("txtObservations");
    const lblPorcentaje = document.getElementById("lblPorcentajeReprobacion");

    function evaluarReprobacion() {
      const total = parseFloat(txtTotal.value) || 0;
      const reprobados = parseFloat(txtFailed.value) || 0;

      if (total > 0) {
        const porcentajeReprobados = (reprobados / total) * 100;
        if (porcentajeReprobados >= 40) {
          lblPorcentaje.innerText = "Reprobación: " + porcentajeReprobados.toFixed(1) + "% (>= 40%)";
          contenedorAccion.classList.remove("d-none");
          txtObservations.setAttribute("required", "required");
        } else {
          contenedorAccion.classList.add("d-none");
          txtObservations.removeAttribute("required");
          txtObservations.value = "";
        }
      } else {
        contenedorAccion.classList.add("d-none");
        txtObservations.removeAttribute("required");
      }
    }

    txtTotal.addEventListener("input", evaluarReprobacion);
    txtFailed.addEventListener("input", evaluarReprobacion);

    document.getElementById('trackingForm').addEventListener('submit', function(e) {
      e.preventDefault();
      const feedback = document.getElementById('feedbackContainer');
      const total = parseInt(txtTotal.value) || 0;
      const approved = parseInt(document.getElementById('txtApproved').value) || 0;
      const failed = parseInt(txtFailed.value) || 0;
      const dropped = parseInt(document.getElementById('txtDropped').value) || 0;

      if ((approved + failed + dropped) !== total) {
        feedback.innerHTML = '<div class="alert alert-danger fw-bold text-center shadow-sm">La suma de aprobados, reprobados y desertores (' + (approved + failed + dropped) + ') debe coincidir exactamente con el total de alumnos (' + total + ').</div>';
        return;
      }

      feedback.innerHTML = '<div class="alert alert-success fw-bold text-center shadow-sm">¡Seguimiento académico registrado exitosamente!</div>';
    });
  </script>
</body>
</html>`;

export const HTML_REPORTS = `<!DOCTYPE html>
<html lang="es">
<head>
  <meta charset="utf-8" />
  <title>Panel de Auditoría y Reportes - SIARA</title>
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" />
  <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.10.5/font/bootstrap-icons.css" />
  <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
</head>
<body style="background-color: #f2f3f5;">
  <div class="container-fluid p-4">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <div>
        <h3 style="color: #112d60; font-weight: 900; text-transform: uppercase; margin: 0;">
          <i class="bi bi-bar-chart-line-fill me-2"></i> PANEL DE AUDITORÍA Y REPORTES
        </h3>
        <p class="text-muted fw-bold mt-1 mb-0">Tablero Analítico Unificado: Semáforo y Sábana de Rendimiento Académico.</p>
      </div>
      <div class="d-flex gap-2">
        <button class="btn btn-danger fw-bold shadow-sm rounded-3"><i class="bi bi-file-earmark-pdf-fill me-1"></i> Descargar PDF</button>
        <button class="btn btn-success fw-bold shadow-sm rounded-3"><i class="bi bi-file-earmark-excel-fill me-1"></i> Descargar Excel</button>
      </div>
    </div>

    <!-- Barra de Filtros -->
    <div class="card shadow-sm border-0 mb-4 bg-light rounded-4 p-3">
      <form class="row g-3 align-items-end" id="filterForm">
        <div class="col-md-3">
          <label class="form-label fw-bold small text-muted">PERIODO ESCOLAR</label>
          <select name="periodoId" class="form-select form-select-sm fw-bold">
            <option value="1" selected>AGOSTO - DICIEMBRE 2026</option>
            <option value="2">ENERO - JUNIO 2026</option>
          </select>
        </div>
        <div class="col-md-3">
          <label class="form-label fw-bold small text-muted">DEPARTAMENTO</label>
          <select name="departamentoId" class="form-select form-select-sm fw-bold">
            <option value="">-- Todos los Departamentos --</option>
            <option value="1" selected>Ingeniería en Sistemas Computacionales</option>
          </select>
        </div>
        <div class="col-md-4">
          <label class="form-label fw-bold small text-muted">BUSCAR MATERIA / DOCENTE</label>
          <div class="input-group input-group-sm">
            <span class="input-group-text bg-white"><i class="bi bi-search"></i></span>
            <input type="text" name="search" id="txtSearch" class="form-control fw-bold" placeholder="Escribe el nombre o clave..." />
          </div>
        </div>
        <div class="col-md-2 d-flex gap-2">
          <button type="submit" class="btn btn-sm btn-primary fw-bold w-100 shadow-sm"><i class="bi bi-funnel-fill me-1"></i> Filtrar</button>
          <a href="/Reports/Index" class="btn btn-sm btn-outline-secondary fw-bold shadow-sm" title="Limpiar filtros"><i class="bi bi-eraser-fill"></i></a>
        </div>
      </form>
    </div>

    <!-- Pestañas de Navegación -->
    <ul class="nav nav-pills mb-4 fw-bold gap-2" id="reportTabs" role="tablist">
      <li class="nav-item">
        <button class="nav-link active rounded-pill px-4 shadow-sm" id="kpi-tab" data-bs-toggle="pill" data-bs-target="#kpi" type="button" role="tab">
          <i class="bi bi-speedometer2 me-1"></i> Resumen Global (KPIs)
        </button>
      </li>
      <li class="nav-item">
        <button class="nav-link rounded-pill px-4 shadow-sm" id="semaforo-tab" data-bs-toggle="pill" data-bs-target="#semaforo" type="button" role="tab">
          <i class="bi bi-traffic-light me-1"></i> Semáforo (Docentes)
        </button>
      </li>
      <li class="nav-item">
        <button class="nav-link rounded-pill px-4 shadow-sm" id="sabana-tab" data-bs-toggle="pill" data-bs-target="#sabana" type="button" role="tab">
          <i class="bi bi-grid-3x3-gap-fill me-1"></i> Sábana de Rendimiento
        </button>
      </li>
    </ul>

    <!-- Contenido de las Pestañas -->
    <div class="tab-content" id="reportTabsContent">
      <!-- TAB 1: KPIs -->
      <div class="tab-pane fade show active" id="kpi" role="tabpanel">
        <div class="row g-3 mb-4">
          <div class="col-md-6 col-lg">
            <div class="card shadow-sm border-0 border-start border-4 border-primary h-100 p-3 rounded-4">
              <div class="text-muted fw-bold small">TOTAL ASIGNATURAS</div>
              <div class="fs-2 fw-bold text-dark mt-1">42</div>
            </div>
          </div>
          <div class="col-md-6 col-lg">
            <div class="card shadow-sm border-0 border-start border-4 border-success h-100 p-3 rounded-4">
              <div class="text-muted fw-bold small">PROMEDIO ACREDITACIÓN</div>
              <div class="fs-2 fw-bold text-success mt-1">84.5%</div>
            </div>
          </div>
          <div class="col-md-6 col-lg">
            <div class="card shadow-sm border-0 border-start border-4 border-danger h-100 p-3 rounded-4">
              <div class="text-muted fw-bold small">PROMEDIO REPROBACIÓN</div>
              <div class="fs-2 fw-bold text-danger mt-1">12.8%</div>
            </div>
          </div>
          <div class="col-md-6 col-lg">
            <div class="card shadow-sm border-0 border-start border-4 border-info h-100 p-3 rounded-4">
              <div class="text-muted fw-bold small">PROMEDIO DESERCIÓN</div>
              <div class="fs-2 fw-bold text-info mt-1">2.7%</div>
            </div>
          </div>
          <div class="col-md-6 col-lg">
            <div class="card shadow-sm border-0 border-start border-4 border-warning h-100 p-3 rounded-4">
              <div class="text-muted fw-bold small">ALERTAS DE RIESGO (≥40%)</div>
              <div class="fs-2 fw-bold text-warning mt-1">3</div>
            </div>
          </div>
        </div>

        <!-- Gráficas Chart.js -->
        <div class="row g-4">
          <div class="col-md-6">
            <div class="card shadow-sm border-0 rounded-4">
              <div class="card-header bg-white fw-bold py-3"><i class="bi bi-bar-chart-fill text-primary me-2"></i> Cumplimiento de Entregas</div>
              <div class="card-body" style="height: 280px;">
                <canvas id="entregasChart"></canvas>
              </div>
            </div>
          </div>
          <div class="col-md-6">
            <div class="card shadow-sm border-0 rounded-4">
              <div class="card-header bg-white fw-bold py-3"><i class="bi bi-pie-chart-fill text-success me-2"></i> Rendimiento Académico</div>
              <div class="card-body d-flex justify-content-center" style="height: 280px;">
                <canvas id="rendimientoChart"></canvas>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- TAB 2: SEMÁFORO -->
      <div class="tab-pane fade" id="semaforo" role="tabpanel">
        <div class="card shadow-sm border-0 rounded-4 overflow-hidden mb-3">
          <div class="card-header text-white fw-bold p-3" style="background-color: #112d60;">
            <i class="bi bi-traffic-light me-2"></i> SEMÁFORO DE ENTREGAS POR DOCENTE
          </div>
          <div class="table-responsive">
            <table class="table table-hover align-middle text-center mb-0" style="font-size: 13px;">
              <thead class="bg-light text-muted fw-bold">
                <tr>
                  <th class="text-start ps-4">ASIGNATURA</th>
                  <th class="text-start">DOCENTE</th>
                  <th>INICIAL</th>
                  <th>1ER SEGUIMIENTO</th>
                  <th>2DO SEGUIMIENTO</th>
                  <th>FINAL</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td class="text-start fw-bold ps-4">
                    <span class="badge bg-light text-dark border">SCD-1008</span>
                    <span class="d-block text-dark mt-1">Estructura de Datos</span>
                  </td>
                  <td class="text-start text-muted fw-bold">Ing. Carlos Mendoza</td>
                  <td><span class="badge bg-success shadow-sm px-2 py-1">A TIEMPO</span></td>
                  <td><span class="badge bg-success shadow-sm px-2 py-1">A TIEMPO</span></td>
                  <td><span class="badge bg-warning text-dark shadow-sm px-2 py-1">PENDIENTE</span></td>
                  <td><span class="badge bg-secondary shadow-sm px-2 py-1">PENDIENTE</span></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>

      <!-- TAB 3: SÁBANA -->
      <div class="tab-pane fade" id="sabana" role="tabpanel">
        <div class="card shadow-sm border-0 rounded-4 overflow-hidden mb-3">
          <div class="card-header text-white fw-bold p-3" style="background-color: #112d60;">
            <i class="bi bi-grid-3x3-gap-fill me-2"></i> SÁBANA CONSOLIDADA DE RENDIMIENTO
          </div>
          <div class="table-responsive">
            <table class="table table-hover align-middle text-center mb-0" style="font-size: 13px;">
              <thead class="bg-light text-muted fw-bold">
                <tr>
                  <th class="text-start ps-4">MATERIA</th>
                  <th class="text-start">DOCENTE</th>
                  <th>SEGUIMIENTOS</th>
                  <th class="text-success">PROM. APROB.</th>
                  <th class="text-danger">PROM. REPROB.</th>
                  <th class="text-warning">PROM. DESERC.</th>
                  <th>ESTADO</th>
                  <th>ACCIÓN</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td class="text-start fw-bold ps-4">
                    <span class="badge bg-light text-dark border">SCD-1008</span>
                    <span class="d-block text-dark mt-1">Estructura de Datos</span>
                  </td>
                  <td class="text-start text-muted fw-bold">Ing. Carlos Mendoza</td>
                  <td class="fw-bold">1 tema(s)</td>
                  <td class="text-success fw-bold">86.7%</td>
                  <td class="text-danger fw-bold">13.3%</td>
                  <td class="text-warning fw-bold">0.0%</td>
                  <td><span class="badge bg-success shadow-sm">SIN RIESGO</span></td>
                  <td><a href="/Reports/Details/1" class="btn btn-sm btn-outline-primary fw-bold shadow-sm rounded-pill px-3 py-1"><i class="bi bi-eye-fill me-1"></i> Detalles</a></td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>
  </div>

  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
  <script>
    // Tab switching support
    document.querySelectorAll('#reportTabs button').forEach(btn => {
      btn.addEventListener('click', function() {
        document.querySelectorAll('#reportTabs button').forEach(b => b.classList.remove('active'));
        this.classList.add('active');
        const targetSelector = this.getAttribute('data-bs-target');
        if (targetSelector) {
          const target = document.querySelector(targetSelector);
          if (target) {
            document.querySelectorAll('.tab-content .tab-pane').forEach(p => p.classList.remove('show', 'active'));
            target.classList.add('show', 'active');
          }
        }
      });
    });

    // Inicializar gráficas Chart.js
    const ctx1 = document.getElementById('entregasChart');
    if (ctx1) {
      new Chart(ctx1, {
        type: 'bar',
        data: {
          labels: ['Inicial', 'Seg 1', 'Seg 2', 'Final'],
          datasets: [{ label: 'Entregas', data: [38, 35, 12, 0], backgroundColor: '#112d60' }]
        },
        options: { responsive: true, maintainAspectRatio: false }
      });
    }

    const ctx2 = document.getElementById('rendimientoChart');
    if (ctx2) {
      new Chart(ctx2, {
        type: 'doughnut',
        data: {
          labels: ['Aprobación', 'Reprobación', 'Deserción'],
          datasets: [{ data: [84.5, 12.8, 2.7], backgroundColor: ['#198754', '#dc3545', '#ffc107'] }]
        },
        options: { responsive: true, maintainAspectRatio: false }
      });
    }
  </script>
</body>
</html>`;
