using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SIARAWEB.Controllers;
using SIARAWEB.Data;
using SIARAWEB.Models;
using SIARAWEB.Tests.Helpers;
using Xunit;

namespace SIARAWEB.Tests
{
    public class DocumentsControllerTests : IDisposable
    {
        private readonly string _testUploadsDirectory;

        public DocumentsControllerTests()
        {
            _testUploadsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "uploads", "documentos");
            if (!Directory.Exists(_testUploadsDirectory))
            {
                Directory.CreateDirectory(_testUploadsDirectory);
            }
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(_testUploadsDirectory))
                {
                    var files = Directory.GetFiles(_testUploadsDirectory);
                    foreach (var file in files)
                    {
                        File.Delete(file);
                    }
                }
            }
            catch { }
        }

        private async Task<(ApplicationDbContext Context, DocumentTask Task, Subject Subject, ApplicationUser Teacher)> SetupEnvironmentAsync(
            string phaseType = "Inicial",
            DateTime? dueDate = null)
        {
            var context = TestHelpers.CreateInMemoryContext();

            var depto = new Departamento { Id = 1, Name = "Ingeniería en Sistemas" };
            var period = new AcademicPeriod { Id = 1, Name = "Enero - Junio 2026", IsActive = true };
            var subject = new Subject { Id = 1, Name = "Programación Web", DepartamentoId = 1 };
            var teacher = new ApplicationUser { Id = "docente-web", FullName = "Profesor Web", DepartamentoId = 1, UserName = "profeweb" };

            var task = new DocumentTask
            {
                Id = 1,
                Title = "Entrega Inicial",
                AcademicPeriodId = 1,
                DepartamentoId = 1,
                PhaseType = phaseType,
                DueDate = dueDate ?? DateTime.Now.AddDays(5),
                IsActive = true
            };

            var assignment = new DocenteAsignatura
            {
                SubjectId = 1,
                DocenteId = "docente-web",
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

        private DocumentsController CreateController(ApplicationDbContext context, ApplicationUser user, string role = "Docente")
        {
            var userManagerMock = TestHelpers.CreateMockUserManager(
                new List<ApplicationUser> { user },
                new Dictionary<string, List<string>> { { user.Id, new List<string> { role } } });

            var loggerMock = new Mock<ILogger<DocumentsController>>();

            var controller = new DocumentsController(context, userManagerMock.Object, loggerMock.Object)
            {
                ControllerContext = TestHelpers.CreateControllerContext(
                    TestHelpers.CreateClaimsPrincipal(user.Id, user.UserName ?? "user", new[] { role }, user.DepartamentoId)),
                TempData = TestHelpers.CreateTempData()
            };

            return controller;
        }

        private byte[] CreateValidPdfBytes()
        {
            // PDF Magic Header %PDF- followed by dummy content
            var header = Encoding.ASCII.GetBytes("%PDF-1.4\n%âãÏÓ\n1 0 obj\n<<>>\nendobj\ntrailer\n<<>>\n%%EOF");
            return header;
        }

        [Theory]
        [InlineData(0, "Instrumentación Didáctica")]
        [InlineData(1, "")]
        [InlineData(1, "   ")]
        public async Task UploadTaskDocument_InvalidTaskIdOrEmptyDocType_RedirectsWithCriticalError(int taskId, string docType)
        {
            // Arrange
            var (context, _, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, taskId, docType, null);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(DocumentsController.Upload));
                controller.TempData["Error"].Should().Be("Error crítico: Datos de fase o tipo de documento inválidos.");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_WhenMarkedAsNotApplicable_CreatesNaDocumentWithApprovedStatus()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Prácticas de Laboratorio", file: null, isNotApplicable: true);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(DocumentsController.Upload));

                var doc = await context.Documents.FirstOrDefaultAsync(d => d.SubjectId == subject.Id && d.DocumentType == "Prácticas de Laboratorio");
                doc.Should().NotBeNull();
                doc!.FilePath.Should().Be("N/A");
                doc.Status.Should().Be("NoAplica");
                doc.ApprovalStatus.Should().Be("Aprobado");
                doc.IsOnTime.Should().BeTrue();
                controller.TempData["Success"].Should().Be("El documento 'Prácticas de Laboratorio' fue marcado como No Aplica.");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_WhenFileNullOrEmpty_RedirectsWithErrorMessage()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var emptyFile = TestHelpers.CreateMockFormFile("empty.pdf", Array.Empty<byte>());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", emptyFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Por favor, selecciona un archivo PDF válido.");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_WhenFileExceeds15MB_RedirectsWithSizeLimitError()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                
                // Create a mock file exceeding 15 MB (15 * 1024 * 1024 + 1 bytes)
                long oversizedBytes = (15 * 1024 * 1024) + 1;
                var oversizedMock = new Mock<Microsoft.AspNetCore.Http.IFormFile>();
                oversizedMock.Setup(f => f.Length).Returns(oversizedBytes);
                oversizedMock.Setup(f => f.FileName).Returns("heavy_file.pdf");

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", oversizedMock.Object);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("El archivo excede el tamaño máximo permitido de 15 MB.");
            }
        }

        [Theory]
        [InlineData("malicious_script.exe")]
        [InlineData("document.docx")]
        [InlineData("image.png")]
        [InlineData("data.zip")]
        [InlineData("file_without_extension")]
        public async Task UploadTaskDocument_InvalidExtension_RejectsWithPdfOnlyError(string filename)
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                var file = TestHelpers.CreateMockFormFile(filename, Encoding.UTF8.GetBytes("Contenido que no es pdf"));

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", file);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("Solo se admiten documentos en formato PDF (.pdf).");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_InvalidMagicBytes_RejectsSpoofedPdf()
        {
            // Arrange: File has .pdf extension but binary content starts with "MZ" (Windows Executable header)
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                byte[] spoofedBytes = new byte[] { 0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00 };
                var spoofedFile = TestHelpers.CreateMockFormFile("fake.pdf", spoofedBytes);

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", spoofedFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("El archivo seleccionado no es un documento PDF válido.");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_HeaderLessThan5Bytes_RejectsTruncatedFile()
        {
            // Arrange: File has only 3 bytes
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);
                byte[] shortBytes = new byte[] { 0x25, 0x50, 0x44 }; // Truncated
                var shortFile = TestHelpers.CreateMockFormFile("tiny.pdf", shortBytes);

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", shortFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().Be("El archivo seleccionado no es un documento PDF válido.");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_ValidPdfOnTime_UploadsSuccessfullyAndSetsStatusEnTiempo()
        {
            // Arrange: Due date is in future (on time)
            var (context, task, subject, teacher) = await SetupEnvironmentAsync(dueDate: DateTime.Now.AddDays(3));
            using (context)
            {
                var controller = CreateController(context, teacher);
                var validFile = TestHelpers.CreateMockFormFile("instrumentacion.PDF", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", validFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(DocumentsController.Upload));

                var doc = await context.Documents.FirstOrDefaultAsync(d => d.SubjectId == subject.Id && d.DocumentType == "Instrumentación Didáctica");
                doc.Should().NotBeNull();
                doc!.IsOnTime.Should().BeTrue();
                doc.Status.Should().Be("EnTiempo");
                doc.ApprovalStatus.Should().Be("Pendiente");
                doc.FilePath.Should().StartWith("/uploads/documentos/");
                doc.FilePath.Should().EndWith(".pdf");
                controller.TempData["Success"].ToString().Should().Contain("subido a tiempo con éxito");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_ValidPdfOverdue_UploadsSuccessfullyAndSetsStatusAtrasado()
        {
            // Arrange: Due date was yesterday (overdue)
            var (context, task, subject, teacher) = await SetupEnvironmentAsync(dueDate: DateTime.Now.AddDays(-1));
            using (context)
            {
                var controller = CreateController(context, teacher);
                var validFile = TestHelpers.CreateMockFormFile("evaluacion.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Evaluación Diagnóstica", validFile);

                // Assert
                var doc = await context.Documents.FirstOrDefaultAsync(d => d.SubjectId == subject.Id && d.DocumentType == "Evaluación Diagnóstica");
                doc.Should().NotBeNull();
                doc!.IsOnTime.Should().BeFalse();
                doc.Status.Should().Be("Atrasado");
                doc.ApprovalStatus.Should().Be("Pendiente");
                controller.TempData["Success"].ToString().Should().Contain("subido con retraso");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_ExistingDocument_UpdatesPathAndResetsFeedbackAndApprovalStatus()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                // Seed existing document rejected with feedback
                context.Documents.Add(new Document
                {
                    Id = 50,
                    SubjectId = subject.Id,
                    DocumentTaskId = task.Id,
                    DocumentType = "Instrumentación Didáctica",
                    FilePath = "/uploads/documentos/old_guid.pdf",
                    UploadedAt = DateTime.Now.AddDays(-2),
                    Status = "EnTiempo",
                    ApprovalStatus = "Rechazado",
                    Feedback = "Corregir formato institucional"
                });
                await context.SaveChangesAsync();

                var controller = CreateController(context, teacher);
                var correctedFile = TestHelpers.CreateMockFormFile("corregido.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", correctedFile);

                // Assert
                var updated = await context.Documents.FindAsync(50);
                updated.Should().NotBeNull();
                updated!.ApprovalStatus.Should().Be("Pendiente", "Correction must reset approval status to Pendiente");
                updated.Feedback.Should().BeNull("Feedback must be cleared for fresh review");
                updated.CorrectionSubmissionDate.Should().NotBeNull();
                updated.FilePath.Should().NotBe("/uploads/documentos/old_guid.pdf");
                controller.TempData["Success"].ToString().Should().Contain("enviada para nueva revisión");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_SequentialRule_Seguimiento2WithoutSeguimiento1_BlocksUpload()
        {
            // Arrange
            var (context, task2, subject, teacher) = await SetupEnvironmentAsync(phaseType: "Seguimiento2");
            using (context)
            {
                var controller = CreateController(context, teacher);
                var validFile = TestHelpers.CreateMockFormFile("avance.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task2.Id, "Avance Programático (apart. 6)", validFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be("DocenteTasks");
                redirect.ControllerName.Should().Be("DocumentTasks");
                controller.TempData["Error"].ToString().Should().Contain("Entrega secuencial bloqueada");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_SequentialRule_Seguimiento2WithPreviousDelivery_AllowsUpload()
        {
            // Arrange
            var (context, task2, subject, teacher) = await SetupEnvironmentAsync(phaseType: "Seguimiento2");
            using (context)
            {
                // Seed a previous task and delivery for Seguimiento1
                var task1 = new DocumentTask
                {
                    Id = 99,
                    Title = "Primer Seguimiento",
                    AcademicPeriodId = 1,
                    DepartamentoId = 1,
                    PhaseType = "Seguimiento1",
                    DueDate = DateTime.Now.AddDays(-10),
                    IsActive = true
                };
                var doc1 = new Document
                {
                    Id = 100,
                    SubjectId = subject.Id,
                    DocumentTaskId = 99,
                    DocumentType = "Avance (apart. 6)",
                    FilePath = "/uploads/documentos/previo.pdf",
                    ApprovalStatus = "Aprobado",
                    Status = "EnTiempo"
                };
                context.DocumentTasks.Add(task1);
                context.Documents.Add(doc1);
                await context.SaveChangesAsync();

                var controller = CreateController(context, teacher);
                var validFile = TestHelpers.CreateMockFormFile("avance2.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task2.Id, "Avance Programático (apart. 6)", validFile);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                redirect!.ActionName.Should().Be(nameof(DocumentsController.Upload));
                controller.TempData["Success"].Should().NotBeNull();
            }
        }

        [Fact]
        public async Task UploadTaskDocument_UserNotAssigned_ReturnsForbid()
        {
            // Arrange
            var (context, task, subject, _) = await SetupEnvironmentAsync();
            using (context)
            {
                var stranger = new ApplicationUser { Id = "stranger-id", FullName = "Profesor Foráneo", DepartamentoId = 55 };
                context.Users.Add(stranger);
                await context.SaveChangesAsync();

                var controller = CreateController(context, stranger);
                var file = TestHelpers.CreateMockFormFile("test.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Instrumentación Didáctica", file);

                // Assert
                result.Should().BeOfType<ForbidResult>();
            }
        }

        [Fact]
        public async Task SetNotApplicable_ExplicitPost_MarksDocumentAsNoAplica()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync();
            using (context)
            {
                var controller = CreateController(context, teacher);

                // Act
                var result = await controller.SetNotApplicable(subject.Id, task.Id, "Proyecto Individual");

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();

                var doc = await context.Documents.FirstOrDefaultAsync(d => d.SubjectId == subject.Id && d.DocumentType == "Proyecto Individual");
                doc.Should().NotBeNull();
                doc!.Status.Should().Be("NoAplica");
                doc.FilePath.Should().Be("N/A");
                doc.ApprovalStatus.Should().Be("Aprobado");
                controller.TempData["Success"].ToString().Should().Contain("no aplica para esta materia");
            }
        }

        [Fact]
        public async Task UploadTaskDocument_PhaseTypeExtra_AllowedWithoutPreviousSequentialPhases()
        {
            // Arrange: Una tarea clasificada como "Extra" (Revisión Colegiada) no debe ser bloqueada
            // aunque no existan entregas previas de Seguimiento1 o Seguimiento2.
            var (context, task, subject, teacher) = await SetupEnvironmentAsync(phaseType: "Extra");
            task.Title = "Revisión Colegiada de Instrumentación";
            await context.SaveChangesAsync();

            using (context)
            {
                var controller = CreateController(context, teacher);
                var file = TestHelpers.CreateMockFormFile("dictamen.pdf", CreateValidPdfBytes());

                // Act
                var result = await controller.UploadTaskDocument(subject.Id, task.Id, "Revisión Colegiada de Instrumentación", file);

                // Assert
                var redirect = result as RedirectToActionResult;
                redirect.Should().NotBeNull();
                controller.TempData["Error"].Should().BeNull();
                controller.TempData["Success"].Should().NotBeNull();

                var doc = await context.Documents.FirstOrDefaultAsync(d => d.SubjectId == subject.Id && d.DocumentTaskId == task.Id);
                doc.Should().NotBeNull();
                doc!.DocumentType.Should().Be("Revisión Colegiada de Instrumentación");
            }
        }

        [Fact]
        public async Task Upload_PhaseTypeExtra_PopulatesDocumentosRequeridosWithTaskTitle()
        {
            // Arrange
            var (context, task, subject, teacher) = await SetupEnvironmentAsync(phaseType: "Extra");
            task.Title = "Minuta de Academia Extraordinaria";
            await context.SaveChangesAsync();

            using (context)
            {
                var controller = CreateController(context, teacher);

                // Act
                var result = await controller.Upload(subject.Id, task.Id) as ViewResult;

                // Assert
                result.Should().NotBeNull();
                var reqDocs = controller.ViewBag.DocumentosRequeridos as List<string>;
                reqDocs.Should().NotBeNull();
                reqDocs.Should().Contain("Minuta de Academia Extraordinaria");
            }
        }
    }
}
