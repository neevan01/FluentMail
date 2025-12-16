namespace EmailSender.Models
{
    /// <summary>
    /// Configuration options for SMTP email provider
    /// </summary>
    public class SmtpOptions
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; } = 587;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool UseSsl { get; set; } = true;
        public string? DefaultFromEmail { get; set; }
        public string? DefaultFromName { get; set; }
        /// <summary>
        /// Maximum total attachment size in bytes (default: 20MB to account for encoding)
        /// Gmail limit is 25MB, but base64 encoding adds ~33% overhead
        /// </summary>
        public long MaxAttachmentSize { get; set; } = 20 * 1024 * 1024; // 20MB
        /// <summary>
        /// Maximum number of retry attempts for transient failures (default: 3)
        /// </summary>
        public int MaxRetries { get; set; } = 3;
        /// <summary>
        /// Initial delay in milliseconds between retries (default: 1000ms)
        /// Uses exponential backoff: delay * 2^attempt
        /// </summary>
        public int RetryDelayMs { get; set; } = 1000;
    }
}
