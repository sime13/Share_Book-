using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ShareBook.Models;

namespace ShareBook.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Livro> Livros { get; set; }
    public DbSet<Categoria> Categorias { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nome = "Romance" },
            new Categoria { Id = 2, Nome = "Ciência" },
            new Categoria { Id = 3, Nome = "História" },
            new Categoria { Id = 4, Nome = "Tecnologia" },
            new Categoria { Id = 5, Nome = "Educação" },
            new Categoria { Id = 6, Nome = "Literatura" },
            new Categoria { Id = 7, Nome = "Outro" }
        );
    }
}
