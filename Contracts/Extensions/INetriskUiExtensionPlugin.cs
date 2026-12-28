namespace Contracts.Extensions;

/// <summary>
/// A plugin that adds navigation items and windows to the desktop. What it adds is declared in the manifest embedded in
/// its assembly, and the host draws it; this interface is only how the host asks for the data of a declared source.
///
/// <para><b>Be stateless.</b> The host creates an instance for one query, calls <c>Initialize(null)</c>, asks once and
/// disposes it. Two people's queries run at the same time: anything kept in a static field for one of them would be shown
/// to the other. Key such state on <see cref="Contracts.Data.PluginCaller.Pseudonym"/>.</para>
///
/// <para><b>Put it in its own package.</b> A host older than this contract cannot load a type that implements it, so an
/// assembly that also holds a secret vault or a connector would lose those on that host.</para>
/// </summary>
public interface INetriskUiExtensionPlugin : INetriskPlugin
{
    /// <summary>
    /// The data of one declared source of one declared window.
    ///
    /// <para>The host checked that the window is offered to the signed-in user, that the source belongs to it, and that
    /// every value in <paramref name="request"/> is of its declared kind. It did not check that an id names a record the
    /// user may see: read it through <see cref="PluginQueryContext.Data"/>, which answers null when it does not.</para>
    ///
    /// <para>Let the exceptions of the reader through; the host shows its own message for each. Any other exception is
    /// logged by the host and shown as "the plugin failed": its text never reaches the screen.</para>
    /// </summary>
    /// <param name="ct">Cancelled when the query's time is over. The host stops waiting at that moment.</param>
    Task<PluginQueryResult> QueryAsync(PluginQueryRequest request, PluginQueryContext context, CancellationToken ct);
}
