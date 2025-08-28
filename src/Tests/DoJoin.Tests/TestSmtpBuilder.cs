using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using DoJoin.Core.Domain.Messages;
using DoJoin.Core.Infrastructure;
using DoJoin.Services.Localization;
using DoJoin.Services.Messages;

namespace DoJoin.Tests;

public class TestSmtpBuilder : SmtpBuilder
{
    public TestSmtpBuilder(EmailAccountSettings emailAccountSettings,
        IEmailAccountService emailAccountService,
        ILocalizationService localizationService,
        IDoJoinFileProvider fileProvider) : base(emailAccountSettings, emailAccountService, localizationService, fileProvider)
    {
    }

    public override Task<SmtpClient> BuildAsync(EmailAccount emailAccount = null)
    {
        return Task.FromResult<SmtpClient>(new TestSmtpClient());
    }

    public class TestSmtpClient : SmtpClient
    {
        public override Task<string> SendAsync(MimeMessage message,
            CancellationToken cancellationToken = default,
            ITransferProgress progress = null)
        {
            MessageIsSent = true;
            return Task.FromResult(string.Empty);
        }

        public static bool MessageIsSent { get; set; }
    }
}