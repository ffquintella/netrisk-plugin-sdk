using Contracts.Secrets;

namespace Contracts.Connectors;

/// <summary>
/// Everything the host tells a connector about one call. The connector is stateless: the host
/// builds a new instance per call and passes all state through here.
/// </summary>
public sealed class ConnectorContext
{
    public required int ConnectionId { get; init; }

    public required string ConnectionName { get; init; }

    /// <summary>The declared, non-secret fields. A secret is never here; it comes from <see cref="Secrets"/>.</summary>
    public required IReadOnlyDictionary<string, string> Settings { get; init; }

    public required IConnectorSecrets Secrets { get; init; }

    /// <summary>The only network path. Subject to the host's SSRF policy, size cap and timeouts.</summary>
    public required IPluginHttpClient Http { get; init; }

    /// <summary>The cursors the connector committed earlier, under the keys it documents.</summary>
    public IReadOnlyDictionary<string, string> Cursors { get; init; } = new Dictionary<string, string>();

    /// <summary>The clock. Take a cursor from it immediately before the request that starts an export.</summary>
    public required TimeProvider Time { get; init; }

    public DateTime RunStartedUtc { get; init; }

    public required ConnectorRunMode Mode { get; init; }

    public required IConnectorLogger Logger { get; init; }

    public required IConnectorSink Sink { get; init; }
}
