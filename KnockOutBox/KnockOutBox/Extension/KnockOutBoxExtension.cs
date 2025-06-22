using Microsoft.Extensions.DependencyInjection;

namespace KnockOutBox.Extension;

public static class KnockOutBoxExtension
{
    public static void AddKnockOutBox(this IServiceCollection services)
    {
        //dependency injection commit 1
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();
        services.AddHostedService<Worker>();
    }
}