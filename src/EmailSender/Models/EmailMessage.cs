using System.Collections.Generic;

namespace EmailSender.Models
{
    /// <summary>
    /// Represents an email message with recipients, subject, body, and attachments
    /// </summary>
    public class EmailMessage
    {
        public EmailAddress From { get; set; } = new EmailAddress();
        public List<EmailAddress> To { get; set; } = new List<EmailAddress>();
        public List<EmailAddress> Cc { get; set; } = new List<EmailAddress>();
        public List<EmailAddress> Bcc { get; set; } = new List<EmailAddress>();
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsHtml { get; set; }
        public List<EmailAttachment>? Attachments { get; set; }
        public EmailAddress? ReplyTo { get; set; }
    }
}
