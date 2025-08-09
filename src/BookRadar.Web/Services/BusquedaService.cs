using BookRadar.Web.Data;
using BookRadar.Web.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace BookRadar.Web.Services;

public sealed class BusquedaService : IBusquedaService
{
    private readonly IOpenLibraryClient _openLibraryClient;
    private readonly AppDbContext _dbContext;
    private readonly ILogger<BusquedaService> _logger;

    public BusquedaService(IOpenLibraryClient openLibraryClient, AppDbContext dbContext, ILogger<BusquedaService> logger)
    {
        _openLibraryClient = openLibraryClient;
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Libro>> BuscarYRegistrarAsync(string autor, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Buscando libros por autor {Autor}", autor);
        var libros = await _openLibraryClient.BuscarPorAutorAsync(autor, cancellationToken);

        var now = DateTime.UtcNow;
        var historialEntries = libros.Select(l => new HistorialBusqueda
        {
            Autor = autor,
            Titulo = l.Titulo,
            AnioPublicacion = l.AnioPublicacion,
            Editorial = l.Editorial,
            FechaConsulta = now
        }).ToList();

        if (historialEntries.Count == 0)
        {
            return libros;
        }

        // Anti-duplicado: no insertar si existe (Autor+Titulo) en los últimos 60 segundos
        var titles = historialEntries.Select(h => h.Titulo).Distinct().ToList();
        var cutoff = now.AddSeconds(-60);

        var recentTitles = await _dbContext.HistorialBusquedas
            .AsNoTracking()
            .Where(h => h.Autor == autor && titles.Contains(h.Titulo) && h.FechaConsulta > cutoff)
            .Select(h => h.Titulo)
            .Distinct()
            .ToListAsync(cancellationToken);

        var recentSet = recentTitles.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var toInsert = historialEntries.Where(h => !recentSet.Contains(h.Titulo)).ToList();

        if (toInsert.Count == 0)
        {
            return libros;
        }

        // Preferir SPs si estamos en SQL Server; fallback a EF Core
        if (_dbContext.Database.IsSqlServer())
        {
            try
            {
                foreach (var e in toInsert)
                {
                    var parameters = new[]
                    {
                        new SqlParameter("@Autor", e.Autor),
                        new SqlParameter("@Titulo", e.Titulo),
                        new SqlParameter("@AnioPublicacion", (object?)e.AnioPublicacion ?? DBNull.Value),
                        new SqlParameter("@Editorial", (object?)e.Editorial ?? DBNull.Value),
                        new SqlParameter("@FechaConsulta", e.FechaConsulta)
                    };

                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "EXEC dbo.Historial_Insert @Autor, @Titulo, @AnioPublicacion, @Editorial, @FechaConsulta",
                        parameters,
                        cancellationToken);
                }

                _logger.LogInformation("Insertados {Count} registros vía SPs", toInsert.Count);
                return libros;
            }
            catch
            {
                // SP no existe o falló; continuar con EF
                _logger.LogWarning("Fallo al usar SPs, usando EF Core como fallback");
            }
        }

        await _dbContext.HistorialBusquedas.AddRangeAsync(toInsert, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Insertados {Count} registros vía EF Core", toInsert.Count);
        return libros;
    }

    public async Task<IReadOnlyList<HistorialBusqueda>> ObtenerHistorialAsync(int take = 50, CancellationToken cancellationToken = default)
    {
        if (_dbContext.Database.IsSqlServer())
        {
            try
            {
                var takeParam = new SqlParameter("@Top", take);
                return await _dbContext.HistorialBusquedas
                    .FromSqlRaw("EXEC dbo.Historial_Top @Top", takeParam)
                    .AsNoTracking()
                    .ToListAsync(cancellationToken);
            }
            catch
            {
                // fallback
                _logger.LogWarning("Fallo al usar SP de listado, usando EF Core como fallback");
            }
        }

        return await _dbContext.HistorialBusquedas
            .AsNoTracking()
            .OrderByDescending(h => h.FechaConsulta)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<HistorialBusqueda> Items, int TotalCount)> ObtenerHistorialPaginadoAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = _dbContext.HistorialBusquedas.AsNoTracking();
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(h => h.FechaConsulta)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return (items, total);
    }
}


