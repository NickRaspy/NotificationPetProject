using NotificationPetProject.Channels;

namespace NotificationPetProject.Services;

//получение приоритетного канала по указанному порядку
public static class PreferredChannelResolver
{
    public static string? GetPreferredChannel(List<string> channels)
    {
        ArgumentNullException.ThrowIfNull(channels);
        if (channels.Count == 0)
            return null;

        return (from preferredKind in ChannelPreferenceOrder.All
            from available in channels
            where string.Equals(preferredKind, available, StringComparison.OrdinalIgnoreCase)
            select preferredKind).FirstOrDefault();
    }
}
