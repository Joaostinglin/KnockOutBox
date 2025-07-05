namespace KnockOutBox.Extension;

public static class KnockOutBoxExtension
{
    public static IServiceCollection AddKnockOutBox(this IServiceCollection services)
    {
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();
        return services;
    }
}