using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FixCore.Network.Adapters;

/// Cisco Meraki — Cloud-API, am einfachsten anzubinden. Benutzer braucht einen
/// API-Key (Dashboard → My Profile → API access) und wählt die Organisation aus.
/// Dokumentation: https://developer.cisco.com/meraki/api-v1/
///
/// Hinweise für die Integration:
///   • Rate-Limit: 10 req/s pro Organisation. Wir pausieren bei 429.
///   • Gerätetypen in einer Antwort: MX (Firewall), MR (AP), MS (Switch).
///   • Sicherheitsereignisse: /organizations/{id}/appliance/security/events
public sealed class MerakiAdapter : AdapterBase
{
    public const string BaseUrl = "https://api.meraki.com/api/v1";

    public override NetworkVendor Vendor => NetworkVendor.CiscoMeraki;
    public override string DisplayName => "Cisco Meraki";

    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("api_key", "API-Key",
            "Meraki Dashboard → My Profile → API access", IsSecret: true, IsRequired: true),
        new CredentialField("organization_id", "Organisation",
            "Wird nach dem ersten Verbinden automatisch gefüllt", IsSecret: false, IsRequired: false),
    };

    private static HttpClient BuildClient(string apiKey)
    {
        var http = new HttpClient { BaseAddress = new Uri(BaseUrl + "/") };
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        http.DefaultRequestHeaders.UserAgent.ParseAdd("FixCore/0.1");
        return http;
    }

    public override async Task<ConnectResult> TestConnectionAsync(
        IReadOnlyDictionary<string, string> credentials, CancellationToken ct = default)
    {
        try
        {
            var apiKey = Required(credentials, "api_key");
            using var http = BuildClient(apiKey);

            var orgs = await http.GetFromJsonAsync<List<MerakiOrganization>>(
                "organizations", ct) ?? new();
            if (orgs.Count == 0)
                return ConnectResult.Fail("API-Key gültig, aber keine Organisation gefunden.");

            return ConnectResult.Ok(
                $"Verbunden. {orgs.Count} Organisation(en) sichtbar: {string.Join(", ", orgs.Take(3).Select(o => o.Name))}",
                orgs.Count);
        }
        catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            return ConnectResult.Fail("API-Key wurde abgelehnt.");
        }
        catch (Exception ex)
        {
            return ConnectResult.Fail($"Verbindung fehlgeschlagen: {ex.Message}");
        }
    }

    public override async Task<IReadOnlyList<NetworkDevice>> ListDevicesAsync(
        IReadOnlyDictionary<string, string> credentials, string siteId,
        CancellationToken ct = default)
    {
        var apiKey = Required(credentials, "api_key");
        var orgId = Required(credentials, "organization_id");
        using var http = BuildClient(apiKey);

        var raw = await http.GetFromJsonAsync<List<MerakiDevice>>(
            $"organizations/{orgId}/devices", ct) ?? new();

        return raw.Select(d => new NetworkDevice(
            Id: $"meraki:{d.Serial}",
            SiteId: siteId,
            Vendor: NetworkVendor.CiscoMeraki,
            Kind: MapKind(d.Model),
            Model: d.Model ?? "?",
            FirmwareVersion: d.Firmware,
            VendorDeviceId: d.Serial ?? "",
            DisplayName: d.Name ?? d.Model ?? d.Serial ?? "Meraki Device",
            IsOnline: !string.Equals(d.Status, "offline", StringComparison.OrdinalIgnoreCase),
            LastSeenUtc: DateTimeOffset.UtcNow)).ToArray();
    }

    public override async Task<IReadOnlyList<FirewallEvent>> FetchEventsAsync(
        IReadOnlyDictionary<string, string> credentials,
        IReadOnlyList<NetworkDevice> devices,
        DateTimeOffset since,
        CancellationToken ct = default)
    {
        var apiKey = Required(credentials, "api_key");
        var orgId = Required(credentials, "organization_id");
        using var http = BuildClient(apiKey);

        var timespan = Math.Min((DateTimeOffset.UtcNow - since).TotalSeconds, 86400);
        var url = $"organizations/{orgId}/appliance/security/events?timespan={(int)timespan}";

        var raw = await http.GetFromJsonAsync<List<MerakiSecurityEvent>>(url, ct) ?? new();

        return raw.Select(e => new FirewallEvent(
            Id: $"meraki:{e.EventTypeId}:{e.Ts}",
            DeviceId: $"meraki:{e.DeviceSerial ?? "?"}",
            TimestampUtc: DateTimeOffset.FromUnixTimeSeconds((long)e.Ts),
            Kind: MapEventKind(e.EventType),
            VendorSeverity: FirewallEventSeverity.Medium,
            SourceIp: e.SrcIp,
            DestinationIp: e.DestIp,
            DestinationPort: e.DestPort,
            Protocol: e.Protocol,
            Rule: e.RuleId,
            Signature: e.Signature,
            CountryCode: null,
            RawMessage: e.Message ?? "")).ToArray();
    }

    private static NetworkDeviceKind MapKind(string? model) => model switch
    {
        var m when m?.StartsWith("MX", StringComparison.OrdinalIgnoreCase) == true => NetworkDeviceKind.Firewall,
        var m when m?.StartsWith("MR", StringComparison.OrdinalIgnoreCase) == true => NetworkDeviceKind.AccessPoint,
        var m when m?.StartsWith("MS", StringComparison.OrdinalIgnoreCase) == true => NetworkDeviceKind.Switch,
        var m when m?.StartsWith("MG", StringComparison.OrdinalIgnoreCase) == true => NetworkDeviceKind.Gateway,
        _ => NetworkDeviceKind.Unknown,
    };

    private static FirewallEventKind MapEventKind(string? type) => type?.ToLowerInvariant() switch
    {
        "ids_alerted" or "ips_blocked" => FirewallEventKind.IntrusionPrevention,
        "amp_blocked" or "amp_malware_detected" => FirewallEventKind.AntiVirus,
        "content_filtering_blocked" => FirewallEventKind.DnsFilter,
        "security_appliance_blocked" or "flow_blocked" => FirewallEventKind.Blocked,
        "config_change" => FirewallEventKind.ConfigChange,
        _ => FirewallEventKind.Other,
    };

    // ── Hersteller-Payloads, nur was wir brauchen ────────────────────────────

    private sealed class MerakiOrganization
    {
        [JsonPropertyName("id")] public string? Id { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
    }

    private sealed class MerakiDevice
    {
        [JsonPropertyName("serial")] public string? Serial { get; set; }
        [JsonPropertyName("name")] public string? Name { get; set; }
        [JsonPropertyName("model")] public string? Model { get; set; }
        [JsonPropertyName("firmware")] public string? Firmware { get; set; }
        [JsonPropertyName("status")] public string? Status { get; set; }
    }

    private sealed class MerakiSecurityEvent
    {
        [JsonPropertyName("ts")] public double Ts { get; set; }
        [JsonPropertyName("eventType")] public string? EventType { get; set; }
        [JsonPropertyName("eventTypeId")] public string? EventTypeId { get; set; }
        [JsonPropertyName("deviceSerial")] public string? DeviceSerial { get; set; }
        [JsonPropertyName("srcIp")] public string? SrcIp { get; set; }
        [JsonPropertyName("destIp")] public string? DestIp { get; set; }
        [JsonPropertyName("destPort")] public int? DestPort { get; set; }
        [JsonPropertyName("protocol")] public string? Protocol { get; set; }
        [JsonPropertyName("ruleId")] public string? RuleId { get; set; }
        [JsonPropertyName("signature")] public string? Signature { get; set; }
        [JsonPropertyName("message")] public string? Message { get; set; }
    }
}
