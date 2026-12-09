using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIARAWEB.Controllers;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Tests.Helpers;
using Xunit;

namespace SIARAWEB.Tests
{
    public class AcademicTrackingValidationTests
    {
        private async Task<(ApplicationDbContext Context, DocumentTask Task, Subject Subject, ApplicationUser Teacher)> SetupEnvironmentAsync(
            string phaseType = "Seguimiento1",
            bool isActive = true)
        {
            var context = TestHelpers.CreateInMemoryContext();

            var depto = new Departamento { Id = 1, Name = "Sistemas Computacionales" };
            var period = new AcademicPeriod { Id = 1, Name = "Enero - Junio 2026", IsActive = true };
            var subject = new Subject { Id = 1, Name = "Estructura de Datos", DepartamentoId = 1 };
            var teacher = new ApplicationUser { Id = "docente-1", FullName = "Profesor Prueba", DepartamentoId = 1, UserName = "docente1" };

            var task = new DocumentTask
            {
                Id = 1,
                Title = "Primer Seguimiento Departamental",
                AcademicPeriodId = 1,
                DepartamentoId = 1,
                PhaseType = phaseType,
                DueDate = DateTime.Now.AddDays(7),
                IsActive = isActive
            };

            var assignment = new DocenteAsignatura
            {
                SubjectId = 1,
                DocenteId = "docente-1",
                AcademicPeriodId = 1,
                Group = "A",
                Turno = "Matutino"
            };

            context.Departamentos.Add(depto);
            context.AcademicPeriods.Add(period);
            context.Subjects.Add(subject);
            context.Users.Add(teacher);
            context.DocumentTasks.Add(task);
            context.DocenteAsignaturas.Add(assignment);
            await context.SaveChangesAsync();

            return (context, task, subject, teacher);
        }

        private AcademicTrackingsController CreateController(ApplicationDbContext context, ApplicationUser user, string role = "Docente")
        {
            var userManagerMock = TestHelpers.CreateMockUserManager(
                new List<ApplicationUser> { user },
                new Dictionary<string, List<string>> { { user.Id, new List<string> { role } } });

            var controller = new AcademicTrackingsController(context, userManagerMock.Object)
            {
                ControllerContext = TestHelpers.CreateControllerContext(
                    TestHelpers.CreateClaimsPrincipal(user.Id, user.UserName ?? "user", new[] { role }, user.DepartamentoId)),
                TempData = TestHelpers.CreateTempData()
            };

            return controller;
        }

        [Fact]
        public async Task Capture_UnitNumberZeroOrNegative_AddsModelStateError()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 0, // Invalido
                    TotalStudents = 30,
                    ApprovedStudents = 25,
                    FailedStudents = 5
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.UnitNumber)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.UnitNumber)]!.Errors[0].ErrorMessage
                    .Should().Be("El número de unidad/tema debe ser mayor a cero.");
            }
        }

        [Theory]
        [InlineData(0, 0, 0, 0)]
        [InlineData(-5, 10, 5, 0)]
        [InlineData(30, -1, 5, 0)]
        [InlineData(30, 25, -2, 0)]
        [InlineData(30, 25, 5, -1)]
        public async Task Capture_NonPositiveTotalOrNegativeQuantities_AddsModelStateError(int total, int approved, int failed, int dropped)
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = total,
                    ApprovedStudents = approved,
                    FailedStudents = failed,
                    DroppedStudents = dropped
                };

                // Act
                await controller.Capture(tracking);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.TotalStudents)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.TotalStudents)]!.Errors[0].ErrorMessage
                    .Should().Be("El total de alumnos debe ser mayor a cero y las cantidades no pueden ser negativas.");
            }
        }

        [Fact]
        public async Task Capture_ApprovedPlusFailedNotEqualToTotal_AddsModelStateError()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 30,
                    ApprovedStudents = 20,
                    FailedStudents = 5 // 20 + 5 = 25 != 30
                };

                // Act
                await controller.Capture(tracking);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.ApprovedStudents)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.ApprovedStudents)]!.Errors[0].ErrorMessage
                    .Should().Be("La suma de alumnos aprobados y reprobados debe ser igual al total de alumnos evaluados.");
            }
        }

        [Fact]
        public async Task Capture_DroppedStudentsExceedTotal_AddsModelStateError()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 25,
                    ApprovedStudents = 20,
                    FailedStudents = 5,
                    DroppedStudents = 26 // Supera al total
                };

                // Act
                await controller.Capture(tracking);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.DroppedStudents)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.DroppedStudents)]!.Errors[0].ErrorMessage
                    .Should().Be("La cantidad de alumnos dados de baja/deserción no puede superar al total de alumnos.");
            }
        }

        [Fact]
        public async Task Capture_ValidInput_CalculatesPercentagesAccurately()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 40,
                    ApprovedStudents = 30,
                    FailedStudents = 10,
                    DroppedStudents = 4
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                tracking.ApprovalPercentage.Should().Be(75.00m);
                tracking.FailurePercentage.Should().Be(25.00m);
                tracking.DropoutPercentage.Should().Be(10.00m);

                var saved = await context.AcademicTrackings.FirstOrDefaultAsync(t => t.SubjectId == subject.Id && t.UnitNumber == 1);
                saved.Should().NotBeNull();
                saved!.ApprovalPercentage.Should().Be(75.00m);
                saved.FailurePercentage.Should().Be(25.00m);
                saved.DropoutPercentage.Should().Be(10.00m);
                saved.ApprovalStatus.Should().Be("Pendiente");
            }
        }

        [Fact]
        public async Task Capture_FailurePercentageGreaterThanOrEqualTo40_WithoutObservations_RejectsWithRequiredError()
        {
            // Arrange: 16 failed out of 40 = exactly 40.00%
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 40,
                    ApprovedStudents = 24,
                    FailedStudents = 16, // 40%
                    Observations = "" // Falta accion correctiva obligatoria
                };

                // Act
                await controller.Capture(tracking);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.Observations)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.Observations)]!.Errors[0].ErrorMessage
                    .Should().Be("La acción correctiva es obligatoria cuando el índice de reprobación es igual o superior al 40%.");
            }
        }

        [Fact]
        public async Task Capture_FailurePercentageGreaterThanOrEqualTo40_WithObservations_Succeeds()
        {
            // Arrange: 20 failed out of 40 = 50%
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 40,
                    ApprovedStudents = 20,
                    FailedStudents = 20,
                    Observations = "Se implementará asesoría de reforzamiento los viernes."
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                controller.ModelState.IsValid.Should().BeTrue();
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(AcademicTrackingsController.Capture));

                var saved = await context.AcademicTrackings.FirstOrDefaultAsync(t => t.SubjectId == subject.Id && t.UnitNumber == 1);
                saved.Should().NotBeNull();
                saved!.FailurePercentage.Should().Be(50.00m);
                saved.Observations.Should().Be("Se implementará asesoría de reforzamiento los viernes.");
            }
        }

        [Fact]
        public async Task Capture_FailurePercentageBelow40_WithoutObservations_Succeeds()
        {
            // Arrange: 15 failed out of 40 = 37.50% (< 40%)
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 40,
                    ApprovedStudents = 25,
                    FailedStudents = 15,
                    Observations = null // No obligatorio cuando < 40%
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                controller.ModelState.IsValid.Should().BeTrue();
                var saved = await context.AcademicTrackings.FirstOrDefaultAsync(t => t.SubjectId == subject.Id && t.UnitNumber == 1);
                saved.Should().NotBeNull();
                saved!.FailurePercentage.Should().Be(37.50m);
            }
        }

        [Fact]
        public async Task Capture_WhenUnitAlreadyApprovedByJefatura_BlocksOverwrite()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                // Seed an existing approved tracking
                context.AcademicTrackings.Add(new AcademicTracking
                {
                    Id = 5,
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 2,
                    TotalStudents = 30,
                    ApprovedStudents = 28,
                    FailedStudents = 2,
                    ApprovalStatus = "Aprobado",
                    Feedback = "Excelente rendimiento"
                });
                await context.SaveChangesAsync();

                var controller = CreateController(context, teacher);
                var trackingUpdateAttempt = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 2,
                    TotalStudents = 30,
                    ApprovedStudents = 20,
                    FailedStudents = 10
                };

                // Act
                await controller.Capture(trackingUpdateAttempt);

                // Assert
                controller.ModelState.ContainsKey(nameof(AcademicTracking.UnitNumber)).Should().BeTrue();
                controller.ModelState[nameof(AcademicTracking.UnitNumber)]!.Errors[0].ErrorMessage
                    .Should().Be("El Tema 2 ya fue aprobado por Jefatura y no puede sobrescribirse.");

                var stored = await context.AcademicTrackings.FindAsync(5);
                stored!.ApprovedStudents.Should().Be(28, "Approved tracking metrics must remain immutable");
                stored.ApprovalStatus.Should().Be("Aprobado");
            }
        }

        [Fact]
        public async Task Capture_WhenUnitExistsAndIsPending_UpdatesMetricsAndResetsFeedback()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                context.AcademicTrackings.Add(new AcademicTracking
                {
                    Id = 5,
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 30,
                    ApprovedStudents = 20,
                    FailedStudents = 10,
                    ApprovalStatus = "Pendiente",
                    Feedback = "Revisar inconsistencias previas"
                });
                await context.SaveChangesAsync();

                var controller = CreateController(context, teacher);
                var updatedTracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 30,
                    ApprovedStudents = 28,
                    FailedStudents = 2,
                    DroppedStudents = 1
                };

                // Act
                await controller.Capture(updatedTracking);

                // Assert
                var stored = await context.AcademicTrackings.FindAsync(5);
                stored!.ApprovedStudents.Should().Be(28);
                stored.FailedStudents.Should().Be(2);
                stored.ApprovalStatus.Should().Be("Pendiente");
                stored.Feedback.Should().BeNull("Feedback must be reset on correction submission");
            }
        }

        [Fact]
        public async Task Capture_WhenTaskIsInactive_ReturnsErrorRedirect()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync(isActive: false);
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 30,
                    ApprovedStudents = 25,
                    FailedStudents = 5
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Esta tarea se encuentra cerrada y no admite nuevas capturas.");
            }
        }

        [Fact]
        public async Task Capture_SequentialRule_Seguimiento2WithoutSeguimiento1_BlocksDelivery()
        {
            // Arrange
            var (context, task2, subject, teacher) = await SetupEnvironmentAsync(phaseType: "Seguimiento2");
            using (context)
            {
                var controller = CreateController(context, teacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task2.Id,
                    UnitNumber = 3,
                    TotalStudents = 30,
                    ApprovedStudents = 25,
                    FailedStudents = 5
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be("DocenteTasks");
                redirect.ControllerName.Should().Be("DocumentTasks");
                controller.TempData["Error"]?.ToString().Should().Contain("Entrega secuencial bloqueada");
            }
        }

        [Fact]
        public async Task Capture_UserNotAssignedToSubject_ReturnsForbid()
        {
            // Arrange
            var (context, task, subject, _) = await SetupEnvironmentAsync();
            using (context)
            {
                var unauthorizedTeacher = new ApplicationUser
                {
                    Id = "docente-externo",
                    FullName = "Docente No Asignado",
                    DepartamentoId = 99,
                    UserName = "docente_externo"
                };
                context.Users.Add(unauthorizedTeacher);
                await context.SaveChangesAsync();

                var controller = CreateController(context, unauthorizedTeacher);
                var tracking = new AcademicTracking
                {
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    UnitNumber = 1,
                    TotalStudents = 30,
                    ApprovedStudents = 25,
                    FailedStudents = 5
                };

                // Act
                var result = await controller.Capture(tracking);

                // Assert
                result.Should().BeOfType<ForbidResult>();
            }
        }
    }
}
