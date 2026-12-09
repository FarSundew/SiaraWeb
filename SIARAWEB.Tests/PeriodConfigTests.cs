using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SIARAWEB.Controllers;
using SIARAWEB.Models;
using SIARAWEB.Services;
using SIARAWEB.Tests.Helpers;
using Xunit;

namespace SIARAWEB.Tests
{
    public class PeriodConfigTests : IDisposable
    {
        private readonly string _settingsFilePath;

        public PeriodConfigTests()
        {
            _settingsFilePath = Path.Combine(Directory.GetCurrentDirectory(), "period_settings.json");
            CleanupFile();
        }

        public void Dispose()
        {
            CleanupFile();
        }

        private void CleanupFile()
        {
            try
            {
                if (File.Exists(_settingsFilePath))
                    File.Delete(_settingsFilePath);
                if (File.Exists(_settingsFilePath + ".tmp"))
                    File.Delete(_settingsFilePath + ".tmp");
            }
            catch { }
        }

        [Fact]
        public void Load_WhenConfigFileDoesNotExist_ShouldReturnDefaultValues()
        {
            // Arrange
            CleanupFile();

            // Reset private static cached config via reflection to test cold load
            var cacheField = typeof(PeriodConfig).GetField("_cachedConfig", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            cacheField?.SetValue(null, null);

            // Act
            var config = PeriodConfig.Load();

            // Assert
            config.Should().NotBeNull();
            config.Periodo1.Should().Be("Enero - Junio");
            config.Periodo2.Should().Be("Julio - Diciembre");
            config.PeriodoExtra.Should().Be("");
        }

        [Fact]
        public void SaveAndLoad_ShouldPersistAndRetrieveConfigCorrectly()
        {
            // Arrange
            var configToSave = new PeriodConfig
            {
                Periodo1 = "Febrero - Julio",
                Periodo2 = "Agosto - Enero",
                PeriodoExtra = "Verano 2026, Intersemestral"
            };

            // Act
            configToSave.Save();
            var loaded = PeriodConfig.Load();

            // Assert
            loaded.Periodo1.Should().Be("Febrero - Julio");
            loaded.Periodo2.Should().Be("Agosto - Enero");
            loaded.PeriodoExtra.Should().Be("Verano 2026, Intersemestral");
            File.Exists(_settingsFilePath).Should().BeTrue();
            File.Exists(_settingsFilePath + ".tmp").Should().BeFalse();
        }

        [Fact]
        public void Save_PerformsAtomicWrite_TargetFileContainsValidJson()
        {
            // Arrange
            var config = new PeriodConfig
            {
                Periodo1 = "Trimestre 1",
                Periodo2 = "Trimestre 2",
                PeriodoExtra = "Trimestre Extra"
            };

            // Act
            config.Save();

            // Assert
            string jsonContent = File.ReadAllText(_settingsFilePath);
            jsonContent.Should().Contain("Trimestre 1");
            jsonContent.Should().Contain("Trimestre 2");
            jsonContent.Should().Contain("Trimestre Extra");
            File.Exists(_settingsFilePath + ".tmp").Should().BeFalse("Atomic rename must remove the temporary file");
        }

        [Fact]
        public async Task SaveAndLoad_ConcurrentAccess_IsThreadSafe()
        {
            // Arrange
            var tasks = new List<Task>();
            int iterations = 20;

            // Act: Run multiple parallel threads saving and reading PeriodConfig
            for (int i = 0; i < iterations; i++)
            {
                int threadId = i;
                tasks.Add(Task.Run(() =>
                {
                    var cfg = new PeriodConfig
                    {
                        Periodo1 = $"Periodo1_Thread_{threadId}",
                        Periodo2 = $"Periodo2_Thread_{threadId}",
                        PeriodoExtra = $"Extra_{threadId}"
                    };
                    cfg.Save();
                    var loaded = PeriodConfig.Load();
                    loaded.Should().NotBeNull();
                    loaded.Periodo1.Should().StartWith("Periodo1_Thread_");
                }));
            }

            // Assert
            Func<Task> act = async () => await Task.WhenAll(tasks);
            await act.Should().NotThrowAsync("Concurrent access must be thread-safe under FileLock");
        }

        [Fact]
        public void GetOpciones_WithWhitespaceAndDuplicates_ReturnsCleanDistinctList()
        {
            // Arrange
            var config = new PeriodConfig
            {
                Periodo1 = "  Enero - Junio  ",
                Periodo2 = " Julio - Diciembre ",
                PeriodoExtra = " Verano , Enero - Junio ,  , Invierno , Julio - Diciembre "
            };

            // Act
            var opciones = config.GetOpciones();

            // Assert
            opciones.Should().HaveCount(4);
            opciones.Should().ContainInOrder("Enero - Junio", "Julio - Diciembre", "Verano", "Invierno");
        }

        [Fact]
        public void GetOpciones_WhenExtraIsEmptyOrWhitespace_ReturnsOnlyMainPeriods()
        {
            // Arrange
            var config = new PeriodConfig
            {
                Periodo1 = "Enero - Junio",
                Periodo2 = "Julio - Diciembre",
                PeriodoExtra = "   ,   ,   "
            };

            // Act
            var opciones = config.GetOpciones();

            // Assert
            opciones.Should().HaveCount(2);
            opciones.Should().Equal("Enero - Junio", "Julio - Diciembre");
        }

        [Fact]
        public async Task UpdateNames_WhenMainPeriodsEmpty_ReturnsRedirectWithErrorMessage()
        {
            // Arrange
            using var context = TestHelpers.CreateInMemoryContext();
            var periodService = new AcademicPeriodService(context, NullLogger<AcademicPeriodService>.Instance);
            var controller = new AcademicPeriodsController(context, periodService)
            {
                TempData = TestHelpers.CreateTempData()
            };

            // Act
            var result = await controller.UpdateNames("", "Julio - Diciembre", null);

            // Assert
            var redirect = result as RedirectToActionResult;
            redirect.Should().NotBeNull();
            redirect!.ActionName.Should().Be(nameof(AcademicPeriodsController.Index));
            controller.TempData["Error"].Should().Be("Los nombres de los dos periodos principales son obligatorios.");
        }

        [Fact]
        public async Task UpdateNames_WhenValid_RenamesExistingPeriodsInDatabase()
        {
            // Arrange
            using var context = TestHelpers.CreateInMemoryContext();
            
            // Set initial config
            var initialConfig = new PeriodConfig
            {
                Periodo1 = "Enero - Junio",
                Periodo2 = "Julio - Diciembre",
                PeriodoExtra = ""
            };
            initialConfig.Save();

            // Seed DB periods
            context.AcademicPeriods.AddRange(
                new AcademicPeriod { Id = 1, Name = "Enero - Junio 2026", IsActive = true },
                new AcademicPeriod { Id = 2, Name = "Julio - Diciembre 2026", IsActive = false },
                new AcademicPeriod { Id = 3, Name = "Verano 2026", IsActive = false }
            );
            await context.SaveChangesAsync();

            var periodService = new AcademicPeriodService(context, NullLogger<AcademicPeriodService>.Instance);
            var controller = new AcademicPeriodsController(context, periodService)
            {
                TempData = TestHelpers.CreateTempData()
            };

            // Act: Change "Julio - Diciembre" to "Agosto - Diciembre"
            var result = await controller.UpdateNames("Enero - Junio", "Agosto - Diciembre", "Verano");

            // Assert
            var redirect = result as RedirectToActionResult;
            redirect.Should().NotBeNull();
            redirect!.ActionName.Should().Be(nameof(AcademicPeriodsController.Index));

            var p1 = await context.AcademicPeriods.FindAsync(1);
            var p2 = await context.AcademicPeriods.FindAsync(2);
            var p3 = await context.AcademicPeriods.FindAsync(3);

            p1!.Name.Should().Be("Enero - Junio 2026", "Periodo1 prefix did not change");
            p2!.Name.Should().Be("Agosto - Diciembre 2026", "Periodo2 prefix was updated from Julio - Diciembre");
            p3!.Name.Should().Be("Verano 2026", "Unrelated period was unaffected");
            controller.TempData["Success"].Should().NotBeNull();
        }

        [Fact]
        public void CutoffDate_ModelProperties_ValidatesCorrectRelationshipsAndDefaults()
        {
            // Arrange & Act
            var now = DateTime.Now;
            var cutoff = new CutoffDate
            {
                Id = 10,
                Name = "Primer Seguimiento",
                StartDate = now,
                DueDate = now.AddDays(15),
                PhaseType = "Seguimiento1",
                AcademicPeriodId = 1,
                DepartamentoId = 2
            };

            // Assert
            cutoff.Id.Should().Be(10);
            cutoff.Name.Should().Be("Primer Seguimiento");
            cutoff.PhaseType.Should().Be("Seguimiento1");
            cutoff.StartDate.Should().Be(now);
            cutoff.DueDate.Should().BeAfter(cutoff.StartDate);
            cutoff.AcademicPeriodId.Should().Be(1);
            cutoff.DepartamentoId.Should().Be(2);
        }
    }
}
