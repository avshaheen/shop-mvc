using FluentAssertions;
using DoJoin.Core.Domain.Messages;
using DoJoin.Services.Messages;
using NUnit.Framework;

namespace DoJoin.Tests.DoJoin.Services.Tests.Messages;

[TestFixture]
public class EmailSenderTests : BaseDoJoinTest
{
    private IEmailSender _emailSender;

    [OneTimeSetUp]
    public void SetUp()
    {
        _emailSender = GetService<IEmailSender>();
    }

    [Test]
    public async Task CanSendEmail()
    {
        TestSmtpBuilder.TestSmtpClient.MessageIsSent = false;

        var emailAccount = new EmailAccount
        {
            Id = 1,
            Email = DoJoinTestsDefaults.AdminEmail,
            DisplayName = "Test name",
            Host = "smtp.test.com",
            Port = 25,
            Username = "test_user",
            Password = "test_password",
            EnableSsl = false
        };

        var subject = "Test subject";
        var body = "Test body";
        var fromAddress = DoJoinTestsDefaults.AdminEmail;
        var fromName = "From name";
        var toAddress = "test@test.com";
        var toName = "To name";
        var replyToAddress = DoJoinTestsDefaults.AdminEmail;
        var replyToName = "Reply to name";
        var bcc = new[] { DoJoinTestsDefaults.AdminEmail };
        var cc = new[] { DoJoinTestsDefaults.AdminEmail };

        await _emailSender.SendEmailAsync(emailAccount, subject, body,
            fromAddress, fromName, toAddress, toName,
            replyToAddress, replyToName, bcc, cc);

        TestSmtpBuilder.TestSmtpClient.MessageIsSent.Should().BeTrue();
    }
}