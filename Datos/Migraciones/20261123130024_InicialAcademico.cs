using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RegistroPersonas.Datos.Migraciones
{
    /// <inheritdoc />
    public partial class InicialAcademico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "RegistroSequence");

            migrationBuilder.CreateTable(
                name: "Empleados",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [RegistroSequence]"),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Cedula = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EstadoCivil = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TipoSangre = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SalarioMensual = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Departamento = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NombreContactoEmergencia = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    TelefonoContactoEmergencia = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    AFP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ARS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empleados", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estudiantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [RegistroSequence]"),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Cedula = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EstadoCivil = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TipoSangre = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Matricula = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ocupacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NombrePadre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    NombreMadre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    TipoColegio = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Carrera = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estudiantes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Profesores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false, defaultValueSql: "NEXT VALUE FOR [RegistroSequence]"),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Nombre = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Cedula = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: true),
                    Sexo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    EstadoCivil = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    TipoSangre = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Religion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Telefono = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Codigo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Ocupacion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TituloGrado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GradoAcademico = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CategoriaProfesoral = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Facultad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Profesores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblAFP",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblAFP", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblARS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblARS", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblCarreras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblCarreras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblDepartamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblDepartamentos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblFacultades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblFacultades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblGradosAcademicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblGradosAcademicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblNacionalidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblNacionalidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblOcupaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblOcupaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblReligiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Inactivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblReligiones", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "tblAFP",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Popular" },
                    { 2, "Siembra" },
                    { 3, "Crecer" },
                    { 4, "Reservas" }
                });

            migrationBuilder.InsertData(
                table: "tblARS",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "SeNaSa" },
                    { 2, "Humano" },
                    { 3, "Palic" },
                    { 4, "Universal" }
                });

            migrationBuilder.InsertData(
                table: "tblCarreras",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Informática" },
                    { 2, "Medicina" },
                    { 3, "Derecho" },
                    { 4, "Contabilidad" },
                    { 5, "Educación Inicial" },
                    { 6, "Ingeniería Civil" }
                });

            migrationBuilder.InsertData(
                table: "tblDepartamentos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Admisiones" },
                    { 2, "Registro" },
                    { 3, "Biblioteca" },
                    { 4, "Recursos Humanos" },
                    { 5, "Tecnología" },
                    { 6, "Contabilidad" }
                });

            migrationBuilder.InsertData(
                table: "tblFacultades",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Humanidades" },
                    { 2, "Ciencias" },
                    { 3, "Ciencias Económicas y Sociales" },
                    { 4, "Ciencias Jurídicas y Políticas" },
                    { 5, "Ingeniería y Arquitectura" },
                    { 6, "Ciencias de la Salud" },
                    { 7, "Ciencias Agronómicas y Veterinarias" },
                    { 8, "Artes" },
                    { 9, "Ciencias de la Educación" }
                });

            migrationBuilder.InsertData(
                table: "tblGradosAcademicos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Licenciatura" },
                    { 2, "Ingeniería" },
                    { 3, "Maestría" },
                    { 4, "Doctorado" }
                });

            migrationBuilder.InsertData(
                table: "tblNacionalidades",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Dominicana" },
                    { 2, "Haitiana" },
                    { 3, "Venezolana" },
                    { 4, "Colombiana" },
                    { 5, "Estadounidense" },
                    { 6, "Española" },
                    { 7, "Otra" }
                });

            migrationBuilder.InsertData(
                table: "tblOcupaciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Abogacía" },
                    { 2, "Administración" },
                    { 3, "Contabilidad" },
                    { 4, "Docencia" },
                    { 5, "Enfermería" },
                    { 6, "Estudiante" },
                    { 7, "Informática" },
                    { 8, "Ingeniería" },
                    { 9, "Medicina" },
                    { 10, "Comercio" }
                });

            migrationBuilder.InsertData(
                table: "tblReligiones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Católica" },
                    { 2, "Evangélica" },
                    { 3, "Adventista" },
                    { 4, "Otra" },
                    { 5, "Ninguna" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Empleados");

            migrationBuilder.DropTable(
                name: "Estudiantes");

            migrationBuilder.DropTable(
                name: "Profesores");

            migrationBuilder.DropTable(
                name: "tblAFP");

            migrationBuilder.DropTable(
                name: "tblARS");

            migrationBuilder.DropTable(
                name: "tblCarreras");

            migrationBuilder.DropTable(
                name: "tblDepartamentos");

            migrationBuilder.DropTable(
                name: "tblFacultades");

            migrationBuilder.DropTable(
                name: "tblGradosAcademicos");

            migrationBuilder.DropTable(
                name: "tblNacionalidades");

            migrationBuilder.DropTable(
                name: "tblOcupaciones");

            migrationBuilder.DropTable(
                name: "tblReligiones");

            migrationBuilder.DropSequence(
                name: "RegistroSequence");
        }
    }
}
