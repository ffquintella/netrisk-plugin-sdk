using Contracts.Ui;

namespace Contracts.Connectors;

/// <summary>
/// A plugin that pulls assets, findings and scores from a vendor API into NetRisk. The plugin
/// translates the vendor's wire format into normalised records and the host persists and decides:
/// a connector never touches the database, the host's logger or any network path but the context's.
/// </summary>
public interface INetriskIntegrationConnectorPlugin : INetriskPlugin
{
    /// <summary>
    /// Stable, lower-case, URL-safe. Stored on every connection and used as the import source of
    /// its findings. The host refuses a kind that collides with an importer or another connector.
    /// </summary>
    string ConnectorKind { get; }

    string DisplayName { get; }

    /// <summary>Return <see cref="ConnectorContract.Major"/>.</summary>
    int ContractMajor { get; }

    /// <summary>Return <see cref="ConnectorContract.Minor"/>.</summary>
    int ContractMinor { get; }

    ConnectorCapabilities Capabilities { get; }

    ConnectorCadence Cadence { get; }

    ConnectorStringTable Strings { get; }

    /// <summary>
    /// The whole connection editor, as data. <c>Choice</c> fields are not allowed. A declaration
    /// that breaks the host's bounds makes the connector's editor invalid.
    /// </summary>
    IReadOnlyList<PluginFieldSpec> DescribeConnection();

    /// <summary>A second check after the host's own. No network, and no secret value is read.</summary>
    ConnectorValidation Validate(ConnectorSettings settings);

    /// <summary>The probe. Runs only against a stored connection.</summary>
    Task<ConnectorTestResult> TestAsync(ConnectorContext ctx, CancellationToken ct);

    /// <summary>
    /// One sync run, idempotent with respect to its cursors: re-running after a crash may repeat
    /// work and must never skip it. Assets before findings.
    /// </summary>
    Task<ConnectorRunOutcome> SyncAsync(ConnectorContext ctx, CancellationToken ct);
}
