using System.ComponentModel.DataAnnotations;

namespace CrudAda.Models;

public class Pokemon
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Range(1, 10000)]
    public int Numero { get; set; }

    [StringLength(300)]
    public string? ImagemPath { get; set; }

    public ICollection<Tipo> Tipos { get; set; } = new List<Tipo>();
}
