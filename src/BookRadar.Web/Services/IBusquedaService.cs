using BookRadar.Web.Domain;

namespace BookRadar.Web.Services;

public interface IBusquedaService
{
    Task<IReadOnlyList<Libro>> BuscarYRegistrarAsync(string autor, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<HistorialBusqueda>> ObtenerHistorialAsync(int take = 50, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<HistorialBusqueda> Items, int TotalCount)> ObtenerHistorialPaginadoAsync(int page, int pageSize, CancellationToken cancellationToken = default);
}


