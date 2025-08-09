using System.Net.Http.Json;
using BookRadar.Web.Domain;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;

namespace BookRadar.Web.Services;

public sealed class OpenLibraryClient : IOpenLibraryClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenLibraryClient> _logger;

    public OpenLibraryClient(HttpClient httpClient, ILogger<OpenLibraryClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<Libro>> BuscarPorAutorAsync(string nombreAutor, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(nombreAutor))
        {
            return Array.Empty<Libro>();
        }

        var url = $"search.json?author={Uri.EscapeDataString(nombreAutor)}";
        _logger.LogInformation("Consultando OpenLibrary por autor {Autor}", nombreAutor);

        var response = await _httpClient.GetFromJsonAsync<SearchResponse>(url, cancellationToken);
        if (response?.Docs == null || response.Docs.Count == 0)
        {
            _logger.LogInformation("OpenLibrary sin resultados para autor {Autor}", nombreAutor);
            return Array.Empty<Libro>();
        }

        var libros = response.Docs
            .Select(d => new Libro
            {
                Titulo = d.Title ?? "(Sin título)",
                AnioPublicacion = d.FirstPublishYear,
                Editorial = d.Publisher?.FirstOrDefault()
            })
            .ToList();

        _logger.LogInformation("OpenLibrary devolvió {Count} resultados para autor {Autor}", libros.Count, nombreAutor);
        return libros;
    }

    private sealed class SearchResponse
    {
        public List<SearchDoc> Docs { get; set; } = new();
    }

    private sealed class SearchDoc
    {
        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }

        [JsonPropertyName("publisher")]
        public List<string>? Publisher { get; set; }
    }
}


