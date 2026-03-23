using System.ComponentModel.DataAnnotations;
using BookRadar.Models;

namespace BookRadar.ViewModels;

public class SearchViewModel
{
    [Required(ErrorMessage = "Debe ingresar el nombre del autor.")]
    [MinLength(2, ErrorMessage = "El nombre del autor debe tener al menos 2 caracteres.")]
    [MaxLength(200, ErrorMessage = "El nombre del autor no puede exceder 200 caracteres.")]
    [Display(Name = "Nombre del Autor")]
    public string Autor { get; set; } = string.Empty;

    public List<BookResultViewModel> Resultados { get; set; } = new();

    public List<HistorialBusqueda> Historial { get; set; } = new();

    public string? MensajeError { get; set; }

    public string? MensajeInfo { get; set; }

    public bool BusquedaRealizada { get; set; }
}
