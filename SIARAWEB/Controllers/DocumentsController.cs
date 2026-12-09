using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;

namespace SIARAWEB.Controllers
{
    [Authorize(Roles = "Docente,JefeCarrera,JefeGeneral,Administrador")]
    public class DocumentsController : Controller
    {
        private const long MaxPdfSizeBytes = 15 * 1024 * 1024; // 15 MB
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<DocumentsController> _logger;

        public DocumentsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<DocumentsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        private async Task<bool> UserCanModifySubjectTaskAsync(int subjectId, DocumentTask task)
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
            bool hasDocs = await _context.Documents.AnyAsync(d =>
                d.SubjectId == subjectId &&
                d.DocumentTask != null &&
                d.DocumentTask.AcademicPeriodId == academicPeriodId &&
                d.DocumentTask.PhaseType == previousPhaseType);

            if (hasDocs) return true;

            return await _context.AcademicTrackings.AnyAsync(at =>
                at.SubjectId == subjectId &&
                at.DocumentTask != null &&
                at.DocumentTask.AcademicPeriodId == academicPeriodId &&
                at.DocumentTask.PhaseType == previousPhaseType);
        }

        private async Task<string?> CheckSequentialPhaseBlockAsync(int subjectId, DocumentTask task)
        {
            if (task.PhaseType == "Seguimiento2" && !await HasPreviousPhaseDeliveryAsync(subjectId, task.AcademicPeriodId, "Seguimiento1"))
            {
                return "Entrega secuencial bloqueada: Debes registrar entregas del 1er Seguimiento antes de continuar al 2do Seguimiento.";
            }

            if (task.PhaseType == "Final" && !await HasPreviousPhaseDeliveryAsync(subjectId, task.AcademicPeriodId, "Seguimiento2"))
            {
                return "Entrega secuencial bloqueada: Debes registrar entregas del 2do Seguimiento antes de subir el Reporte Final.";
            }

            return null;
        }

        private void TryDeletePhysicalFile(string? relativeFilePath)
        {
            if (string.IsNullOrWhiteSpace(relativeFilePath) || relativeFilePath == "N/A")
                return;

            try
            {
                var fileName = Path.GetFileName(relativeFilePath);
                var appDataPath = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "uploads", "documentos", fileName);
                if (System.IO.File.Exists(appDataPath))
                {
                    System.IO.File.Delete(appDataPath);
                    return;
                }

                var safeRelative = relativeFilePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                var legacyPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", safeRelative);
                if (System.IO.File.Exists(legacyPath))
                {
                    System.IO.File.Delete(legacyPath);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _logger.LogWarning(ex, "No se pudo eliminar el archivo físico anterior: {FilePath}", relativeFilePath);
            }
        }

        // GET: Documents/ViewPdf/5
        [HttpGet]
        public async Task<IActionResult> ViewPdf(int id)
        {
            var doc = await _context.Documents
                .AsNoTracking()
                .Include(d => d.Subject)
                .Include(d => d.DocumentTask)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (doc == null || string.IsNullOrWhiteSpace(doc.FilePath) || doc.FilePath == "N/A")
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            bool isAdminOrGeneral = User.IsInRole("Administrador") || User.IsInRole("JefeGeneral");
            if (!isAdminOrGeneral)
            {
                bool isAssigned = await _context.DocenteAsignaturas.AnyAsync(da =>
                    da.SubjectId == doc.SubjectId && da.DocenteId == currentUser.Id);

                bool isSameDeptoJefe = User.IsInRole("JefeCarrera") &&
                    currentUser.DepartamentoId is int userDeptoId &&
                    doc.Subject?.DepartamentoId == userDeptoId;

                if (!isAssigned && !isSameDeptoJefe)
                    return Forbid();
            }

            var fileName = Path.GetFileName(doc.FilePath);
            var appDataFolder = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "uploads", "documentos"));
            var physicalPath = Path.GetFullPath(Path.Combine(appDataFolder, fileName));

            if (!physicalPath.StartsWith(appDataFolder, StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(physicalPath))
            {
                var legacyRoot = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"));
                var safeRelative = doc.FilePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                var legacyPath = Path.GetFullPath(Path.Combine(legacyRoot, safeRelative));
                if (legacyPath.StartsWith(legacyRoot, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(legacyPath))
                {
                    physicalPath = legacyPath;
                }
                else
                {
                    return NotFound("El archivo PDF solicitado no se encuentra en el servidor.");
                }
            }

            Response.Headers.Append("Content-Disposition", "inline");
            return PhysicalFile(physicalPath, "application/pdf");
        }

        // GET: Documents/Upload/5
        [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
        public async Task<IActionResult> Upload(int id, int taskId)
        {
            var subject = await _context.Subjects
                .AsNoTracking()
                .Include(s => s.Documents!.Where(d => d.DocumentTaskId == taskId))
                .FirstOrDefaultAsync(s => s.Id == id);

            if (subject == null) return NotFound();

            var task = await _context.DocumentTasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == taskId);
            if (task == null) return NotFound("La tarea/buzón no existe.");

            if (!await UserCanModifySubjectTaskAsync(id, task))
                return Forbid();

            // [SECUENCIAL]
            var sequentialBlock = await CheckSequentialPhaseBlockAsync(id, task);
            if (sequentialBlock != null)
            {
                TempData["Error"] = sequentialBlock;
                return RedirectToAction("DocenteTasks", "DocumentTasks");
            }

            var documentosRequeridos = task.PhaseType switch
            {
                "Inicial" => new List<string>
                {
                    "Instrumentación Didáctica",
                    "Instrumentos de Evaluación",
                    "Prácticas de Laboratorio",
                    "Proyecto Individual",
                    "Evaluación Diagnóstica"
                },
                "Seguimiento1" => new List<string>
                {
                    "Avance (apart. 6)",
                    "Calif. Parc. (Calificaciones Parciales)",
                    "Instr. Eval. (Instrumentos de Evaluación)",
                    "Eval. Diagn. (Evaluación Diagnóstica)",
                    "Avance Proy. Ind. (Proyecto Individual)"
                },
                "Seguimiento2" => new List<string>
                {
                    "Avance Programático (apart. 6)",
                    "Instrumentos de Evaluación",
                    "Reporte de Seguimiento Intermedio"
                },
                "Final" => new List<string>
                {
                    "Acta de Calificaciones",
                    "Instrumentos de Evaluación Finales",
                    "Cierre de Proyecto / Reporte Final"
                },
                "Extra" => new List<string>
                {
                    !string.IsNullOrWhiteSpace(task.Title) ? task.Title : "Documento de Revisión Colegiada / Evidencia Extra"
                },
                _ => new List<string>()
            };

            ViewBag.Task = task;
            ViewBag.DocumentosRequeridos = documentosRequeridos;

            return View(subject);
        }

        // POST: Documents/UploadTaskDocument
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
        [RequestSizeLimit(MaxPdfSizeBytes)]
        public async Task<IActionResult> UploadTaskDocument(int subjectId, int documentTaskId, string documentType, IFormFile? file, bool isNotApplicable = false)
        {
            if (documentTaskId == 0 || string.IsNullOrWhiteSpace(documentType))
            {
                TempData["Error"] = "Error crítico: Datos de fase o tipo de documento inválidos.";
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
            }

            var task = await _context.DocumentTasks.FindAsync(documentTaskId);
            if (task == null) return NotFound();

            if (!await UserCanModifySubjectTaskAsync(subjectId, task))
                return Forbid();

            // [SECUENCIAL POST]
            var sequentialBlock = await CheckSequentialPhaseBlockAsync(subjectId, task);
            if (sequentialBlock != null)
            {
                TempData["Error"] = sequentialBlock;
                return RedirectToAction("DocenteTasks", "DocumentTasks");
            }

            string cleanDocType = documentType.Trim();
            var existingDoc = await _context.Documents.FirstOrDefaultAsync(d =>
                d.SubjectId == subjectId &&
                d.DocumentTaskId == documentTaskId &&
                d.DocumentType == cleanDocType);

            // Caso 1: Marcado como No Aplica (N/A)
            if (isNotApplicable)
            {
                string? oldFileToDelete = existingDoc?.FilePath;
                ApplyNotApplicableStatus(existingDoc, subjectId, documentTaskId, cleanDocType);
                await _context.SaveChangesAsync();
                TryDeletePhysicalFile(oldFileToDelete);

                TempData["Success"] = $"El documento '{cleanDocType}' fue marcado como No Aplica.";
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
            }

            // Caso 2: Carga de archivo PDF
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "Por favor, selecciona un archivo PDF válido.";
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
            }

            if (file.Length > MaxPdfSizeBytes)
            {
                TempData["Error"] = "El archivo excede el tamaño máximo permitido de 15 MB.";
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
            }

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Solo se admiten documentos en formato PDF (.pdf).";
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
            }

            // Validar firma mágica %PDF-
            byte[] headerBytes = new byte[5];
            await using (var readStream = file.OpenReadStream())
            {
                int read = await readStream.ReadAsync(headerBytes.AsMemory(0, 5));
                if (read < 5 || !headerBytes.AsSpan(0, 5).SequenceEqual("%PDF-"u8))
                {
                    TempData["Error"] = "El archivo seleccionado no es un documento PDF válido.";
                    return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
                }
            }

            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "uploads", "documentos");
            if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

            // Usar exclusivamente GUID para evitar Stored XSS o caracteres inválidos en FilePath
            string uniqueFileName = $"{Guid.NewGuid():N}.pdf";
            string dbRelativePath = "/uploads/documentos/" + uniqueFileName;
            string physicalPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using (var fileStream = new FileStream(physicalPath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 81920, useAsync: true))
            {
                await file.CopyToAsync(fileStream);
            }

            DateTime fechaActual = DateTime.Now;
            string? oldPreviousPath = null;

            if (existingDoc == null)
            {
                bool entregadoATiempo = fechaActual <= task.DueDate;

                var nuevoDocumento = new Document
                {
                    SubjectId = subjectId,
                    DocumentTaskId = documentTaskId,
                    DocumentType = cleanDocType,
                    FilePath = dbRelativePath,
                    UploadedAt = fechaActual,
                    IsOnTime = entregadoATiempo,
                    Status = entregadoATiempo ? "EnTiempo" : "Atrasado",
                    ApprovalStatus = "Pendiente"
                };

                _context.Documents.Add(nuevoDocumento);
                TempData["Success"] = entregadoATiempo
                    ? $"Archivo '{cleanDocType}' subido a tiempo con éxito."
                    : $"Archivo '{cleanDocType}' subido con retraso.";
            }
            else
            {
                oldPreviousPath = existingDoc.FilePath;
                existingDoc.FilePath = dbRelativePath;
                existingDoc.CorrectionSubmissionDate = fechaActual;
                existingDoc.ApprovalStatus = "Pendiente";
                existingDoc.Feedback = null;
                _context.Documents.Update(existingDoc);

                TempData["Success"] = $"Corrección de '{cleanDocType}' enviada para nueva revisión.";
            }

            try
            {
                await _context.SaveChangesAsync();
                TryDeletePhysicalFile(oldPreviousPath);
            }
            catch
            {
                TryDeletePhysicalFile(dbRelativePath);
                throw;
            }

            return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
        }

        // POST: Documents/DeleteDocument
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
        public async Task<IActionResult> DeleteDocument(int id, int subjectId, int taskId = 0)
        {
            var doc = await _context.Documents
                .Include(d => d.DocumentTask)
                .FirstOrDefaultAsync(d => d.Id == id);

            int redirectTaskId = doc?.DocumentTaskId ?? taskId;

            if (doc != null)
            {
                if (doc.DocumentTask != null && !await UserCanModifySubjectTaskAsync(doc.SubjectId, doc.DocumentTask))
                    return Forbid();

                string? fileToDelete = doc.FilePath;
                _context.Documents.Remove(doc);
                await _context.SaveChangesAsync();
                TryDeletePhysicalFile(fileToDelete);

                TempData["Success"] = "ARCHIVO ELIMINADO CON ÉXITO";
            }

            if (redirectTaskId > 0)
            {
                return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = redirectTaskId });
            }
            return RedirectToAction("DocenteTasks", "DocumentTasks");
        }

        // POST: Documents/SetNotApplicable
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Docente,JefeCarrera,Administrador")]
        public async Task<IActionResult> SetNotApplicable(int subjectId, int documentTaskId, string documentType)
        {
            var task = await _context.DocumentTasks.FindAsync(documentTaskId);
            if (task == null) return NotFound();

            if (!await UserCanModifySubjectTaskAsync(subjectId, task))
                return Forbid();

            string cleanDocType = documentType.Trim();
            var documentoExistente = await _context.Documents
                .FirstOrDefaultAsync(d => d.SubjectId == subjectId &&
                                          d.DocumentTaskId == documentTaskId &&
                                          d.DocumentType == cleanDocType);

            string? oldFilePath = documentoExistente?.FilePath;
            ApplyNotApplicableStatus(documentoExistente, subjectId, documentTaskId, cleanDocType);

            await _context.SaveChangesAsync();
            TryDeletePhysicalFile(oldFilePath);

            TempData["Success"] = $"Se ha registrado que '{cleanDocType}' no aplica para esta materia.";
            return RedirectToAction(nameof(Upload), new { id = subjectId, taskId = documentTaskId });
        }

        private Document ApplyNotApplicableStatus(Document? existingDoc, int subjectId, int documentTaskId, string cleanDocType)
        {
            if (existingDoc == null)
            {
                var naDoc = new Document
                {
                    SubjectId = subjectId,
                    DocumentTaskId = documentTaskId,
                    DocumentType = cleanDocType,
                    FilePath = "N/A",
                    UploadedAt = DateTime.Now,
                    IsOnTime = true,
                    Status = "NoAplica",
                    ApprovalStatus = "Aprobado"
                };
                _context.Documents.Add(naDoc);
                return naDoc;
            }

            existingDoc.FilePath = "N/A";
            existingDoc.Status = "NoAplica";
            existingDoc.CorrectionSubmissionDate = DateTime.Now;
            existingDoc.ApprovalStatus = "Aprobado";
            existingDoc.Feedback = null;
            _context.Documents.Update(existingDoc);
            return existingDoc;
        }
    }
}
