using CrudAda.Data;
using CrudAda.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudAda.Controllers;

public class PokemonsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PokemonsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    // GET: Pokemons
    public async Task<IActionResult> Index()
    {
        var list = await _context.Pokemons
            .AsNoTracking()
            .Include(p => p.Tipos)
            .OrderBy(p => p.Numero)
            .ToListAsync();
        return View(list);
    }

    // GET: Pokemons/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var pokemon = await _context.Pokemons
            .AsNoTracking()
            .Include(p => p.Tipos)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pokemon == null) return NotFound();
        return View(pokemon);
    }

    // GET: Pokemons/Create
    public async Task<IActionResult> Create()
    {
        var vm = new PokemonFormViewModel
        {
            TodosTipos = await _context.Tipos.OrderBy(t => t.Nome).ToListAsync()
        };
        return View(vm);
    }

    // POST: Pokemons/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PokemonFormViewModel vm, IFormFile? imagem)
    {
        if (!ModelState.IsValid)
        {
            vm.TodosTipos = await _context.Tipos.OrderBy(t => t.Nome).ToListAsync();
            return View(vm);
        }

        var pokemon = new Pokemon
        {
            Nome = vm.Nome,
            Numero = vm.Numero
        };

        if (imagem != null && imagem.Length > 0)
        {
            pokemon.ImagemPath = await SaveImageAsync(imagem);
        }

        if (vm.SelectedTipoIds?.Length > 0)
        {
            var tipos = await _context.Tipos.Where(t => vm.SelectedTipoIds.Contains(t.Id)).ToListAsync();
            foreach (var t in tipos) pokemon.Tipos.Add(t);
        }

        _context.Add(pokemon);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // GET: Pokemons/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var pokemon = await _context.Pokemons
            .Include(p => p.Tipos)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pokemon == null) return NotFound();

        var vm = new PokemonFormViewModel
        {
            Id = pokemon.Id,
            Nome = pokemon.Nome,
            Numero = pokemon.Numero,
            ImagemPath = pokemon.ImagemPath,
            SelectedTipoIds = pokemon.Tipos.Select(t => t.Id).ToArray(),
            TodosTipos = await _context.Tipos.OrderBy(t => t.Nome).ToListAsync()
        };
        return View(vm);
    }

    // POST: Pokemons/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PokemonFormViewModel vm, IFormFile? imagem)
    {
        if (id != vm.Id) return NotFound();

        var existing = await _context.Pokemons
            .Include(p => p.Tipos)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (existing == null) return NotFound();

        if (!ModelState.IsValid)
        {
            vm.TodosTipos = await _context.Tipos.OrderBy(t => t.Nome).ToListAsync();
            // manter preview da imagem existente
            vm.ImagemPath = existing.ImagemPath;
            return View(vm);
        }

        existing.Nome = vm.Nome;
        existing.Numero = vm.Numero;

        if (imagem != null && imagem.Length > 0)
        {
            await DeleteImageIfExistsAsync(existing.ImagemPath);
            existing.ImagemPath = await SaveImageAsync(imagem);
        }

        // Atualiza tipos (replace)
        existing.Tipos.Clear();
        if (vm.SelectedTipoIds?.Length > 0)
        {
            var tipos = await _context.Tipos.Where(t => vm.SelectedTipoIds.Contains(t.Id)).ToListAsync();
            foreach (var t in tipos) existing.Tipos.Add(t);
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await PokemonExists(existing.Id)) return NotFound();
            else throw;
        }
        return RedirectToAction(nameof(Index));
    }

    // GET: Pokemons/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var pokemon = await _context.Pokemons
            .AsNoTracking()
            .Include(p => p.Tipos)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (pokemon == null) return NotFound();
        return View(pokemon);
    }

    // POST: Pokemons/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var pokemon = await _context.Pokemons
            .Include(p => p.Tipos)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (pokemon != null)
        {
            await DeleteImageIfExistsAsync(pokemon.ImagemPath);
            _context.Pokemons.Remove(pokemon);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> PokemonExists(int id)
    {
        return await _context.Pokemons.AnyAsync(e => e.Id == id);
    }

    private async Task<string> SaveImageAsync(IFormFile file)
    {
        var uploadsDir = Path.Combine(_env.WebRootPath, "images", "pokemons");
        if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid():N}{ext}";
        var savePath = Path.Combine(uploadsDir, fileName);
        await using (var stream = System.IO.File.Create(savePath))
        {
            await file.CopyToAsync(stream);
        }
        var relative = $"/images/pokemons/{fileName}";
        return relative;
    }

    private Task DeleteImageIfExistsAsync(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return Task.CompletedTask;
        try
        {
            var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath)) System.IO.File.Delete(fullPath);
        }
        catch
        {
            // ignorar erros de IO
        }
        return Task.CompletedTask;
    }
}
