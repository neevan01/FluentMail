using EmailSender.Models;
using System.Collections.Generic;
using System.Linq;

namespace EmailSender.Extensions
{
    /// <summary>
    /// Fluent extension methods for building email messages
    /// </summary>
    public static class EmailMessageExtensions
    {
        public static EmailMessage From(this EmailMessage message, string email, string? displayName = null)
        {
            message.From = new EmailAddress(email, displayName);
            return message;
        }

        public static EmailMessage To(this EmailMessage message, string email, string? displayName = null)
        {
            message.To.Add(new EmailAddress(email, displayName));
            return message;
        }

        public static EmailMessage To(this EmailMessage message, IEnumerable<string> emails)
        {
            message.To.AddRange(emails.Select(e => new EmailAddress(e)));
            return message;
        }

        public static EmailMessage Cc(this EmailMessage message, string email, string? displayName = null)
        {
            message.Cc.Add(new EmailAddress(email, displayName));
            return message;
        }

        public static EmailMessage Bcc(this EmailMessage message, string email, string? displayName = null)
        {
            message.Bcc.Add(new EmailAddress(email, displayName));
            return message;
        }

        public static EmailMessage WithSubject(this EmailMessage message, string subject)
        {
            message.Subject = subject;
            return message;
        }

        public static EmailMessage WithBody(this EmailMessage message, string body, bool isHtml = false)
        {
            message.Body = body;
            message.IsHtml = isHtml;
            return message;
        }

        public static EmailMessage WithHtmlBody(this EmailMessage message, string htmlBody)
        {
            message.Body = htmlBody;
            message.IsHtml = true;
            return message;
        }

        public static EmailMessage WithAttachment(this EmailMessage message, EmailAttachment attachment)
        {
            message.Attachments ??= new List<EmailAttachment>();
            message.Attachments.Add(attachment);
            return message;
        }

        public static EmailMessage ReplyTo(this EmailMessage message, string email, string? displayName = null)
        {
            message.ReplyTo = new EmailAddress(email, displayName);
            return message;
        }
    }
}
