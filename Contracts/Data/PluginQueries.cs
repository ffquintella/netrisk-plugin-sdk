using Contracts.Importers;

namespace Contracts.Data;

/// <summary>
/// Names the record field a filter compares. Filters exist only over fields every grant exposes: filtering by a field the
/// plugin cannot read would tell it that field one query at a time.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PluginFilterFieldAttribute(string field) : Attribute
{
    public string Field { get; } = field;
}

/// <summary>What every list query has: a size and a keyset cursor. Filters are typed; there is no free-form one.</summary>
public abstract class PluginRecordQuery
{
    /// <summary>The limit used when a query names none.</summary>
    public const int DefaultLimit = 100;

    /// <summary>The most records wanted. The host lowers it to the grant's cap and to what the query's budget has left.</summary>
    public int Limit { get; init; } = DefaultLimit;

    /// <summary>Only records whose id is greater: the previous page's <see cref="PluginPage{T}.NextAfterId"/>.</summary>
    public int? AfterId { get; init; }
}

/// <summary>Filters over risks. A filter left null does not filter.</summary>
public sealed class PluginRiskQuery : PluginRecordQuery
{
    [PluginFilterField(nameof(PluginRiskRecord.Status))]
    public string? Status { get; init; }

    [PluginFilterField(nameof(PluginRiskRecord.EntityId))]
    public int? EntityId { get; init; }

    /// <summary>Changed at or after this moment.</summary>
    [PluginFilterField(nameof(PluginRiskRecord.UpdatedAt))]
    public DateTime? UpdatedSince { get; init; }
}

/// <summary>Filters over vulnerabilities. A filter left null does not filter.</summary>
public sealed class PluginVulnerabilityQuery : PluginRecordQuery
{
    /// <summary>The status name a record carries; a name the host does not know matches nothing.</summary>
    [PluginFilterField(nameof(PluginVulnerabilityRecord.Status))]
    public string? Status { get; init; }

    /// <summary>This severity or worse. <see cref="NormalizedSeverity.None"/> filters nothing.</summary>
    [PluginFilterField(nameof(PluginVulnerabilityRecord.Severity))]
    public NormalizedSeverity? MinimumSeverity { get; init; }

    [PluginFilterField(nameof(PluginVulnerabilityRecord.EntityId))]
    public int? EntityId { get; init; }

    [PluginFilterField(nameof(PluginVulnerabilityRecord.HostId))]
    public int? HostId { get; init; }

    /// <summary>Last detected at or after this moment.</summary>
    [PluginFilterField(nameof(PluginVulnerabilityRecord.LastDetectedAt))]
    public DateTime? DetectedSince { get; init; }
}

/// <summary>Filters over incidents. A filter left null does not filter.</summary>
public sealed class PluginIncidentQuery : PluginRecordQuery
{
    /// <summary>The status name a record carries; a name the host does not know matches nothing.</summary>
    [PluginFilterField(nameof(PluginIncidentRecord.Status))]
    public string? Status { get; init; }

    /// <summary>
    /// This severity or worse, which leaves out an incident nobody assessed. <see cref="NormalizedSeverity.None"/> filters
    /// nothing.
    /// </summary>
    [PluginFilterField(nameof(PluginIncidentRecord.Severity))]
    public NormalizedSeverity? MinimumSeverity { get; init; }

    [PluginFilterField(nameof(PluginIncidentRecord.EntityId))]
    public int? EntityId { get; init; }

    /// <summary>Reported at or after this moment.</summary>
    [PluginFilterField(nameof(PluginIncidentRecord.ReportedAt))]
    public DateTime? ReportedSince { get; init; }
}

/// <summary>Filters over hosts. A filter left null does not filter.</summary>
public sealed class PluginHostQuery : PluginRecordQuery
{
    /// <summary>The status name a record carries; a name the host does not know matches nothing.</summary>
    [PluginFilterField(nameof(PluginHostRecord.Status))]
    public string? Status { get; init; }

    [PluginFilterField(nameof(PluginHostRecord.EntityId))]
    public int? EntityId { get; init; }

    /// <summary>Last verified at or after this moment.</summary>
    [PluginFilterField(nameof(PluginHostRecord.LastVerifiedAt))]
    public DateTime? VerifiedSince { get; init; }
}
