using Ampara.Application.Common;
using Ampara.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace Ampara.Infrastructure.Persistence;

// Development only: applies the migrations and, on an empty database, inserts the demo data from DemoData
// (team, adopters, animals with photos and adoption requests), so every screen already has something to show.
public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var db = provider.GetRequiredService<AppDbContext>();
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DatabaseInitializer));

        try
        {
            await db.Database.MigrateAsync();

            if (await db.Users.AnyAsync())
                return;

            var password = provider.GetRequiredService<IConfiguration>()["Seed:DemoPassword"];
            if (string.IsNullOrWhiteSpace(password))
            {
                logger.LogWarning("Seed:DemoPassword não configurado; os dados de demonstração não foram criados.");
                return;
            }

            await SeedAsync(db, provider.GetRequiredService<IPasswordHasher>(), provider.GetRequiredService<UploadsRoot>(), password,
                provider.GetRequiredService<TimeProvider>().GetUtcNow());
        }
        catch (Exception ex) when (ex is Npgsql.NpgsqlException or InvalidOperationException)
        {
            // Lets the API start (Swagger) even before PostgreSQL is running.
            logger.LogError(ex, "Não foi possível preparar o banco. Confira a connection string e se o PostgreSQL está rodando.");
        }
    }

    private static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher, UploadsRoot uploads, string password, DateTimeOffset now)
    {
        var data = DemoData.Build(hasher.Hash(password), now);

        // The demo photos live in uploads/animals (not versioned); an animal without its file keeps no photo.
        foreach (var item in data.Animals)
        {
            if (File.Exists(Path.Combine(uploads.Path, "animals", item.PhotoFile)))
                item.Animal.SetPhoto($"{LocalFileStorage.RequestPath}/animals/{item.PhotoFile}");
        }

        db.Users.AddRange(data.Users);
        db.Animals.AddRange(data.Animals.Select(item => item.Animal));
        db.AdoptionRequests.AddRange(data.Requests);
        await db.SaveChangesAsync();
    }
}
