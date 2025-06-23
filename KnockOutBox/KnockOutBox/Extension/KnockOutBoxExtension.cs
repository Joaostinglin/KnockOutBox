namespace KnockOutBox.Extension;

public static class KnockOutBoxExtension
{
    public static void AddKnockOutBox(this IServiceCollection services)
    {
        services.AddTransient<IEnqeueEvent, EnqeueEvent>();
        services.AddHostedService<Worker>();
    }
}