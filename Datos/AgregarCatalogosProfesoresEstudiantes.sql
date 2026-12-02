SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH(N'dbo.Profesores', N'Departamento') IS NULL
    ALTER TABLE dbo.Profesores ADD Departamento nvarchar(50) NULL;

IF COL_LENGTH(N'dbo.Profesores', N'AFP') IS NULL
    ALTER TABLE dbo.Profesores ADD AFP nvarchar(50) NULL;

IF COL_LENGTH(N'dbo.Profesores', N'ARS') IS NULL
    ALTER TABLE dbo.Profesores ADD ARS nvarchar(50) NULL;

IF COL_LENGTH(N'dbo.Estudiantes', N'Departamento') IS NULL
    ALTER TABLE dbo.Estudiantes ADD Departamento nvarchar(50) NULL;

IF COL_LENGTH(N'dbo.Estudiantes', N'AFP') IS NULL
    ALTER TABLE dbo.Estudiantes ADD AFP nvarchar(50) NULL;

IF COL_LENGTH(N'dbo.Estudiantes', N'ARS') IS NULL
    ALTER TABLE dbo.Estudiantes ADD ARS nvarchar(50) NULL;

COMMIT TRANSACTION;
