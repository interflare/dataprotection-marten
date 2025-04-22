namespace DataProtection.Marten;

/// <summary>
/// Represents a data protection key.
/// </summary>
public sealed record DataProtectionKey
{
    public Guid Id { get; init; }
    public string? FriendlyName { get; init; }
    public string? XmlData { get; init; }
}