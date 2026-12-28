namespace Contracts.Data;

/// <summary>
/// The only way a plugin reads the host's records. The host builds one reader per query it runs and disposes it when the
/// query returns; the plugin never opens a connection, never sees an entity of the host and never learns who the user is.
///
/// <para><b>What a call returns.</b> The intersection of what an administrator granted the plugin, what the source being
/// run declared in its manifest, what the signed-in user may read, and the records inside that user's entity scope. None
/// of it is the plugin's to widen: there is no parameter that names a user, a scope or a grant.</para>
///
/// <para><b>What a call throws.</b> <see cref="PluginCapabilityDeniedException"/> when the plugin holds no grant,
/// <see cref="PluginPermissionDeniedException"/> when the user may not read the records,
/// <see cref="PluginBudgetExceededException"/> when the query spent its budget and
/// <see cref="PluginDataUnavailableException"/> when the host could not serve or record the read. A record that exists
/// outside the user's scope is not an error: it reads as absent. Let the exceptions through, so the host can show its
/// own "not available" state.</para>
///
/// <para><b>Do not keep it.</b> A reader used after its query returned throws <see cref="ObjectDisposedException"/>.</para>
/// </summary>
public interface IPluginDataReader
{
    /// <summary>One page of risks, by ascending id. Needs <c>data.risks.read</c>.</summary>
    Task<PluginPage<PluginRiskRecord>> ListRisksAsync(PluginRiskQuery query, CancellationToken ct = default);

    /// <summary>One risk, or null when there is none the user may see. Needs <c>data.risks.read</c>.</summary>
    Task<PluginRiskRecord?> GetRiskAsync(int id, CancellationToken ct = default);

    /// <summary>One page of vulnerabilities, by ascending id. Needs <c>data.vulnerabilities.read</c>.</summary>
    Task<PluginPage<PluginVulnerabilityRecord>> ListVulnerabilitiesAsync(PluginVulnerabilityQuery query, CancellationToken ct = default);

    /// <summary>One vulnerability, or null when there is none the user may see. Needs <c>data.vulnerabilities.read</c>.</summary>
    Task<PluginVulnerabilityRecord?> GetVulnerabilityAsync(int id, CancellationToken ct = default);

    /// <summary>One page of incidents, by ascending id. Needs <c>data.incidents.read</c>.</summary>
    Task<PluginPage<PluginIncidentRecord>> ListIncidentsAsync(PluginIncidentQuery query, CancellationToken ct = default);

    /// <summary>One incident, or null when there is none the user may see. Needs <c>data.incidents.read</c>.</summary>
    Task<PluginIncidentRecord?> GetIncidentAsync(int id, CancellationToken ct = default);

    /// <summary>One page of hosts, by ascending id. Needs <c>data.hosts.read</c>.</summary>
    Task<PluginPage<PluginHostRecord>> ListHostsAsync(PluginHostQuery query, CancellationToken ct = default);

    /// <summary>One host, or null when there is none the user may see. Needs <c>data.hosts.read</c>.</summary>
    Task<PluginHostRecord?> GetHostAsync(int id, CancellationToken ct = default);

    /// <summary>What the signed-in user may do — that user only. Needs <c>data.permissions.read</c>.</summary>
    Task<PluginCallerPermissions> GetCallerPermissionsAsync(CancellationToken ct = default);
}

/// <summary>One page of records, by ascending id.</summary>
public sealed class PluginPage<T>
{
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>
    /// Pass it as <see cref="PluginRecordQuery.AfterId"/> to read the next page; null when there is no more. A page may be
    /// shorter than the limit asked for — the grant and the query's row budget cap it too — so go by this, not by the count.
    /// </summary>
    public int? NextAfterId { get; init; }
}
