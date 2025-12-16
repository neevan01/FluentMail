using EmailSender;
using EmailSender.Extensions;
using EmailSender.Models;
using EmailSender.Providers;
using System;

Console.WriteLine("=== EmailSender Demo ===\n");

// Example 1: Configuration with retry and validation
var options = new SmtpOptions
{
    Host = "smtp.gmail.com",
    Port = 587,
    Username = "your-email@gmail.com",
    Password = "your-app-password",
    UseSsl = true,
    MaxAttachmentSize = 10 * 1024 * 1024, // 10MB limit
    MaxRetries = 3,
    RetryDelayMs = 1000
};

var provider = new SmtpEmailProvider(options);
var emailService = new EmailService(provider);

Console.WriteLine("Configuration:");
Console.WriteLine($"  Max Attachment Size: {options.MaxAttachmentSize / 1024 / 1024}MB");
Console.WriteLine($"  Max Retries: {options.MaxRetries}");
Console.WriteLine($"  Retry Delay: {options.RetryDelayMs}ms\n");

// Example 2: Send simple email
Console.WriteLine("=== Example 1: Simple Email ===");
var message = new EmailMessage()
    .From("sender@example.com", "Sender Name")
    .To("recipient@example.com", "Recipient Name")
    .WithSubject("Test Email")
    .WithHtmlBody("<h1>Hello!</h1><p>This is a test email.</p>");

Console.WriteLine("Sending email...");
var result = await emailService.SendAsync(message);

if (result.IsSuccess)
{
    Console.WriteLine($"✓ Email sent successfully!");
    Console.WriteLine($"  MessageId: {result.MessageId}");
}
else
{
    Console.WriteLine($"✗ Failed to send email");
    Console.WriteLine($"  Error: {result.ErrorMessage}");
}

// Example 3: Multiple recipients
Console.WriteLine("\n=== Example 2: Multiple Recipients ===");
var multiMessage = new EmailMessage()
    .From("sender@example.com")
    .To("user1@example.com")
    .To("user2@example.com")
    .To(new[] { "user3@example.com", "user4@example.com" })
    .Cc("manager@example.com")
    .Bcc("admin@example.com")
    .WithSubject("Team Announcement")
    .WithBody("This email goes to multiple recipients!");

Console.WriteLine($"Recipients: {multiMessage.To.Count} To, {multiMessage.Cc.Count} Cc, {multiMessage.Bcc.Count} Bcc");

// Example 4: Validation demo
Console.WriteLine("\n=== Example 3: Validation Demo ===");
var invalidMessage = new EmailMessage()
    .From("invalid-email") // Invalid format
    .To("recipient@example.com")
    .WithSubject("Test")
    .WithBody("This will fail validation");

var validationResult = await emailService.SendAsync(invalidMessage);
Console.WriteLine($"Expected validation failure: {!validationResult.IsSuccess}");
Console.WriteLine($"Error: {validationResult.ErrorMessage}");

// Example 5: With attachments (simulated)
Console.WriteLine("\n=== Example 4: With Attachments ===");
using var stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes("Sample file content"));
var attachmentMessage = new EmailMessage()
    .From("sender@example.com")
    .To("recipient@example.com")
    .WithSubject("Document Attached")
    .WithBody("Please find the attached document.")
    .WithAttachment(new EmailAttachment("document.txt", stream, "text/plain"));

Console.WriteLine($"Message with {attachmentMessage.Attachments?.Count ?? 0} attachment(s) created");

Console.WriteLine("\n=== Demo Complete ===");
Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();
