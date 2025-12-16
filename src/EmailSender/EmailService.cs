using EmailSender.Abstractions;
using EmailSender.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace EmailSender
{
    /// <summary>
    /// Main email service implementation
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IEmailProvider _provider;
        private readonly ILogger<EmailService>? _logger;
        private readonly long _maxAttachmentSize;
        private static readonly Regex EmailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public EmailService(IEmailProvider provider, ILogger<EmailService>? logger = null, long maxAttachmentSize = 20 * 1024 * 1024)
        {
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));
            _logger = logger;
            _maxAttachmentSize = maxAttachmentSize;
        }

        public EmailService(IEmailProvider provider, long maxAttachmentSize)
            : this(provider, null, maxAttachmentSize)
        {
        }

        public async Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
        {
            try
            {
                var validationError = ValidateMessage(message);
                if (validationError != null)
                    return EmailResult.Failure(validationError);

                _logger?.LogInformation("Sending email to {RecipientCount} recipient(s)", message.To.Count);

                var result = await _provider.SendAsync(message, cancellationToken);

                if (result.IsSuccess)
                    _logger?.LogInformation("Email sent successfully. MessageId: {MessageId}", result.MessageId);
                else
                    _logger?.LogError("Failed to send email: {ErrorMessage}", result.ErrorMessage);

                return result;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Unexpected error sending email");
                return EmailResult.Failure($"Unexpected error: {ex.Message}");
            }
        }

        private string? ValidateMessage(EmailMessage message)
        {
            if (message == null)
                return "Email message cannot be null";

            if (string.IsNullOrWhiteSpace(message.From?.Email) || !EmailRegex.IsMatch(message.From.Email))
                return "Valid sender email is required";

            if (message.To == null || message.To.Count == 0)
                return "At least one recipient is required";

            foreach (var recipient in message.To.Concat(message.Cc ?? Enumerable.Empty<EmailAddress>()).Concat(message.Bcc ?? Enumerable.Empty<EmailAddress>()))
            {
                if (string.IsNullOrWhiteSpace(recipient.Email) || !EmailRegex.IsMatch(recipient.Email))
                    return $"Invalid email address: {recipient.Email}";
            }

            if (message.Attachments != null && message.Attachments.Any())
            {
                long totalSize = 0;
                foreach (var attachment in message.Attachments)
                {
                    if (attachment.Content.CanSeek)
                        totalSize += attachment.Content.Length;
                }

                if (totalSize > _maxAttachmentSize)
                    return $"Total attachment size ({totalSize / 1024 / 1024}MB) exceeds limit ({_maxAttachmentSize / 1024 / 1024}MB)";
            }

            return null;
        }
    }
}
