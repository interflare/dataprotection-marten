using Marten;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Xml.Linq;

namespace DataProtection.Marten;

public class DataProtectionMartenXmlRepository : IXmlRepository
{
    private readonly ILogger<DataProtectionMartenXmlRepository> _logger;
    private readonly IServiceProvider _services;

    public DataProtectionMartenXmlRepository(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);

        var loggerFactory = services.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance;
        _logger = loggerFactory.CreateLogger<DataProtectionMartenXmlRepository>();
        _services = services;
    }

    public IReadOnlyCollection<XElement> GetAllElements()
    {
        _logger.LogReadingAllKeys();

        // Since IXmlRepository is synchronous by design, we need to run async operations synchronously.
        // > We use Task.Run to avoid deadlocks that can occur with .Wait() or .Result.
        // > The non-async methods in Marten are deprecated and will be removed in v8, so are not used here.
        return Task.Run(async () =>
        {
            await using var scope = _services.CreateAsyncScope();

            using var store = scope.ServiceProvider.GetRequiredService<IDocumentStore>();
            await using var session = store.LightweightSession();

            var results = new List<XElement>();
            var keys = await session.Query<DataProtectionKey>().ToListAsync();
            foreach (var key in keys)
            {
                _logger.LogReadingKey(key.FriendlyName, key.XmlData);
                if (string.IsNullOrWhiteSpace(key.XmlData))
                    continue;

                try
                {
                    results.Add(XElement.Parse(key.XmlData));
                }
                catch (Exception ex)
                {
                    _logger.LogParsingError(ex, key.FriendlyName);
                }
            }

            return results;
        }).GetAwaiter().GetResult();
    }

    public void StoreElement(XElement element, string friendlyName)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(friendlyName);

        _logger.LogWritingKey(friendlyName);

        // Since IXmlRepository is synchronous by design, we need to run async operations synchronously.
        // > We use Task.Run to avoid deadlocks that can occur with .Wait() or .Result.
        // > The non-async methods in Marten are deprecated and will be removed in v8, so are not used here.
        Task.Run(async () =>
        {
            await using var scope = _services.CreateAsyncScope();

            using var store = scope.ServiceProvider.GetRequiredService<IDocumentStore>();
            await using var session = store.LightweightSession();

            var key = new DataProtectionKey
            {
                FriendlyName = friendlyName,
                XmlData = element.ToString(SaveOptions.DisableFormatting)
            };

            session.Insert(key);
            await session.SaveChangesAsync();
        }).GetAwaiter().GetResult();
    }
}

internal static partial class LoggerExtensions
{
    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Reading all keys")]
    public static partial void LogReadingAllKeys(this ILogger logger);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Read data with key {friendlyName}: {xmlData}")]
    public static partial void LogReadingKey(this ILogger logger, string? friendlyName, string? xmlData);

    [LoggerMessage(
        Level = LogLevel.Debug,
        Message = "Writing data with key {friendlyName}")]
    public static partial void LogWritingKey(this ILogger logger, string? friendlyName);

    [LoggerMessage(
        Level = LogLevel.Error,
        Message = "Failed to parse XML data for key {friendlyName}")]
    public static partial void LogParsingError(this ILogger logger, Exception ex, string? friendlyName);
}