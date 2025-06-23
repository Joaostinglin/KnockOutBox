using Microsoft.EntityFrameworkCore;

namespace KnockOutBox.Extension;

public static class KnockOutBoxDatabaseExtension
{
    public static void AddKnockOutBoxSqlServer(
        this IServiceCollection services,
        string connectionString) //Connection string sent on cliets who install the package
    {
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();

        services.AddHostedService<Worker>();
        services.AddDbContext<KOBContext>(options =>
            options.UseSqlServer(connectionString));

        using var scope = services.BuildServiceProvider().CreateScope();
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = scope.ServiceProvider.GetRequiredService<KOBContext>();
        dbContext.Database.EnsureCreated();
    }

    public static void AddKnockOutBoxMySql(
        this IServiceCollection services,
        string connectionString)
    {
        //TODO: Implement this
    }
}