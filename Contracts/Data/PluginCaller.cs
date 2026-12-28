namespace Contracts.Data;

/// <summary>
/// The person a query runs for, as far as a plugin may know: a language and a stable handle. Never a name, a login, an
/// e-mail or an id of the host.
/// </summary>
public sealed class PluginCaller
{
    /// <summary>The culture to answer in, such as <c>pt-BR</c>.</summary>
    public required string Culture { get; init; }

    /// <summary>
    /// 32 hexadecimal characters, the same for the same person every time and different in every plugin: a key for a
    /// plugin's own state, which two plugins cannot compare and which does not lead back to the person.
    /// </summary>
    public required string Pseudonym { get; init; }
}

/// <summary>
/// What the signed-in user may do, so a plugin can tailor itself to the person in front of it. It is that user's own and
/// nobody else's: there is no way to ask about another one.
/// </summary>
public sealed class PluginCallerPermissions
{
    /// <summary>The permission keys the user holds, out of the host's documented ones, sorted.</summary>
    public required IReadOnlyList<string> PermissionKeys { get; init; }

    public bool IsAdministrator { get; init; }

    /// <summary>True when the user sees the records of every entity; <see cref="EntityIds"/> is then empty.</summary>
    public bool HasUnrestrictedScope { get; init; }

    /// <summary>The entities the user was assigned. The host also shows the user the entities below them.</summary>
    public required IReadOnlyList<int> EntityIds { get; init; }

    /// <summary>Whether <b>this plugin</b> can read risks for this user, in the query running now.</summary>
    public bool CanReadRisks { get; init; }

    /// <inheritdoc cref="CanReadRisks"/>
    public bool CanReadVulnerabilities { get; init; }

    /// <inheritdoc cref="CanReadRisks"/>
    public bool CanReadIncidents { get; init; }

    /// <inheritdoc cref="CanReadRisks"/>
    public bool CanReadHosts { get; init; }
}
