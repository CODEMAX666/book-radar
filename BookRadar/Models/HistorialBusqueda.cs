using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookRadar.Models;

[Table("HistorialBusquedas")]
public class HistorialBusqueda
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Autor { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Titulo { get; set; } = string.Empty;

    public int? AnioPublicacion { get; set; }

    [MaxLength(500)]
    public string? Editorial { get; set; }

    public DateTime FechaConsulta { get; set; } = DateTime.Now;
}
