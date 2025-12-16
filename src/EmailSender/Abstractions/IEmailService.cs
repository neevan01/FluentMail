using EmailSender.Models;
using System.Threading;
using System.Threading.Tasks;

namespace EmailSender.Abstractions
{
    /// <summary>
    /// Main email service interface
    /// </summary>
    public interface IEmailService
    {
        Task<EmailResult> SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
    }
}
