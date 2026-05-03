using System.Text;
using Microsoft.Extensions.DependencyInjection;
using NotificationPetProject.Channels;
using NotificationPetProject.DI;
using NotificationPetProject.Services;

namespace NotificationPetProject;

internal static class Program
{
    public static async Task Main()
    {
        //сначала внедрение зависимостей
        var services = new ServiceCollection();
        services.AddNotificationSystem();

        await using var provider = services.BuildServiceProvider();

        var notificationService = provider.GetRequiredService<NotificationService>();

        //потом создание "демо" персон
        DemoPerson personOne = new("Person One", [NotificationChannelTypes.Email, NotificationChannelTypes.Sms]);

        DemoPerson personTwo = new("Person Two", [
            NotificationChannelTypes.Email,
            NotificationChannelTypes.Sms,
            NotificationChannelTypes.Push
        ]);

        //асинхронный запуск демо
        await RunDemoAsync(notificationService, personOne, personTwo);
    }

    private static async Task RunDemoAsync(NotificationService notificationService, DemoPerson normalPerson, DemoPerson quickPerson)
    {
        //сначала смотрим, какие есть каналы у каждого
        PrintPersonChannels(normalPerson);
        PrintPersonChannels(quickPerson);
        PrintPreferredChannel(normalPerson);
        PrintPreferredChannel(quickPerson);

        //потом пробуем обычную отправку с персоной 1
        await RunNormalExampleAsync(notificationService, normalPerson, NotificationChannelTypes.Email);
        //затем пробуем скорую отправку с персоной 2
        await RunQuickExampleAsync(notificationService, quickPerson);
    }

    private static void PrintPersonChannels(DemoPerson demoPerson)
    {
        //выводим все каналы, что есть у персоны
        Console.WriteLine($"Channels for {demoPerson.Name}: {string.Join(", ", demoPerson.Channels)}\n");
    }

    private static void PrintPreferredChannel(DemoPerson demoPerson)
    {
        //выводим приоритетный канал
        var preferred = PreferredChannelResolver.GetPreferredChannel(demoPerson.Channels) ?? "(none)";
        Console.WriteLine($"Preferred channel for {demoPerson.Name}: {preferred}\n");
    }

    private static async Task RunNormalExampleAsync(NotificationService notificationService, DemoPerson person, string type)
    {
        Console.WriteLine($"Test Normal for {person.Name} with channel {type}");
        await notificationService.SendNormalAsync(person.Channels, type, "Normal Message");
        Console.Write("\n");
    }

    private static async Task RunQuickExampleAsync(NotificationService notificationService, DemoPerson person)
    {
        Console.WriteLine($"Test Quick for {person.Name} with channels: {string.Join(", ", person.Channels)}");
        await notificationService.SendQuickAsync(person.Channels, "Quick Message");
        Console.Write("\n");
    }
    
    //персона для "демо"
    private class DemoPerson(string name, List<string> channels)
    {
        public string Name { get; } = name;
        public List<string> Channels { get; } = channels;
    }
}
