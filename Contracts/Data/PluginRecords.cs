using Contracts.Importers;

namespace Contracts.Data;

// The records a plugin reads. The properties on the record are what the `summary` field set grants; `Detail` carries what
// `detail` adds, and is null when the plugin holds only `summary` — so an empty field is never confused with a withheld
// one. They are plain data on purpose: nothing here is an entity of the host, reaches one or can be saved, and the same
// types can cross a process boundary. They are classes and not C# records so that writing one to a log prints a type
// name, not the content.
//
// No type here may gain a note, a comment, scanner evidence, a hardware address, a credential or anything that names a
// person; the host's contract inventory test fails on one.

/// <summary>A risk of the register.</summary>
public sealed class PluginRiskRecord
{
    public required int Id { get; init; }

    public required string Subject { get; init; }

    /// <summary>The register's status, as stored (<c>New</c>, <c>Mitigation Planned</c>, …).</summary>
    public required string Status { get; init; }

    public int? CategoryId { get; init; }

    public int? SourceId { get; init; }

    public int? EntityId { get; init; }

    /// <summary>The residual score when there is one, else the calculated one; null when the risk was not scored.</summary>
    public double? CurrentScore { get; init; }

    public int? BusinessRank { get; init; }

    public bool ReviewRequested { get; init; }

    public DateTime SubmittedAt { get; init; }

    public DateTime UpdatedAt { get; init; }

    /// <summary>Null unless <c>detail</c> is granted.</summary>
    public PluginRiskDetail? Detail { get; init; }
}

/// <summary>What the <c>detail</c> field set adds to a risk.</summary>
public sealed class PluginRiskDetail
{
    public string? ReferenceId { get; init; }

    public string? ControlNumber { get; init; }

    public string? Assessment { get; init; }

    public string? ScenarioCause { get; init; }

    public string? ScenarioVulnerability { get; init; }

    public string? ScenarioCentralEvent { get; init; }

    public string? ScenarioConsequences { get; init; }

    /// <summary><c>Confirmed</c>, <c>Indicative</c>, <c>Hypothesis</c>, or null when nobody said.</summary>
    public string? EvidenceConfidence { get; init; }

    public bool HasMitigation { get; init; }

    /// <summary>How much of the mitigation is done, 0 to 100; null when there is none.</summary>
    public int? MitigationPercent { get; init; }
}

/// <summary>A vulnerability of the inventory.</summary>
public sealed class PluginVulnerabilityRecord
{
    public required int Id { get; init; }

    public required string Title { get; init; }

    public NormalizedSeverity Severity { get; init; }

    public double? Score { get; init; }

    /// <summary>The CVSS v3 base score when there is one, else the v2 one.</summary>
    public double? CvssBaseScore { get; init; }

    /// <summary>The host's status name, or its number when the host has no name for it.</summary>
    public required string Status { get; init; }

    public int? HostId { get; init; }

    public int? EntityId { get; init; }

    public DateTime FirstDetectedAt { get; init; }

    public DateTime LastDetectedAt { get; init; }

    public int DetectionCount { get; init; }

    public IReadOnlyList<string> Cves { get; init; } = [];

    /// <summary>Null when no source said.</summary>
    public bool? ExploitAvailable { get; init; }

    /// <summary>Null unless <c>detail</c> is granted.</summary>
    public PluginVulnerabilityDetail? Detail { get; init; }
}

/// <summary>What the <c>detail</c> field set adds to a vulnerability. Never the scanner's evidence.</summary>
public sealed class PluginVulnerabilityDetail
{
    public string? Description { get; init; }

    public string? Solution { get; init; }

    public string? Technology { get; init; }

    /// <summary>The CVSS v3 vector when there is one, else the v2 one.</summary>
    public string? CvssVector { get; init; }

    public DateTime? PatchPublishedAt { get; init; }

    public DateTime? VulnerabilityPublishedAt { get; init; }

    public string? ThreatIntensity { get; init; }

    public string? ThreatRecency { get; init; }

    public string? ThreatSources { get; init; }
}

/// <summary>An incident or a near miss.</summary>
public sealed class PluginIncidentRecord
{
    public required int Id { get; init; }

    public int Year { get; init; }

    public int Sequence { get; init; }

    public required string Name { get; init; }

    /// <summary>The host's status name, or its number when the host has no name for it.</summary>
    public required string Status { get; init; }

    /// <summary>Null means nobody assessed it, never "low".</summary>
    public NormalizedSeverity? Severity { get; init; }

    /// <summary><c>Incident</c> or <c>NearMiss</c>.</summary>
    public required string Kind { get; init; }

    public string? Category { get; init; }

    public int? EntityId { get; init; }

    public int? ImpactedEntityId { get; init; }

    public DateTime ReportedAt { get; init; }

    public DateTime CreatedAt { get; init; }

    public DateTime? StartedAt { get; init; }

    public DateTime? ResolvedAt { get; init; }

    public TimeSpan? Duration { get; init; }

    /// <summary>Null unless <c>detail</c> is granted.</summary>
    public PluginIncidentDetail? Detail { get; init; }
}

/// <summary>What the <c>detail</c> field set adds to an incident. Never the report's text or who is involved.</summary>
public sealed class PluginIncidentDetail
{
    public string? Description { get; init; }

    public string? Impact { get; init; }

    public string? Cause { get; init; }

    public string? Solution { get; init; }

    public string? Recommendations { get; init; }
}

/// <summary>A host of the asset inventory.</summary>
public sealed class PluginHostRecord
{
    public required int Id { get; init; }

    public string? HostName { get; init; }

    public string? OperatingSystem { get; init; }

    /// <summary>The host's status name, or its number when the host has no name for it.</summary>
    public required string Status { get; init; }

    public int? EntityId { get; init; }

    public DateTime RegisteredAt { get; init; }

    public DateTime? LastVerifiedAt { get; init; }

    public string? Source { get; init; }

    /// <summary>Null unless <c>detail</c> is granted.</summary>
    public PluginHostDetail? Detail { get; init; }
}

/// <summary>What the <c>detail</c> field set adds to a host.</summary>
public sealed class PluginHostDetail
{
    public string? IpAddress { get; init; }

    public string? Fqdn { get; init; }
}
