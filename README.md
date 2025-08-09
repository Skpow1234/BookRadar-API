# BookRadar

Aplicación ASP.NET Core MVC (.NET 8) que busca libros por autor en Open Library, muestra resultados en vistas Razor fuertemente tipadas y persiste un historial en SQL Server (LocalDB) usando EF Core.

## Tecnologías

- **Backend**: .NET 8, C#, ASP.NET Core MVC
- **HTTP**: HttpClient (Typed client)
- **Data**: SQL Server LocalDB, EF Core (Code First, Migrations)
- **UI**: Bootstrap 5, Razor Views (`@model`)
- **Tests**: xUnit, FluentAssertions, Moq, EFCore.InMemory
- **Tooling**: dotnet CLI, EF Core Tools

## Estructura

```bash
src/
  BookRadar.Web/
    Controllers/LibrosController.cs
    Services/{IOpenLibraryClient, OpenLibraryClient, IBusquedaService, BusquedaService}
    Data/{AppDbContext.cs, Migrations/*}
    Domain/{Libro.cs, HistorialBusqueda.cs}
    ViewModels/{BuscarAutorInput.cs, LibroViewModel.cs, HistorialViewModel.cs}
    Views/Libros/{Buscar.cshtml, Resultados.cshtml, Historial.cshtml}
    appsettings.json
    Program.cs

tests/
  BookRadar.Tests/
    Services/{BusquedaServiceTests.cs, OpenLibraryClientTests.cs}
    Mapping/MappingTests.cs

db/
  scripts/
    01_create_table_historial.sql
```

## Configuración rápida (PowerShell)

Ejecuta estos comandos en PowerShell desde la raíz del repo.

```powershell
# 1) Restaurar paquetes
dotnet restore

# 2) Crear base de datos y aplicar migraciones (LocalDB)
dotnet tool update --global dotnet-ef --version 9.0.8
$env:ASPNETCORE_ENVIRONMENT="Development"
dotnet ef database update --project src/BookRadar.Web --startup-project src/BookRadar.Web

# 3) Ejecutar la app
cd src/BookRadar.Web
dotnet run
```

Puertos por defecto (según `Properties/launchSettings.json`):

- **HTTP**: `http://localhost:5157`
- **HTTPS**: `https://localhost:7089`

La app abrirá el navegador en el perfil activo. Ruta por defecto: `Libros/Buscar`.

Si prefieres crear la base con script manual, usa `db/scripts/01_create_table_historial.sql` en SQL Server Management Studio (SSMS) apuntando a LocalDB.

## Variables y conexión

`appsettings.json` incluye `DefaultConnection` a LocalDB:

```bash
Server=(localdb)\\MSSQLLocalDB;Database=BookRadarDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;
```

Ajusta para tu SQL Server si lo deseas.

## ¿Cómo funciona?

- Formulario en `Libros/Buscar` recibe `Autor` y envía POST a `Libros/Buscar`.
- `BusquedaService` consulta Open Library: `GET https://openlibrary.org/search.json?author={autor}`
- Se mapean campos: Titulo, AnioPublicacion, Editorial.
- Se persisten los resultados como entradas de `HistorialBusqueda` con `FechaConsulta` (UTC).
- **Anti-duplicado**: evita insertar resultados repetidos para el mismo `Autor+Titulo` en los últimos 60 segundos.
- **Stored Procedures (opcionales)**: la app intenta usar `dbo.Historial_Insert` y `dbo.Historial_Top` si existen; si no, usa EF Core.
- **UI**: Historial paginado (Anterior/Siguiente) con badge de total.
- **Logging**: mensajes informativos al consultar Open Library y al insertar historial (SP o EF).
  - Vistas principales:
    - `Resultados`: tabla de libros devueltos.
    - `Historial`: listado paginado desde DB.

## Tests

Ejecuta:

```powershell
dotnet test
```

Cubre:

- Servicio de búsqueda guarda en DB (InMemory).
- Cliente Open Library mapea respuesta.
- Mapeo `Libro` -> `LibroViewModel`.

## Notas de arquitectura

- Controladores delgados; IO en servicios (`OpenLibraryClient`, `BusquedaService`).
- DI configurada en `Program.cs` (DbContext + HttpClient + servicios).
- Migraciones automáticas en arranque (Development) vía `Database.Migrate()`.
- Vistas Razor con `@model` y validación por DataAnnotations.

## Comandos útiles (PowerShell)

```powershell
# Crear nueva migración
dotnet ef migrations add <Nombre> --project src/BookRadar.Web --startup-project src/BookRadar.Web --output-dir Data/Migrations

# Actualizar DB
dotnet ef database update --project src/BookRadar.Web --startup-project src/BookRadar.Web

# Ejecutar pruebas
dotnet test

# Crear objetos de base de datos opcionales (SPs e índice)
sqlcmd -S (localdb)\MSSQLLocalDB -d BookRadarDb -i .\db\scripts\02_stored_procedures.sql
```

## Roadmap (extras)

- Anti-duplicado (<1 min) por combinación Autor+Titulo+Fecha truncada. Implementado.
- Stored Procedures para inserción/consulta de historial. Implementado con fallback.
- Validaciones y mejoras de UI con Bootstrap. Implementado lo básico.
