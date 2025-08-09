using BookRadar.Web.Data;
using BookRadar.Web.Domain;
using BookRadar.Web.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Microsoft.Extensions.Logging.Abstractions;

namespace BookRadar.Tests.Services;

public class BusquedaServiceTests
{
    [Fact]
    public async Task BuscarYRegistrarAsync_Should_Save_Results_To_DB()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var db = new AppDbContext(options);

        var mockClient = new Mock<IOpenLibraryClient>();
        mockClient.Setup(c => c.BuscarPorAutorAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Libro>
            {
                new Libro { Titulo = "Cien años de soledad", AnioPublicacion = 1967, Editorial = "Sudamericana" }
            });

        var sut = new BusquedaService(mockClient.Object, db, NullLogger<BusquedaService>.Instance);

        var result = await sut.BuscarYRegistrarAsync("Gabriel García Márquez");

        result.Should().HaveCount(1);
        db.HistorialBusquedas.Count().Should().Be(1);
    }
}


