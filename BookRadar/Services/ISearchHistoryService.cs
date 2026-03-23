using BookRadar.Models;
using BookRadar.ViewModels;

namespace BookRadar.Services;

public interface ISearchHistoryService
{
    Task<bool> WasSearchedRecentlyAsync(string author);
    Task SaveSearchResultsAsync(string author, List<BookResultViewModel> results);
    Task<List<HistorialBusqueda>> GetHistorialAsync();
}
