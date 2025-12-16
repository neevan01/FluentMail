using EmailSender.Abstractions;
using EmailSender.Models;
using EmailSender.Providers;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace EmailSender.Extensions
{
    /// <summary>
    /// Extension methods for registering email services
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddFluentMail(this IServiceCollection services, Action<SmtpOptions> configureOptions)
        {
            var options = new SmtpOptions();
            configureOptions(options);

            services.AddSingleton(options);
            services.AddSingleton<IEmailProvider, SmtpEmailProvider>();
            services.AddSingleton<IEmailService>(sp =>
                new EmailService(
                    sp.GetRequiredService<IEmailProvider>(),
                    sp.GetService<Microsoft.Extensions.Logging.ILogger<EmailService>>(),
                    options.MaxAttachmentSize));

            return services;
        }

        public static IServiceCollection AddFluentMail(this IServiceCollection services, SmtpOptions options)
        {
            services.AddSingleton(options);
            services.AddSingleton<IEmailProvider, SmtpEmailProvider>();
            services.AddSingleton<IEmailService>(sp =>
                new EmailService(
                    sp.GetRequiredService<IEmailProvider>(),
                    sp.GetService<Microsoft.Extensions.Logging.ILogger<EmailService>>(),
                    options.MaxAttachmentSize));

            return services;
        }
    }
}
