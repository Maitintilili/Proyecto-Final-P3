# Registro académico

Proyecto INF-516 de la Universidad Autónoma de Santo Domingo, recinto San Francisco de Macorís. Aplicación Blazor Web App con .NET 10, interactividad de servidor, Entity Framework Core y SQL Server.

## Ejecutar

1. Abre `RegistroPersonas.csproj` en Visual Studio o usa una terminal en esta carpeta con el SDK de .NET 10.
2. Completa `Autor:Nombre` y `Autor:Matricula` en `appsettings.json`. La cadena `ConnectionStrings:Registro` apunta a `.\SQLEXPRESS` y a la base `P3` con autenticación de Windows.
3. Usa una base SQL Server que ya tenga las tres tablas de expedientes y los nueve catálogos con sus datos. Actualiza `ConnectionStrings:Registro` si la instancia o el nombre de la base son diferentes.
4. Pulsa F5 o ejecuta `dotnet run --launch-profile http` y abre [http://localhost:5001](http://localhost:5001).

Los expedientes tienen formularios en español, validación, vista de detalle, orden por nombre y páginas de diez resultados. La desactivación se registra en `Inactivo` y oculta el expediente de las vistas activas. Los catálogos se consultan desde SQL Server y sus valores fijos se concentran en `Modelos/Constantes.cs`.

Fuente del catálogo de facultades: [UASD · Facultades](https://uasd.edu.do/facultades/).
