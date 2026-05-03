using NotificationPetProject.Channels;
using NotificationPetProject.Services;

namespace NotificationPetProject_Tests;

[TestFixture]
public sealed class PreferredChannelResolverTests
{
    [Test]
    public void Preferred_Empty_IsNull()
    {
        var result = PreferredChannelResolver.GetPreferredChannel([]);
        Assert.That(result, Is.Null);
    }

    [Test]
    public void Preferred_NullList_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            PreferredChannelResolver.GetPreferredChannel(null!));
    }

    [Test]
    public void Preferred_AllTypes_IsPush()
    {
        var channels = new List<string>
            { NotificationChannelTypes.Email, NotificationChannelTypes.Sms, NotificationChannelTypes.Push };
        Assert.That(PreferredChannelResolver.GetPreferredChannel(channels), Is.EqualTo(NotificationChannelTypes.Push));
    }

    [Test]
    public void Preferred_NoPush_IsSms()
    {
        var channels = new List<string> { NotificationChannelTypes.Email, NotificationChannelTypes.Sms };
        Assert.That(PreferredChannelResolver.GetPreferredChannel(channels), Is.EqualTo(NotificationChannelTypes.Sms));
    }

    [Test]
    public void Preferred_OnlyEmail()
    {
        var channels = new List<string> { NotificationChannelTypes.Email };
        Assert.That(PreferredChannelResolver.GetPreferredChannel(channels),
            Is.EqualTo(NotificationChannelTypes.Email));
    }

    [Test]
    public void Preferred_IgnoreCase()
    {
        var channels = new List<string> { "push", "EMAIL" };
        Assert.That(PreferredChannelResolver.GetPreferredChannel(channels),
            Is.EqualTo(NotificationChannelTypes.Push));
    }

    [Test]
    public void Preferred_Unknown_IsNull()
    {
        var channels = new List<string> { "Telegram", "Max" };
        Assert.That(PreferredChannelResolver.GetPreferredChannel(channels), Is.Null);
    }
}
