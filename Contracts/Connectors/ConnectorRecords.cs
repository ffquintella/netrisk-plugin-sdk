using Contracts.Importers;

namespace Contracts.Connectors;

/// <summary>
/// One tag of an asset, as the vendor wrote it. Sent <b>raw</b>: the host canonicalises, bounds and
/// de-duplicates tags, so a connector depends on none of the host's code.
/// </summary>
public sealed class ConnectorTag
{
    public required string Category { get; init; }

    public required string Value { get; init; }
}

/// <summary>
/// A numeric reading about an asset — an exposure score, a criticality rating. A <b>reading</b> only:
/// a connector never sets an asset's criticality.
/// </summary>
public sealed class ConnectorScore
{
    /// <summary>The vendor's kind (<c>acr</c>, <c>aes</c>). The host maps it to its own enum per connector kind;
    /// an unknown kind is a skipped warning, not a failure.</summary>
    public required string Kind { get; init; }

    public required double Value { get; init; }

    /// <summary>The top of the vendor's scale (10 for ACR, 1000 for AES), so the host can normalise.</summary>
    public required double ScaleMax { get; init; }

    public string? Details { get; init; }
}

/// <summary>One asset as the vendor reported it, before the host matches it to a host record.</summary>
public sealed class ConnectorAsset
{
    /// <summary>The vendor's own id for the asset. The strongest identity there is.</summary>
    public required string ExternalId { get; init; }

    public string? DisplayName { get; init; }

    public IReadOnlyList<string> Hostnames { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Fqdns { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Ipv4s { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> MacAddresses { get; init; } = Array.Empty<string>();

    public string? OperatingSystem { get; init; }

    public IReadOnlyList<ConnectorTag> Tags { get; init; } = Array.Empty<ConnectorTag>();

    public DateTime? LastAssessedAt { get; init; }

    /// <summary>True when the vendor reports the asset deleted or terminated; the host skips it.</summary>
    public bool Gone { get; init; }

    public IReadOnlyList<ConnectorScore> Scores { get; init; } = Array.Empty<ConnectorScore>();
}

/// <summary>
/// A finding and the asset it was seen on. Reuses <see cref="NormalizedFinding"/> so the ingestion
/// pipeline is the same one every importer feeds.
/// </summary>
public sealed class ConnectorFinding
{
    public required NormalizedFinding Finding { get; init; }

    /// <summary>The vendor's id of the asset, so the host can bind the finding to the host the asset step matched.</summary>
    public string? AssetExternalId { get; init; }
}

/// <summary>A finding the vendor reports as fixed. The host closes it through the lifecycle, never through ingestion.</summary>
public sealed class ConnectorFixedFinding
{
    /// <summary>The finding's <see cref="NormalizedFinding.ToolUniqueId"/>.</summary>
    public required string ToolUniqueId { get; init; }

    public string? Reason { get; init; }
}

/// <summary>The kinds of <see cref="ExploitSignal"/> the host understands.</summary>
public static class ExploitSignalKinds
{
    public const string Epss = "epss";
}

/// <summary>A per-CVE signal. The host keeps the maximum per CVE across a run.</summary>
public sealed class ExploitSignal
{
    public required string Cve { get; init; }

    public string Kind { get; init; } = ExploitSignalKinds.Epss;

    public required double Value { get; init; }

    public DateTime AsOfUtc { get; init; } = DateTime.UtcNow;
}
