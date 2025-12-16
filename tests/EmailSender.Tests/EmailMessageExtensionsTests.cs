using EmailSender.Extensions;
using EmailSender.Models;
using FluentAssertions;
using Xunit;

namespace EmailSender.Tests
{
    public class EmailMessageExtensionsTests
    {
        [Fact]
        public void From_SetsFromAddress()
        {
            // Arrange
            var message = new EmailMessage();

            // Act
            message.From("sender@test.com", "Sender Name");

            // Assert
            message.From.Email.Should().Be("sender@test.com");
            message.From.DisplayName.Should().Be("Sender Name");
        }

        [Fact]
        public void To_AddsSingleRecipient()
        {
            // Arrange
            var message = new EmailMessage();

            // Act
            message.To("recipient@test.com", "Recipient Name");

            // Assert
            message.To.Should().HaveCount(1);
            message.To[0].Email.Should().Be("recipient@test.com");
            message.To[0].DisplayName.Should().Be("Recipient Name");
        }

        [Fact]
        public void To_AddsMultipleRecipients()
        {
            // Arrange
            var message = new EmailMessage();
            var emails = new[] { "user1@test.com", "user2@test.com", "user3@test.com" };

            // Act
            message.To(emails);

            // Assert
            message.To.Should().HaveCount(3);
            message.To[0].Email.Should().Be("user1@test.com");
            message.To[1].Email.Should().Be("user2@test.com");
            message.To[2].Email.Should().Be("user3@test.com");
        }

        [Fact]
        public void WithSubject_SetsSubject()
        {
            // Arrange
            var message = new EmailMessage();

            // Act
            message.WithSubject("Test Subject");

            // Assert
            message.Subject.Should().Be("Test Subject");
        }

        [Fact]
        public void WithBody_SetsPlainTextBody()
        {
            // Arrange
            var message = new EmailMessage();

            // Act
            message.WithBody("Plain text body", false);

            // Assert
            message.Body.Should().Be("Plain text body");
            message.IsHtml.Should().BeFalse();
        }

        [Fact]
        public void WithHtmlBody_SetsHtmlBody()
        {
            // Arrange
            var message = new EmailMessage();

            // Act
            message.WithHtmlBody("<h1>HTML Body</h1>");

            // Assert
            message.Body.Should().Be("<h1>HTML Body</h1>");
            message.IsHtml.Should().BeTrue();
        }

        [Fact]
        public void FluentApi_ChainsMultipleCalls()
        {
            // Act
            var message = new EmailMessage()
                .From("sender@test.com")
                .To("recipient@test.com")
                .Cc("cc@test.com")
                .Bcc("bcc@test.com")
                .WithSubject("Test")
                .WithHtmlBody("<p>Body</p>")
                .ReplyTo("reply@test.com");

            // Assert
            message.From.Email.Should().Be("sender@test.com");
            message.To.Should().HaveCount(1);
            message.Cc.Should().HaveCount(1);
            message.Bcc.Should().HaveCount(1);
            message.Subject.Should().Be("Test");
            message.Body.Should().Be("<p>Body</p>");
            message.IsHtml.Should().BeTrue();
            message.ReplyTo!.Email.Should().Be("reply@test.com");
        }
    }
}
