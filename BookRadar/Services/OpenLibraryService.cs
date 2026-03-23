using System.Text.Json;
using BookRadar.Models;
using BookRadar.ViewModels;

namespace BookRadar.Services;

public class OpenLibraryService : IOpenLibraryService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenLibraryService> _logger;

    public OpenLibraryService(HttpClient httpClient, ILogger<OpenLibraryService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<BookResultViewModel>> SearchByAuthorAsync(string author)
    {
        var encodedAuthor = Uri.EscapeDataString(author.Trim());
        var requestUrl = $"search.json?author={encodedAuthor}";

        _logger.LogInformation("Consultando Open Library API para autor: {Author}", author);

        var response = await _httpClient.GetAsync(requestUrl);
        response.EnsureSuccessStatusCode();

        var jsonContent = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<OpenLibraryResponse>(jsonContent);

        if (apiResponse?.Docs == null || apiResponse.Docs.Count == 0)
        {
            _logger.LogInformation("No se encontraron resultados para el autor: {Author}", author);
            return new List<BookResultViewModel>();
        }

        var results = apiResponse.Docs
            .Where(doc => !string.IsNullOrWhiteSpace(doc.Title))
            .Select(doc => new BookResultViewModel
            {
                Titulo = doc.Title!,
                AnioPublicacion = doc.FirstPublishYear,
                Editorial = doc.Publisher?.FirstOrDefault() ?? "N/A"
            })
            .ToList();

        _logger.LogInformation("Se encontraron {Count} libros para el autor: {Author}", results.Count, author);

        return results;
    }
}
