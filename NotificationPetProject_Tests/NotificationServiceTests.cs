using NotificationPetProject.Channels;
using NotificationPetProject.Routing;
using NotificationPetProject.Services;
using NotificationPetProject_Tests.TestDoubles;

namespace NotificationPetProject_Tests;

[TestFixture]
public sealed class NotificationServiceTests
{
    private const string TestMessage = "test";

    [Test]
    public async Task Normal_OneChannel()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sms = new RecordingNotificationChannel(NotificationChannelTypes.Sms);
        var sut = new NotificationService(new ChannelLookup([email, sms]));

        await sut.SendNormalAsync(
            [NotificationChannelTypes.Email, NotificationChannelTypes.Sms],
            NotificationChannelTypes.Email,
            TestMessage);

        Assert.Multiple(() =>
        {
            Assert.That(email.Messages, Is.EqualTo(new List<string> { TestMessage }));
            Assert.That(sms.Messages, Is.Empty);
        });
    }

    [Test]
    public void Normal_BadSelection_Throws()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sut = new NotificationService(new ChannelLookup([email]));

        var ex = Assert.Throws<ArgumentException>(() =>
            sut.SendNormalAsync([NotificationChannelTypes.Sms], NotificationChannelTypes.Email, TestMessage).GetAwaiter()
                .GetResult());

        Assert.That(ex!.ParamName, Is.EqualTo("selectedChannelType"));
    }

    [Test]
    public void Normal_NoChannels_Throws()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sut = new NotificationService(new ChannelLookup([email]));

        var ex = Assert.Throws<ArgumentException>(() =>
            sut.SendNormalAsync([], NotificationChannelTypes.Email, TestMessage).GetAwaiter().GetResult());

        Assert.That(ex!.ParamName, Is.EqualTo("selectedChannelType"));
    }

    [Test]
    public void Normal_Unregistered_Throws()
    {
        var sms = new RecordingNotificationChannel(NotificationChannelTypes.Sms);
        var sut = new NotificationService(new ChannelLookup([sms]));

        var ex = Assert.Throws<ArgumentException>(() =>
            sut.SendNormalAsync([NotificationChannelTypes.Email], NotificationChannelTypes.Email, TestMessage).GetAwaiter()
                .GetResult());

        Assert.That(ex!.ParamName, Is.EqualTo("selectedChannelType"));
    }

    [Test]
    public async Task Quick_AllChannels()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sms = new RecordingNotificationChannel(NotificationChannelTypes.Sms);
        var sut = new NotificationService(new ChannelLookup([email, sms]));

        await sut.SendQuickAsync([NotificationChannelTypes.Email, NotificationChannelTypes.Sms], TestMessage);

        Assert.Multiple(() =>
        {
            Assert.That(email.Messages, Is.EqualTo(new List<string> { TestMessage }));
            Assert.That(sms.Messages, Is.EqualTo(new List<string> { TestMessage }));
        });
    }

    [Test]
    public async Task Quick_IgnoresUnknown()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sut = new NotificationService(new ChannelLookup([email]));

        await sut.SendQuickAsync(["Telegram", NotificationChannelTypes.Email], TestMessage);

        Assert.That(email.Messages, Is.EqualTo(new List<string> { TestMessage }));
    }

    [Test]
    public async Task Quick_Dedupes()
    {
        var email = new RecordingNotificationChannel(NotificationChannelTypes.Email);
        var sut = new NotificationService(new ChannelLookup([email]));

        await sut.SendQuickAsync(["Email", "email", "EMAIL"], TestMessage);

        Assert.That(email.Messages, Is.EqualTo(new List<string> { TestMessage }));
    }

    [Test]
    public void Normal_NullChannels_Throws()
    {
        var sut = new NotificationService(new ChannelLookup([new RecordingNotificationChannel(NotificationChannelTypes.Email)]));

        var ex = Assert.Throws<ArgumentNullException>(() =>
            sut.SendNormalAsync(null!, NotificationChannelTypes.Email, TestMessage).GetAwaiter().GetResult());

        Assert.That(ex!.ParamName, Is.EqualTo("userChannelTypes"));
    }

    [Test]
    public void Quick_EmptyMessage_Throws()
    {
        var sut = new NotificationService(new ChannelLookup([new RecordingNotificationChannel(NotificationChannelTypes.Email)]));

        var ex = Assert.Throws<ArgumentException>(() =>
            sut.SendQuickAsync([NotificationChannelTypes.Email], "").GetAwaiter().GetResult());

        Assert.That(ex!.ParamName, Is.EqualTo("message"));
    }
}
