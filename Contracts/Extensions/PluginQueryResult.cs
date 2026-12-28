using Contracts.Importers;

namespace Contracts.Extensions;

/// <summary>
/// The answer to one query. Fill the member the components bound to the source draw: <see cref="Rows"/> for a table,
/// <see cref="Row"/> for a detail, <see cref="Metrics"/> for metrics, <see cref="Series"/> for a chart. A source that
/// feeds two components fills two; what no component of the source draws is discarded.
///
/// <para>The host cleans every text, keeps only declared columns, reads each value by its declared format, and cuts the
/// answer at 1,000 rows and 1 MiB. It draws text as plain text: there is no markup, no colour and no style to ask
/// for.</para>
/// </summary>
public sealed class PluginQueryResult
{
    public IReadOnlyList<PluginRow>? Rows { get; init; }

    /// <summary>One record as label and value pairs, in order. Null or empty reads as "nothing found".</summary>
    public IReadOnlyList<PluginDetailField>? Row { get; init; }

    public IReadOnlyList<PluginMetric>? Metrics { get; init; }

    public IReadOnlyList<PluginSeries>? Series { get; init; }

    /// <summary>One line shown above the components, in the caller's language, such as why there is nothing to show.</summary>
    public string? Message { get; init; }
}

/// <summary>One row of a table.</summary>
public sealed class PluginRow
{
    /// <summary>The values by column key. A column that is absent draws empty; a key that is no declared column is discarded.</summary>
    public required IReadOnlyDictionary<string, PluginValue> Values { get; init; }

    /// <summary>
    /// What the table's row action passes to the window it opens, such as the id of the record. Without it the row does
    /// not open anything. The user can change it on the way: re-read the record through the reader.
    /// </summary>
    public string? ActionValue { get; init; }
}

/// <summary>One label and value of a detail.</summary>
public sealed class PluginDetailField
{
    public required string Label { get; init; }

    public PluginValueFormat Format { get; init; } = PluginValueFormat.Text;

    public PluginValue? Value { get; init; }
}

/// <summary>One tile of a metrics component.</summary>
public sealed class PluginMetric
{
    /// <summary>The key of the declared metric. Where the manifest declares none, any key, and <see cref="Label"/> names it.</summary>
    public required string Key { get; init; }

    /// <summary>In the caller's language. Ignored for a metric the manifest declares: its label is the approved one.</summary>
    public string? Label { get; init; }

    public double? Value { get; init; }

    /// <summary>True when <see cref="Value"/> is a percentage: 40 is drawn as 40 %.</summary>
    public bool IsPercent { get; init; }

    /// <summary>Null keeps the tone the manifest declares.</summary>
    public PluginTone? Tone { get; init; }
}

/// <summary>One named series of a chart. The host picks its colour; at most 6 series are drawn. A pie draws the first.</summary>
public sealed class PluginSeries
{
    public required string Name { get; init; }

    public required IReadOnlyList<PluginPoint> Points { get; init; }
}

/// <summary>One bar, one point of a line or one slice.</summary>
public sealed class PluginPoint
{
    public required string Label { get; init; }

    public double Value { get; init; }
}

/// <summary>
/// One typed value. Write a string, a number, a date, a truth value or a severity where one is expected: it converts by
/// itself. The declared format says which member is read; a value of another kind draws empty rather than being guessed.
/// </summary>
public sealed class PluginValue
{
    /// <summary>Read by <c>text</c> and <c>status</c>.</summary>
    public string? Text { get; init; }

    /// <summary>Read by <c>number</c> and <c>percent</c>; 40 is 40 %.</summary>
    public double? Number { get; init; }

    /// <summary>Read by <c>date</c> and <c>datetime</c>, in UTC.</summary>
    public DateTime? Date { get; init; }

    /// <summary>Read by <c>boolean</c>.</summary>
    public bool? Flag { get; init; }

    /// <summary>Read by <c>severity</c>.</summary>
    public NormalizedSeverity? Severity { get; init; }

    /// <summary>How a <c>status</c> reads. Ignored by every other format.</summary>
    public PluginTone? Tone { get; init; }

    public static implicit operator PluginValue(string? value) => new() { Text = value };

    public static implicit operator PluginValue(double value) => new() { Number = value };

    public static implicit operator PluginValue(int value) => new() { Number = value };

    public static implicit operator PluginValue(DateTime value) => new() { Date = value };

    public static implicit operator PluginValue(bool value) => new() { Flag = value };

    public static implicit operator PluginValue(NormalizedSeverity value) => new() { Severity = value };
}
