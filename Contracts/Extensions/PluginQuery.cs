using Contracts.Data;
using Contracts.Secrets;

namespace Contracts.Extensions;

/// <summary>Which declared source is asked for, and with what the window was opened and filtered.</summary>
public sealed class PluginQueryRequest
{
    public required string WindowId { get; init; }

    public required string SourceId { get; init; }

    /// <summary>
    /// The window's declared parameters by key; one that was not given is absent. An <c>int</c> is written in invariant
    /// digits. The value comes from the client: it is of its declared type, and nothing else about it is known.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Parameters { get; init; }

    /// <summary>
    /// The window's filter values by field key; one the user left empty is absent. A toggle is <c>true</c> or
    /// <c>false</c>, a number is in invariant digits, a date is <c>yyyy-MM-dd</c>, a choice is one of its declared values.
    /// </summary>
    public required IReadOnlyDictionary<string, string> Filters { get; init; }
}

/// <summary>
/// Everything the host lends a plugin for one query, and all of it: there is no service provider, no connection, no
/// configuration and no identity here. It is worth nothing once the query returned.
/// </summary>
public sealed class PluginQueryContext
{
    public required IPluginDataReader Data { get; init; }

    /// <summary>Null unless an administrator granted <c>net.outbound</c>; then limited to the granted hosts, https only.</summary>
    public IPluginHttpClient? Http { get; init; }

    public required PluginCaller Caller { get; init; }

    public required IPluginQueryLogger Logger { get; init; }
}

/// <summary>
/// The only logger a query gets. The host cleans and shortens each message, writes it under a template of its own, and
/// keeps only the first ones of a query. Never log the content of a record: the host's log is read by people who may not
/// see it.
/// </summary>
public interface IPluginQueryLogger
{
    void Information(string message);

    void Warning(string message);

    /// <param name="exception">Reduced to its type and message: no stack trace and no inner exception.</param>
    void Error(string message, Exception? exception = null);
}
