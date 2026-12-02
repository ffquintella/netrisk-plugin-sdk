namespace Contracts.Connectors;

/// <summary>
/// The connection's credentials, resolved by the host on demand. A field may hold a vault
/// reference; the plugin cannot tell and need not. Call <see cref="GetAsync"/> when the value is
/// needed: never keep one in a field or static, persist it, or return it.
/// </summary>
public interface IConnectorSecrets
{
    /// <summary>
    /// The value of the secret field <paramref name="fieldKey"/>. Throws
    /// <see cref="ConnectorSecretMissingException"/> when the field is empty or unresolvable.
    /// </summary>
    Task<string> GetAsync(string fieldKey, CancellationToken ct = default);
}

/// <summary>
/// A secret field has no value, or its vault reference did not resolve. The message names the
/// field, never a value.
/// </summary>
public class ConnectorSecretMissingException : Exception
{
    public ConnectorSecretMissingException(string fieldKey)
        : base($"The secret field '{fieldKey}' has no usable value.")
    {
        FieldKey = fieldKey;
    }

    public string FieldKey { get; }
}
