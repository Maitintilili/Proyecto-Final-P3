USE [P3];
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Lote varchar(8) = LEFT(REPLACE(CONVERT(varchar(36), NEWID()), '-', ''), 8);
DECLARE @Hoy date = CAST(GETDATE() AS date);
DECLARE @Catalogos TABLE (Campo varchar(20), Posicion int, Nombre nvarchar(50), PRIMARY KEY (Campo, Posicion));

INSERT INTO @Catalogos (Campo, Posicion, Nombre)
SELECT 'Carrera', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblCarreras WHERE Inactivo = 0
UNION ALL
SELECT 'Facultad', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblFacultades WHERE Inactivo = 0
UNION ALL
SELECT 'Departamento', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblDepartamentos WHERE Inactivo = 0
UNION ALL
SELECT 'Religion', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblReligiones WHERE Inactivo = 0
UNION ALL
SELECT 'Ocupacion', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblOcupaciones WHERE Inactivo = 0
UNION ALL
SELECT 'GradoAcademico', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblGradosAcademicos WHERE Inactivo = 0
UNION ALL
SELECT 'Nacionalidad', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblNacionalidades WHERE Inactivo = 0
UNION ALL
SELECT 'AFP', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblAFP WHERE Inactivo = 0
UNION ALL
SELECT 'ARS', ROW_NUMBER() OVER (ORDER BY Id), Nombre FROM dbo.tblARS WHERE Inactivo = 0;

IF (SELECT COUNT(DISTINCT Campo) FROM @Catalogos) <> 9
    THROW 50001, N'Uno o más catálogos no tienen opciones activas.', 1;

;WITH Nombres AS (
    SELECT * FROM (VALUES
        (0, N'Ana', N'Femenino'),
        (1, N'María', N'Femenino'),
        (2, N'Lucía', N'Femenino'),
        (3, N'Sofía', N'Femenino'),
        (4, N'Daniela', N'Femenino'),
        (5, N'Valeria', N'Femenino'),
        (6, N'Gabriela', N'Femenino'),
        (7, N'Natalia', N'Femenino'),
        (8, N'Elena', N'Femenino'),
        (9, N'Camila', N'Femenino'),
        (10, N'José', N'Masculino'),
        (11, N'Juan', N'Masculino'),
        (12, N'Luis', N'Masculino'),
        (13, N'Miguel', N'Masculino'),
        (14, N'Rafael', N'Masculino'),
        (15, N'Diego', N'Masculino'),
        (16, N'Carlos', N'Masculino'),
        (17, N'Andrés', N'Masculino'),
        (18, N'Jorge', N'Masculino'),
        (19, N'Mateo', N'Masculino')
    ) AS lista(Posicion, Nombre, Sexo)
),
Apellidos AS (
    SELECT * FROM (VALUES
        (0, N'Pérez'),
        (1, N'García'),
        (2, N'Martínez'),
        (3, N'Díaz'),
        (4, N'Rodríguez'),
        (5, N'Reyes'),
        (6, N'Rosario'),
        (7, N'Santos'),
        (8, N'Peña'),
        (9, N'Vargas'),
        (10, N'Cruz'),
        (11, N'Medina'),
        (12, N'Castillo'),
        (13, N'Núñez'),
        (14, N'Guzmán'),
        (15, N'Álvarez'),
        (16, N'Peralta'),
        (17, N'Suárez'),
        (18, N'Méndez'),
        (19, N'Mejía')
    ) AS lista(Posicion, Apellido)
),
Catalogos AS (
    SELECT *, COUNT(*) OVER (PARTITION BY Campo) AS Total FROM @Catalogos
)
SELECT 10 * n.Posicion + a.Posicion % 10 + 1 AS Numero, n.Nombre, a.Apellido, n.Sexo,
       Carrera.Nombre AS Carrera,
       Facultad.Nombre AS Facultad,
       Departamento.Nombre AS Departamento,
       Religion.Nombre AS Religion,
       Ocupacion.Nombre AS Ocupacion,
       GradoAcademico.Nombre AS GradoAcademico,
       Nacionalidad.Nombre AS Nacionalidad,
       AFP.Nombre AS AFP,
       ARS.Nombre AS ARS
INTO #CargaExpedientes
FROM Nombres AS n
INNER JOIN Apellidos AS a ON a.Posicion / 10 = n.Posicion % 2
INNER JOIN Catalogos AS Carrera ON Carrera.Campo = 'Carrera'
    AND Carrera.Posicion = 1 + (n.Posicion + a.Posicion + 0) % Carrera.Total
INNER JOIN Catalogos AS Facultad ON Facultad.Campo = 'Facultad'
    AND Facultad.Posicion = 1 + (n.Posicion + a.Posicion + 1) % Facultad.Total
INNER JOIN Catalogos AS Departamento ON Departamento.Campo = 'Departamento'
    AND Departamento.Posicion = 1 + (n.Posicion + a.Posicion + 2) % Departamento.Total
INNER JOIN Catalogos AS Religion ON Religion.Campo = 'Religion'
    AND Religion.Posicion = 1 + (n.Posicion + a.Posicion + 3) % Religion.Total
INNER JOIN Catalogos AS Ocupacion ON Ocupacion.Campo = 'Ocupacion'
    AND Ocupacion.Posicion = 1 + (n.Posicion + a.Posicion + 4) % Ocupacion.Total
INNER JOIN Catalogos AS GradoAcademico ON GradoAcademico.Campo = 'GradoAcademico'
    AND GradoAcademico.Posicion = 1 + (n.Posicion + a.Posicion + 5) % GradoAcademico.Total
INNER JOIN Catalogos AS Nacionalidad ON Nacionalidad.Campo = 'Nacionalidad'
    AND Nacionalidad.Posicion = 1 + (n.Posicion + a.Posicion + 6) % Nacionalidad.Total
INNER JOIN Catalogos AS AFP ON AFP.Campo = 'AFP'
    AND AFP.Posicion = 1 + (n.Posicion + a.Posicion + 7) % AFP.Total
INNER JOIN Catalogos AS ARS ON ARS.Campo = 'ARS'
    AND ARS.Posicion = 1 + (n.Posicion + a.Posicion + 8) % ARS.Total;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Estudiantes int, @Profesores int, @Empleados int;

    INSERT INTO dbo.Estudiantes (Nombre, Apellido, Sexo, FechaNacimiento, FechaIngreso, Nacionalidad, Religion, Email, Inactivo, Matricula, Ocupacion, Carrera, TipoColegio)
    SELECT Nombre, Apellido, Sexo, DATEADD(day, -Numero * 19, DATEADD(year, -18, @Hoy)),
           DATEADD(day, -Numero * 3, @Hoy), Nacionalidad, Religion,
           CONCAT('estudiantes-', @Lote, '-', Numero, '@example.invalid'), 0,
           CONCAT('EST-', @Lote, '-', Numero), Ocupacion, Carrera, N'Público'
    FROM #CargaExpedientes;
    SET @Estudiantes = @@ROWCOUNT;

    INSERT INTO dbo.Profesores (Nombre, Apellido, Sexo, FechaNacimiento, FechaIngreso, Nacionalidad, Religion, Email, Inactivo, Codigo, Ocupacion, Facultad, GradoAcademico, CategoriaProfesoral)
    SELECT Nombre, Apellido, Sexo, DATEADD(day, -Numero * 53, DATEADD(year, -29, @Hoy)),
           DATEADD(day, -Numero * 8, @Hoy), Nacionalidad, Religion,
           CONCAT('profesores-', @Lote, '-', Numero, '@example.invalid'), 0,
           CONCAT('PRO-', @Lote, '-', Numero), Ocupacion, Facultad, GradoAcademico, N'Provisional'
    FROM #CargaExpedientes;
    SET @Profesores = @@ROWCOUNT;

    INSERT INTO dbo.Empleados (Nombre, Apellido, Sexo, FechaNacimiento, FechaIngreso, Nacionalidad, Religion, Email, Inactivo, Codigo, Departamento, AFP, ARS, SalarioMensual)
    SELECT Nombre, Apellido, Sexo, DATEADD(day, -Numero * 67, DATEADD(year, -23, @Hoy)),
           DATEADD(day, -Numero * 7, @Hoy), Nacionalidad, Religion,
           CONCAT('empleados-', @Lote, '-', Numero, '@example.invalid'), 0,
           CONCAT('EMP-', @Lote, '-', Numero), Departamento, AFP, ARS, 25000 + Numero * 175.50
    FROM #CargaExpedientes;
    SET @Empleados = @@ROWCOUNT;

    IF @Estudiantes <> 200 OR @Profesores <> 200 OR @Empleados <> 200
        THROW 50002, N'Se esperaban 200 registros por módulo.', 1;

    COMMIT TRANSACTION;
    SELECT @Estudiantes AS EstudiantesInsertados, @Profesores AS ProfesoresInsertados,
           @Empleados AS EmpleadosInsertados, @Lote AS Lote;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
DROP TABLE #CargaExpedientes;
