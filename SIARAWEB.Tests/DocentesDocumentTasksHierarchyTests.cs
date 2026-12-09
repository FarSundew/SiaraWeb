using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SIARAWEB.Controllers;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Services;
using SIARAWEB.Tests.Helpers;
using Xunit;

namespace SIARAWEB.Tests
{
    public class DocentesDocumentTasksHierarchyTests
    {
        private async Task<(ApplicationDbContext Context, ApplicationUser TitularHead, ApplicationUser AuxiliaryTeacher, ApplicationUser OtherDeptoTeacher, ApplicationUser AdminUser)> SetupHierarchyAsync()
        {
            var context = TestHelpers.CreateInMemoryContext();

            var depto1 = new Departamento { Id = 1, Name = "Sistemas Computacionales", HeadOfDepartmentId = "jefe-titular-1" };
            var depto2 = new Departamento { Id = 2, Name = "Industrial", HeadOfDepartmentId = "jefe-titular-2" };

            var titularHead = new ApplicationUser
            {
                Id = "jefe-titular-1",
                FullName = "Ing. Jefe Titular",
                UserName = "jefetitular",
                DepartamentoId = 1
            };

            var auxiliaryTeacher = new ApplicationUser
            {
                Id = "docente-aux-1",
                FullName = "Prof. Juan Pérez",
                UserName = "juanperez",
                DepartamentoId = 1
            };

            var otherDeptoTeacher = new ApplicationUser
            {
                Id = "docente-industrial-1",
                FullName = "Prof. Ana Gómez",
                UserName = "anagomez",
                DepartamentoId = 2
            };

            var adminUser = new ApplicationUser
            {
                Id = "admin-user-1",
                FullName = "Administrador General",
                UserName = "admin",
                DepartamentoId = 1
            };

            context.Departamentos.AddRange(depto1, depto2);
            context.Users.AddRange(titularHead, auxiliaryTeacher, otherDeptoTeacher, adminUser);
            await context.SaveChangesAsync();

            return (context, titularHead, auxiliaryTeacher, otherDeptoTeacher, adminUser);
        }

        private DocentesController CreateDocentesController(
            ApplicationDbContext context,
            ApplicationUser executorUser,
            List<ApplicationUser> allUsers,
            Dictionary<string, List<string>> userRoles,
            string executorRole = "JefeCarrera")
        {
            var userManagerMock = TestHelpers.CreateMockUserManager(allUsers, userRoles);
            var periodService = new AcademicPeriodService(context, NullLogger<AcademicPeriodService>.Instance);

            var controller = new DocentesController(context, userManagerMock.Object, periodService)
            {
                ControllerContext = TestHelpers.CreateControllerContext(
                    TestHelpers.CreateClaimsPrincipal(executorUser.Id, executorUser.UserName ?? "user", new[] { executorRole }, executorUser.DepartamentoId)),
                TempData = TestHelpers.CreateTempData()
            };

            return controller;
        }

        [Fact]
        public async Task ToggleReviewerRole_SelfModification_BlocksWithDeniedError()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { titularHead.Id, new List<string> { "JefeCarrera", "Docente" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Titular attempts to commission himself
                var result = await controller.ToggleReviewerRole(titularHead.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(DocentesController.Index));
                controller.TempData["Error"].Should().Be("Operación denegada: No puedes modificar tus propios permisos jerárquicos.");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_TargetIsTitularHead_BlocksRevokingTitularFaculties()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { admin.Id, new List<string> { "Administrador" } },
                { titularHead.Id, new List<string> { "JefeCarrera", "Docente" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, admin, allUsers, roles, executorRole: "Administrador");

                // Act: Admin attempts to alter titular head
                var result = await controller.ToggleReviewerRole(titularHead.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Operación denegada: No se pueden revocar ni alterar las facultades del Jefe de Carrera Titular.");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_ExecutorNotTitularNorAdmin_BlocksExecution()
        {
            // Arrange: Auxiliary teacher attempts to commission another teacher
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var candidateTeacher = new ApplicationUser { Id = "docente-candidato", FullName = "Candidato", DepartamentoId = 1 };
            context.Users.Add(candidateTeacher);
            await context.SaveChangesAsync();

            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin, candidateTeacher };
            var roles = new Dictionary<string, List<string>>
            {
                { auxiliaryTeacher.Id, new List<string> { "JefeCarrera", "Docente" } },
                { candidateTeacher.Id, new List<string> { "Docente" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, auxiliaryTeacher, allUsers, roles);

                // Act
                var result = await controller.ToggleReviewerRole(candidateTeacher.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Operación denegada: Solo el Jefe de Carrera Titular puede otorgar o revocar comisiones de revisión auxiliar.");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_TargetIsAdministratorOrJefeGeneral_BlocksAlteration()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { titularHead.Id, new List<string> { "JefeCarrera" } },
                { admin.Id, new List<string> { "Administrador" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Titular attempts to change admin's role
                var result = await controller.ToggleReviewerRole(admin.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Operación denegada: No es posible alterar los privilegios de un Administrador o Jefe General.");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_TargetFromOtherDepartment_BlocksCommissioningForeignTeacher()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { titularHead.Id, new List<string> { "JefeCarrera" } },
                { otherTeacher.Id, new List<string> { "Docente" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Titular of Dept 1 attempts to commission teacher from Dept 2
                var result = await controller.ToggleReviewerRole(otherTeacher.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Operación denegada: No puedes otorgar permisos de revisor auxiliar a un docente adscrito a otra carrera.");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_ValidCandidate_GrantsAuxiliaryRoleAndPreservesBaseDocenteRole()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { titularHead.Id, new List<string> { "JefeCarrera", "Docente" } },
                { auxiliaryTeacher.Id, new List<string> { "Docente" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act
                var result = await controller.ToggleReviewerRole(auxiliaryTeacher.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                roles[auxiliaryTeacher.Id].Should().Contain("JefeCarrera");
                roles[auxiliaryTeacher.Id].Should().Contain("Docente");
                controller.TempData["Success"]?.ToString().Should().Contain("fue comisionado como revisor auxiliar de la academia");
            }
        }

        [Fact]
        public async Task ToggleReviewerRole_AlreadyCommissioned_RevokesAuxiliaryRoleAndGuaranteesBaseDocenteRole()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, otherTeacher, admin) = await SetupHierarchyAsync();
            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher, otherTeacher, admin };
            var roles = new Dictionary<string, List<string>>
            {
                { titularHead.Id, new List<string> { "JefeCarrera", "Docente" } },
                { auxiliaryTeacher.Id, new List<string> { "Docente", "JefeCarrera" } }
            };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Revoke commission
                var result = await controller.ToggleReviewerRole(auxiliaryTeacher.Id);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                roles[auxiliaryTeacher.Id].Should().NotContain("JefeCarrera");
                roles[auxiliaryTeacher.Id].Should().Contain("Docente", "Docente base role must never be stripped");
                controller.TempData["Success"]?.ToString().Should().Contain("Se retiraron los permisos de revisión auxiliar");
            }
        }

        [Fact]
        public async Task AssignTeacher_AutomaticAcademicPeriodCalculation_FirstSemester_CalculatesDatesAndCreatesPeriod()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, _, _) = await SetupHierarchyAsync();
            var subject = new Subject { Id = 10, Name = "Cálculo Integral", DepartamentoId = 1, Semestre = 2 };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher };
            var roles = new Dictionary<string, List<string>> { { titularHead.Id, new List<string> { "JefeCarrera" } } };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Assign with automatic period calculation for Enero - Junio 2027
                var result = await controller.AssignTeacher(
                    subjectId: 10,
                    academicPeriodId: null,
                    semestre: "  Enero - Junio  ",
                    anio: 2027,
                    docenteId: auxiliaryTeacher.Id,
                    group: " b ",
                    turno: " Vespertino ");

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();

                var period = await context.AcademicPeriods.FirstOrDefaultAsync(p => p.Name == "Enero - Junio 2027");
                period.Should().NotBeNull();
                period!.StartDate.Should().Be(new DateTime(2027, 1, 1));
                period.EndDate.Should().Be(new DateTime(2027, 6, 30));
                // In year 2027, a future period is not active today (2026)
                period.IsActive.Should().BeFalse();

                var assignment = await context.DocenteAsignaturas.FirstOrDefaultAsync(da =>
                    da.SubjectId == 10 && da.DocenteId == auxiliaryTeacher.Id && da.AcademicPeriodId == period.Id);
                assignment.Should().NotBeNull();
                assignment!.Group.Should().Be("b", "Group must be trimmed");
                assignment.Turno.Should().Be("Vespertino", "Turno must be trimmed");
            }
        }

        [Fact]
        public async Task AssignTeacher_AutomaticAcademicPeriodCalculation_SecondSemester_CalculatesDatesAndPreventsDuplicates()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, _, _) = await SetupHierarchyAsync();
            var subject = new Subject { Id = 20, Name = "Física General", DepartamentoId = 1, Semestre = 3 };
            context.Subjects.Add(subject);
            await context.SaveChangesAsync();

            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher };
            var roles = new Dictionary<string, List<string>> { { titularHead.Id, new List<string> { "JefeCarrera" } } };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act 1: First assignment creates Agosto - Diciembre 2027
                await controller.AssignTeacher(20, null, "Agosto - Diciembre", 2027, auxiliaryTeacher.Id, "A", "Matutino");

                var period1 = await context.AcademicPeriods.FirstOrDefaultAsync(p => p.Name == "Agosto - Diciembre 2027");
                period1.Should().NotBeNull();
                period1!.StartDate.Should().Be(new DateTime(2027, 8, 1));
                period1.EndDate.Should().Be(new DateTime(2027, 12, 31));

                // Act 2: Second assignment in the same semester reuses existing period without creating duplicate
                await controller.AssignTeacher(20, null, "Agosto - Diciembre", 2027, auxiliaryTeacher.Id, "B", "Vespertino");

                var matchingPeriods = await context.AcademicPeriods.Where(p => p.Name == "Agosto - Diciembre 2027").ToListAsync();
                matchingPeriods.Should().HaveCount(1, "Academic periods must not be duplicated when matching existing name");
            }
        }

        [Fact]
        public async Task AssignTeacher_DuplicateGroupAndTurno_BlocksDuplicateAssignment()
        {
            // Arrange
            var (context, titularHead, auxiliaryTeacher, _, _) = await SetupHierarchyAsync();
            var subject = new Subject { Id = 30, Name = "Química", DepartamentoId = 1, Semestre = 1 };
            var period = new AcademicPeriod { Id = 5, Name = "Enero - Junio 2026", IsActive = true };
            context.Subjects.Add(subject);
            context.AcademicPeriods.Add(period);

            var existingAssignment = new DocenteAsignatura
            {
                SubjectId = 30,
                AcademicPeriodId = 5,
                DocenteId = "otro-docente",
                Group = "A",
                Turno = "MATUTINO"
            };
            context.DocenteAsignaturas.Add(existingAssignment);
            await context.SaveChangesAsync();

            var allUsers = new List<ApplicationUser> { titularHead, auxiliaryTeacher };
            var roles = new Dictionary<string, List<string>> { { titularHead.Id, new List<string> { "JefeCarrera" } } };

            using (context)
            {
                var controller = CreateDocentesController(context, titularHead, allUsers, roles);

                // Act: Attempt to assign same Group A and Turno Matutino to auxiliary teacher
                var result = await controller.AssignTeacher(30, 5, null, null, auxiliaryTeacher.Id, "A", "Matutino");

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"]?.ToString().Should().Contain("ya tiene un docente asignado en este mismo periodo");
            }
        }
    }
}
