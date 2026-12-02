namespace Contracts.Connectors;

/// <summary>Why a connector is being invoked.</summary>
public enum ConnectorRunMode
{
    /// <summary>The scheduled sync of a connection that is due.</summary>
    Scheduled = 0,

    /// <summary>A sync an operator asked for.</summary>
    Manual = 1,

    /// <summary>The connection test. The sink rejects every data write in this mode.</summary>
    Test = 2
}

/// <summary>What a connector can bring into NetRisk. Informational.</summary>
[Flags]
public enum ConnectorCapabilities
{
    None = 0,
    Assets = 1,
    Findings = 2,
    Scores = 4,
    Signals = 8
}

/// <summary>
/// The sync interval a connector suggests, in hours. Advisory: it is the default shown for a
/// new connection, and the host enforces only its own range.
/// </summary>
public sealed class ConnectorCadence
{
    public int DefaultIntervalHours { get; init; } = 24;

    public int MinIntervalHours { get; init; } = 1;

    public int MaxIntervalHours { get; init; } = 168;
}

/// <summary>The step names a connector reports to the sink. Stored in the sync log, so they are fixed.</summary>
public static class ConnectorSteps
{
    public const string Assets = "assets";

    public const string Findings = "findings";
}

/// <summary>
/// A message as stored and shown: a key into the connector's string table plus positional
/// values, resolved in the reader's culture. Neither the key nor a value may carry a secret.
/// </summary>
public sealed class ConnectorMessage
{
    public required string Key { get; init; }

    public IReadOnlyList<string> Values { get; init; } = Array.Empty<string>();
}

/// <summary>
/// A connector's probe messages, warnings and run messages. Field labels use the per-culture
/// members of <c>PluginFieldSpec</c> instead. Keys are stable and never reused, and the
/// <c>en-US</c> table is mandatory. The host bounds the table and drops one that breaks a bound.
/// </summary>
public sealed class ConnectorStringTable
{
    public const string FallbackCulture = "en-US";

    /// <summary>Culture (<c>en-US</c>, <c>pt-BR</c>) → key → text with positional placeholders.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> ByCulture { get; init; } =
        new Dictionary<string, IReadOnlyDictionary<string, string>>();

    public static ConnectorStringTable Empty { get; } = new();
}
