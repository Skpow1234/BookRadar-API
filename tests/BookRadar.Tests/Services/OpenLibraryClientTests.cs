using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using BookRadar.Web.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookRadar.Tests.Services;

public class OpenLibraryClientTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        public FakeHandler(HttpResponseMessage response) => _response = response;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_response);
    }

    [Fact]
    public async Task BuscarPorAutorAsync_Should_Map_Results()
    {
        var json = """
        { "docs": [ { "title": "Libro A", "first_publish_year": 2001, "publisher": ["Ed A"] } ] }
        """;
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json)
        };
        response.Content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

        var httpClient = new HttpClient(new FakeHandler(response)) { BaseAddress = new Uri("https://openlibrary.org/") };
        var client = new OpenLibraryClient(httpClient, NullLogger<OpenLibraryClient>.Instance);

        var result = await client.BuscarPorAutorAsync("autor");

        result.Should().HaveCount(1);
        result[0].Titulo.Should().Be("Libro A");
        result[0].AnioPublicacion.Should().Be(2001);
        result[0].Editorial.Should().Be("Ed A");
    }
}


