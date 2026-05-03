using NotificationPetProject.Channels;

namespace NotificationPetProject.Services;

//порядок отправки уведомления
public static class ChannelPreferenceOrder
{
    public static IReadOnlyList<string> All { get; } =
    [
        NotificationChannelTypes.Push,
        NotificationChannelTypes.Sms,
        NotificationChannelTypes.Email
    ];
}
