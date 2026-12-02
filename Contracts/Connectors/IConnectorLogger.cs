namespace Contracts.Connectors;

/// <summary>
/// The only logger a connector gets. The host's implementation redacts the rendered message and
/// every structured property, and reduces an exception to its type and redacted message: no
/// stack trace and no inner exception.
/// </summary>
public interface IConnectorLogger
{
    void Information(string messageTemplate, params object?[] args);

    void Warning(string messageTemplate, params object?[] args);

    void Error(string messageTemplate, params object?[] args);

    void Error(Exception exception, string messageTemplate, params object?[] args);
}
