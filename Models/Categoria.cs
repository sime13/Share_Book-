using System.ComponentModel.DataAnnotations;

namespace ShareBook.Models;

public class Categoria
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório")]
    [StringLength(100)]
    [Display(Name = "Categoria")]
    public string Nome { get; set; } = string.Empty;

    public ICollection<Livro> Livros { get; set; } = [];
}
