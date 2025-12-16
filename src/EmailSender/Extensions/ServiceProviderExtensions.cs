using System;

namespace EmailSender.Extensions
{
    internal static class ServiceProviderExtensions
    {
        public static T GetRequiredService<T>(this IServiceProvider provider)
        {
            return (T)(provider.GetService(typeof(T)) ?? throw new InvalidOperationException($"Service of type {typeof(T)} is not registered"));
        }

        public static T? GetService<T>(this IServiceProvider provider) where T : class
        {
            return provider.GetService(typeof(T)) as T;
        }
    }
}
