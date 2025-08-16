using CrudAda.Data;
using CrudAda.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Database migrations and seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    // Seed Tipos (idempotente)
    var nomesTipos = new[]
    {
        "Normal", "Fogo", "Água", "Elétrico", "Grama", "Gelo", "Lutador", "Veneno",
        "Terrestre", "Voador", "Psíquico", "Inseto", "Pedra", "Fantasma", "Dragão",
        "Noturno", "Aço", "Fada"
    };

    var existentes = await db.Tipos.Select(t => t.Nome).ToListAsync();
    var faltantes = nomesTipos.Except(existentes).ToList();
    if (faltantes.Count > 0)
    {
        db.Tipos.AddRange(faltantes.Select(n => new Tipo { Nome = n }));
        await db.SaveChangesAsync();
    }

    var tipos = await db.Tipos.ToListAsync();
    Tipo T(string nome) => tipos.First(t => t.Nome == nome);

    // Seed Pokémons iniciais
    if (!db.Pokemons.Any())
    {
        var bulba = new Pokemon { Nome = "Bulbasaur", Numero = 1, Tipos = { T("Grama"), T("Veneno") } };
        var charmander = new Pokemon { Nome = "Charmander", Numero = 4, Tipos = { T("Fogo") } };
        var squirtle = new Pokemon { Nome = "Squirtle", Numero = 7, Tipos = { T("Água") } };

        db.Pokemons.AddRange(bulba, charmander, squirtle);
        await db.SaveChangesAsync();
    }
    else
    {
        // Completar tipos para Pokémons existentes sem associação
        var pokes = await db.Pokemons.Include(p => p.Tipos).ToListAsync();
        foreach (var p in pokes)
        {
            if (p.Tipos.Count == 0)
            {
                if (p.Numero == 1) { p.Tipos.Add(T("Grama")); p.Tipos.Add(T("Veneno")); }
                else if (p.Numero == 4) { p.Tipos.Add(T("Fogo")); }
                else if (p.Numero == 7) { p.Tipos.Add(T("Água")); }
            }
        }
        await db.SaveChangesAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();