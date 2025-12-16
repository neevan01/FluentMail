using EmailSender.Models;
using EmailSender.Providers;
using FluentAssertions;
using System.Threading.Tasks;
using Xunit;

namespace EmailSender.Tests
{
    public class SmtpEmailProviderTests
    {
        [Fact]
        public async Task SendAsync_WithInvalidSmtpServer_ReturnsFailure()
        {
            // Arrange
            var options = new SmtpOptions
            {
                Host = "invalid.smtp.server",
                Port = 587,
                Username = "test@test.com",
                Password = "password",
                MaxRetries = 0 // No retries for faster test
            };

            var provider = new SmtpEmailProvider(options);
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test body"
            };

            // Act
            var result = await provider.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void SmtpOptions_HasCorrectDefaults()
        {
            // Arrange & Act
            var options = new SmtpOptions();

            // Assert
            options.Port.Should().Be(587);
            options.UseSsl.Should().BeTrue();
            options.MaxAttachmentSize.Should().Be(20 * 1024 * 1024);
            options.MaxRetries.Should().Be(3);
            options.RetryDelayMs.Should().Be(1000);
        }

        [Fact]
        public async Task SendAsync_WithRetries_AttemptsMultipleTimes()
        {
            // Arrange
            var options = new SmtpOptions
            {
                Host = "invalid.smtp.server",
                Port = 587,
                MaxRetries = 2,
                RetryDelayMs = 100 // Short delay for testing
            };

            var provider = new SmtpEmailProvider(options);
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test"
            };

            var startTime = System.DateTime.UtcNow;

            // Act
            var result = await provider.SendAsync(message);

            // Assert
            var elapsed = (System.DateTime.UtcNow - startTime).TotalMilliseconds;
            result.IsSuccess.Should().BeFalse();
            // Should have waited: 100ms + 200ms = 300ms minimum
            elapsed.Should().BeGreaterThan(250);
        }
    }
}
