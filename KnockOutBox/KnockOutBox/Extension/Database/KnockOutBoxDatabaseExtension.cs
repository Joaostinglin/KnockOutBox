using KnockOutBox.Messaging.RabbitMQ;
using KnockOutBox.Strategy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace KnockOutBox.Extension;

public static class KnockOutBoxDatabaseExtension
{
    public static IServiceCollection AddKnockOutBoxSqlServer(
        this IServiceCollection services,
        string connectionString) //Connection string sent on cliets who install the package
    {
        services.AddDbContext<KOBContext>(options =>
            options.UseSqlServer(connectionString));

        using var scope = services.BuildServiceProvider().CreateScope();
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = scope.ServiceProvider.GetRequiredService<KOBContext>();
        dbContext.Database.EnsureCreated();

        return services;
    }

    public static void AddKnockOutBoxMySql(
        this IServiceCollection services,
        string connectionString)
    {
        //TODO: Implement this
    }
}