using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;

namespace SIARAWEB.Controllers
{
    [Authorize(Roles = "JefeCarrera,Administrador")]
    public class SubjectsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAcademicPeriodService _academicPeriodService;

        public SubjectsController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IAcademicPeriodService academicPeriodService)
        {
            _context = context;
            _userManager = userManager;
            _academicPeriodService = academicPeriodService;
        }

        // GET: Subjects
        public async Task<IActionResult> Index(int? periodoId, string? sortOrder)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            // 1. Determinar el periodo activo (Sincronizado automáticamente por fecha)
            var periodoActivo = await _academicPeriodService.GetActivePeriodAsync();

            int activePeriodId = periodoId ?? periodoActivo?.Id ?? 0;

            // 2. Consulta del catálogo maestro de asignaturas
            var query = _context.Subjects
                .AsNoTracking()
                .AsSplitQuery()
                .Include(s => s.Departamento)
                .Include(s => s.DocenteAsignaturas!)
                    .ThenInclude(da => da.Docente)
                .Include(s => s.DocenteAsignaturas!)
                    .ThenInclude(da => da.AcademicPeriod)
                .AsQueryable();

            // 🔒 REGLA MULTI-TENANT: El Jefe de Carrera solo ve el catálogo de su carrera
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                query = query.Where(s => s.DepartamentoId == currentUser.DepartamentoId);
            }

            ViewBag.Periodos = await _context.AcademicPeriods.OrderByDescending(p => p.Id).ToListAsync();
            ViewBag.PeriodoSeleccionado = activePeriodId;
            ViewBag.ActivePeriodName = periodoActivo?.Name ?? "Sin Periodo Activo";
            ViewBag.EsPeriodoActivo = periodoActivo != null && periodoActivo.Id == activePeriodId && periodoActivo.IsActive;
            ViewBag.CurrentSort = sortOrder ?? "semestre_asc";

            // Cargar la lista unificada de docentes para el modal de asignación rápida
            ViewBag.Docentes = new SelectList(await ObtenerDocentesDisponibles(), "Id", "FullName");

            // Ordenamiento dinámico
            query = (sortOrder ?? "semestre_asc") switch
            {
                "semestre_desc" => query.OrderByDescending(s => s.Semestre).ThenBy(s => s.Name),
                "name_asc"      => query.OrderBy(s => s.Name),
                "name_desc"     => query.OrderByDescending(s => s.Name),
                "code_asc"      => query.OrderBy(s => s.Code),
                "code_desc"     => query.OrderByDescending(s => s.Code),
                _               => query.OrderBy(s => s.Semestre).ThenBy(s => s.Name)
            };

            return View(await query.ToListAsync());
        }

        // GET: Subjects/Create
        public async Task<IActionResult> Create()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            // Cargar todos los periodos (o al menos los activos si existen)
            var periodos = await _context.AcademicPeriods.OrderByDescending(p => p.Id).ToListAsync();

            // Si quieres mostrar solo activos pero no hay ninguno, muestra todos para no romper la vista:
            var periodosDisponibles = periodos.Any(p => p.IsActive)
                ? periodos.Where(p => p.IsActive).ToList()
                : periodos;

            ViewBag.AcademicPeriods = new SelectList(periodosDisponibles, "Id", "Name");

            // Departamentos
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.Where(d => d.Id == currentUser.DepartamentoId).ToListAsync(),
                    "Id", "Name", currentUser.DepartamentoId);
            }
            else
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name");
            }

            return View();
        }

        // POST: Subjects/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Subject subject)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            // 🔒 Forzar el departamento del usuario si es Jefe de Carrera
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (!currentUser.DepartamentoId.HasValue)
                {
                    TempData["Error"] = "Tu cuenta de usuario no tiene un departamento asociado.";
                    return RedirectToAction(nameof(Index));
                }
                subject.DepartamentoId = currentUser.DepartamentoId.Value;
            }

            if (ModelState.IsValid)
            {
                subject.Code = subject.Code?.Trim().ToUpper() ?? string.Empty;

                _context.Add(subject);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Asignatura registrada exitosamente en el catálogo maestro.";
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.Where(d => d.Id == currentUser.DepartamentoId).ToListAsync(),
                    "Id", "Name", currentUser.DepartamentoId);
            }
            else
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name", subject.DepartamentoId);
            }

            return View(subject);
        }

        // POST: Subjects/AssignTeacher
        // Vincula un docente a un grupo/turno para la materia en el periodo indicado
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> AssignTeacher(int subjectId, int? academicPeriodId, string? semestre, int? anio, string docenteId, string group, string turno)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var subject = await _context.Subjects.FindAsync(subjectId);
            if (subject == null) return NotFound();

            // 🔒 Validación de departamento
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (subject.DepartamentoId != currentUser.DepartamentoId) return Forbid();
            }

            if (string.IsNullOrWhiteSpace(docenteId))
            {
                TempData["Error"] = "Debes seleccionar un docente titular.";
                return RedirectToAction("Details", "Docentes", new { id = docenteId });
            }

            AcademicPeriod? period = null;

            // 1. Prioridad absoluta al ID del Periodo existente
            if (academicPeriodId.HasValue && academicPeriodId.Value > 0)
            {
                period = await _context.AcademicPeriods.FindAsync(academicPeriodId.Value);
            }

            // 2. Si no viene ID pero vienen semestre y año, estandarizar a la nomenclatura oficial TecNM
            if (period == null && !string.IsNullOrWhiteSpace(semestre) && anio.HasValue)
            {
                string semClean = semestre.Trim();
                bool esEneroJunio = semClean.Contains("Enero", StringComparison.OrdinalIgnoreCase)
                                 || semClean.Contains("Primer", StringComparison.OrdinalIgnoreCase);

                // Estandarización oficial: Solo "Enero - Junio" o "Agosto - Diciembre" (eliminando "Julio - Diciembre")
                string canonicalSemestre = esEneroJunio ? "Enero - Junio" : "Agosto - Diciembre";
                string targetPeriodName = $"{canonicalSemestre} {anio.Value}".Trim();

                period = await _context.AcademicPeriods
                    .FirstOrDefaultAsync(p => p.Name.ToLower() == targetPeriodName.ToLower());

                // Reutilizar y normalizar si existía con variante "Julio - Diciembre"
                if (period == null && !esEneroJunio)
                {
                    string legacyName = $"Julio - Diciembre {anio.Value}";
                    period = await _context.AcademicPeriods
                        .FirstOrDefaultAsync(p => p.Name.ToLower() == legacyName.ToLower());
                    if (period != null)
                    {
                        period.Name = targetPeriodName;
                        period.StartDate = new DateTime(anio.Value, 8, 1);
                        await _context.SaveChangesAsync();
                    }
                }

                if (period == null)
                {
                    int y = anio.Value;
                    DateTime startDate = esEneroJunio ? new DateTime(y, 1, 1) : new DateTime(y, 8, 1);
                    DateTime endDate = esEneroJunio ? new DateTime(y, 6, 30) : new DateTime(y, 12, 31);
                    bool esVigenteHoy = DateTime.Now >= startDate && DateTime.Now <= endDate;

                    if (esVigenteHoy)
                    {
                        var activosPrevios = await _context.AcademicPeriods.Where(p => p.IsActive).ToListAsync();
                        foreach (var p in activosPrevios)
                        {
                            p.IsActive = false;
                        }
                    }

                    period = new AcademicPeriod
                    {
                        Name = targetPeriodName,
                        StartDate = startDate,
                        EndDate = endDate,
                        IsActive = esVigenteHoy
                    };
                    _context.AcademicPeriods.Add(period);
                    await _context.SaveChangesAsync();
                }
            }

            period ??= await _academicPeriodService.GetActivePeriodAsync();

            if (period == null)
            {
                TempData["Error"] = "No hay un periodo escolar activo configurado en el sistema.";
                return RedirectToAction("Details", "Docentes", new { id = docenteId });
            }

            string periodName = period.Name;

            string grupoNormalizado = string.IsNullOrWhiteSpace(group) ? "Grupo A" : group.Trim();
            string turnoNormalizado = string.IsNullOrWhiteSpace(turno) ? "Matutino" : turno.Trim();

            // Evitar duplicar el mismo grupo/turno en el mismo ciclo para la misma materia
            bool yaExisteGrupo = await _context.DocenteAsignaturas.AnyAsync(da =>
                da.SubjectId == subjectId &&
                da.AcademicPeriodId == period.Id &&
                da.Group == grupoNormalizado &&
                da.Turno == turnoNormalizado);

            if (yaExisteGrupo)
            {
                TempData["Error"] = $"El {grupoNormalizado} ({turnoNormalizado}) ya tiene un docente asignado para {periodName}.";
                return RedirectToAction("Details", "Docentes", new { id = docenteId });
            }

            var asignacionExistente = await _context.DocenteAsignaturas
                .FirstOrDefaultAsync(da => da.DocenteId == docenteId && da.SubjectId == subjectId);

            if (asignacionExistente != null)
            {
                asignacionExistente.AcademicPeriodId = period.Id;
                asignacionExistente.Group = grupoNormalizado;
                asignacionExistente.Turno = turnoNormalizado;
                _context.DocenteAsignaturas.Update(asignacionExistente);
            }
            else
            {
                var nuevaAsignacion = new DocenteAsignatura
                {
                    SubjectId = subjectId,
                    AcademicPeriodId = period.Id,
                    DocenteId = docenteId,
                    Group = grupoNormalizado,
                    Turno = turnoNormalizado
                };
                _context.DocenteAsignaturas.Add(nuevaAsignacion);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Docente asignado exitosamente al {grupoNormalizado} en {periodName}.";
            return RedirectToAction("Details", "Docentes", new { id = docenteId });
        }

        // POST: Subjects/UnassignTeacher
        // Desvincula un grupo/turno específico de una materia
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> UnassignTeacher(string docenteId, int subjectId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var asignacion = await _context.DocenteAsignaturas
                .Include(da => da.Subject)
                .FirstOrDefaultAsync(da => da.DocenteId == docenteId && da.SubjectId == subjectId);

            if (asignacion == null) return NotFound();

            // 🔒 Validación de departamento
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (asignacion.Subject?.DepartamentoId != currentUser.DepartamentoId) return Forbid();
            }

            _context.DocenteAsignaturas.Remove(asignacion);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Asignación de grupo desvinculada correctamente.";
            return RedirectToAction("Details", "Docentes", new { id = docenteId });
        }

        // GET: Subjects/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var subject = await _context.Subjects.FindAsync(id);
            if (subject == null) return NotFound();

            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (subject.DepartamentoId != currentUser.DepartamentoId) return Forbid();
            }

            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.Where(d => d.Id == currentUser.DepartamentoId).ToListAsync(),
                    "Id", "Name", subject.DepartamentoId);
            }
            else
            {
                ViewBag.Departamentos = new SelectList(
                    await _context.Departamentos.OrderBy(d => d.Name).ToListAsync(),
                    "Id", "Name", subject.DepartamentoId);
            }

            return View(subject);
        }

        // POST: Subjects/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Subject subject)
        {
            if (id != subject.Id) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            var materiaExistente = await _context.Subjects.FindAsync(id);
            if (materiaExistente == null) return NotFound();

            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (materiaExistente.DepartamentoId != currentUser.DepartamentoId) return Forbid();
                subject.DepartamentoId = currentUser.DepartamentoId.Value;
            }

            if (ModelState.IsValid)
            {
                materiaExistente.Code = subject.Code?.Trim().ToUpper() ?? string.Empty;
                materiaExistente.Name = subject.Name;
                materiaExistente.Semestre = subject.Semestre;
                materiaExistente.DepartamentoId = subject.DepartamentoId;

                await _context.SaveChangesAsync();
                TempData["Success"] = "Datos de la asignatura actualizados correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departamentos = new SelectList(
                await _context.Departamentos.OrderBy(d => d.Name).ToListAsync(),
                "Id", "Name", subject.DepartamentoId);

            return View(subject);
        }

        // POST: Subjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var subject = await _context.Subjects
                .Include(s => s.DocenteAsignaturas)
                .Include(s => s.Documents)
                .Include(s => s.AcademicTrackings)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subject == null) return NotFound();

            // 🔒 Seguridad Multi-Tenant: Un Jefe de Carrera no puede borrar materias de otra carrera
            if (User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador"))
            {
                if (subject.DepartamentoId != currentUser?.DepartamentoId)
                {
                    TempData["Error"] = "No tienes autorización para eliminar asignaturas de otro departamento.";
                    return RedirectToAction(nameof(Index));
                }
            }

            try
            {
                // 1. Si tiene asignaciones de docentes/grupos, las retiramos primero
                if (subject.DocenteAsignaturas != null && subject.DocenteAsignaturas.Any())
                {
                    _context.DocenteAsignaturas.RemoveRange(subject.DocenteAsignaturas);
                }

                // 2. Eliminamos la materia del catálogo maestro
                _context.Subjects.Remove(subject);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"La asignatura {subject.Name} fue eliminada del catálogo maestro.";
            }
            catch (DbUpdateException)
            {
                // 🛡️ Si ya tiene PDFs o calificaciones subidas en algún ciclo, SQL Server bloquea el borrado
                TempData["Error"] = "No es posible eliminar esta asignatura porque ya cuenta con evidencias documentales o calificaciones registradas en el historial. Primero deben removerse esos registros.";
            }

            return RedirectToAction(nameof(Index));
        }


        // Método auxiliar para obtener lista unificada de docentes en una sola consulta SQL
        private async Task<List<ApplicationUser>> ObtenerDocentesDisponibles()
        {
            var roleIds = _context.Roles
                .Where(r => r.Name == "Docente" || r.Name == "JefeCarrera" || r.Name == "JefeGeneral")
                .Select(r => r.Id);

            var userIds = _context.UserRoles
                .Where(ur => roleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId);

            return await _context.Users
                .AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

    }
}
