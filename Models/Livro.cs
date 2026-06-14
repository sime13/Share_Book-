using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace ShareBook.Models;

public class Livro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(200)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "O autor é obrigatório")]
    [StringLength(150)]
    public string Autor { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    [StringLength(20)]
    public string? ISBN { get; set; }

    [Display(Name = "Ano de Publicação")]
    public int? AnoPublicacao { get; set; }

    [Display(Name = "Capa")]
    public string? CapaUrl { get; set; }

    [Display(Name = "Ficheiro PDF")]
    public string? FicheiroUrl { get; set; }

    [Display(Name = "Data de Partilha")]
    public DateTime DataPartilha { get; set; } = DateTime.Now;

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public string UtilizadorId { get; set; } = string.Empty;
    public IdentityUser? Utilizador { get; set; }

    [NotMapped]
    public int Downloads { get; set; }
}
