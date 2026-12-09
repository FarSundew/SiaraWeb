using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;
using SIARAWEB.Tests.Helpers;
using Xunit;

namespace SIARAWEB.Tests
{
    public class AcademicPeriodServiceTests
    {
        private ApplicationDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task GetActivePeriodAsync_WhenCurrentDateIsIn2026_SelectsCurrentPeriodInsteadOfFuture2027()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var logger = NullLogger<AcademicPeriodService>.Instance;
            var service = new AcademicPeriodService(context, logger);

            // Simular escenario real: en la BD existe 2026 y un periodo futuro 2027 con Id mayor
            var period2026 = new AcademicPeriod
            {
                Id = 1,
                Name = "Agosto - Diciembre 2026",
                StartDate = new DateTime(2026, 8, 1),
                EndDate = new DateTime(2026, 12, 31),
                IsActive = true
            };

            var period2027 = new AcademicPeriod
            {
                Id = 2,
                Name = "Enero - Junio 2027",
                StartDate = new DateTime(2027, 1, 1),
                EndDate = new DateTime(2027, 6, 30),
                IsActive = true // Errneamente activo o con mayor Id
            };

            context.AcademicPeriods.AddRange(period2026, period2027);
            await context.SaveChangesAsync();

            // Act: Consultar con fecha en noviembre 2026 (ciclo escolar en curso)
            var referenceDate = new DateTime(2026, 11, 14);
            var activePeriod = await service.GetActivePeriodAsync(referenceDate);

            // Assert
            activePeriod.Should().NotBeNull();
            activePeriod.Name.Should().Be("Agosto - Diciembre 2026");
            activePeriod.Id.Should().Be(1);

            // Verificar que corrigi el flag IsActive en la base de datos
            var period2027InDb = await context.AcademicPeriods.FindAsync(2);
            period2027InDb!.IsActive.Should().BeFalse("Un periodo futuro no debe permanecer activo mientras no inicie su ciclo");

            var period2026InDb = await context.AcademicPeriods.FindAsync(1);
            period2026InDb!.IsActive.Should().BeTrue("El periodo en curso debe ser el nico activo");
        }

        [Fact]
        public async Task GetActivePeriodAsync_WhenDateTransitionsTo2027_ActivatesEneroJunio2027()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var logger = NullLogger<AcademicPeriodService>.Instance;
            var service = new AcademicPeriodService(context, logger);

            var period2026 = new AcademicPeriod
            {
                Id = 1,
                Name = "Agosto - Diciembre 2026",
                StartDate = new DateTime(2026, 8, 1),
                EndDate = new DateTime(2026, 12, 31),
                IsActive = true
            };

            var period2027 = new AcademicPeriod
            {
                Id = 2,
                Name = "Enero - Junio 2027",
                StartDate = new DateTime(2027, 1, 1),
                EndDate = new DateTime(2027, 6, 30),
                IsActive = false
            };

            context.AcademicPeriods.AddRange(period2026, period2027);
            await context.SaveChangesAsync();

            // Act: Fecha en febrero de 2027
            var referenceDate = new DateTime(2027, 2, 10);
            var activePeriod = await service.GetActivePeriodAsync(referenceDate);

            // Assert
            activePeriod.Should().NotBeNull();
            activePeriod.Name.Should().Be("Enero - Junio 2027");
            activePeriod.Id.Should().Be(2);

            var period2026InDb = await context.AcademicPeriods.FindAsync(1);
            period2026InDb!.IsActive.Should().BeFalse();

            var period2027InDb = await context.AcademicPeriods.FindAsync(2);
            period2027InDb!.IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task GetActivePeriodAsync_WhenDatabaseEmpty_CreatesAndActivatesPeriodForCurrentDate()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var logger = NullLogger<AcademicPeriodService>.Instance;
            var service = new AcademicPeriodService(context, logger);

            var referenceDate = new DateTime(2026, 10, 5);

            // Act
            var created = await service.GetActivePeriodAsync(referenceDate);

            // Assert
            created.Should().NotBeNull();
            created.Name.Should().Contain("2026");
            created.IsActive.Should().BeTrue();

            var all = await context.AcademicPeriods.ToListAsync();
            all.Should().HaveCount(1);
            all[0].IsActive.Should().BeTrue();
        }

        [Fact]
        public async Task SetActivePeriodAsync_ManuallyActivatesSpecifiedPeriodAndDeactivatesOthers()
        {
            // Arrange
            using var context = CreateInMemoryContext();
            var logger = NullLogger<AcademicPeriodService>.Instance;
            var service = new AcademicPeriodService(context, logger);

            var p1 = new AcademicPeriod { Id = 1, Name = "P1", StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 6, 30), IsActive = true };
            var p2 = new AcademicPeriod { Id = 2, Name = "P2", StartDate = new DateTime(2025, 8, 1), EndDate = new DateTime(2025, 12, 31), IsActive = false };
            context.AcademicPeriods.AddRange(p1, p2);
            await context.SaveChangesAsync();

            // Act
            await service.SetActivePeriodAsync(2);

            // Assert
            var p1InDb = await context.AcademicPeriods.FindAsync(1);
            var p2InDb = await context.AcademicPeriods.FindAsync(2);
            p1InDb!.IsActive.Should().BeFalse();
            p2InDb!.IsActive.Should().BeTrue();
        }
    }
}
