namespace Contracts.Extensions;

// The closed vocabulary of manifest schema 1: what the host can draw. Each member is written in the manifest as its name
// in lower case. A member is added only with a new schema and a renderer for it, never before.

/// <summary>What one component of a window draws.</summary>
public enum PluginComponentKind
{
    /// <summary>A paragraph of the manifest's text.</summary>
    Text = 0,

    /// <summary>Up to 8 number and label tiles, from <see cref="PluginQueryResult.Metrics"/>.</summary>
    Metrics = 1,

    /// <summary>A read-only table of up to 12 declared columns, from <see cref="PluginQueryResult.Rows"/>.</summary>
    Table = 2,

    /// <summary>The label and value pairs of one record, from <see cref="PluginQueryResult.Row"/>.</summary>
    Detail = 3,

    /// <summary>A <see cref="PluginChartKind"/>, from <see cref="PluginQueryResult.Series"/>.</summary>
    Chart = 4,

    /// <summary>Inputs whose values reach every source of the window as <see cref="PluginQueryRequest.Filters"/>.</summary>
    Filters = 5,

    /// <summary>A button that opens an https page of a granted host in the system browser.</summary>
    Link = 6
}

/// <summary>How a table column or a detail value is read and drawn.</summary>
public enum PluginValueFormat
{
    Text = 0,
    Number = 1,
    Date = 2,
    DateTime = 3,
    Percent = 4,
    Severity = 5,
    Status = 6,
    Boolean = 7
}

/// <summary>What a value means, never how it looks: the host maps each tone to a style of its own.</summary>
public enum PluginTone
{
    Neutral = 0,
    Info = 1,
    Success = 2,
    Warning = 3,
    Danger = 4
}

public enum PluginChartKind
{
    Bar = 0,
    Line = 1,
    Pie = 2
}

/// <summary>The input one filter field is drawn as. There is no secret kind: a window never asks for a credential.</summary>
public enum PluginFilterKind
{
    Text = 0,
    Choice = 1,
    Toggle = 2,
    Number = 3,
    Date = 4
}
