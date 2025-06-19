using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace KnockOutBox;

public static class KnockOutBoxExtension
{
    public static void AddKnockOutBox(
        this IServiceCollection services,
        string connectionString) //Connection string sent on cliets who install the package
    {
        //dependency injection commit 1
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();
        
        services.AddHostedService<Worker>();
        services.AddDbContext<KOBContext>(options =>
            options.UseSqlServer(connectionString));

        using var scope = services.BuildServiceProvider().CreateScope();
        var serviceProvider = services.BuildServiceProvider();
        var dbContext = scope.ServiceProvider.GetRequiredService<KOBContext>();
        dbContext.Database.EnsureCreated();
    }
}