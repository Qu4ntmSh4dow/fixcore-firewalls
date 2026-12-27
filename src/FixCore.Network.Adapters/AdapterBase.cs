namespace FixCore.Network.Adapters;

/// Gemeinsamer Unterbau: Hilfsmethoden zum Credentials-Lesen, einheitliche
/// Fehlermeldungen für nicht-implementierte Adapter-Schritte (die Stubs werfen
/// NotImplementedException, der Add-Dialog zeigt das als "noch nicht verfügbar").
public abstract class AdapterBase : IFirewallAdapter
{
    public abstract NetworkVendor Vendor { get; }
    public abstract string DisplayName { get; }
    public abstract IReadOnlyList<CredentialField> CredentialFields { get; }

    public virtual Task<ConnectResult> TestConnectionAsync(
        IReadOnlyDictionary<string, string> credentials,
        CancellationToken ct = default)
        => Task.FromResult(ConnectResult.Fail(
            $"{DisplayName}: noch kein Live-Test gebaut, nur Stub."));

    public virtual Task<IReadOnlyList<NetworkDevice>> ListDevicesAsync(
        IReadOnlyDictionary<string, string> credentials,
        string siteId,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<NetworkDevice>>(Array.Empty<NetworkDevice>());

    public virtual Task<IReadOnlyList<FirewallEvent>> FetchEventsAsync(
        IReadOnlyDictionary<string, string> credentials,
        IReadOnlyList<NetworkDevice> devices,
        DateTimeOffset since,
        CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<FirewallEvent>>(Array.Empty<FirewallEvent>());

    protected static string? Read(IReadOnlyDictionary<string, string> credentials, string key)
        => credentials.TryGetValue(key, out var v) ? v : null;

    protected static string Required(IReadOnlyDictionary<string, string> credentials, string key)
        => credentials.TryGetValue(key, out var v) && !string.IsNullOrWhiteSpace(v)
            ? v
            : throw new ArgumentException($"Feld '{key}' fehlt.");
}
