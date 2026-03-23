namespace BookRadar.ViewModels;

public class BookResultViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public int? AnioPublicacion { get; set; }
    public string Editorial { get; set; } = "N/A";
}
