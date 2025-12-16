using System.Collections.Generic;

namespace EmailSender.Models
{
    /// <summary>
    /// Represents the result of an email send operation
    /// </summary>
    public class EmailResult
    {
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public List<string>? FailedRecipients { get; set; }
        public string? MessageId { get; set; }

        public static EmailResult Success(string? messageId = null)
        {
            return new EmailResult { IsSuccess = true, MessageId = messageId };
        }

        public static EmailResult Failure(string errorMessage, List<string>? failedRecipients = null)
        {
            return new EmailResult
            {
                IsSuccess = false,
                ErrorMessage = errorMessage,
                FailedRecipients = failedRecipients
            };
        }
    }
}
