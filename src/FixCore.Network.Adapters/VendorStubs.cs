namespace FixCore.Network.Adapters;

// ──────────────────────────────────────────────────────────────────────────────
//  Hersteller-Stubs. Jeder Stub kennt sich selbst (Vendor, Anzeige-Name) und
//  weiß, welche Felder der Benutzer im Add-Dialog ausfüllen muss. Die echte
//  API-Anbindung folgt pro Hersteller, wenn er dran ist. Reihenfolge nach
//  Marco-Nachricht: Meraki → UniFi → ASA → Fortinet → … .
//
//  Das Muster ist absichtlich klein: ein Hersteller = eine Klasse. Neue
//  Hersteller sind kein Umbau, sondern eine neue Klasse + eine Zeile im
//  FirewallAdapterRegistry.
// ──────────────────────────────────────────────────────────────────────────────

/// Cisco ASA / Firepower-Threat-Defense über die REST-API (FXOS). Benutzer
/// braucht Appliance-URL, Benutzer und Passwort. Eigenständige ASA-Geräte
/// nutzen die klassische ASA REST-API, FTD die FMC-REST-API.
public sealed class CiscoAsaAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.CiscoAsa;
    public override string DisplayName => "Cisco ASA";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Appliance-Adresse", "z. B. https://asa.lokal", false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// Cisco Firepower Threat Defense über den Firepower Management Center.
public sealed class CiscoFirepowerAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.CiscoFirepower;
    public override string DisplayName => "Cisco Firepower (FMC)";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("fmc_url", "FMC-Adresse", "z. B. https://fmc.lokal", false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// Fortinet FortiGate — REST-API, API-Token oder Benutzer+Passwort.
public sealed class FortinetAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.FortinetFortiGate;
    public override string DisplayName => "Fortinet FortiGate";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Appliance-Adresse", "z. B. https://fortigate.lokal", false, true),
        new CredentialField("api_token", "API-Token", "Alternativ: Benutzer + Passwort", true, false),
        new CredentialField("username", "Benutzername", null, false, false),
        new CredentialField("password", "Passwort", null, true, false),
    };
}

/// Palo Alto PAN-OS — XML- und REST-API. Benutzer braucht einen API-Key
/// (erzeugt mit /api/?type=keygen).
public sealed class PaloAltoAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.PaloAltoPanOs;
    public override string DisplayName => "Palo Alto PAN-OS";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Firewall-Adresse", "z. B. https://palo.lokal", false, true),
        new CredentialField("api_key", "API-Key", "aus /api/?type=keygen", true, true),
    };
}

/// Sophos Central — Cloud, OAuth 2.0. Client-ID und Client-Secret aus dem
/// Central-Portal (My Products → Central Admin → API Credentials).
public sealed class SophosCentralAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.SophosCentral;
    public override string DisplayName => "Sophos Central";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("client_id", "Client-ID", null, false, true),
        new CredentialField("client_secret", "Client-Secret", null, true, true),
    };
}

/// Sophos XG / XGS — lokale REST-API.
public sealed class SophosXgAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.SophosXg;
    public override string DisplayName => "Sophos XG";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Firewall-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// pfSense — FauxAPI oder pfSense-REST-API.
public sealed class PfSenseAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.PfSense;
    public override string DisplayName => "pfSense";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "pfSense-Adresse", null, false, true),
        new CredentialField("api_key", "API-Key", null, true, true),
        new CredentialField("api_secret", "API-Secret", null, true, true),
    };
}

/// OPNsense — REST-API mit Key und Secret.
public sealed class OpnSenseAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.OpnSense;
    public override string DisplayName => "OPNsense";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "OPNsense-Adresse", null, false, true),
        new CredentialField("api_key", "API-Key", null, true, true),
        new CredentialField("api_secret", "API-Secret", null, true, true),
    };
}

/// WatchGuard Firebox — REST-API über WatchGuard Cloud oder lokal.
public sealed class WatchGuardAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.WatchGuard;
    public override string DisplayName => "WatchGuard Firebox";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Firebox-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// SonicWall — SonicOS-API.
public sealed class SonicWallAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.SonicWall;
    public override string DisplayName => "SonicWall";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Appliance-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// Check Point — Management-API, Session-basiertes Login.
public sealed class CheckPointAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.CheckPoint;
    public override string DisplayName => "Check Point";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("mgmt_url", "Management-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// Juniper SRX — Junos REST/NETCONF.
public sealed class JuniperSrxAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.JuniperSrx;
    public override string DisplayName => "Juniper SRX";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "SRX-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// MikroTik RouterOS — REST-API ab RouterOS 7.
public sealed class MikrotikAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.MikrotikRouterOs;
    public override string DisplayName => "MikroTik RouterOS";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("appliance_url", "Router-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// TP-Link Omada — Controller-API (lokal oder Cloud).
public sealed class TpLinkOmadaAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.TpLinkOmada;
    public override string DisplayName => "TP-Link Omada";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("controller_url", "Controller-Adresse", null, false, true),
        new CredentialField("username", "Benutzername", null, false, true),
        new CredentialField("password", "Passwort", null, true, true),
    };
}

/// Aruba Instant On — Cloud-API (OAuth).
public sealed class ArubaInstantOnAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.ArubaInstantOn;
    public override string DisplayName => "Aruba Instant On";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("client_id", "Client-ID", null, false, true),
        new CredentialField("client_secret", "Client-Secret", null, true, true),
    };
}

/// Aruba Central — Cloud-API für Enterprise.
public sealed class ArubaCentralAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.ArubaCentral;
    public override string DisplayName => "Aruba Central";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("api_base_url", "API-Adresse", "regionabhängig", false, true),
        new CredentialField("access_token", "Access-Token", null, true, true),
    };
}

/// Zyxel Nebula — Cloud-API.
public sealed class ZyxelNebulaAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.ZyxelNebula;
    public override string DisplayName => "Zyxel Nebula";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("api_token", "API-Token", null, true, true),
    };
}

/// Teltonika RMS — Cloud-API für Teltonika-Router.
public sealed class TeltonikaAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.Teltonika;
    public override string DisplayName => "Teltonika RMS";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("api_token", "API-Token", "aus RMS → User Settings → API Tokens", true, true),
    };
}

/// Generischer Syslog-Empfänger — der Rettungsanker. Für alles, was keine
/// eigene API hat oder deren API wir noch nicht gebaut haben. Die App startet
/// einen UDP-Listener auf einem wählbaren Port, der Benutzer trägt ihn in der
/// Firewall als Syslog-Ziel ein. Schlägt kein Honig, aber liefert Ereignisse.
public sealed class GenericSyslogAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.GenericSyslog;
    public override string DisplayName => "Generisch (Syslog)";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("listen_port", "Listen-Port", "Standard 514 (UDP)", false, true),
        new CredentialField("device_ip", "IP-Adresse des Geräts", "zum Zuordnen", false, true),
        new CredentialField("device_name", "Anzeigename", "frei wählbar", false, true),
    };
}
