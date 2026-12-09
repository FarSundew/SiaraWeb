using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIARAWEB.Controllers
{
    [Authorize]
    public class DocumentTasksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAcademicPeriodService _academicPeriodService;

        public DocumentTasksController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IAcademicPeriodService academicPeriodService)
        {
            _context = context;
            _userManager = userManager;
            _academicPeriodService = academicPeriodService;
        }

        private async Task<bool> CanManageDepartmentAsync(int departamentoId)
        {
            if (User.IsInRole("Administrador") || User.IsInRole("JefeGeneral"))
                return true;

            var user = await _userManager.GetUserAsync(User);
            return user?.DepartamentoId.HasValue == true && user.DepartamentoId.Value == departamentoId;
        }

        private async Task<AcademicPeriod?> ResolveOrCreatePeriodAsync(int? academicPeriodId, string? semestre, int? anio)
        {
            AcademicPeriod? period = null;

            // 1. Prioridad absoluta al ID del Periodo existente
            if (academicPeriodId.HasValue && academicPeriodId.Value > 0)
            {
                period = await _context.AcademicPeriods.FindAsync(academicPeriodId.Value);
                if (period != null) return period;
            }

            // 2. Si no viene ID pero vienen semestre y año, estandarizar a la nomenclatura oficial TecNM
            if (!string.IsNullOrWhiteSpace(semestre) && anio.HasValue)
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
                        return period;
                    }
                }

                if (period == null)
                {
                    int y = anio.Value;
                    DateTime startDate = esEneroJunio ? new DateTime(y, 1, 1) : new DateTime(y, 8, 1);
                    DateTime endDate = esEneroJunio ? new DateTime(y, 6, 30) : new DateTime(y, 12, 31);
                    bool esVigenteHoy = DateTime.Now >= startDate && DateTime.Now <= endDate;

                    // Desactivar periodos previos solo si el nuevo es realmente el vigente hoy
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

            if (period == null)
            {
                period = await _academicPeriodService.GetActivePeriodAsync();
            }

            return period;
        }

        // =========================================================================
        // BANDEJA DEL DOCENTE (Estilo Classroom / Teams)
        // =========================================================================
        [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
        public async Task<IActionResult> DocenteTasks(int? periodoId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // 1. Cargar todos los periodos académicos disponibles para el selector histórico
            var allPeriods = await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.StartDate)
                .ToListAsync();
            ViewBag.AllPeriods = allPeriods;

            AcademicPeriod? targetPeriod = null;
            if (periodoId.HasValue && periodoId.Value > 0)
            {
                targetPeriod = allPeriods.FirstOrDefault(p => p.Id == periodoId.Value);
            }

            if (targetPeriod == null)
            {
                targetPeriod = await _academicPeriodService.GetActivePeriodAsync()
                    ?? allPeriods.FirstOrDefault(p => p.IsActive)
                    ?? allPeriods.FirstOrDefault();
            }

            int targetPeriodId = targetPeriod?.Id ?? 0;
            ViewBag.SelectedPeriodId = targetPeriodId;
            ViewBag.SelectedPeriodName = targetPeriod?.Name ?? "Periodo Actual";
            ViewBag.IsHistorical = targetPeriod != null && !targetPeriod.IsActive;

            var misMaterias = await _context.DocenteAsignaturas
                .AsNoTracking()
                .AsSplitQuery()
                .Include(da => da.Subject)
                    .ThenInclude(s => s!.Departamento)
                .Include(da => da.Subject)
                    .ThenInclude(s => s!.Documents!.Where(d => d.DocumentTask != null && d.DocumentTask.AcademicPeriodId == targetPeriodId))
                        .ThenInclude(d => d.DocumentTask)
                .Include(da => da.Subject)
                    .ThenInclude(s => s!.AcademicTrackings!.Where(t => t.DocumentTask != null && t.DocumentTask.AcademicPeriodId == targetPeriodId))
                        .ThenInclude(t => t.DocumentTask)
                .Where(da => da.DocenteId == user.Id && (targetPeriodId == 0 || da.AcademicPeriodId == targetPeriodId))
                .ToListAsync();

            var deptosDelDocente = misMaterias
                .Where(da => da.Subject != null)
                .Select(da => da.Subject!.DepartamentoId)
                .Distinct()
                .ToList();

            if (user.DepartamentoId.HasValue && !deptosDelDocente.Contains(user.DepartamentoId.Value))
            {
                deptosDelDocente.Add(user.DepartamentoId.Value);
            }

            var tareasQuery = _context.DocumentTasks
                .AsNoTracking()
                .Include(t => t.AcademicPeriod)
                .Include(t => t.Departamento)
                .Where(t => deptosDelDocente.Contains(t.DepartamentoId));

            if (targetPeriodId > 0)
            {
                tareasQuery = tareasQuery.Where(t => t.AcademicPeriodId == targetPeriodId);
            }
            else
            {
                tareasQuery = tareasQuery.Where(t => t.IsActive);
            }

            var tareas = await tareasQuery
                .OrderByDescending(t => t.DueDate)
                .ThenBy(t => t.Departamento != null ? t.Departamento.Name : "")
                .ToListAsync();

            ViewBag.MisMaterias = misMaterias;
            return View(tareas);
        }

        // =========================================================================
        // ACCIONES DE GESTIÓN Y REVISIÓN (Jefes y Administrador)
        // =========================================================================

        // GET: DocumentTasks
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var query = _context.DocumentTasks
                .AsNoTracking()
                .Include(t => t.AcademicPeriod)
                .Include(t => t.Departamento)
                .AsQueryable();

            if (User.IsInRole("JefeCarrera") && !User.IsInRole("Administrador") && user?.DepartamentoId != null)
            {
                query = query.Where(t => t.DepartamentoId == user.DepartamentoId);
            }

            var tasks = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
            return View(tasks);
        }

        // GET: DocumentTasks/Details/5
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Details(int id)
        {
            var task = await _context.DocumentTasks
                .AsNoTracking()
                .Include(t => t.AcademicPeriod)
                .Include(t => t.Departamento)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            if (!await CanManageDepartmentAsync(task.DepartamentoId)) return Forbid();

            return View(task);
        }

        // GET: DocumentTasks/Create
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Create()
        {
            ViewBag.AcademicPeriods = await _context.AcademicPeriods.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
            if (User.IsInRole("Administrador"))
            {
                ViewBag.Departamentos = await _context.Departamentos.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
            }
            return View();
        }

        // POST: DocumentTasks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Create(string title, int? academicPeriodId, string? semestre, int? anio, string phaseType, DateTime dueDate, string? description, int? departamentoId)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                ModelState.AddModelError("", "El título de la entrega es obligatorio.");
                ViewBag.AcademicPeriods = await _context.AcademicPeriods.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
                if (User.IsInRole("Administrador"))
                    ViewBag.Departamentos = await _context.Departamentos.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            int? targetDeptoId = (User.IsInRole("Administrador") && departamentoId.HasValue && departamentoId.Value > 0)
                ? departamentoId.Value
                : user?.DepartamentoId;

            if (!targetDeptoId.HasValue)
            {
                var firstDepto = await _context.Departamentos.AsNoTracking().OrderBy(d => d.Id).FirstOrDefaultAsync();
                targetDeptoId = firstDepto?.Id;
            }

            if (!targetDeptoId.HasValue)
            {
                ModelState.AddModelError("", "No hay un departamento válido asignado o registrado para publicar esta tarea.");
                ViewBag.AcademicPeriods = await _context.AcademicPeriods.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
                if (User.IsInRole("Administrador"))
                    ViewBag.Departamentos = await _context.Departamentos.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
                return View();
            }

            var period = await ResolveOrCreatePeriodAsync(academicPeriodId, semestre, anio);
            if (period == null)
            {
                ModelState.AddModelError("", "Debes seleccionar un Periodo Escolar válido.");
                ViewBag.AcademicPeriods = await _context.AcademicPeriods.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
                if (User.IsInRole("Administrador"))
                    ViewBag.Departamentos = await _context.Departamentos.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
                return View();
            }

            var nuevaTarea = new DocumentTask
            {
                Title = title.Trim(),
                Description = description,
                PhaseType = phaseType,
                DueDate = dueDate,
                AcademicPeriodId = period.Id,
                DepartamentoId = targetDeptoId.Value,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.DocumentTasks.Add(nuevaTarea);

            // NOTIFICACIONES (Importantes: Nueva entrega pendiente)
            var docentesAfectados = await _context.DocenteAsignaturas
                .AsNoTracking()
                .Where(da => da.AcademicPeriodId == period.Id && da.Subject != null && da.Subject.DepartamentoId == targetDeptoId.Value)
                .Select(da => da.DocenteId)
                .Distinct()
                .ToListAsync();

            var notifications = new List<Notification>(docentesAfectados.Count);
            foreach (var docId in docentesAfectados)
            {
                notifications.Add(new Notification
                {
                    UserId = docId,
                    Message = "Nueva Tarea: " + nuevaTarea.Title + " - Vence: " + nuevaTarea.DueDate.ToString("dd/MMM/yyyy HH:mm"),
                    ActionUrl = "/DocumentTasks/DocenteTasks",
                    CreatedAt = DateTime.Now,
                    IsRead = false,
                    Type = "Importante"
                });
            }
            if (notifications.Count > 0)
            {
                _context.Notifications.AddRange(notifications);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Tarea/Buzón de entrega publicado exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: DocumentTasks/Edit/5
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Edit(int id)
        {
            var task = await _context.DocumentTasks
                .AsNoTracking()
                .Include(t => t.AcademicPeriod)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            if (!await CanManageDepartmentAsync(task.DepartamentoId)) return Forbid();

            ViewBag.AcademicPeriods = await _context.AcademicPeriods.AsNoTracking().OrderByDescending(p => p.Id).ToListAsync();
            return View(task);
        }

        // POST: DocumentTasks/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Edit(int id, string title, int? academicPeriodId, string? semestre, int? anio, string phaseType, DateTime dueDate, string? description)
        {
            var task = await _context.DocumentTasks.FindAsync(id);
            if (task == null) return NotFound();
            if (!await CanManageDepartmentAsync(task.DepartamentoId)) return Forbid();

            var period = await ResolveOrCreatePeriodAsync(academicPeriodId, semestre, anio);

            if (!string.IsNullOrWhiteSpace(title))
            {
                task.Title = title.Trim();
            }
            task.Description = description;
            task.PhaseType = phaseType;
            task.DueDate = dueDate;
            if (period != null)
            {
                task.AcademicPeriodId = period.Id;
            }

            _context.DocumentTasks.Update(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Fecha y configuración del buzón actualizadas correctamente (Prórroga/Edición aplicada).";
            return RedirectToAction(nameof(Index));
        }

        // POST: DocumentTasks/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Delete(int id)
        {
            var task = await _context.DocumentTasks.FindAsync(id);
            if (task == null) return NotFound();
            if (!await CanManageDepartmentAsync(task.DepartamentoId)) return Forbid();

            bool hasDeliveries = await _context.Documents.AnyAsync(d => d.DocumentTaskId == id)
                              || await _context.AcademicTrackings.AnyAsync(t => t.DocumentTaskId == id);

            if (hasDeliveries)
            {
                TempData["Error"] = "No se puede eliminar la tarea porque ya cuenta con entregas registradas.";
                return RedirectToAction(nameof(Index));
            }

            _context.DocumentTasks.Remove(task);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tarea eliminada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET: DocumentTasks/Review/5
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> Review(int id)
        {
            var task = await _context.DocumentTasks
                .AsNoTracking()
                .Include(t => t.AcademicPeriod)
                .Include(t => t.Departamento)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null) return NotFound();
            if (!await CanManageDepartmentAsync(task.DepartamentoId)) return Forbid();

            var asignaciones = await _context.DocenteAsignaturas
                .AsNoTracking()
                .AsSplitQuery()
                .Include(da => da.Docente)
                .Include(da => da.Subject)
                    .ThenInclude(s => s!.Documents!.Where(d => d.DocumentTaskId == id))
                .Include(da => da.Subject)
                    .ThenInclude(s => s!.AcademicTrackings!.Where(at => at.DocumentTaskId == id))
                .Where(da => da.AcademicPeriodId == task.AcademicPeriodId && da.Subject != null && da.Subject.DepartamentoId == task.DepartamentoId)
                .OrderBy(da => da.Subject!.Name)
                .ThenBy(da => da.Group)
                .ToListAsync();

            ViewBag.Task = task;
            return View(asignaciones);
        }

        // POST: DocumentTasks/ReviewDocument
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> ReviewDocument(int documentId, int taskId, string status, string? feedback)
        {
            var document = await _context.Documents
                .Include(d => d.Subject)
                .Include(d => d.DocumentTask)
                .FirstOrDefaultAsync(d => d.Id == documentId);

            if (document != null)
            {
                if (document.DocumentTask != null && !await CanManageDepartmentAsync(document.DocumentTask.DepartamentoId))
                    return Forbid();

                document.ApprovalStatus = status;
                document.Feedback = feedback ?? string.Empty;

                _context.Documents.Update(document);

                var docAsig = await _context.DocenteAsignaturas
                    .AsNoTracking()
                    .FirstOrDefaultAsync(da => da.SubjectId == document.SubjectId && document.DocumentTask != null && da.AcademicPeriodId == document.DocumentTask.AcademicPeriodId);

                if (docAsig != null)
                {
                    var notif = new Notification
                    {
                        UserId = docAsig.DocenteId,
                        Message = $"Tu documento de {document.DocumentType} en {document.Subject?.Name} fue {status.ToLower()}",
                        ActionUrl = "/DocumentTasks/DocenteTasks",
                        CreatedAt = DateTime.Now,
                        IsRead = false,
                        Type = "Normal"
                    };
                    _context.Notifications.Add(notif);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Documento {status.ToLower()} exitosamente.";
            }

            return RedirectToAction(nameof(Review), new { id = taskId });
        }

        [HttpPost]
        [Authorize(Roles = "JefeCarrera,Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewTracking(int trackingId, int taskId, string status, string? feedback)
        {
            var tracking = await _context.AcademicTrackings
                .Include(t => t.Subject)
                .Include(t => t.DocumentTask)
                .FirstOrDefaultAsync(t => t.Id == trackingId);

            if (tracking == null) return NotFound();
            if (tracking.DocumentTask != null && !await CanManageDepartmentAsync(tracking.DocumentTask.DepartamentoId))
                return Forbid();

            tracking.ApprovalStatus = status;
            tracking.Feedback = feedback;
            _context.Update(tracking);

            var docAsig = await _context.DocenteAsignaturas
                .AsNoTracking()
                .FirstOrDefaultAsync(da => da.SubjectId == tracking.SubjectId && tracking.DocumentTask != null && da.AcademicPeriodId == tracking.DocumentTask.AcademicPeriodId);

            if (docAsig != null)
            {
                var notif = new Notification
                {
                    UserId = docAsig.DocenteId,
                    Message = $"Tu seguimiento de la Unidad {tracking.UnitNumber} en {tracking.Subject?.Name} fue {status.ToLower()}",
                    ActionUrl = "/DocumentTasks/DocenteTasks",
                    CreatedAt = DateTime.Now,
                    IsRead = false,
                    Type = "Normal"
                };
                _context.Notifications.Add(notif);
            }

            await _context.SaveChangesAsync();

            bool tieneAccionCorrectiva = tracking.FailurePercentage >= 40 && !string.IsNullOrWhiteSpace(tracking.Observations);
            if (status == "Aprobado")
            {
                TempData["Success"] = tieneAccionCorrectiva
                    ? $"Seguimiento y Estrategia Remedial (Reprobación {tracking.FailurePercentage:F1}%) validados y aprobados exitosamente."
                    : "Seguimiento aprobado exitosamente.";
            }
            else
            {
                TempData["Success"] = tieneAccionCorrectiva
                    ? $"Seguimiento y Acción Correctiva rechazados. Se notificó al docente para reestructurar su estrategia remedial."
                    : "Seguimiento rechazado exitosamente.";
            }

            return RedirectToAction(nameof(Review), new { id = taskId });
        }

        // GET: DocumentTasks/SubjectHistory/5
        [Authorize(Roles = "JefeCarrera,Administrador")]
        public async Task<IActionResult> SubjectHistory(int id)
        {
            var subject = await _context.Subjects
                .AsNoTracking()
                .Include(s => s.Departamento)
                .Include(s => s.DocenteAsignaturas!)
                    .ThenInclude(da => da.Docente)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subject == null) return NotFound();
            if (!await CanManageDepartmentAsync(subject.DepartamentoId)) return Forbid();

            var documents = await _context.Documents
                .AsNoTracking()
                .Include(d => d.DocumentTask)
                .Where(d => d.SubjectId == id && d.DocumentTaskId != null)
                .ToListAsync();

            var trackings = await _context.AcademicTrackings
                .AsNoTracking()
                .Include(t => t.DocumentTask)
                .Where(t => t.SubjectId == id && t.DocumentTaskId != null)
                .ToListAsync();

            var taskIds = documents.Select(d => d.DocumentTaskId!.Value)
                .Union(trackings.Select(t => t.DocumentTaskId!.Value))
                .Distinct()
                .ToList();

            var tasks = await _context.DocumentTasks
                .AsNoTracking()
                .Where(t => taskIds.Contains(t.Id))
                .OrderBy(t => t.DueDate)
                .ToListAsync();

            var viewModel = new SIARAWEB.ViewModel.SubjectHistoryViewModel
            {
                Subject = subject,
                Docente = subject.DocenteAsignaturas?.FirstOrDefault()?.Docente,
                TaskGroups = tasks.Select(t => new SIARAWEB.ViewModel.TaskHistoryGroup
                {
                    Task = t,
                    Documents = documents.Where(d => d.DocumentTaskId == t.Id).ToList(),
                    Trackings = trackings.Where(tr => tr.DocumentTaskId == t.Id).OrderBy(tr => tr.UnitNumber).ToList()
                }).OrderByDescending(g => g.Task.DueDate).ToList()
            };

            return View(viewModel);
        }
    }
}







