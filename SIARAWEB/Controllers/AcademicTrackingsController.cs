using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SIARAWEB.Controllers
{
    [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
    public class AcademicTrackingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AcademicTrackingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private async Task<bool> UserCanAccessSubjectTaskAsync(int subjectId, DocumentTask task)
        {
            if (User.IsInRole("Administrador")) return true;

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId)) return false;

            bool isAssignedTeacher = await _context.DocenteAsignaturas.AnyAsync(da =>
                da.SubjectId == subjectId &&
                da.DocenteId == userId &&
                da.AcademicPeriodId == task.AcademicPeriodId);

            if (isAssignedTeacher) return true;

            if (User.IsInRole("JefeCarrera"))
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var subject = await _context.Subjects.AsNoTracking().FirstOrDefaultAsync(s => s.Id == subjectId);
                return currentUser?.DepartamentoId != null &&
                       subject?.DepartamentoId == currentUser.DepartamentoId &&
                       task.DepartamentoId == currentUser.DepartamentoId;
            }

            return false;
        }

        private async Task<bool> HasPreviousPhaseDeliveryAsync(int subjectId, int academicPeriodId, string previousPhaseType)
        {
            bool hasTrackings = await _context.AcademicTrackings.AnyAsync(at =>
                at.SubjectId == subjectId &&
                at.DocumentTask != null &&
                at.DocumentTask.AcademicPeriodId == academicPeriodId &&
                at.DocumentTask.PhaseType == previousPhaseType);

            if (hasTrackings) return true;

            return await _context.Documents.AnyAsync(d =>
                d.SubjectId == subjectId &&
                d.DocumentTask != null &&
                d.DocumentTask.AcademicPeriodId == academicPeriodId &&
                d.DocumentTask.PhaseType == previousPhaseType);
        }

        private async Task<string?> CheckSequentialPhaseBlockAsync(int subjectId, DocumentTask task)
        {
            if (task.PhaseType == "Seguimiento2" && !await HasPreviousPhaseDeliveryAsync(subjectId, task.AcademicPeriodId, "Seguimiento1"))
            {
                return "Entrega secuencial bloqueada: Debes registrar entregas del 1er Seguimiento antes del 2do Seguimiento.";
            }

            if (task.PhaseType == "Final" && !await HasPreviousPhaseDeliveryAsync(subjectId, task.AcademicPeriodId, "Seguimiento2"))
            {
                return "Entrega secuencial bloqueada: Debes registrar entregas del 2do Seguimiento antes del Reporte Final.";
            }

            return null;
        }

        public async Task<IActionResult> Capture(int id, int taskId)
        {
            var subject = await _context.Subjects
                .AsNoTracking()
                .Include(s => s.Departamento)
                .Include(s => s.AcademicTrackings!.Where(at => at.DocumentTaskId == taskId))
                    .ThenInclude(at => at.DocumentTask)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subject == null) return NotFound();

            var task = await _context.DocumentTasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return NotFound("Tarea no encontrada.");

            if (!await UserCanAccessSubjectTaskAsync(id, task))
                return Forbid();

            // 🔒 REGLA DE NEGOCIO: Entrega secuencial de seguimientos
            var sequentialBlock = await CheckSequentialPhaseBlockAsync(id, task);
            if (sequentialBlock != null)
            {
                TempData["Error"] = sequentialBlock;
                return RedirectToAction("DocenteTasks", "DocumentTasks");
            }

            bool esSoloLectura = task.DueDate < DateTime.Now || !task.IsActive;

            ViewBag.Subject = subject;
            ViewBag.Task = task;
            ViewBag.EsSoloLectura = esSoloLectura;

            int nextUnit = 1;
            if (subject.AcademicTrackings != null && subject.AcademicTrackings.Any(at => at.DocumentTaskId == taskId))
            {
                nextUnit = subject.AcademicTrackings.Where(at => at.DocumentTaskId == taskId).Max(t => t.UnitNumber) + 1;
            }
            return View(new AcademicTracking { SubjectId = id, DocumentTaskId = task.Id, UnitNumber = nextUnit });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Capture(AcademicTracking tracking)
        {
            var task = await _context.DocumentTasks.FirstOrDefaultAsync(t => t.Id == tracking.DocumentTaskId);
            if (task == null) return NotFound();

            if (!await UserCanAccessSubjectTaskAsync(tracking.SubjectId, task))
                return Forbid();

            if (!task.IsActive)
            {
                TempData["Error"] = "Esta tarea se encuentra cerrada y no admite nuevas capturas.";
                return RedirectToAction(nameof(Capture), new { id = tracking.SubjectId, taskId = tracking.DocumentTaskId });
            }

            // 🔒 REGLA DE NEGOCIO: Entrega secuencial de seguimientos
            var sequentialBlock = await CheckSequentialPhaseBlockAsync(tracking.SubjectId, task);
            if (sequentialBlock != null)
            {
                TempData["Error"] = sequentialBlock;
                return RedirectToAction("DocenteTasks", "DocumentTasks");
            }

            if (tracking.UnitNumber <= 0)
            {
                ModelState.AddModelError(nameof(tracking.UnitNumber), "El número de unidad/tema debe ser mayor a cero.");
            }

            if (tracking.TotalStudents <= 0 || tracking.ApprovedStudents < 0 || tracking.FailedStudents < 0 || tracking.DroppedStudents < 0)
            {
                ModelState.AddModelError(nameof(tracking.TotalStudents), "El total de alumnos debe ser mayor a cero y las cantidades no pueden ser negativas.");
            }
            else
            {
                if (tracking.ApprovedStudents + tracking.FailedStudents != tracking.TotalStudents)
                {
                    ModelState.AddModelError(nameof(tracking.ApprovedStudents), "La suma de alumnos aprobados y reprobados debe ser igual al total de alumnos evaluados.");
                }
                if (tracking.DroppedStudents > tracking.TotalStudents)
                {
                    ModelState.AddModelError(nameof(tracking.DroppedStudents), "La cantidad de alumnos dados de baja/deserción no puede superar al total de alumnos.");
                }

                tracking.ApprovalPercentage = Math.Min(100m, Math.Round(((decimal)tracking.ApprovedStudents / tracking.TotalStudents) * 100, 2));
                tracking.FailurePercentage = Math.Min(100m, Math.Round(((decimal)tracking.FailedStudents / tracking.TotalStudents) * 100, 2));
                tracking.DropoutPercentage = Math.Min(100m, Math.Round(((decimal)tracking.DroppedStudents / tracking.TotalStudents) * 100, 2));
            }

            if (tracking.FailurePercentage >= 40 && string.IsNullOrWhiteSpace(tracking.Observations))
            {
                ModelState.AddModelError(nameof(tracking.Observations), "La acción correctiva es obligatoria cuando el índice de reprobación es igual o superior al 40%.");
            }

            var existingUnit = await _context.AcademicTrackings.FirstOrDefaultAsync(at =>
                at.SubjectId == tracking.SubjectId &&
                at.DocumentTaskId == tracking.DocumentTaskId &&
                at.UnitNumber == tracking.UnitNumber);

            if (existingUnit != null && existingUnit.ApprovalStatus == "Aprobado")
            {
                ModelState.AddModelError(nameof(tracking.UnitNumber), $"El Tema {tracking.UnitNumber} ya fue aprobado por Jefatura y no puede sobrescribirse.");
            }

            if (ModelState.IsValid)
            {
                if (existingUnit != null)
                {
                    existingUnit.TotalStudents = tracking.TotalStudents;
                    existingUnit.ApprovedStudents = tracking.ApprovedStudents;
                    existingUnit.FailedStudents = tracking.FailedStudents;
                    existingUnit.DroppedStudents = tracking.DroppedStudents;
                    existingUnit.ApprovalPercentage = tracking.ApprovalPercentage;
                    existingUnit.FailurePercentage = tracking.FailurePercentage;
                    existingUnit.DropoutPercentage = tracking.DropoutPercentage;
                    existingUnit.Observations = tracking.Observations;
                    existingUnit.ApprovalStatus = "Pendiente";
                    existingUnit.Feedback = null;
                    _context.AcademicTrackings.Update(existingUnit);
                }
                else
                {
                    tracking.Id = 0;
                    tracking.CreatedAt = DateTime.Now;
                    tracking.ApprovalStatus = "Pendiente";
                    _context.AcademicTrackings.Add(tracking);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = $"Métricas del Tema {tracking.UnitNumber} registradas exitosamente.";
                return RedirectToAction(nameof(Capture), new { id = tracking.SubjectId, taskId = tracking.DocumentTaskId });
            }

            var subject = await _context.Subjects
                .AsNoTracking()
                .Include(s => s.Departamento)
                .Include(s => s.AcademicTrackings!.Where(at => at.DocumentTaskId == tracking.DocumentTaskId))
                    .ThenInclude(at => at.DocumentTask)
                .FirstOrDefaultAsync(s => s.Id == tracking.SubjectId);

            ViewBag.Subject = subject;
            ViewBag.Task = task;
            ViewBag.EsSoloLectura = task.DueDate < DateTime.Now || !task.IsActive;

            return View(tracking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int subjectId, int taskId)
        {
            var tracking = await _context.AcademicTrackings
                .Include(t => t.DocumentTask)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tracking == null)
            {
                return NotFound();
            }

            if (tracking.SubjectId != subjectId || (tracking.DocumentTaskId is int docTaskId && docTaskId != taskId))
            {
                return BadRequest("Inconsistencia en los identificadores de la solicitud.");
            }

            var task = tracking.DocumentTask ?? (tracking.DocumentTaskId is int dTaskId ? await _context.DocumentTasks.FindAsync(dTaskId) : null);
            if (task == null)
            {
                return NotFound("La tarea asociada al seguimiento no existe.");
            }

            if (!await UserCanAccessSubjectTaskAsync(tracking.SubjectId, task))
            {
                return Forbid();
            }

            if (tracking.ApprovalStatus == "Aprobado")
            {
                TempData["Error"] = "No se puede eliminar un seguimiento que ya fue aprobado por Jefatura.";
                return RedirectToAction(nameof(Capture), new { id = subjectId, taskId = taskId });
            }

            _context.AcademicTrackings.Remove(tracking);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Registro de tema eliminado.";
            return RedirectToAction(nameof(Capture), new { id = subjectId, taskId = taskId });
        }
    }
}

