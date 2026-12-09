-- ============================================================================
-- SIARAWEB - Script 02: Datos de Prueba Completos para Servidor (Staging / QA)
-- Motor: Microsoft SQL Server
-- Prerrequisito: Ejecutar primero 01_Esquema_SiaraDB.sql
--
-- CREDENCIALES DE PRUEBA (Contrasena para todas las cuentas: Siara2026!)
--   1. Administrador TI   : admin@campeche.tecnm.mx
--   2. Subdirector Acad.  : subdirector@campeche.tecnm.mx
--   3. Jefe de Carrera DSC: jefe.sistemas@campeche.tecnm.mx
--   4. Jefe de Carrera DII: jefe.industrial@campeche.tecnm.mx
--   5. Docente DSC        : docente1@campeche.tecnm.mx
--   6. Docente Prestamo   : docente2@campeche.tecnm.mx (adscrito a DCB, imparte en DSC)
-- ============================================================================

USE [SiaraDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- ============================================================================
-- 1. ROLES OFICIALES DEL SISTEMA (RBAC)
-- ============================================================================
DECLARE @RoleAdmin NVARCHAR(450)       = N'10000000-0000-0000-0000-000000000001';
DECLARE @RoleJefeGeneral NVARCHAR(450) = N'10000000-0000-0000-0000-000000000002';
DECLARE @RoleJefeCarrera NVARCHAR(450) = N'10000000-0000-0000-0000-000000000003';
DECLARE @RoleDocente NVARCHAR(450)     = N'10000000-0000-0000-0000-000000000004';

IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'ADMINISTRADOR')
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (@RoleAdmin, N'Administrador', N'ADMINISTRADOR', NEWID());
ELSE
    SELECT @RoleAdmin = [Id] FROM [AspNetRoles] WHERE [NormalizedName] = N'ADMINISTRADOR';

IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'JEFEGENERAL')
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (@RoleJefeGeneral, N'JefeGeneral', N'JEFEGENERAL', NEWID());
ELSE
    SELECT @RoleJefeGeneral = [Id] FROM [AspNetRoles] WHERE [NormalizedName] = N'JEFEGENERAL';

IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'JEFECARRERA')
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (@RoleJefeCarrera, N'JefeCarrera', N'JEFECARRERA', NEWID());
ELSE
    SELECT @RoleJefeCarrera = [Id] FROM [AspNetRoles] WHERE [NormalizedName] = N'JEFECARRERA';

IF NOT EXISTS (SELECT 1 FROM [AspNetRoles] WHERE [NormalizedName] = N'DOCENTE')
    INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp])
    VALUES (@RoleDocente, N'Docente', N'DOCENTE', NEWID());
ELSE
    SELECT @RoleDocente = [Id] FROM [AspNetRoles] WHERE [NormalizedName] = N'DOCENTE';

-- ============================================================================
-- 2. DEPARTAMENTOS ACADEMICOS
-- ============================================================================
DECLARE @DeptoDSC INT, @DeptoDII INT, @DeptoDCB INT;

IF NOT EXISTS (SELECT 1 FROM [Departamentos] WHERE [Code] = N'DSC')
    INSERT INTO [Departamentos] ([Name], [Code], [HeadOfDepartmentId])
    VALUES (N'Departamento de Sistemas y Computación', N'DSC', NULL);
SELECT @DeptoDSC = [Id] FROM [Departamentos] WHERE [Code] = N'DSC';

IF NOT EXISTS (SELECT 1 FROM [Departamentos] WHERE [Code] = N'DII')
    INSERT INTO [Departamentos] ([Name], [Code], [HeadOfDepartmentId])
    VALUES (N'Departamento de Ingeniería Industrial', N'DII', NULL);
SELECT @DeptoDII = [Id] FROM [Departamentos] WHERE [Code] = N'DII';

IF NOT EXISTS (SELECT 1 FROM [Departamentos] WHERE [Code] = N'DCB')
    INSERT INTO [Departamentos] ([Name], [Code], [HeadOfDepartmentId])
    VALUES (N'Departamento de Ciencias Básicas', N'DCB', NULL);
SELECT @DeptoDCB = [Id] FROM [Departamentos] WHERE [Code] = N'DCB';

-- ============================================================================
-- 3. USUARIOS DE PRUEBA (Contrasena: Siara2026! - Hash Identity V3 PBKDF2-SHA512)
-- ============================================================================
DECLARE @UsrAdmin NVARCHAR(450)       = N'20000000-0000-0000-0000-000000000001';
DECLARE @UsrSubdir NVARCHAR(450)      = N'20000000-0000-0000-0000-000000000002';
DECLARE @UsrJefeDSC NVARCHAR(450)     = N'20000000-0000-0000-0000-000000000003';
DECLARE @UsrJefeDII NVARCHAR(450)     = N'20000000-0000-0000-0000-000000000004';
DECLARE @UsrDocente1 NVARCHAR(450)    = N'20000000-0000-0000-0000-000000000005';
DECLARE @UsrDocente2 NVARCHAR(450)    = N'20000000-0000-0000-0000-000000000006';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'ADMIN@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrAdmin, N'Ing. Cristian Administrador TI', N'AATI850101ABC', N'AATI850101HCCMRN01', 1, NULL,
        N'admin@campeche.tecnm.mx', N'ADMIN@CAMPECHE.TECNM.MX', N'admin@campeche.tecnm.mx', N'ADMIN@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEDja3odhB4T6GkZX6MOD0Js4b8DdhEv5yx6OeBRVhPGT/dtDAy3eFK7rPalNghChDg==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrAdmin = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'ADMIN@CAMPECHE.TECNM.MX';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'SUBDIRECTOR@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrSubdir, N'Mtro. Carlos Subdirector Académico', N'SUBA780315XYZ', N'SUBA780315HCCMRN02', 1, NULL,
        N'subdirector@campeche.tecnm.mx', N'SUBDIRECTOR@CAMPECHE.TECNM.MX', N'subdirector@campeche.tecnm.mx', N'SUBDIRECTOR@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEE82rjWgDFZAxL/BOWu8l3PKZZ+tBzM6UBnmG8zbje3shqvtgq93pw+RYTP0f1EJkQ==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrSubdir = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'SUBDIRECTOR@CAMPECHE.TECNM.MX';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'JEFE.SISTEMAS@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrJefeDSC, N'Mtro. José Ramón Cab Chan', N'CACJ800520H12', N'CACJ800520HCCMRN03', 1, @DeptoDSC,
        N'jefe.sistemas@campeche.tecnm.mx', N'JEFE.SISTEMAS@CAMPECHE.TECNM.MX', N'jefe.sistemas@campeche.tecnm.mx', N'JEFE.SISTEMAS@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEHEHkmV+e3OnZGztRZ4QhcaZJDUWyQazTv/iIE4sJ1c9tNJCmPuwXSX+NLR16Okr3Q==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrJefeDSC = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'JEFE.SISTEMAS@CAMPECHE.TECNM.MX';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'JEFE.INDUSTRIAL@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrJefeDII, N'Mtra. Laura Méndez Uc', N'MEUL820910M45', N'MEUL820910MCCMRN04', 1, @DeptoDII,
        N'jefe.industrial@campeche.tecnm.mx', N'JEFE.INDUSTRIAL@CAMPECHE.TECNM.MX', N'jefe.industrial@campeche.tecnm.mx', N'JEFE.INDUSTRIAL@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEA6O1bjaFdXcxIUeM4V8AZvhoZAoGz+2L69kXIvZtfStLk3Hz44NEp6WIZqzY7aFCw==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrJefeDII = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'JEFE.INDUSTRIAL@CAMPECHE.TECNM.MX';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'DOCENTE1@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrDocente1, N'Dra. Martina Díaz Rosado', N'DIRM840418K89', N'DIRM840418MCCMRN05', 1, @DeptoDSC,
        N'docente1@campeche.tecnm.mx', N'DOCENTE1@CAMPECHE.TECNM.MX', N'docente1@campeche.tecnm.mx', N'DOCENTE1@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEEFtl+0nBQ7L24BHycXbNe0+evHHy02SfovNJQcQQXtxIwfYrGVYKk5s3ZG6EpoJVg==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrDocente1 = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'DOCENTE1@CAMPECHE.TECNM.MX';

IF NOT EXISTS (SELECT 1 FROM [AspNetUsers] WHERE [NormalizedEmail] = N'DOCENTE2@CAMPECHE.TECNM.MX')
    INSERT INTO [AspNetUsers] (
        [Id], [FullName], [RFC], [CURP], [IsActive], [DepartamentoId],
        [UserName], [NormalizedUserName], [Email], [NormalizedEmail], [EmailConfirmed],
        [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
        [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled], [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
    ) VALUES (
        @UsrDocente2, N'Ing. Roberto Pech Moo', N'PEMR871105J21', N'PEMR871105HCCMRN06', 1, @DeptoDCB,
        N'docente2@campeche.tecnm.mx', N'DOCENTE2@CAMPECHE.TECNM.MX', N'docente2@campeche.tecnm.mx', N'DOCENTE2@CAMPECHE.TECNM.MX', 1,
        N'AQAAAAIAAYagAAAAEJUPr6+7gjC7a2W7QtnAC2p/raDHrfCEQMk796xUfb15qBG8nQGlz9zcKAIrudHx7A==',
        NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0
    );
ELSE
    SELECT @UsrDocente2 = [Id] FROM [AspNetUsers] WHERE [NormalizedEmail] = N'DOCENTE2@CAMPECHE.TECNM.MX';

-- Asignar Jefes Titulares a sus departamentos (Inmunidad RN-01)
UPDATE [Departamentos] SET [HeadOfDepartmentId] = @UsrJefeDSC WHERE [Id] = @DeptoDSC AND [HeadOfDepartmentId] IS NULL;
UPDATE [Departamentos] SET [HeadOfDepartmentId] = @UsrJefeDII WHERE [Id] = @DeptoDII AND [HeadOfDepartmentId] IS NULL;

-- Asignar Roles a Usuarios
IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrAdmin AND [RoleId] = @RoleAdmin)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrAdmin, @RoleAdmin);

IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrSubdir AND [RoleId] = @RoleJefeGeneral)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrSubdir, @RoleJefeGeneral);

IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrJefeDSC AND [RoleId] = @RoleJefeCarrera)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrJefeDSC, @RoleJefeCarrera);
IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrJefeDSC AND [RoleId] = @RoleDocente)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrJefeDSC, @RoleDocente);

IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrJefeDII AND [RoleId] = @RoleJefeCarrera)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrJefeDII, @RoleJefeCarrera);
IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrJefeDII AND [RoleId] = @RoleDocente)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrJefeDII, @RoleDocente);

IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrDocente1 AND [RoleId] = @RoleDocente)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrDocente1, @RoleDocente);

IF NOT EXISTS (SELECT 1 FROM [AspNetUserRoles] WHERE [UserId] = @UsrDocente2 AND [RoleId] = @RoleDocente)
    INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES (@UsrDocente2, @RoleDocente);

-- ============================================================================
-- 4. PERIODOS ESCOLARES (1 Historico + 1 Vigente)
-- ============================================================================
DECLARE @PeriodoHist INT, @PeriodoActivo INT;

IF NOT EXISTS (SELECT 1 FROM [AcademicPeriods] WHERE [Name] = N'Enero - Junio 2026')
    INSERT INTO [AcademicPeriods] ([Name], [StartDate], [EndDate], [IsActive])
    VALUES (N'Enero - Junio 2026', '2026-01-01', '2026-06-30', 0);
SELECT @PeriodoHist = [Id] FROM [AcademicPeriods] WHERE [Name] = N'Enero - Junio 2026';

IF NOT EXISTS (SELECT 1 FROM [AcademicPeriods] WHERE [Name] = N'Agosto - Diciembre 2026')
    INSERT INTO [AcademicPeriods] ([Name], [StartDate], [EndDate], [IsActive])
    VALUES (N'Agosto - Diciembre 2026', '2026-08-01', '2026-12-31', 1);
SELECT @PeriodoActivo = [Id] FROM [AcademicPeriods] WHERE [Name] = N'Agosto - Diciembre 2026';

UPDATE [AcademicPeriods] SET [IsActive] = CASE WHEN [Id] = @PeriodoActivo THEN 1 ELSE 0 END;

-- ============================================================================
-- 5. ASIGNATURAS (Subjects)
-- ============================================================================
DECLARE @SubjMetodos INT, @SubjBD INT, @SubjAutomatas INT, @SubjCalculo INT, @SubjIndustrial INT;

IF NOT EXISTS (SELECT 1 FROM [Subjects] WHERE [Code] = N'SCC-1017')
    INSERT INTO [Subjects] ([Code], [Name], [Semestre], [DepartamentoId])
    VALUES (N'SCC-1017', N'Métodos Numéricos', 4, @DeptoDSC);
SELECT @SubjMetodos = [Id] FROM [Subjects] WHERE [Code] = N'SCC-1017';

IF NOT EXISTS (SELECT 1 FROM [Subjects] WHERE [Code] = N'SCA-1025')
    INSERT INTO [Subjects] ([Code], [Name], [Semestre], [DepartamentoId])
    VALUES (N'SCA-1025', N'Taller de Base de Datos', 5, @DeptoDSC);
SELECT @SubjBD = [Id] FROM [Subjects] WHERE [Code] = N'SCA-1025';

IF NOT EXISTS (SELECT 1 FROM [Subjects] WHERE [Code] = N'SCD-1015')
    INSERT INTO [Subjects] ([Code], [Name], [Semestre], [DepartamentoId])
    VALUES (N'SCD-1015', N'Lenguajes y Autómatas I', 6, @DeptoDSC);
SELECT @SubjAutomatas = [Id] FROM [Subjects] WHERE [Code] = N'SCD-1015';

IF NOT EXISTS (SELECT 1 FROM [Subjects] WHERE [Code] = N'ACF-0904')
    INSERT INTO [Subjects] ([Code], [Name], [Semestre], [DepartamentoId])
    VALUES (N'ACF-0904', N'Cálculo Vectorial', 3, @DeptoDCB);
SELECT @SubjCalculo = [Id] FROM [Subjects] WHERE [Code] = N'ACF-0904';

IF NOT EXISTS (SELECT 1 FROM [Subjects] WHERE [Code] = N'INC-1012')
    INSERT INTO [Subjects] ([Code], [Name], [Semestre], [DepartamentoId])
    VALUES (N'INC-1012', N'Estudio del Trabajo I', 4, @DeptoDII);
SELECT @SubjIndustrial = [Id] FROM [Subjects] WHERE [Code] = N'INC-1012';

-- ============================================================================
-- 6. CARGAS ACADEMICAS (DocenteAsignaturas - incluye Prestamo Interdepartamental)
-- ============================================================================
-- Docente1 (DSC) -> Metodos Numericos (Grupo A, Matutino) y Taller de BD (Grupo B, Vespertino)
IF NOT EXISTS (SELECT 1 FROM [DocenteAsignaturas] WHERE [DocenteId] = @UsrDocente1 AND [SubjectId] = @SubjMetodos)
    INSERT INTO [DocenteAsignaturas] ([DocenteId], [SubjectId], [AcademicPeriodId], [Group], [Turno])
    VALUES (@UsrDocente1, @SubjMetodos, @PeriodoActivo, N'A', N'Matutino');

IF NOT EXISTS (SELECT 1 FROM [DocenteAsignaturas] WHERE [DocenteId] = @UsrDocente1 AND [SubjectId] = @SubjBD)
    INSERT INTO [DocenteAsignaturas] ([DocenteId], [SubjectId], [AcademicPeriodId], [Group], [Turno])
    VALUES (@UsrDocente1, @SubjBD, @PeriodoActivo, N'B', N'Vespertino');

-- Docente2 (adscrito a DCB) -> Prestamo en DSC para Lenguajes y Automatas I (Grupo A, Matutino)
IF NOT EXISTS (SELECT 1 FROM [DocenteAsignaturas] WHERE [DocenteId] = @UsrDocente2 AND [SubjectId] = @SubjAutomatas)
    INSERT INTO [DocenteAsignaturas] ([DocenteId], [SubjectId], [AcademicPeriodId], [Group], [Turno])
    VALUES (@UsrDocente2, @SubjAutomatas, @PeriodoActivo, N'A', N'Matutino');

-- Docente2 (DCB) -> Calculo Vectorial en su departamento base (Historico Ene-Jun 2026)
IF NOT EXISTS (SELECT 1 FROM [DocenteAsignaturas] WHERE [DocenteId] = @UsrDocente2 AND [SubjectId] = @SubjCalculo)
    INSERT INTO [DocenteAsignaturas] ([DocenteId], [SubjectId], [AcademicPeriodId], [Group], [Turno])
    VALUES (@UsrDocente2, @SubjCalculo, @PeriodoHist, N'A', N'Matutino');

-- Jefe DII -> Estudio del Trabajo I (auto-asignacion de jefatura)
IF NOT EXISTS (SELECT 1 FROM [DocenteAsignaturas] WHERE [DocenteId] = @UsrJefeDII AND [SubjectId] = @SubjIndustrial)
    INSERT INTO [DocenteAsignaturas] ([DocenteId], [SubjectId], [AcademicPeriodId], [Group], [Turno])
    VALUES (@UsrJefeDII, @SubjIndustrial, @PeriodoActivo, N'A', N'Matutino');

-- ============================================================================
-- 7. BUZONES DE ENTREGA (DocumentTasks - 4 Fases Troncales + Fase Extra + Historico)
-- ============================================================================
DECLARE @TaskIni INT, @TaskSeg1 INT, @TaskSeg2 INT, @TaskFinal INT, @TaskExtra INT, @TaskHist INT, @TaskDII INT;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Entrega Inicial de Semestre' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Entrega Inicial de Semestre', N'Instrumentación didáctica, instrumentos de evaluación, prácticas, proyecto individual y evaluación diagnóstica.', @PeriodoActivo, @DeptoDSC, N'Inicial', '2026-09-15T23:59:00', '2026-08-20T09:00:00', 1);
SELECT @TaskIni = [Id] FROM [DocumentTasks] WHERE [Title] = N'Entrega Inicial de Semestre' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Primer Seguimiento Departamental' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Primer Seguimiento Departamental', N'Captura de índices de aprobación, reprobación, deserción y plan remedial si >= 40%.', @PeriodoActivo, @DeptoDSC, N'Seguimiento1', '2026-10-20T23:59:00', '2026-09-20T09:00:00', 1);
SELECT @TaskSeg1 = [Id] FROM [DocumentTasks] WHERE [Title] = N'Primer Seguimiento Departamental' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Segundo Seguimiento Departamental' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Segundo Seguimiento Departamental', N'Segundo corte evaluativo del semestre con verificación de avances y acciones correctivas.', @PeriodoActivo, @DeptoDSC, N'Seguimiento2', '2026-11-25T23:59:00', '2026-10-25T09:00:00', 1);
SELECT @TaskSeg2 = [Id] FROM [DocumentTasks] WHERE [Title] = N'Segundo Seguimiento Departamental' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Reporte Final de Semestre' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Reporte Final de Semestre', N'Acta final de calificaciones y reporte global de aprovechamiento del curso.', @PeriodoActivo, @DeptoDSC, N'Final', '2026-12-20T23:59:00', '2026-11-26T09:00:00', 1);
SELECT @TaskFinal = [Id] FROM [DocumentTasks] WHERE [Title] = N'Reporte Final de Semestre' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Revisión Colegiada de Instrumentación Didáctica' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Revisión Colegiada de Instrumentación Didáctica', N'Buzón Extra para hoja de dictaminación de academia y borrador previo sin bloqueo secuencial.', @PeriodoActivo, @DeptoDSC, N'Extra', '2026-12-18T23:59:00', '2026-11-01T09:00:00', 1);
SELECT @TaskExtra = [Id] FROM [DocumentTasks] WHERE [Title] = N'Revisión Colegiada de Instrumentación Didáctica' AND [DepartamentoId] = @DeptoDSC AND [AcademicPeriodId] = @PeriodoActivo;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Regularización Histórica Ene-Jun 2026' AND [DepartamentoId] = @DeptoDCB AND [AcademicPeriodId] = @PeriodoHist)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Regularización Histórica Ene-Jun 2026', N'Buzón histórico para carga extemporánea de evidencias pendientes de auditoría.', @PeriodoHist, @DeptoDCB, N'Inicial', '2026-02-20T23:59:00', '2026-01-20T09:00:00', 1);
SELECT @TaskHist = [Id] FROM [DocumentTasks] WHERE [Title] = N'Regularización Histórica Ene-Jun 2026' AND [DepartamentoId] = @DeptoDCB AND [AcademicPeriodId] = @PeriodoHist;

IF NOT EXISTS (SELECT 1 FROM [DocumentTasks] WHERE [Title] = N'Entrega Inicial Industrial' AND [DepartamentoId] = @DeptoDII AND [AcademicPeriodId] = @PeriodoActivo)
    INSERT INTO [DocumentTasks] ([Title], [Description], [AcademicPeriodId], [DepartamentoId], [PhaseType], [DueDate], [CreatedAt], [IsActive])
    VALUES (N'Entrega Inicial Industrial', N'Evidencias iniciales para Ingeniería Industrial.', @PeriodoActivo, @DeptoDII, N'Inicial', '2026-12-22T23:59:00', '2026-08-22T09:00:00', 1);
SELECT @TaskDII = [Id] FROM [DocumentTasks] WHERE [Title] = N'Entrega Inicial Industrial' AND [DepartamentoId] = @DeptoDII AND [AcademicPeriodId] = @PeriodoActivo;

-- ============================================================================
-- 8. EVIDENCIAS DOCUMENTALES DE PRUEBA (Documents)
--    Apuntan a /uploads/documentos/demo_evidencia.pdf incluido en publish_staging
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Instrumentación Didáctica')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjMetodos, NULL, N'Instrumentación Didáctica', N'/uploads/documentos/demo_evidencia.pdf', '2026-09-10T10:15:00', NULL, 1, N'EnTiempo', N'Aprobado', N'Cumple con competencias y fuentes actualizadas.');

IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Instrumentos de Evaluación')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjMetodos, NULL, N'Instrumentos de Evaluación', N'/uploads/documentos/demo_evidencia.pdf', '2026-09-11T11:30:00', NULL, 1, N'EnTiempo', N'Aprobado', N'Rúbricas y listas de cotejo completas.');

IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Prácticas de Laboratorio')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjMetodos, NULL, N'Prácticas de Laboratorio', N'N/A', '2026-09-11T11:35:00', NULL, 1, N'NoAplica', N'Aprobado', N'Marcado como No Aplica (N/A) por ser asignatura teórica.');

IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Proyecto Individual')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjMetodos, NULL, N'Proyecto Individual', N'/uploads/documentos/demo_evidencia.pdf', '2026-09-12T09:00:00', NULL, 1, N'EnTiempo', N'Rechazado', N'Falta incluir el cronograma de entregas del proyecto en la sección 3.');

IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Evaluación Diagnóstica')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjMetodos, NULL, N'Evaluación Diagnóstica', N'/uploads/documentos/demo_evidencia.pdf', '2026-09-12T09:20:00', NULL, 1, N'EnTiempo', N'Pendiente', NULL);

IF NOT EXISTS (SELECT 1 FROM [Documents] WHERE [SubjectId] = @SubjBD AND [DocumentTaskId] = @TaskIni AND [DocumentType] = N'Instrumentación Didáctica')
    INSERT INTO [Documents] ([DocumentTaskId], [SubjectId], [CutoffDateId], [DocumentType], [FilePath], [UploadedAt], [CorrectionSubmissionDate], [IsOnTime], [Status], [ApprovalStatus], [Feedback])
    VALUES (@TaskIni, @SubjBD, NULL, N'Instrumentación Didáctica', N'/uploads/documentos/demo_evidencia.pdf', '2026-09-18T14:10:00', NULL, 0, N'Atrasado', N'Aprobado', N'Entregada con retraso; contenido validado.');

-- ============================================================================
-- 9. SEGUIMIENTOS ACADEMICOS (AcademicTrackings - incluye caso critico >= 40%)
-- ============================================================================
-- Unidad 1 Metodos Numericos: 30 alumnos, 24 aprobados (80%), 6 reprobados (20%), 1 desertor (3.33%)
IF NOT EXISTS (SELECT 1 FROM [AcademicTrackings] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskSeg1 AND [UnitNumber] = 1)
    INSERT INTO [AcademicTrackings] (
        [DocumentTaskId], [SubjectId], [CutoffDateId], [UnitNumber],
        [TotalStudents], [ApprovedStudents], [FailedStudents], [DroppedStudents],
        [ApprovalPercentage], [FailurePercentage], [DropoutPercentage],
        [Observations], [CreatedAt], [ApprovalStatus], [Feedback]
    ) VALUES (
        @TaskSeg1, @SubjMetodos, NULL, 1,
        30, 24, 6, 1,
        80.00, 20.00, 3.33,
        NULL, '2026-10-15T12:00:00', N'Aprobado', N'Indicadores dentro del rango esperado.'
    );

-- Unidad 2 Metodos Numericos (RIESGO CRITICO >= 40%): 40 alumnos, 22 aprobados (55%), 18 reprobados (45%), 2 desertores (5%)
IF NOT EXISTS (SELECT 1 FROM [AcademicTrackings] WHERE [SubjectId] = @SubjMetodos AND [DocumentTaskId] = @TaskSeg1 AND [UnitNumber] = 2)
    INSERT INTO [AcademicTrackings] (
        [DocumentTaskId], [SubjectId], [CutoffDateId], [UnitNumber],
        [TotalStudents], [ApprovedStudents], [FailedStudents], [DroppedStudents],
        [ApprovalPercentage], [FailurePercentage], [DropoutPercentage],
        [Observations], [CreatedAt], [ApprovalStatus], [Feedback]
    ) VALUES (
        @TaskSeg1, @SubjMetodos, NULL, 2,
        40, 22, 18, 2,
        55.00, 45.00, 5.00,
        N'Plan Remedial: Se programaron 3 sesiones de asesoría extraclase enfocadas en interpolación polinomial y entrega de problemario guiado previo a segunda oportunidad.',
        '2026-10-18T16:40:00', N'Pendiente', NULL
    );

-- Unidad 1 Taller de BD: 25 alumnos, 22 aprobados (88%), 3 reprobados (12%), 0 desertores (0%)
IF NOT EXISTS (SELECT 1 FROM [AcademicTrackings] WHERE [SubjectId] = @SubjBD AND [DocumentTaskId] = @TaskSeg1 AND [UnitNumber] = 1)
    INSERT INTO [AcademicTrackings] (
        [DocumentTaskId], [SubjectId], [CutoffDateId], [UnitNumber],
        [TotalStudents], [ApprovedStudents], [FailedStudents], [DroppedStudents],
        [ApprovalPercentage], [FailurePercentage], [DropoutPercentage],
        [Observations], [CreatedAt], [ApprovalStatus], [Feedback]
    ) VALUES (
        @TaskSeg1, @SubjBD, NULL, 1,
        25, 22, 3, 0,
        88.00, 12.00, 0.00,
        NULL, '2026-10-19T10:30:00', N'Aprobado', N'Excelente aprovechamiento.'
    );

-- ============================================================================
-- 10. NOTIFICACIONES DE PRUEBA (Notifications)
-- ============================================================================
IF NOT EXISTS (SELECT 1 FROM [Notifications] WHERE [UserId] = @UsrDocente1 AND [Message] LIKE N'%Proyecto Individual%')
    INSERT INTO [Notifications] ([UserId], [Message], [ActionUrl], [IsRead], [Type], [CreatedAt])
    VALUES (@UsrDocente1, N'Tu entrega "Proyecto Individual" de Métodos Numéricos requiere correcciones.', N'/DocumentTasks/DocenteTasks', 0, N'Importante', '2026-10-19T11:00:00');

IF NOT EXISTS (SELECT 1 FROM [Notifications] WHERE [UserId] = @UsrDocente1 AND [Message] LIKE N'%Revisión Colegiada%')
    INSERT INTO [Notifications] ([UserId], [Message], [ActionUrl], [IsRead], [Type], [CreatedAt])
    VALUES (@UsrDocente1, N'Se habilitó el buzón Extra: Revisión Colegiada de Instrumentación Didáctica.', N'/DocumentTasks/DocenteTasks', 0, N'Normal', '2026-11-01T09:05:00');

IF NOT EXISTS (SELECT 1 FROM [Notifications] WHERE [UserId] = @UsrJefeDSC AND [Message] LIKE N'%45.00%%')
    INSERT INTO [Notifications] ([UserId], [Message], [ActionUrl], [IsRead], [Type], [CreatedAt])
    VALUES (@UsrJefeDSC, N'Alerta >=40%: Métodos Numéricos (Unidad 2) registró 45.00% de reprobación con Plan Remedial pendiente de dictamen.', N'/Reports/Index', 0, N'Importante', '2026-10-18T16:45:00');

COMMIT TRANSACTION;
PRINT N'✔ Datos de prueba de SIARAWEB cargados exitosamente en SiaraDB.';
GO
