using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SIARAWEB.Models;

namespace SIARAWEB.Services
{
    public interface IAcademicPeriodService
    {
        /// <summary>
        /// Obtiene el periodo académico activo, sincronizándolo automáticamente
        /// con la fecha real del sistema (o la fecha de referencia provista).
        /// Garantiza que no se seleccione un periodo futuro si el actual no ha culminado.
        /// </summary>
        Task<AcademicPeriod> GetActivePeriodAsync(DateTime? referenceDate = null);

        /// <summary>
        /// Obtiene la lista completa de periodos académicos ordenados cronológicamente descendente.
        /// </summary>
        Task<List<AcademicPeriod>> GetAllPeriodsAsync();

        /// <summary>
        /// Establece manualmente como activo un periodo específico por su Id,
        /// desactivando los demás para mantener la coherencia.
        /// </summary>
        Task SetActivePeriodAsync(int periodId);

        /// <summary>
        /// Fuerza la sincronización del periodo activo contra la fecha calendario de hoy.
        /// </summary>
        Task SyncActivePeriodWithDateAsync(DateTime? referenceDate = null);
    }
}
