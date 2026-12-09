using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SIARAWEB.Data;
using SIARAWEB.Models;

namespace SIARAWEB.Services
{
    public class AcademicPeriodService : IAcademicPeriodService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AcademicPeriodService> _logger;

        public AcademicPeriodService(ApplicationDbContext context, ILogger<AcademicPeriodService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AcademicPeriod> GetActivePeriodAsync(DateTime? referenceDate = null)
        {
            DateTime now = (referenceDate ?? DateTime.Now).Date;
            var allPeriods = await _context.AcademicPeriods.ToListAsync();

            if (!allPeriods.Any())
            {
                return await CreateDefaultPeriodForDateAsync(now);
            }

            // 1. Prioridad: Buscar por coincidencia estricta en el rango de fechas (StartDate <= now <= EndDate)
            var currentVigente = allPeriods.FirstOrDefault(p =>
                now >= p.StartDate.Date && now <= p.EndDate.Date);

            // 2. Si no coincide por rango de fecha exacto, buscar por correspondencia semántica (Año y Semestre)
            if (currentVigente == null)
            {
                int currentYear = now.Year;
                bool isSecondHalf = now.Month > 6;

                currentVigente = allPeriods.FirstOrDefault(p =>
                {
                    bool matchesYear = p.Name.Contains(currentYear.ToString());
                    if (!matchesYear) return false;

                    if (isSecondHalf)
                    {
                        return p.Name.Contains("Agosto", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Julio", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Segundo", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Diciembre", StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        return p.Name.Contains("Enero", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Febrero", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Primer", StringComparison.OrdinalIgnoreCase)
                            || p.Name.Contains("Junio", StringComparison.OrdinalIgnoreCase);
                    }
                });
            }

            // 3. Si encontramos el periodo correspondiente a la fecha actual:
            if (currentVigente != null)
            {
                // Verificar si hay inconsistencia en el flag IsActive (ej. si está inactivo o si un periodo futuro como 2027 está activo)
                bool needsFix = !currentVigente.IsActive || allPeriods.Any(p => p.Id != currentVigente.Id && p.IsActive);
                if (needsFix)
                {
                    _logger.LogInformation("Sincronizando periodo activo automáticamente a '{PeriodName}' para la fecha {Date}.", currentVigente.Name, now.ToShortDateString());
                    foreach (var p in allPeriods)
                    {
                        p.IsActive = (p.Id == currentVigente.Id);
                    }
                    await _context.SaveChangesAsync();
                }

                return currentVigente;
            }

            // 4. Si la fecha actual no coincide con ninguno, pero hay un periodo marcado explícitamente como activo por el Administrador:
            var explicitlyActive = allPeriods.FirstOrDefault(p => p.IsActive);
            if (explicitlyActive != null)
            {
                return explicitlyActive;
            }

            // 5. Fallback final: si no existe periodo para la fecha actual, crearlo automáticamente
            return await CreateDefaultPeriodForDateAsync(now);
        }

        public async Task<List<AcademicPeriod>> GetAllPeriodsAsync()
        {
            return await _context.AcademicPeriods
                .AsNoTracking()
                .OrderByDescending(p => p.StartDate)
                .ThenByDescending(p => p.Id)
                .ToListAsync();
        }

        public async Task SetActivePeriodAsync(int periodId)
        {
            var periods = await _context.AcademicPeriods.ToListAsync();
            var target = periods.FirstOrDefault(p => p.Id == periodId);
            if (target == null)
            {
                throw new ArgumentException($"El periodo con Id {periodId} no existe.");
            }

            foreach (var p in periods)
            {
                p.IsActive = (p.Id == target.Id);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("El administrador activó manualmente el periodo '{PeriodName}' (Id: {PeriodId}).", target.Name, target.Id);
        }

        public async Task SyncActivePeriodWithDateAsync(DateTime? referenceDate = null)
        {
            await GetActivePeriodAsync(referenceDate);
        }

        private async Task<AcademicPeriod> CreateDefaultPeriodForDateAsync(DateTime date)
        {
            var config = PeriodConfig.Load();
            bool isSecondHalf = date.Month > 6;
            int y = date.Year;

            string periodName = isSecondHalf
                ? $"{config.Periodo2} {y}"
                : $"{config.Periodo1} {y}";

            var newPeriod = new AcademicPeriod
            {
                Name = periodName,
                StartDate = isSecondHalf ? new DateTime(y, 8, 1) : new DateTime(y, 1, 1),
                EndDate = isSecondHalf ? new DateTime(y, 12, 31) : new DateTime(y, 6, 30),
                IsActive = true
            };

            // Desactivar cualquier otro periodo existente
            var existingPeriods = await _context.AcademicPeriods.ToListAsync();
            foreach (var p in existingPeriods)
            {
                p.IsActive = false;
            }

            _context.AcademicPeriods.Add(newPeriod);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Se creó automáticamente el periodo oficial '{PeriodName}' para el ciclo escolar activo.", periodName);
            return newPeriod;
        }
    }
}
