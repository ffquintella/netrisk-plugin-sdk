namespace Contracts.Connectors;

/// <summary>One step of the connection probe, built from the response only.</summary>
public sealed class ConnectorTestStep
{
    public required string StepKey { get; init; }

    public required bool Passed { get; init; }

    public required string MessageKey { get; init; }

    public IReadOnlyList<string> Values { get; init; } = Array.Empty<string>();

    /// <summary>Optional free text. The host redacts and clips it before it is stored or shown.</summary>
    public string? Detail { get; init; }
}

/// <summary>The probe behind "Test connection": ordered steps, each pass or fail.</summary>
public sealed class ConnectorTestResult
{
    public IReadOnlyList<ConnectorTestStep> Steps { get; init; } = Array.Empty<ConnectorTestStep>();

    /// <summary>True when there is at least one step and every step passed.</summary>
    public bool Success => Steps.Count > 0 && Steps.All(s => s.Passed);
}

/// <summary>
/// What a sync returns: the counts the plugin knows. Created, updated and closed counts belong to
/// the host, because only the host persists.
/// </summary>
public sealed class ConnectorRunOutcome
{
    public int AssetsReceived { get; init; }

    public int FindingsReceived { get; init; }

    public IReadOnlyList<ConnectorMessage> Messages { get; init; } = Array.Empty<ConnectorMessage>();
}
