using Marten;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;

namespace DataProtection.Marten;

[ExcludeFromCodeCoverage]
public static class DataProtectionMartenExtensions
{
    /// <summary>
    /// Configures the data protection system to persist keys to the already configured Marten database.
    /// </summary>
    /// <remarks>
    /// Expects that Marten is already configured. When adding, it is important to run migrations and code-gen as if any other table was being added.
    /// </remarks>
    public static IDataProtectionBuilder PersistKeysToMarten(this IDataProtectionBuilder builder)
    {
        builder.Services.ConfigureMarten(options => options.ConfigurePersistence());
        builder.Services.AddSingleton<IConfigureOptions<KeyManagementOptions>>(services =>
            new ConfigureOptions<KeyManagementOptions>(options => options.XmlRepository = new DataProtectionMartenXmlRepository(services)));

        return builder;
    }

    private static StoreOptions ConfigurePersistence(this StoreOptions options)
    {
        options.Schema.For<DataProtectionKey>();
        return options;
    }
}