using EmailSender.Abstractions;
using EmailSender.Models;
using FluentAssertions;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EmailSender.Tests
{
    public class EmailServiceTests
    {
        private readonly Mock<IEmailProvider> _mockProvider;
        private readonly EmailService _emailService;

        public EmailServiceTests()
        {
            _mockProvider = new Mock<IEmailProvider>();
            _emailService = new EmailService(_mockProvider.Object);
        }

        [Fact]
        public async Task SendAsync_WithValidMessage_ReturnsSuccess()
        {
            // Arrange
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test body"
            };

            _mockProvider.Setup(p => p.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(EmailResult.Success("msg-123"));

            // Act
            var result = await _emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.MessageId.Should().Be("msg-123");
        }

        [Fact]
        public async Task SendAsync_WithNullMessage_ReturnsFailure()
        {
            // Act
            var result = await _emailService.SendAsync(null!);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Be("Email message cannot be null");
        }

        [Fact]
        public async Task SendAsync_WithNoRecipients_ReturnsFailure()
        {
            // Arrange
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                Subject = "Test",
                Body = "Test body"
            };

            // Act
            var result = await _emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Be("At least one recipient is required");
        }

        [Fact]
        public async Task SendAsync_WithInvalidFromEmail_ReturnsFailure()
        {
            // Arrange
            var message = new EmailMessage
            {
                From = new EmailAddress("invalid-email"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test body"
            };

            // Act
            var result = await _emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Be("Valid sender email is required");
        }

        [Fact]
        public async Task SendAsync_WithInvalidRecipientEmail_ReturnsFailure()
        {
            // Arrange
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("invalid-email") },
                Subject = "Test",
                Body = "Test body"
            };

            // Act
            var result = await _emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Contain("Invalid email address");
        }

        [Fact]
        public async Task SendAsync_WhenProviderThrowsException_ReturnsFailure()
        {
            // Arrange
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test body"
            };

            _mockProvider.Setup(p => p.SendAsync(It.IsAny<EmailMessage>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new System.Exception("Network error"));

            // Act
            var result = await _emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Contain("Unexpected error");
        }
    }
}
