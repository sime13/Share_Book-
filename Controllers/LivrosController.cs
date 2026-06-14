using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShareBook.Data;
using ShareBook.Models;

namespace ShareBook.Controllers;

public class LivrosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public LivrosController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index(string? pesquisa, int? categoriaId, int pagina = 1)
    {
        int tamanhoPagina = 12;
        var query = _context.Livros
            .Include(l => l.Categoria)
            .Include(l => l.Utilizador)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(pesquisa))
            query = query.Where(l => l.Titulo.Contains(pesquisa) || l.Autor.Contains(pesquisa));

        if (categoriaId.HasValue)
            query = query.Where(l => l.CategoriaId == categoriaId);

        int total = await query.CountAsync();

        var livros = await query
            .OrderByDescending(l => l.DataPartilha)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        ViewBag.Pesquisa = pesquisa;
        ViewBag.CategoriaId = categoriaId;
        ViewBag.PaginaAtual = pagina;
        ViewBag.TotalPaginas = (int)Math.Ceiling(total / (double)tamanhoPagina);
        ViewBag.Categorias = await _context.Categorias.OrderBy(c => c.Nome).ToListAsync();

        return View(livros);
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        var livro = await _context.Livros
            .Include(l => l.Categoria)
            .Include(l => l.Utilizador)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (livro == null) return NotFound();
        return View(livro);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Partilhar()
    {
        ViewBag.Categorias = new SelectList(_context.Categorias.OrderBy(c => c.Nome), "Id", "Nome");
        return View();
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Partilhar(Livro livro, IFormFile? capa, IFormFile? ficheiro)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categorias = new SelectList(_context.Categorias.OrderBy(c => c.Nome), "Id", "Nome");
            return View(livro);
        }

        livro.UtilizadorId = _userManager.GetUserId(User)!;
        livro.DataPartilha = DateTime.Now;

        if (capa != null && capa.Length > 0)
            livro.CapaUrl = await GuardarFicheiro(capa, "capas");

        if (ficheiro != null && ficheiro.Length > 0)
            livro.FicheiroUrl = await GuardarFicheiro(ficheiro, "livros");

        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Livro partilhado com sucesso!";
        return RedirectToAction(nameof(Detalhes), new { id = livro.Id });
    }

    [Authorize]
    public async Task<IActionResult> MeusLivros()
    {
        var userId = _userManager.GetUserId(User);
        var livros = await _context.Livros
            .Include(l => l.Categoria)
            .Where(l => l.UtilizadorId == userId)
            .OrderByDescending(l => l.DataPartilha)
            .ToListAsync();
        return View(livros);
    }

    [Authorize]
    public async Task<IActionResult> Eliminar(int id)
    {
        var userId = _userManager.GetUserId(User);
        var livro = await _context.Livros.FindAsync(id);

        if (livro == null || livro.UtilizadorId != userId)
            return Forbid();

        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Livro eliminado.";
        return RedirectToAction(nameof(MeusLivros));
    }

    // AJAX: pesquisa rápida
    [HttpGet]
    public async Task<IActionResult> PesquisaRapida(string termo)
    {
        if (string.IsNullOrWhiteSpace(termo))
            return Json(new List<object>());

        var resultados = await _context.Livros
            .Where(l => l.Titulo.Contains(termo) || l.Autor.Contains(termo))
            .Take(8)
            .Select(l => new { l.Id, l.Titulo, l.Autor, l.CapaUrl })
            .ToListAsync();

        return Json(resultados);
    }

    private async Task<string> GuardarFicheiro(IFormFile ficheiro, string pasta)
    {
        var dir = Path.Combine(_env.WebRootPath, "uploads", pasta);
        Directory.CreateDirectory(dir);
        var nome = $"{Guid.NewGuid()}{Path.GetExtension(ficheiro.FileName)}";
        var caminho = Path.Combine(dir, nome);
        using var stream = new FileStream(caminho, FileMode.Create);
        await ficheiro.CopyToAsync(stream);
        return $"/uploads/{pasta}/{nome}";
    }
}
