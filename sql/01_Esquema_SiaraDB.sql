-- ============================================================================
-- SIARAWEB - Script 01: Creacion de Base de Datos y Esquema Completo (EF Core 9)
-- Motor: Microsoft SQL Server 2019 / 2022 / Express / LocalDB
-- Nota: Script idempotente (puede ejecutarse de forma segura multiples veces)
-- ============================================================================

IF DB_ID(N'SiaraDB') IS NULL
BEGIN
    CREATE DATABASE [SiaraDB];
END
GO

USE [SiaraDB];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AcademicPeriods] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [EndDate] datetime2 NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_AcademicPeriods] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [DataProtectionKeys] (
        [Id] int NOT NULL IDENTITY,
        [FriendlyName] nvarchar(max) NULL,
        [Xml] nvarchar(max) NULL,
        CONSTRAINT [PK_DataProtectionKeys] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [Departamentos] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Code] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Departamentos] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [TrackingDeadline] (
        [Id] int NOT NULL IDENTITY,
        [Phase] nvarchar(max) NOT NULL,
        [CutoffDate] datetime2 NOT NULL,
        CONSTRAINT [PK_TrackingDeadline] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [CutoffDates] (
        [Id] int NOT NULL IDENTITY,
        [AcademicPeriodId] int NOT NULL,
        [PhaseNumber] int NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [StartDate] datetime2 NOT NULL,
        [DueDate] datetime2 NOT NULL,
        [AcademicPeriodId1] int NULL,
        CONSTRAINT [PK_CutoffDates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CutoffDates_AcademicPeriods_AcademicPeriodId] FOREIGN KEY ([AcademicPeriodId]) REFERENCES [AcademicPeriods] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_CutoffDates_AcademicPeriods_AcademicPeriodId1] FOREIGN KEY ([AcademicPeriodId1]) REFERENCES [AcademicPeriods] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FullName] nvarchar(max) NOT NULL,
        [RFC] nvarchar(max) NULL,
        [CURP] nvarchar(max) NULL,
        [IsActive] bit NOT NULL,
        [DepartamentoId] int NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUsers_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [Subjects] (
        [Id] int NOT NULL IDENTITY,
        [Code] nvarchar(max) NOT NULL,
        [Name] nvarchar(max) NOT NULL,
        [DepartamentoId] int NOT NULL,
        [AcademicPeriodId] int NOT NULL,
        CONSTRAINT [PK_Subjects] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Subjects_AcademicPeriods_AcademicPeriodId] FOREIGN KEY ([AcademicPeriodId]) REFERENCES [AcademicPeriods] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Subjects_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(128) NOT NULL,
        [ProviderKey] nvarchar(128) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(128) NOT NULL,
        [Name] nvarchar(128) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [AcademicTrackings] (
        [Id] int NOT NULL IDENTITY,
        [SubjectId] int NOT NULL,
        [CutoffDateId] int NOT NULL,
        [UnitNumber] int NOT NULL,
        [ApprovalPercentage] decimal(18,2) NOT NULL,
        [FailurePercentage] decimal(18,2) NOT NULL,
        [DropoutPercentage] decimal(18,2) NOT NULL,
        [Observations] nvarchar(max) NULL,
        CONSTRAINT [PK_AcademicTrackings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AcademicTrackings_CutoffDates_CutoffDateId] FOREIGN KEY ([CutoffDateId]) REFERENCES [CutoffDates] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AcademicTrackings_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [DocenteAsignaturas] (
        [DocenteId] nvarchar(450) NOT NULL,
        [SubjectId] int NOT NULL,
        CONSTRAINT [PK_DocenteAsignaturas] PRIMARY KEY ([DocenteId], [SubjectId]),
        CONSTRAINT [FK_DocenteAsignaturas_AspNetUsers_DocenteId] FOREIGN KEY ([DocenteId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DocenteAsignaturas_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE TABLE [Documents] (
        [Id] int NOT NULL IDENTITY,
        [SubjectId] int NOT NULL,
        [CutoffDateId] int NOT NULL,
        [DocumentType] nvarchar(max) NOT NULL,
        [FilePath] nvarchar(max) NOT NULL,
        [UploadedAt] datetime2 NOT NULL,
        [IsOnTime] bit NOT NULL,
        [Status] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Documents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Documents_CutoffDates_CutoffDateId] FOREIGN KEY ([CutoffDateId]) REFERENCES [CutoffDates] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Documents_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AcademicTrackings_CutoffDateId] ON [AcademicTrackings] ([CutoffDateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AcademicTrackings_SubjectId] ON [AcademicTrackings] ([SubjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_DepartamentoId] ON [AspNetUsers] ([DepartamentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CutoffDates_AcademicPeriodId] ON [CutoffDates] ([AcademicPeriodId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_CutoffDates_AcademicPeriodId1] ON [CutoffDates] ([AcademicPeriodId1]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocenteAsignaturas_SubjectId] ON [DocenteAsignaturas] ([SubjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_CutoffDateId] ON [Documents] ([CutoffDateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Documents_SubjectId] ON [Documents] ([SubjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subjects_AcademicPeriodId] ON [Subjects] ([AcademicPeriodId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Subjects_DepartamentoId] ON [Subjects] ([DepartamentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260810165248_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260810165248_InitialCreate', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    ALTER TABLE [AspNetUsers] DROP CONSTRAINT [FK_AspNetUsers_Departamentos_DepartamentoId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    DROP INDEX [IX_AspNetUsers_DepartamentoId] ON [AspNetUsers];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD [Id] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    DECLARE @var sysname;
    SELECT @var = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Departamentos]') AND [c].[name] = N'Name');
    IF @var IS NOT NULL EXEC(N'ALTER TABLE [Departamentos] DROP CONSTRAINT [' + @var + '];');
    ALTER TABLE [Departamentos] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Departamentos]') AND [c].[name] = N'Code');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Departamentos] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [Departamentos] ALTER COLUMN [Code] nvarchar(50) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    ALTER TABLE [Departamentos] ADD [HeadOfDepartmentId] nvarchar(450) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Departamentos_HeadOfDepartmentId] ON [Departamentos] ([HeadOfDepartmentId]) WHERE [HeadOfDepartmentId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    ALTER TABLE [Departamentos] ADD CONSTRAINT [FK_Departamentos_AspNetUsers_HeadOfDepartmentId] FOREIGN KEY ([HeadOfDepartmentId]) REFERENCES [AspNetUsers] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260815163234_AddEstructuraAcademica'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260815163234_AddEstructuraAcademica', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818161746_AddTablaDocenteAsignatura'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260818161746_AddTablaDocenteAsignatura', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AcademicTrackings]') AND [c].[name] = N'FailurePercentage');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [AcademicTrackings] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [AcademicTrackings] ALTER COLUMN [FailurePercentage] decimal(5,2) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AcademicTrackings]') AND [c].[name] = N'DropoutPercentage');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [AcademicTrackings] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [AcademicTrackings] ALTER COLUMN [DropoutPercentage] decimal(5,2) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AcademicTrackings]') AND [c].[name] = N'ApprovalPercentage');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [AcademicTrackings] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [AcademicTrackings] ALTER COLUMN [ApprovalPercentage] decimal(5,2) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [ApprovedStudents] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [DroppedStudents] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [FailedStudents] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [TotalStudents] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260818183927_AddAcademicTracking'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260818183927_AddAcademicTracking', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    ALTER TABLE [Documents] ADD [ApprovalStatus] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    ALTER TABLE [Documents] ADD [Feedback] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    ALTER TABLE [CutoffDates] ADD [IsInitialPhase] bit NOT NULL DEFAULT CAST(0 AS bit);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [ApprovalStatus] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [Feedback] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821162735_AddApprovalSystem'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260821162735_AddApprovalSystem', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821185943_LimpiezaFasesCutoffDate'
)
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CutoffDates]') AND [c].[name] = N'IsInitialPhase');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [CutoffDates] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [CutoffDates] DROP COLUMN [IsInitialPhase];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821185943_LimpiezaFasesCutoffDate'
)
BEGIN
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CutoffDates]') AND [c].[name] = N'PhaseNumber');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [CutoffDates] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [CutoffDates] DROP COLUMN [PhaseNumber];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821185943_LimpiezaFasesCutoffDate'
)
BEGIN
    ALTER TABLE [CutoffDates] ADD [PhaseType] nvarchar(max) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260821185943_LimpiezaFasesCutoffDate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260821185943_LimpiezaFasesCutoffDate', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260909014839_AddAccionCorrectiva'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [AccionCorrectiva] nvarchar(max) NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260909014839_AddAccionCorrectiva'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260909014839_AddAccionCorrectiva', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917154522_AddCorrectionDateToDocuments'
)
BEGIN
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Documents]') AND [c].[name] = N'DocumentType');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [Documents] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [Documents] ALTER COLUMN [DocumentType] nvarchar(150) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917154522_AddCorrectionDateToDocuments'
)
BEGIN
    ALTER TABLE [Documents] ADD [CorrectionSubmissionDate] datetime2 NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917154522_AddCorrectionDateToDocuments'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260917154522_AddCorrectionDateToDocuments', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917183507_AddDepartamentoToCutoffDates'
)
BEGIN
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CutoffDates]') AND [c].[name] = N'Name');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [CutoffDates] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [CutoffDates] ALTER COLUMN [Name] nvarchar(150) NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917183507_AddDepartamentoToCutoffDates'
)
BEGIN
    ALTER TABLE [CutoffDates] ADD [DepartamentoId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917183507_AddDepartamentoToCutoffDates'
)
BEGIN
    CREATE INDEX [IX_CutoffDates_DepartamentoId] ON [CutoffDates] ([DepartamentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917183507_AddDepartamentoToCutoffDates'
)
BEGIN
    ALTER TABLE [CutoffDates] ADD CONSTRAINT [FK_CutoffDates_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917183507_AddDepartamentoToCutoffDates'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260917183507_AddDepartamentoToCutoffDates', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917193452_AddFinalSubjectGrade'
)
BEGIN
    CREATE TABLE [FinalSubjectGrades] (
        [Id] int NOT NULL IDENTITY,
        [SubjectId] int NOT NULL,
        [CutoffDateId] int NOT NULL,
        [TotalStudents] int NOT NULL,
        [ApprovedRegularStudents] int NOT NULL,
        [ApprovedMakeupStudents] int NOT NULL,
        [FinalApprovedStudents] int NOT NULL,
        [FinalFailedStudents] int NOT NULL,
        [FinalDroppedStudents] int NOT NULL,
        [FinalApprovalPercentage] decimal(5,2) NOT NULL,
        [FinalFailurePercentage] decimal(5,2) NOT NULL,
        [FinalDropoutPercentage] decimal(5,2) NOT NULL,
        [Observations] nvarchar(max) NULL,
        [RegisteredAt] datetime2 NOT NULL,
        [ApprovalStatus] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_FinalSubjectGrades] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FinalSubjectGrades_CutoffDates_CutoffDateId] FOREIGN KEY ([CutoffDateId]) REFERENCES [CutoffDates] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FinalSubjectGrades_Subjects_SubjectId] FOREIGN KEY ([SubjectId]) REFERENCES [Subjects] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917193452_AddFinalSubjectGrade'
)
BEGIN
    CREATE INDEX [IX_FinalSubjectGrades_CutoffDateId] ON [FinalSubjectGrades] ([CutoffDateId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917193452_AddFinalSubjectGrade'
)
BEGIN
    CREATE INDEX [IX_FinalSubjectGrades_SubjectId] ON [FinalSubjectGrades] ([SubjectId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260917193452_AddFinalSubjectGrade'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260917193452_AddFinalSubjectGrade', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919154920_AddPeriodoToDocenteAsignatura'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD [AcademicPeriodId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919154920_AddPeriodoToDocenteAsignatura'
)
BEGIN
    CREATE INDEX [IX_DocenteAsignaturas_AcademicPeriodId] ON [DocenteAsignaturas] ([AcademicPeriodId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919154920_AddPeriodoToDocenteAsignatura'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD CONSTRAINT [FK_DocenteAsignaturas_AcademicPeriods_AcademicPeriodId] FOREIGN KEY ([AcademicPeriodId]) REFERENCES [AcademicPeriods] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919154920_AddPeriodoToDocenteAsignatura'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260919154920_AddPeriodoToDocenteAsignatura', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919162138_AddGruposMaterias'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD [Group] nvarchar(20) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260919162138_AddGruposMaterias'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260919162138_AddGruposMaterias', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    DROP INDEX [IX_Departamentos_HeadOfDepartmentId] ON [Departamentos];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    ALTER TABLE [Documents] ADD [DocumentTaskId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD [DocumentTaskId] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE TABLE [DocumentTasks] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [Description] nvarchar(max) NULL,
        [AcademicPeriodId] int NOT NULL,
        [DepartamentoId] int NOT NULL,
        [PhaseType] nvarchar(30) NOT NULL,
        [DueDate] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [IsActive] bit NOT NULL,
        CONSTRAINT [PK_DocumentTasks] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DocumentTasks_AcademicPeriods_AcademicPeriodId] FOREIGN KEY ([AcademicPeriodId]) REFERENCES [AcademicPeriods] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DocumentTasks_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_Documents_DocumentTaskId] ON [Documents] ([DocumentTaskId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_Departamentos_HeadOfDepartmentId] ON [Departamentos] ([HeadOfDepartmentId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_AspNetUsers_DepartamentoId] ON [AspNetUsers] ([DepartamentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_AcademicTrackings_DocumentTaskId] ON [AcademicTrackings] ([DocumentTaskId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_DocumentTasks_AcademicPeriodId] ON [DocumentTasks] ([AcademicPeriodId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    CREATE INDEX [IX_DocumentTasks_DepartamentoId] ON [DocumentTasks] ([DepartamentoId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    ALTER TABLE [AcademicTrackings] ADD CONSTRAINT [FK_AcademicTrackings_DocumentTasks_DocumentTaskId] FOREIGN KEY ([DocumentTaskId]) REFERENCES [DocumentTasks] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD CONSTRAINT [FK_AspNetUsers_Departamentos_DepartamentoId] FOREIGN KEY ([DepartamentoId]) REFERENCES [Departamentos] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    ALTER TABLE [Documents] ADD CONSTRAINT [FK_Documents_DocumentTasks_DocumentTaskId] FOREIGN KEY ([DocumentTaskId]) REFERENCES [DocumentTasks] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003171642_AddModuloDocumentTasks'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261003171642_AddModuloDocumentTasks', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261003192004_RelacionDocumentTaskConDocenteAsignatura'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261003192004_RelacionDocumentTaskConDocenteAsignatura', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] DROP CONSTRAINT [FK_DocenteAsignaturas_AcademicPeriods_AcademicPeriodId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    ALTER TABLE [Subjects] DROP CONSTRAINT [FK_Subjects_AcademicPeriods_AcademicPeriodId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    DROP INDEX [IX_Subjects_AcademicPeriodId] ON [Subjects];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Subjects]') AND [c].[name] = N'AcademicPeriodId');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [Subjects] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [Subjects] DROP COLUMN [AcademicPeriodId];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[DocenteAsignaturas]') AND [c].[name] = N'Id');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [DocenteAsignaturas] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [DocenteAsignaturas] DROP COLUMN [Id];
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD [AcademicPeriodId1] int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    CREATE INDEX [IX_DocenteAsignaturas_AcademicPeriodId1] ON [DocenteAsignaturas] ([AcademicPeriodId1]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD CONSTRAINT [FK_DocenteAsignaturas_AcademicPeriods_AcademicPeriodId] FOREIGN KEY ([AcademicPeriodId]) REFERENCES [AcademicPeriods] ([Id]) ON DELETE NO ACTION;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD CONSTRAINT [FK_DocenteAsignaturas_AcademicPeriods_AcademicPeriodId1] FOREIGN KEY ([AcademicPeriodId1]) REFERENCES [AcademicPeriods] ([Id]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007162309_ModuloClassroomTareasFinal'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007162309_ModuloClassroomTareasFinal', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007184353_MakeCutoffDateNullable'
)
BEGIN
    ALTER TABLE Documents ALTER COLUMN CutoffDateId int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007184353_MakeCutoffDateNullable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007184353_MakeCutoffDateNullable', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007193140_MakeAcademicTrackingCutoffDateNullable'
)
BEGIN
    ALTER TABLE AcademicTrackings ALTER COLUMN CutoffDateId int NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007193140_MakeAcademicTrackingCutoffDateNullable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007193140_MakeAcademicTrackingCutoffDateNullable', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007200841_AddNotifications'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Message] nvarchar(250) NOT NULL,
        [ActionUrl] nvarchar(250) NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007200841_AddNotifications'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007200841_AddNotifications'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007200841_AddNotifications', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007214941_AddNotificationType'
)
BEGIN
    ALTER TABLE [Notifications] ADD [Type] nvarchar(50) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261007214941_AddNotificationType'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261007214941_AddNotificationType', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015175203_AddTurnoToDocenteAsignatura'
)
BEGIN
    ALTER TABLE [DocenteAsignaturas] ADD [Turno] nvarchar(20) NOT NULL DEFAULT N'';
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015175203_AddTurnoToDocenteAsignatura'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261015175203_AddTurnoToDocenteAsignatura', N'9.0.16');
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015203347_AddSemestreToSubject'
)
BEGIN
    ALTER TABLE [Subjects] ADD [Semestre] int NOT NULL DEFAULT 0;
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261015203347_AddSemestreToSubject'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261015203347_AddSemestreToSubject', N'9.0.16');
END;

COMMIT;
GO

