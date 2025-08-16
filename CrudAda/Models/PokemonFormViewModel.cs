using System.ComponentModel.DataAnnotations;

namespace CrudAda.Models;

public class PokemonFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int Numero { get; set; }

    public string? ImagemPath { get; set; }

    public int[] SelectedTipoIds { get; set; } = Array.Empty<int>();

    public IEnumerable<Tipo> TodosTipos { get; set; } = Enumerable.Empty<Tipo>();
}

