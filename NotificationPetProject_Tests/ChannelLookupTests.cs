using NotificationPetProject.Channels;
using NotificationPetProject.Routing;
using NotificationPetProject_Tests.TestDoubles;

namespace NotificationPetProject_Tests;

[TestFixture]
public sealed class ChannelLookupTests
{
    [Test]
    public void Lookup_Hit()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sut = new ChannelLookup([email]);

        Assert.Multiple(() =>
        {
            Assert.That(sut.Resolve("email"), Is.SameAs(email));
            Assert.That(sut.Resolve(" Email "), Is.SameAs(email));
        });
    }

    [Test]
    public void Lookup_Miss()
    {
        var sut = new ChannelLookup([new RecordingNotificationChannel(NotificationChannelTypes.Email)]);
        Assert.That(sut.Resolve(NotificationChannelTypes.Sms), Is.Null);
    }

    [Test]
    public void Lookup_Duplicate_Throws()
    {
        var a = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var b = new RecordingNotificationChannel(NotificationChannelTypes.Email);

        var ex = Assert.Throws<InvalidOperationException>(() => _ = new ChannelLookup([a, b]));
        Assert.That(ex!.Message, Does.Contain(NotificationChannelTypes.Email));
    }
}
