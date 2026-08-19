using System.ComponentModel.DataAnnotations;

namespace _19._08.Models;

public class Animal
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Especie { get; set; } = string.Empty;

    [StringLength(80)]
    public string? Raca { get; set; }

    [Range(0, 100)]
    public int Idade { get; set; }

    [StringLength(30)]
    public string? Sexo { get; set; }

    [StringLength(100)]
    public string? NomeTutor { get; set; }

    [Phone, StringLength(30)]
    public string? TelefoneTutor { get; set; }
}
