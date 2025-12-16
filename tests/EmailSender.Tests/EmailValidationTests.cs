using EmailSender.Abstractions;
using EmailSender.Models;
using FluentAssertions;
using Moq;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace EmailSender.Tests
{
    public class EmailValidationTests
    {
        private readonly Mock<IEmailProvider> _mockProvider;

        public EmailValidationTests()
        {
            _mockProvider = new Mock<IEmailProvider>();
        }

        [Theory]
        [InlineData("test@example.com")]
        [InlineData("user.name@example.com")]
        [InlineData("user+tag@example.co.uk")]
        [InlineData("123@test.com")]
        public async Task SendAsync_WithValidEmailFormats_Succeeds(string email)
        {
            // Arrange
            var emailService = new EmailService(_mockProvider.Object);
            var message = new EmailMessage
            {
                From = new EmailAddress(email),
                To = { new EmailAddress(email) },
                Subject = "Test",
                Body = "Test"
            };

            _mockProvider.Setup(p => p.SendAsync(It.IsAny<EmailMessage>(), default))
                .ReturnsAsync(EmailResult.Success());

            // Act
            var result = await emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeTrue();
        }

        [Theory]
        [InlineData("invalid")]
        [InlineData("@example.com")]
        [InlineData("user@")]
        [InlineData("user @example.com")]
        [InlineData("")]
        public async Task SendAsync_WithInvalidEmailFormats_Fails(string email)
        {
            // Arrange
            var emailService = new EmailService(_mockProvider.Object);
            var message = new EmailMessage
            {
                From = new EmailAddress(email),
                To = { new EmailAddress("valid@test.com") },
                Subject = "Test",
                Body = "Test"
            };

            // Act
            var result = await emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
        }

        [Fact]
        public async Task SendAsync_WithAttachmentExceedingLimit_ReturnsFailure()
        {
            // Arrange
            var maxSize = 1024; // 1KB limit
            var emailService = new EmailService(_mockProvider.Object, null, maxSize);

            var largeStream = new MemoryStream(new byte[2048]); // 2KB
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("recipient@test.com") },
                Subject = "Test",
                Body = "Test",
                Attachments = new System.Collections.Generic.List<EmailAttachment>
                {
                    new EmailAttachment("file.pdf", largeStream)
                }
            };

            // Act
            var result = await emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Contain("exceeds limit");
        }

        [Fact]
        public async Task SendAsync_WithMultipleInvalidRecipients_ReturnsFirstError()
        {
            // Arrange
            var emailService = new EmailService(_mockProvider.Object);
            var message = new EmailMessage
            {
                From = new EmailAddress("sender@test.com"),
                To = { new EmailAddress("invalid1"), new EmailAddress("invalid2") },
                Subject = "Test",
                Body = "Test"
            };

            // Act
            var result = await emailService.SendAsync(message);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Contain("Invalid email address");
        }
    }
}
