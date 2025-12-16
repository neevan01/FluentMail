# Changelog

All notable changes to this project will be documented in this file.

## [1.1.0] - 2025

### Added

- Automatic retry logic with exponential backoff for transient failures
- Configurable `MaxRetries` (default: 3) and `RetryDelayMs` (default: 1000ms)
- Email address format validation using RFC-compliant regex
- Attachment size validation with configurable `MaxAttachmentSize` (default: 20MB)
- Required field validation (From, To, Subject)
- Optional logging support via `Microsoft.Extensions.Logging.Abstractions`

### Changed

- Updated package description to highlight new features

## [1.0.0] - 2024

### Added

- Initial release
- .NET Standard 2.0 support
- SMTP email provider using MailKit
- Multiple recipients support (To, Cc, Bcc)
- HTML and plain text email support
- Attachment support
- Fluent API for building email messages
- Structured result objects (EmailResult)
- Dependency injection extensions
- Async/await throughout
