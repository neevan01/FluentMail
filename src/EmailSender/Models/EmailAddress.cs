namespace EmailSender.Models
{
    /// <summary>
    /// Represents an email address with optional display name
    /// </summary>
    public class EmailAddress
    {
        public string Email { get; set; } = string.Empty;
        public string? DisplayName { get; set; }

        public EmailAddress() { }

        public EmailAddress(string email, string? displayName = null)
        {
            Email = email;
            DisplayName = displayName;
        }
    }
}
