using Microsoft.Extensions.DependencyInjection;
using NotificationPetProject.Channels;
using NotificationPetProject.Routing;
using NotificationPetProject.Services;

namespace NotificationPetProject.DI;

//для внедрения зависимостей
public static class NotificationDependencyInjection
{
    public static void AddNotificationSystem(this IServiceCollection services)
    {
        services.AddSingleton<INotificationChannel, EmailNotificationChannel>();
        services.AddSingleton<INotificationChannel, SmsNotificationChannel>();
        services.AddSingleton<INotificationChannel, PushNotificationChannel>();

        services.AddSingleton<ChannelLookup>();
        services.AddSingleton<NotificationService>();
    }
}
