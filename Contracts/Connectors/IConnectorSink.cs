namespace Contracts.Connectors;

/// <summary>
/// Where a connector sends what it reads. The host implements every method. Calls are
/// sequential: await each one. A concurrent call throws, and so does any call once
/// <c>SyncAsync</c> has returned.
/// </summary>
public interface IConnectorSink
{
    /// <summary>Progress and heartbeat: a key plus values, and optional free-text detail the host redacts and clips.</summary>
    Task StepAsync(string step, string messageKey, IReadOnlyList<string>? values = null,
        int? processed = null, string? detail = null, CancellationToken ct = default);

    /// <summary>Applied immediately: match or create hosts, apply tag rules, write score readings.</summary>
    Task WriteAssetsAsync(IReadOnlyList<ConnectorAsset> assets, CancellationToken ct = default);

    /// <summary>
    /// Once, before the first <see cref="WriteFindingsAsync"/>. The default is not a full scan,
    /// and v1 rejects <c>true</c>: only a full scan may auto-close findings it no longer reports.
    /// </summary>
    void DeclareFindingsScope(bool isFullScan, DateTime? scanDate = null);

    /// <summary>Buffered until <see cref="CommitStepAsync"/>.</summary>
    Task WriteFindingsAsync(IReadOnlyList<ConnectorFinding> findings, CancellationToken ct = default);

    /// <summary>Buffered. Closes through the lifecycle, never through ingestion.</summary>
    Task CloseFindingsAsync(IReadOnlyList<ConnectorFixedFinding> fixedFindings, CancellationToken ct = default);

    /// <summary>Buffered. Never throws: a failure to record a signal is logged and does not fail the step.</summary>
    Task WriteSignalsAsync(IReadOnlyList<ExploitSignal> signals, CancellationToken ct = default);

    /// <summary>A per-record problem. A <paramref name="skipped"/> record was dropped and makes the run partial.</summary>
    void Warn(string messageKey, IReadOnlyList<string>? values = null, string? recordReference = null,
        bool skipped = false);

    /// <summary>
    /// The step is complete. The host flushes what is buffered (ingest, close, then signals as a
    /// maximum per CVE) and persists <paramref name="cursors"/> only after ingestion and closure
    /// succeed. If either fails this throws and no cursor moves.
    /// </summary>
    Task CommitStepAsync(string step, IReadOnlyDictionary<string, string>? cursors = null,
        CancellationToken ct = default);
}
