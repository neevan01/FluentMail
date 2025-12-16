using EmailSender.Models;
using System.Threading;
using System.Threading.Tasks;

namespace EmailSender.Abstractions
{
    /// <summary>
    /// Interface for email provider implementations (SMTP, SendGrid, etc.)
    /// </summary>
    public interface IEmailProvider
    {
        /// <summary>
        /// Sends an email message asynchronously using the provider implementation.
        /// </summary>
        /// <param name="message">The email message to send.</param>
        /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
        /// <returns>
        /// A task that represents the asynchronous send operation. The task result contains an <see cref="EmailResult"/>
        /// indicating the outcome of the send operation.
        /// </returns>
        Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
    }
}
