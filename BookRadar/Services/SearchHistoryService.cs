using BookRadar.Data;
using BookRadar.Models;
using BookRadar.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Services;

public class SearchHistoryService : ISearchHistoryService
{
    private readonly BookRadarDbContext _context;
    private readonly ILogger<SearchHistoryService> _logger;

    public SearchHistoryService(BookRadarDbContext context, ILogger<SearchHistoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<bool> WasSearchedRecentlyAsync(string author)
    {
        var autorParam = new SqlParameter("@Autor", author.Trim());
        var resultadoParam = new SqlParameter("@Resultado", System.Data.SqlDbType.Bit)
        {
            Direction = System.Data.ParameterDirection.Output
        };

        await _context.Database.ExecuteSqlRawAsync(
            "EXEC [dbo].[sp_VerificarBusquedaReciente] @Autor, @Resultado OUTPUT",
            autorParam, resultadoParam);

        var wasRecent = (bool)resultadoParam.Value;

        _logger.LogInformation(
            "Verificacion de busqueda reciente para '{Author}': {Result}",
            author, wasRecent ? "encontrada" : "no encontrada");

        return wasRecent;
    }

    public async Task SaveSearchResultsAsync(string author, List<BookResultViewModel> results)
    {
        if (results.Count == 0) return;

        var fechaConsulta = DateTime.Now;
        var entities = results.Select(r => new HistorialBusqueda
        {
            Autor = author.Trim(),
            Titulo = r.Titulo,
            AnioPublicacion = r.AnioPublicacion,
            Editorial = r.Editorial == "N/A" ? null : r.Editorial,
            FechaConsulta = fechaConsulta
        }).ToList();

        await _context.HistorialBusquedas.AddRangeAsync(entities);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Se guardaron {Count} resultados en el historial para el autor: {Author}",
            results.Count, author);
    }

    public async Task<List<HistorialBusqueda>> GetHistorialAsync()
    {
        return await _context.HistorialBusquedas
            .OrderByDescending(h => h.FechaConsulta)
            .ToListAsync();
    }
}
