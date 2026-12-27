namespace FixCore.Network;

// ──────────────────────────────────────────────────────────────────────────────
//  Spiegelt FixCore.Core (IncidentSeverity, StorageFinding-Shape). Beim
//  Integrieren in die App werden diese Enums gelöscht und durch Core ersetzt.
//  Signaturen der Adapter bleiben dabei unverändert.
// ──────────────────────────────────────────────────────────────────────────────

public enum IncidentSeverity { Info, Notice, Warning, High, Critical }

/// Welche Art Gerät hängt am Netz? Firewalls stehen im Zentrum, Access Points
/// und Switches werden mit erfasst, weil sie die gleiche Hersteller-API teilen
/// (Meraki Dashboard listet MX, MR, MS in einer Antwort; UniFi Controller auch).
public enum NetworkDeviceKind { Firewall, AccessPoint, Switch, Router, Gateway, Unknown }

/// Hersteller, mit dem die App sprechen kann. "Generic" ist der Syslog-Fallback
/// für alles, was keine eigene API hat.
public enum NetworkVendor
{
    CiscoMeraki,
    UbiquitiUniFi,
    CiscoAsa,
    CiscoFirepower,
    FortinetFortiGate,
    PaloAltoPanOs,
    SophosCentral,
    SophosXg,
    PfSense,
    OpnSense,
    WatchGuard,
    SonicWall,
    CheckPoint,
    JuniperSrx,
    MikrotikRouterOs,
    TpLinkOmada,
    ArubaInstantOn,
    ArubaCentral,
    ZyxelNebula,
    Teltonika,
    GenericSyslog,
}

/// Ein Standort, an dem eine oder mehrere Geräte hängen. Der Nutzer vergibt den
/// Namen beim Hinzufügen ("Praxis Berlin", "Büro Stuttgart"). Pro Standort
/// kann in der App eine eigene Ampel angezeigt werden.
public sealed record NetworkSite(string Id, string Name, string? Address);

/// Konkretes Gerät. VendorDeviceId ist die Kennung, die der Hersteller benutzt
/// (Meraki-Serial, UniFi-MAC, ASA-Hostname, …). SiteId verbindet mit NetworkSite.
public sealed record NetworkDevice(
    string Id,
    string SiteId,
    NetworkVendor Vendor,
    NetworkDeviceKind Kind,
    string Model,
    string? FirmwareVersion,
    string VendorDeviceId,
    string DisplayName,
    bool IsOnline,
    DateTimeOffset LastSeenUtc);

/// Ein einzelnes Ereignis, das die Firewall gemeldet hat: geblockte Verbindung,
/// Intrusion-Prevention-Treffer, Antivirus-Treffer, DNS-Filter, usw. Die Felder
/// sind bewusst breit — nicht jeder Hersteller liefert alle Werte.
public sealed record FirewallEvent(
    string Id,
    string DeviceId,
    DateTimeOffset TimestampUtc,
    FirewallEventKind Kind,
    FirewallEventSeverity VendorSeverity,
    string? SourceIp,
    string? DestinationIp,
    int? DestinationPort,
    string? Protocol,
    string? Rule,
    string? Signature,
    string? CountryCode,
    string RawMessage);

public enum FirewallEventKind
{
    Blocked,
    IntrusionPrevention,
    AntiVirus,
    DnsFilter,
    GeoFilter,
    Authentication,
    ConfigChange,
    DeviceStatus,
    Other,
}

public enum FirewallEventSeverity { Informational, Low, Medium, High, Critical }

/// Das, was der Nutzer in FixCore oben in groß sieht: Lage ruhig, erhöht, unter
/// Beschuss. Berechnet aus einem Zeitfenster von FirewallEvents (siehe
/// SecurityPostureCalculator).
public enum SecurityPosture { Calm, Elevated, UnderFire, Unknown }

/// Zusammenfassung über ein Zeitfenster. Das zeigt FixCore als drei Kacheln
/// (Angriffe heute, Top-Herkunftsland, Geräte online) plus die Ampel.
public sealed record NetworkSnapshot(
    DateTimeOffset GeneratedAtUtc,
    TimeSpan Window,
    SecurityPosture Posture,
    int TotalEvents,
    int CriticalEvents,
    int BlockedConnections,
    int DevicesOnline,
    int DevicesTotal,
    IReadOnlyDictionary<string, int> TopSourceCountries,
    IReadOnlyDictionary<FirewallEventKind, int> EventsByKind);

/// Das, was aus einem Ereignisstrom als Behavioral Finding wird (verzahnt sich
/// 1:1 mit dem anderen Spike: fixcore-spike-finding-engine). Hier nur das Shape,
/// die Analyse ist dort.
public sealed record NetworkFinding(
    string Id,
    string DeviceId,
    IncidentSeverity Severity,
    string Title,
    string Description,
    string Evidence,
    double Confidence,
    DateTimeOffset TimestampUtc);
