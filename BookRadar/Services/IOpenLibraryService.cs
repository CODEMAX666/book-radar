using BookRadar.ViewModels;

namespace BookRadar.Services;

public interface IOpenLibraryService
{
    Task<List<BookResultViewModel>> SearchByAuthorAsync(string author);
}
