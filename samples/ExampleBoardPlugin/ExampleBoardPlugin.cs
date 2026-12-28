using System.Globalization;
using Contracts.Data;
using Contracts.Extensions;
using Serilog;

namespace ExampleBoardPlugin;

/// <summary>
/// A board of risks. The windows are in <c>netrisk-plugin.json</c> and the host draws them; this class only answers the
/// three sources declared there. It keeps no state: the host creates an instance for each query and disposes it.
/// </summary>
public sealed class ExampleBoardPlugin : INetriskUiExtensionPlugin
{
    private const int PageSize = 200;

    /// <summary>A query has 10 calls and 2,000 rows. Stopping at 5 pages leaves room, and the board says that it stopped.</summary>
    private const int MostPages = 5;

    // Both must be exactly what the manifest says, or the host refuses the plugin.
    public string PluginName => "ExampleBoardPlugin";

    public string PluginVersion => "1.0.0";

    public string PluginDescription => "A board of the risks you can see, with the details of each.";

    public void Initialize(ILogger? logger) { }

    public void Dispose() { }

    // No try/catch around the reader: its exceptions are how the host knows to show "not available" and why.
    public Task<PluginQueryResult> QueryAsync(PluginQueryRequest request, PluginQueryContext context, CancellationToken ct) =>
        (request.WindowId, request.SourceId) switch
        {
            ("board", "totals") => TotalsAsync(request, context, ct),
            ("board", "risks") => RisksAsync(request, context, ct),
            ("risk", "facts") => FactsAsync(request, context, ct),
            _ => throw new InvalidOperationException($"No source {request.WindowId}/{request.SourceId}.")
        };

    private static async Task<PluginQueryResult> TotalsAsync(PluginQueryRequest request, PluginQueryContext context,
        CancellationToken ct)
    {
        int count = 0, high = 0, pages = 0;
        int? after = null;
        do
        {
            var page = await context.Data.ListRisksAsync(
                new PluginRiskQuery { Status = Status(request), Limit = PageSize, AfterId = after }, ct);
            count += page.Items.Count;
            high += page.Items.Count(r => r.CurrentScore >= 7);
            after = page.NextAfterId;
        } while (after is not null && ++pages < MostPages);

        return new PluginQueryResult
        {
            // The labels and the tone of these two come from the manifest: an administrator approved them.
            Metrics = [new PluginMetric { Key = "count", Value = count }, new PluginMetric { Key = "high", Value = high }],
            Message = after is null
                ? null
                : Say(context, $"Counted the first {count} risks only.", $"Só os primeiros {count} riscos foram contados.")
        };
    }

    private static async Task<PluginQueryResult> RisksAsync(PluginQueryRequest request, PluginQueryContext context,
        CancellationToken ct)
    {
        var page = await context.Data.ListRisksAsync(new PluginRiskQuery { Status = Status(request), Limit = PageSize }, ct);

        return new PluginQueryResult
        {
            Rows = page.Items.Select(risk => new PluginRow
            {
                Values = new Dictionary<string, PluginValue>
                {
                    ["subject"] = risk.Subject,
                    ["status"] = new() { Text = risk.Status, Tone = risk.Status == "New" ? PluginTone.Warning : PluginTone.Neutral },
                    ["score"] = new() { Number = risk.CurrentScore },
                    ["updated"] = risk.UpdatedAt
                },
                ActionValue = risk.Id.ToString(CultureInfo.InvariantCulture)
            }).ToList()
        };
    }

    private static async Task<PluginQueryResult> FactsAsync(PluginQueryRequest request, PluginQueryContext context,
        CancellationToken ct)
    {
        // The id came back from the client, so it is a wish and not a fact. The reader answers null for a risk this user
        // may not see, exactly as for one that does not exist.
        var risk = request.Parameters.TryGetValue("riskId", out var text) &&
                   int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var id)
            ? await context.Data.GetRiskAsync(id, ct)
            : null;
        if (risk is null) return new PluginQueryResult();

        return new PluginQueryResult
        {
            Row =
            [
                new PluginDetailField { Label = Say(context, "Risk", "Risco"), Value = risk.Subject },
                new PluginDetailField { Label = "Status", Value = risk.Status },
                new PluginDetailField
                {
                    Label = Say(context, "Score", "Pontuação"), Format = PluginValueFormat.Number,
                    Value = new PluginValue { Number = risk.CurrentScore }
                },
                new PluginDetailField
                {
                    Label = Say(context, "Updated", "Atualizado"), Format = PluginValueFormat.Date, Value = risk.UpdatedAt
                }
            ]
        };
    }

    /// <summary>A filter the user left empty is absent, and a null filter does not filter.</summary>
    private static string? Status(PluginQueryRequest request) => request.Filters.GetValueOrDefault("status");

    private static string Say(PluginQueryContext context, string english, string portuguese) =>
        context.Caller.Culture.StartsWith("pt", StringComparison.OrdinalIgnoreCase) ? portuguese : english;
}
