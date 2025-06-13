using Microsoft.EntityFrameworkCore;

namespace KnockOutBox;

public static class KnockOutBoxExtension
{
    public static void AddKnockOutBox(
        this IServiceCollection services,
        string connectionString) //Connection string sent on cliets who install the package
    {
        services.AddDbContext<KOBContext>(options =>
            options.UseSqlServer(connectionString));

        var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<KOBContext>();
        dbContext.Database.EnsureCreated();
    }
}

