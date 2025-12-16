using System.IO;

namespace EmailSender.Models
{
    /// <summary>
    /// Represents an email attachment
    /// </summary>
    public class EmailAttachment
    {
        public string FileName { get; set; } = string.Empty;
        public Stream Content { get; set; } = Stream.Null;
        public string? ContentType { get; set; }

        public EmailAttachment() { }

        public EmailAttachment(string fileName, Stream content, string? contentType = null)
        {
            FileName = fileName;
            Content = content;
            ContentType = contentType;
        }
    }
}
