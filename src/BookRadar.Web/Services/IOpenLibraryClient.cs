using BookRadar.Web.Domain;

namespace BookRadar.Web.Services;

public interface IOpenLibraryClient
{
    Task<IReadOnlyList<Libro>> BuscarPorAutorAsync(string nombreAutor, CancellationToken cancellationToken = default);
}


