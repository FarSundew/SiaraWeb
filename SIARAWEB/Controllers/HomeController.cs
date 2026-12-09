using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;

namespace SIARAWEB.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAcademicPeriodService _academicPeriodService;

        public HomeController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IAcademicPeriodService academicPeriodService)
        {
            _context = context;
            _userManager = userManager;
            _academicPeriodService = academicPeriodService;
        }

        public async Task<IActionResult> Index(int? periodoId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Challenge();

            // 1. Periodos Académicos y Selección (Soporte de Navegación Histórica)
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
            int activePeriodId = targetPeriodId;
            ViewBag.ActivePeriodName = targetPeriod?.Name ?? "Sin Periodo Activo";
            ViewBag.SelectedPeriodId = targetPeriodId;
            ViewBag.IsHistoricalPeriod = targetPeriod != null && !targetPeriod.IsActive;
            ViewBag.UserFullName = string.IsNullOrEmpty(currentUser.FullName) ? currentUser.UserName : currentUser.FullName;

            // 2. Métricas para Docente (o Jefe de Carrera que imparte cátedra)
            if (User.IsInRole("Docente") || User.IsInRole("JefeCarrera"))
            {
                var mySubjects = await _context.DocenteAsignaturas
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Include(da => da.Subject)
                        .ThenInclude(s => s!.Documents!.Where(d => d.DocumentTask != null && d.DocumentTask.AcademicPeriodId == targetPeriodId))
                    .Include(da => da.Subject)
                        .ThenInclude(s => s!.AcademicTrackings!.Where(t => t.DocumentTask != null && t.DocumentTask.AcademicPeriodId == targetPeriodId))
                    .Where(da => da.DocenteId == currentUser.Id &&
                                 da.Subject != null &&
                                 da.AcademicPeriodId == targetPeriodId)
                    .Select(da => da.Subject!)
                    .ToListAsync();

                ViewBag.MySubjectsCount = mySubjects.Count;
                ViewBag.MyDocsCount = mySubjects.Sum(s => s.Documents?.Count ?? 0);

                var allTrackings = mySubjects
                    .SelectMany(s => s.AcademicTrackings ?? new List<AcademicTracking>())
                    .ToList();

                ViewBag.MyAvgApproval = allTrackings.Any()
                    ? Math.Round(allTrackings.Average(t => t.ApprovalPercentage), 1)
                    : 0;
            }

            // 3. Indicadores de Dirección Académica (Jefe de Carrera vs. Jefe General)
            if (User.IsInRole("JefeCarrera") || User.IsInRole("JefeGeneral") || User.IsInRole("Administrador"))
            {
                bool esJefeCarrera = User.IsInRole("JefeCarrera") && !User.IsInRole("JefeGeneral") && !User.IsInRole("Administrador");
                int deptoId = currentUser.DepartamentoId ?? 0;

                var docenteRoleIds = _context.Roles
                    .Where(r => r.Name == "Docente")
                    .Select(r => r.Id);
                var docentesUserIds = _context.UserRoles
                    .Where(ur => docenteRoleIds.Contains(ur.RoleId))
                    .Select(ur => ur.UserId);

                if (esJefeCarrera)
                {
                    // CONSULTAS LIMITADAS A SU CARRERA
                    var depto = await _context.Departamentos.AsNoTracking().FirstOrDefaultAsync(d => d.Id == deptoId);
                    ViewBag.NombreCarrera = depto?.Code ?? depto?.Name ?? "Mi Carrera";

                    // Docentes: Adscritos a su academia O docentes de apoyo con materias en su departamento
                    ViewBag.TotalDocentes = await _context.Users
                        .AsNoTracking()
                        .Where(u => docentesUserIds.Contains(u.Id) &&
                                   (u.DepartamentoId == deptoId ||
                                    u.DocenteAsignaturas!.Any(da => da.Subject != null &&
                                                                   da.Subject.DepartamentoId == deptoId &&
                                                                   da.AcademicPeriodId == activePeriodId)))
                        .CountAsync();

                    // Asignaturas de su carrera en el periodo activo
                    ViewBag.TotalAsignaturas = await _context.Subjects
                        .AsNoTracking()
                        .Where(s => s.DepartamentoId == deptoId && s.DocenteAsignaturas!.Any(da => da.AcademicPeriodId == activePeriodId))
                        .CountAsync();

                    // Carreras a su cargo
                    ViewBag.TotalDepartamentos = 1;

                    // Acreditación promedio de su carrera en el periodo activo calculada en SQL
                    var kpisCarrera = await _context.AcademicTrackings
                        .AsNoTracking()
                        .Where(t => t.Subject != null &&
                                    t.Subject.DepartamentoId == deptoId &&
                                    t.DocumentTask != null &&
                                    t.DocumentTask.AcademicPeriodId == activePeriodId)
                        .GroupBy(_ => 1)
                        .Select(g => new
                        {
                            AvgApproval = g.Average(t => t.ApprovalPercentage),
                            AvgFailure = g.Average(t => t.FailurePercentage),
                            AvgDropout = g.Average(t => t.DropoutPercentage)
                        })
                        .FirstOrDefaultAsync();

                    ViewBag.GlobalApproval = kpisCarrera != null ? Math.Round(kpisCarrera.AvgApproval, 1) : 0;
                    ViewBag.GlobalFailure = kpisCarrera != null ? Math.Round(kpisCarrera.AvgFailure, 1) : 0;
                    ViewBag.GlobalDropout = kpisCarrera != null ? Math.Round(kpisCarrera.AvgDropout, 1) : 0;
                }
                else
                {
                    // CONSULTA INSTITUCIONAL GLOBAL (Jefe General / Subdirector / Admin)
                    ViewBag.NombreCarrera = "Todas las Carreras";
                    ViewBag.TotalDocentes = await _context.Users.AsNoTracking().CountAsync(u => docentesUserIds.Contains(u.Id));
                    ViewBag.TotalAsignaturas = await _context.Subjects
                        .AsNoTracking()
                        .Where(s => s.DocenteAsignaturas!.Any(da => da.AcademicPeriodId == activePeriodId))
                        .CountAsync();
                    ViewBag.TotalDepartamentos = await _context.Departamentos.AsNoTracking().CountAsync();

                    var kpisGlobal = await _context.AcademicTrackings
                        .AsNoTracking()
                        .Where(t => t.DocumentTask != null && t.DocumentTask.AcademicPeriodId == activePeriodId)
                        .GroupBy(_ => 1)
                        .Select(g => new
                        {
                            AvgApproval = g.Average(t => t.ApprovalPercentage),
                            AvgFailure = g.Average(t => t.FailurePercentage),
                            AvgDropout = g.Average(t => t.DropoutPercentage)
                        })
                        .FirstOrDefaultAsync();

                    ViewBag.GlobalApproval = kpisGlobal != null ? Math.Round(kpisGlobal.AvgApproval, 1) : 0;
                    ViewBag.GlobalFailure = kpisGlobal != null ? Math.Round(kpisGlobal.AvgFailure, 1) : 0;
                    ViewBag.GlobalDropout = kpisGlobal != null ? Math.Round(kpisGlobal.AvgDropout, 1) : 0;
                }
            }

            // 4. Métricas para Administrador (TI)
            if (User.IsInRole("Administrador"))
            {
                ViewBag.TotalUsers = await _context.Users.AsNoTracking().CountAsync();
            }

            return View();
        }

        [Authorize]
        public async Task<IActionResult> MarkNotificationRead(int id, string returnUrl)
        {
            var notif = await _context.Notifications.FindAsync(id);
            if (notif != null && notif.UserId == _userManager.GetUserId(User))
            {
                notif.IsRead = true;
                await _context.SaveChangesAsync();
            }
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

