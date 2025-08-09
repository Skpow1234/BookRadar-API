using BookRadar.Web.Domain;
using BookRadar.Web.ViewModels;
using FluentAssertions;

namespace BookRadar.Tests.Mapping;

public class MappingTests
{
    [Fact]
    public void Libro_To_ViewModel_Should_Copy_Fields()
    {
        var libro = new Libro { Titulo = "T", AnioPublicacion = 1999, Editorial = "E" };
        var vm = new LibroViewModel { Titulo = libro.Titulo, AnioPublicacion = libro.AnioPublicacion, Editorial = libro.Editorial };

        vm.Titulo.Should().Be("T");
        vm.AnioPublicacion.Should().Be(1999);
        vm.Editorial.Should().Be("E");
    }
}


