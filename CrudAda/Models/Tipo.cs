using System.ComponentModel.DataAnnotations;

namespace CrudAda.Models;

public class Tipo
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Nome { get; set; } = string.Empty;

    public ICollection<Pokemon> Pokemons { get; set; } = new List<Pokemon>();
}

