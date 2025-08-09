using BookRadar.Web.Domain;
using BookRadar.Web.Services;
using BookRadar.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookRadar.Web.Controllers;

public class LibrosController : Controller
{
    private readonly IBusquedaService _busquedaService;

    public LibrosController(IBusquedaService busquedaService)
    {
        _busquedaService = busquedaService;
    }

    [HttpGet]
    public IActionResult Buscar()
    {
        return View(new BuscarAutorInput());
    }

    [HttpPost]
    public async Task<IActionResult> Buscar(BuscarAutorInput input, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        input.Autor = input.Autor.Trim();
        if (string.IsNullOrWhiteSpace(input.Autor))
        {
            ModelState.AddModelError("Autor", "El autor es requerido.");
            return View(input);
        }

        var resultados = await _busquedaService.BuscarYRegistrarAsync(input.Autor, cancellationToken);
        var vm = resultados.Select(l => new LibroViewModel
        {
            Titulo = l.Titulo,
            AnioPublicacion = l.AnioPublicacion,
            Editorial = l.Editorial
        }).ToList();

        return View("Resultados", vm);
    }

    [HttpGet]
    public async Task<IActionResult> Historial(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var (items, total) = await _busquedaService.ObtenerHistorialPaginadoAsync(page, pageSize, cancellationToken);
        var vm = items.Select(h => new HistorialViewModel
        {
            Autor = h.Autor,
            Titulo = h.Titulo,
            AnioPublicacion = h.AnioPublicacion,
            Editorial = h.Editorial,
            FechaConsulta = h.FechaConsulta
        }).ToList();

        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total = total;
        return View(vm);
    }
}


