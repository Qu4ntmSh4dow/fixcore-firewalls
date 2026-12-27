namespace FixCore.Network;

/// Jeder Hersteller bekommt einen eigenen Adapter. Der Adapter übersetzt
/// Hersteller-API in die gemeinsamen Shapes (NetworkDevice, FirewallEvent).
/// Alles Neue, was wir anbinden wollen, muss nur dieses Interface implementieren.
public interface IFirewallAdapter
{
    /// Welcher Hersteller — bestimmt, welche Zugangsdaten der Benutzer eingeben muss.
    NetworkVendor Vendor { get; }

    /// Anzeigename im Add-Dialog ("Cisco Meraki", "Ubiquiti UniFi", …).
    string DisplayName { get; }

    /// Welche Felder der Benutzer im Add-Dialog ausfüllt. Die App rendert diese
    /// Felder generisch und reicht die Werte dann an Connect weiter. Dadurch
    /// bleibt die UI für alle Hersteller gleich.
    IReadOnlyList<CredentialField> CredentialFields { get; }

    /// Testet die Zugangsdaten, ohne etwas zu speichern. Liefert eine kurze
    /// Antwort, die die App im Add-Dialog anzeigen kann ("Verbunden mit
    /// Organisation XY, 3 Geräte gefunden").
    Task<ConnectResult> TestConnectionAsync(
        IReadOnlyDictionary<string, string> credentials,
        CancellationToken ct = default);

    /// Listet alle Geräte, die unter diesen Zugangsdaten sichtbar sind.
    /// SiteId wird vom Aufrufer zugewiesen (der Benutzer hat den Standort
    /// im Add-Dialog benannt).
    Task<IReadOnlyList<NetworkDevice>> ListDevicesAsync(
        IReadOnlyDictionary<string, string> credentials,
        string siteId,
        CancellationToken ct = default);

    /// Zieht neue Ereignisse. 'since' ist der Zeitpunkt der letzten Abfrage —
    /// der Adapter paginiert selbst, wenn der Hersteller das verlangt.
    Task<IReadOnlyList<FirewallEvent>> FetchEventsAsync(
        IReadOnlyDictionary<string, string> credentials,
        IReadOnlyList<NetworkDevice> devices,
        DateTimeOffset since,
        CancellationToken ct = default);
}

/// Ein Eingabefeld im Add-Dialog. Secret=true bedeutet: die App zeigt den Wert
/// nicht im Klartext und legt ihn verschlüsselt ab (DPAPI unter Windows).
public sealed record CredentialField(
    string Key,
    string DisplayName,
    string? Hint,
    bool IsSecret,
    bool IsRequired);

public sealed record ConnectResult(bool Success, string Message, int? DeviceCount)
{
    public static ConnectResult Ok(string message, int? deviceCount = null) =>
        new(true, message, deviceCount);
    public static ConnectResult Fail(string message) => new(false, message, null);
}

/// Zentrale Anlaufstelle: die App fragt die Registry "welche Hersteller gibt es"
/// und bekommt die passenden Adapter zurück. Neue Hersteller registrieren sich
/// hier einmal — der Add-Dialog erweitert sich automatisch.
public interface IFirewallAdapterRegistry
{
    IReadOnlyList<IFirewallAdapter> All { get; }
    IFirewallAdapter? Get(NetworkVendor vendor);
}

/// Der Behavioral-Engine-Haken: Firewall-Ereignisse fließen in dieselbe
/// Analyse-Logik wie Sensor-Werte. Hier nur das Interface — Implementierung
/// liegt im anderen Spike (fixcore-spike-finding-engine).
public interface INetworkFindingEngine
{
    IReadOnlyList<NetworkFinding> Analyze(
        NetworkDevice device,
        IReadOnlyList<FirewallEvent> events,
        TimeSpan baselineWindow,
        TimeSpan detectionWindow);
}
