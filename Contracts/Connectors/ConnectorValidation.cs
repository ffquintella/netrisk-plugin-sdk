namespace Contracts.Connectors;

/// <summary>
/// What <c>Validate</c> sees: the declared, non-secret values about to be stored, and which
/// secret fields will hold a value after the write, never the values. The host has already
/// enforced the declared fields, so this is the second check, for rules only the connector knows.
/// </summary>
public sealed class ConnectorSettings
{
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>();

    public IReadOnlySet<string> SecretFieldsSet { get; init; } = new HashSet<string>();
}

/// <summary>One reason a connection was refused.</summary>
public sealed class ConnectorValidationError
{
    /// <summary>A stable, lower-case code the API returns as <c>error</c>.</summary>
    public required string Code { get; init; }

    /// <summary>The field it is about, when there is one.</summary>
    public string? FieldKey { get; init; }

    /// <summary>The operator-facing wording, as a key into the connector's string table.</summary>
    public required ConnectorMessage Message { get; init; }
}

/// <summary>The outcome of <c>Validate</c>.</summary>
public sealed class ConnectorValidation
{
    public IReadOnlyList<ConnectorValidationError> Errors { get; init; } = Array.Empty<ConnectorValidationError>();

    public bool IsValid => Errors.Count == 0;

    public static ConnectorValidation Ok { get; } = new();

    public static ConnectorValidation Fail(params ConnectorValidationError[] errors) =>
        new() { Errors = errors };

    public static ConnectorValidation Fail(string code, string messageKey, string? fieldKey = null) =>
        new()
        {
            Errors =
            [
                new ConnectorValidationError
                {
                    Code = code,
                    FieldKey = fieldKey,
                    Message = new ConnectorMessage { Key = messageKey }
                }
            ]
        };
}
