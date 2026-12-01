namespace Contracts.Secrets;

/// <summary>
/// The host's seam to the machine identity of the server NetRisk runs on (the FerroGate Machine
/// Identity Agent), handed to a plugin in <see cref="SecretVaultContext.MachineIdentity"/>. The host
/// owns the agent's socket, wire format and the ephemeral DPoP key (RFC 9449); the plugin receives
/// a token and a proof bound to one request, and the private key never enters its load context.
/// </summary>
public interface IMachineIdentityProvider
{
    /// <summary>
    /// Mints a machine token for <see cref="MachineIdentityRequest.Audience"/> and a DPoP proof that
    /// binds it to one HTTP request. Nothing is cached: every call asks the agent again, and the token
    /// lives for about a minute.
    /// </summary>
    /// <exception cref="MachineIdentityException">The agent is absent, unreachable, refused this
    /// process or answered something unreadable. The message names the remedy, never a token.</exception>
    Task<MachineIdentityProof> ProveAsync(MachineIdentityRequest request, CancellationToken ct = default);
}

/// <summary>What a plugin asks the machine identity for.</summary>
public sealed class MachineIdentityRequest
{
    /// <summary>
    /// The audience the token is minted for: the relying party's configured name for itself (for
    /// BastionVault, <c>auth/ferrogate/config.expected_audience</c>, advertised by the unauthenticated
    /// <c>auth/ferrogate/requirement</c>). Not the address the request goes to.
    /// </summary>
    public required string Audience { get; init; }

    /// <summary>The HTTP method the proof is bound to (DPoP <c>htm</c>).</summary>
    public string HttpMethod { get; init; } = "POST";

    /// <summary>
    /// The request target the proof is bound to (DPoP <c>htu</c>). Null means <see cref="Audience"/>,
    /// FerroGate's convention: the relying party compares <c>htu</c> with its configured audience.
    /// </summary>
    public string? HttpTarget { get; init; }
}

/// <summary>
/// A machine token and the proof that binds it to one request. Both are credentials: send them, never
/// log, store or return them. <see cref="ToString"/> is redacted so an interpolation cannot leak them.
/// </summary>
public sealed class MachineIdentityProof
{
    /// <summary>The machine token (a compact JWS), sent as the relying party's login field.</summary>
    public required string Token { get; init; }

    /// <summary>The DPoP proof JWS for the request method and target.</summary>
    public required string DpopProof { get; init; }

    /// <summary>When the token stops being accepted: about a minute after it was minted.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// The machine the token names (FerroGate: the host's SPIFFE ID, the token's <c>iss</c>), read
    /// without verification for messages and logs: it is what an administrator approves and binds.
    /// Null when the token does not say. Not a credential, and proves nothing on its own.
    /// </summary>
    public string? MachineId { get; init; }

    public override string ToString() => $"MachineIdentityProof {{ MachineId = {MachineId}, [token redacted] }}";
}

/// <summary>Why a machine identity could not be proved. Stable: a plugin may branch on it.</summary>
public enum MachineIdentityFailure
{
    /// <summary>No agent answers at the helper address: not installed, not running, or not mounted.</summary>
    AgentUnavailable = 0,

    /// <summary>The helper address exists but this process may not open it (group or directory permissions).</summary>
    AccessDenied = 1,

    /// <summary>The agent refused this process: its executable (and user) is not on the host's allowlist.</summary>
    NotAllowlisted = 2,

    /// <summary>The agent cannot mint for a reason of its own: no host identity, stale CRL, rate limit, internal.</summary>
    AgentRefused = 3,

    /// <summary>The agent answered something this host could not read, or did not answer in time.</summary>
    ProtocolError = 4,

    /// <summary>This host cannot reach a machine identity agent on this platform.</summary>
    Unsupported = 5,

    /// <summary>The request itself was unusable (an empty or oversized audience or target).</summary>
    InvalidRequest = 6
}

/// <summary>
/// The machine identity could not be proved. A <see cref="SecretVaultException"/>, so a plugin that
/// lets it escape still reaches the operator as a vault failure whose message names the remedy.
/// </summary>
public class MachineIdentityException : SecretVaultException
{
    public MachineIdentityException(MachineIdentityFailure reason, string message)
        : base(message)
    {
        Reason = reason;
    }

    public MachineIdentityException(MachineIdentityFailure reason, string message, Exception inner)
        : base(message, inner)
    {
        Reason = reason;
    }

    public MachineIdentityFailure Reason { get; }
}
