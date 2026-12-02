namespace Contracts.Connectors;

/// <summary>
/// The integration-connector contract version a plugin was built against.
/// <see cref="Major"/> changes for a breaking change; the host refuses another major.
/// <see cref="Minor"/> changes for every addition; the host refuses a newer minor than its own,
/// because that plugin may call a member this host lacks.
/// </summary>
public static class ConnectorContract
{
    public const int Major = 1;

    public const int Minor = 0;
}
