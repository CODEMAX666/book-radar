using BookRadar.Services;
using BookRadar.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookRadar.Controllers;

public class BooksController : Controller
{
    private readonly IOpenLibraryService _openLibraryService;
    private readonly ISearchHistoryService _historyService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(
        IOpenLibraryService openLibraryService,
        ISearchHistoryService historyService,
        ILogger<BooksController> logger)
    {
        _openLibraryService = openLibraryService;
        _historyService = historyService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var historial = await _historyService.GetHistorialAsync();

        var viewModel = new SearchViewModel
        {
            Historial = historial
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(SearchViewModel model)
    {
        var historial = await _historyService.GetHistorialAsync();
        model.Historial = historial;

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        try
        {
            var wasRecent = await _historyService.WasSearchedRecentlyAsync(model.Autor);

            if (wasRecent)
            {
                model.MensajeInfo = $"La busqueda del autor \"{model.Autor}\" ya fue realizada recientemente (hace menos de 1 minuto). " +
                                    "Se muestran los resultados previos desde el historial.";

                model.Resultados = historial
                    .Where(h => h.Autor.Equals(model.Autor.Trim(), StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(h => h.FechaConsulta)
                    .Take(100)
                    .Select(h => new BookResultViewModel
                    {
                        Titulo = h.Titulo,
                        AnioPublicacion = h.AnioPublicacion,
                        Editorial = h.Editorial ?? "N/A"
                    })
                    .ToList();

                model.BusquedaRealizada = true;
                return View("Index", model);
            }

            var results = await _openLibraryService.SearchByAuthorAsync(model.Autor);

            if (results.Count == 0)
            {
                model.MensajeInfo = $"No se encontraron libros para el autor \"{model.Autor}\".";
                model.BusquedaRealizada = true;
                return View("Index", model);
            }

            await _historyService.SaveSearchResultsAsync(model.Autor, results);

            model.Resultados = results;
            model.BusquedaRealizada = true;
            model.Historial = await _historyService.GetHistorialAsync();

            _logger.LogInformation(
                "Busqueda completada para '{Author}': {Count} resultados",
                model.Autor, results.Count);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error al consultar la API de Open Library para '{Author}'", model.Autor);
            model.MensajeError = "Error al conectar con la API de Open Library. Por favor, intente nuevamente.";
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(ex, "Timeout al consultar la API para '{Author}'", model.Autor);
            model.MensajeError = "La consulta a la API excedio el tiempo de espera. Por favor, intente nuevamente.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inesperado durante la busqueda de '{Author}'", model.Autor);
            model.MensajeError = "Ocurrio un error inesperado. Por favor, intente nuevamente.";
        }

        return View("Index", model);
    }

    [HttpGet]
    public async Task<IActionResult> Historial()
    {
        var historial = await _historyService.GetHistorialAsync();
        return View(historial);
    }
}
