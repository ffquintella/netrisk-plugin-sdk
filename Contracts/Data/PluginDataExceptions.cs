namespace Contracts.Data;

/// <summary>
/// Why the host did not answer a read. The message is fixed text: it names no record, no user and no grant, because the
/// plugin may show or log it.
/// </summary>
public abstract class PluginDataException(string message, string? capability, Exception? innerException = null)
    : Exception(message, innerException)
{
    /// <summary>The capability the call needed, such as <c>data.risks.read</c>.</summary>
    public string? Capability { get; } = capability;
}

/// <summary>The plugin may not make this call: not granted, not declared by the source being run, or switched off.</summary>
public sealed class PluginCapabilityDeniedException(string? capability = null)
    : PluginDataException("The plugin does not hold the capability this call needs.", capability);

/// <summary>The signed-in user may not read these records, whatever the plugin was granted.</summary>
public sealed class PluginPermissionDeniedException(string? capability = null)
    : PluginDataException("The signed-in user may not read these records.", capability);

/// <summary>The query used up its calls, its rows or its time. Every later call of the query fails.</summary>
public sealed class PluginBudgetExceededException(string? capability = null)
    : PluginDataException("The query exceeded what the host allows one query to read.", capability);

/// <summary>The host could not serve the read, or could not record it — and what is not recorded is not served.</summary>
public sealed class PluginDataUnavailableException(string? capability = null, Exception? innerException = null)
    : PluginDataException("The host could not serve this read.", capability, innerException);
