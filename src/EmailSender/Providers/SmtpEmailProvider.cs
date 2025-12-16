using EmailSender.Abstractions;
using EmailSender.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace EmailSender.Providers
{
    /// <summary>
    /// SMTP email provider using MailKit
    /// </summary>
    public class SmtpEmailProvider : IEmailProvider
    {
        private readonly SmtpOptions _options;

        public SmtpEmailProvider(SmtpOptions options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }

        public async Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            Exception? lastException = null;

            for (int attempt = 0; attempt <= _options.MaxRetries; attempt++)
            {
                try
                {
                    var mimeMessage = CreateMimeMessage(message);

                    using var client = new SmtpClient();
                    await client.ConnectAsync(_options.Host, _options.Port, _options.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.None, cancellationToken);

                    if (!string.IsNullOrEmpty(_options.Username))
                    {
                        await client.AuthenticateAsync(_options.Username, _options.Password, cancellationToken);
                    }

                    var response = await client.SendAsync(mimeMessage, cancellationToken);
                    await client.DisconnectAsync(true, cancellationToken);

                    return EmailResult.Success(response);
                }
                catch (Exception ex)
                {
                    lastException = ex;

                    if (attempt < _options.MaxRetries)
                    {
                        var delay = _options.RetryDelayMs * (int)Math.Pow(2, attempt);
                        await Task.Delay(delay, cancellationToken);
                    }
                }
            }

            return EmailResult.Failure(lastException?.Message ?? "Failed to send email after retries");
        }

        private MimeMessage CreateMimeMessage(EmailMessage message)
        {
            var mimeMessage = new MimeMessage();

            mimeMessage.From.Add(new MailboxAddress(message.From.DisplayName, message.From.Email));

            foreach (var to in message.To)
                mimeMessage.To.Add(new MailboxAddress(to.DisplayName, to.Email));

            foreach (var cc in message.Cc)
                mimeMessage.Cc.Add(new MailboxAddress(cc.DisplayName, cc.Email));

            foreach (var bcc in message.Bcc)
                mimeMessage.Bcc.Add(new MailboxAddress(bcc.DisplayName, bcc.Email));

            if (message.ReplyTo != null)
                mimeMessage.ReplyTo.Add(new MailboxAddress(message.ReplyTo.DisplayName, message.ReplyTo.Email));

            mimeMessage.Subject = message.Subject;

            var bodyBuilder = new BodyBuilder();
            if (message.IsHtml)
                bodyBuilder.HtmlBody = message.Body;
            else
                bodyBuilder.TextBody = message.Body;

            if (message.Attachments != null && message.Attachments.Any())
            {
                foreach (var attachment in message.Attachments)
                {
                    bodyBuilder.Attachments.Add(attachment.FileName, attachment.Content);
                }
            }

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            return mimeMessage;
        }
    }
}
