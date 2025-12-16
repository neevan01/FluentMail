using EmailSender.Models;
using FluentAssertions;
using System.Collections.Generic;
using Xunit;

namespace EmailSender.Tests
{
    public class EmailResultTests
    {
        [Fact]
        public void Success_CreatesSuccessResult()
        {
            // Act
            var result = EmailResult.Success("msg-123");

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.MessageId.Should().Be("msg-123");
            result.ErrorMessage.Should().BeNull();
            result.FailedRecipients.Should().BeNull();
        }

        [Fact]
        public void Success_WithoutMessageId_CreatesSuccessResult()
        {
            // Act
            var result = EmailResult.Success();

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.MessageId.Should().BeNull();
        }

        [Fact]
        public void Failure_CreatesFailureResult()
        {
            // Act
            var result = EmailResult.Failure("Connection failed");

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Be("Connection failed");
            result.MessageId.Should().BeNull();
            result.FailedRecipients.Should().BeNull();
        }

        [Fact]
        public void Failure_WithFailedRecipients_CreatesFailureResult()
        {
            // Arrange
            var failedRecipients = new List<string> { "user1@test.com", "user2@test.com" };

            // Act
            var result = EmailResult.Failure("Partial failure", failedRecipients);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.ErrorMessage.Should().Be("Partial failure");
            result.FailedRecipients.Should().HaveCount(2);
            result.FailedRecipients.Should().Contain("user1@test.com");
            result.FailedRecipients.Should().Contain("user2@test.com");
        }
    }
}
