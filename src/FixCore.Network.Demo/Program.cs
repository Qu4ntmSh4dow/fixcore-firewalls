using FixCore.Network;
using FixCore.Network.Adapters;

// CLI zum schnellen Testen des Spikes. Zwei Modi:
//   --list-vendors           Zeigt alle Hersteller und ihre Eingabefelder.
//   --demo                   Erzeugt synthetische Firewall-Ereignisse und
//                            rechnet daraus die Ampel aus.
//   --test <vendor> <key=val ...>   Ruft TestConnectionAsync live auf.

var reg = new FirewallAdapterRegistry();

if (args.Length == 0 || args.Contains("--help"))
{
    Console.WriteLine("FixCore Network Spike — Demo CLI");
    Console.WriteLine("  --list-vendors");
    Console.WriteLine("  --demo");
    Console.WriteLine("  --test <vendor> <feld=wert> ...");
    return 0;
}

if (args[0] == "--list-vendors")
{
    foreach (var a in reg.All)
    {
        Console.WriteLine($"{a.Vendor,-20} {a.DisplayName}");
        foreach (var f in a.CredentialFields)
        {
            var mark = f.IsRequired ? "*" : " ";
            var sec = f.IsSecret ? " [geheim]" : "";
            Console.WriteLine($"   {mark} {f.Key,-20} {f.DisplayName}{sec}");
        }
        Console.WriteLine();
    }
    return 0;
}

if (args[0] == "--demo")
{
    RunDemo();
    return 0;
}

if (args[0] == "--test" && args.Length >= 2)
{
    if (!Enum.TryParse<NetworkVendor>(args[1], ignoreCase: true, out var vendor))
    {
        Console.WriteLine($"Unbekannter Hersteller: {args[1]}");
        return 2;
    }
    var adapter = reg.Get(vendor);
    if (adapter is null) { Console.WriteLine("Kein Adapter."); return 2; }

    var creds = args.Skip(2)
        .Select(a => a.Split('=', 2))
        .Where(p => p.Length == 2)
        .ToDictionary(p => p[0], p => p[1]);

    var result = await adapter.TestConnectionAsync(creds);
    Console.WriteLine(result.Success ? "✓ " + result.Message : "✗ " + result.Message);
    return result.Success ? 0 : 1;
}

Console.WriteLine("Argument nicht erkannt. --help für Hilfe.");
return 2;

static void RunDemo()
{
    var now = DateTimeOffset.UtcNow;
    var rnd = new Random(42);

    var berlin = new NetworkSite("site-1", "Praxis Berlin", "Beispielstraße 1");
    var muenchen = new NetworkSite("site-2", "Praxis München", "Musterweg 7");

    var devices = new[]
    {
        new NetworkDevice("mx-1", berlin.Id, NetworkVendor.CiscoMeraki, NetworkDeviceKind.Firewall,
            "MX67", "17.10", "Q2XX-1234-5678", "Praxis Berlin — Firewall", true, now),
        new NetworkDevice("mr-1", berlin.Id, NetworkVendor.CiscoMeraki, NetworkDeviceKind.AccessPoint,
            "MR33", "29.7", "Q2XX-AAAA-BBBB", "Wartezimmer-WLAN", true, now),
        new NetworkDevice("fg-1", muenchen.Id, NetworkVendor.FortinetFortiGate, NetworkDeviceKind.Firewall,
            "FortiGate 40F", "7.4.3", "FG40F-ABC-9988", "Praxis München — Firewall", true, now),
        new NetworkDevice("ap-mu-1", muenchen.Id, NetworkVendor.UbiquitiUniFi, NetworkDeviceKind.AccessPoint,
            "U6-Pro", "6.5.59", "F4:92:BF-DE-AD-01", "Empfang-WLAN", true, now),
    };

    RunSite(berlin, devices.Where(d => d.SiteId == berlin.Id).ToArray(), now, rnd,
        baselineBlocks: 40, ipsHits: 5);
    Console.WriteLine();
    RunSite(muenchen, devices.Where(d => d.SiteId == muenchen.Id).ToArray(), now, rnd,
        baselineBlocks: 22, ipsHits: 1);
}

static void RunSite(NetworkSite site, IReadOnlyList<NetworkDevice> devices,
    DateTimeOffset now, Random rnd, int baselineBlocks, int ipsHits)
{
    var firewall = devices.First(d => d.Kind == NetworkDeviceKind.Firewall);
    var events = new List<FirewallEvent>();

    for (var i = 0; i < baselineBlocks; i++)
        events.Add(new FirewallEvent(
            Id: $"{site.Id}-evt-{i}",
            DeviceId: firewall.Id,
            TimestampUtc: now.AddMinutes(-rnd.Next(1, 360)),
            Kind: FirewallEventKind.Blocked,
            VendorSeverity: FirewallEventSeverity.Low,
            SourceIp: $"185.{rnd.Next(0, 255)}.{rnd.Next(0, 255)}.{rnd.Next(0, 255)}",
            DestinationIp: "192.168.1.10", DestinationPort: 445,
            Protocol: "tcp", Rule: "default-deny", Signature: null,
            CountryCode: new[] { "RU", "CN", "US", "BR" }[rnd.Next(4)],
            RawMessage: "flow_blocked"));

    for (var i = 0; i < ipsHits; i++)
        events.Add(new FirewallEvent(
            Id: $"{site.Id}-ips-{i}",
            DeviceId: firewall.Id,
            TimestampUtc: now.AddMinutes(-rnd.Next(1, 60)),
            Kind: FirewallEventKind.IntrusionPrevention,
            VendorSeverity: FirewallEventSeverity.High,
            SourceIp: "203.0.113.42", DestinationIp: "192.168.1.5", DestinationPort: 3389,
            Protocol: "tcp", Rule: "snort-12345", Signature: "ET SCAN Possible NMAP OS Scan",
            CountryCode: "RU",
            RawMessage: "ids_alerted"));

    var snapshot = SecurityPostureCalculator.Build(devices, events, TimeSpan.FromHours(24), now);

    Console.WriteLine($"Standort:  {site.Name}");
    Console.WriteLine($"Zeitraum:  letzte {snapshot.Window.TotalHours} Stunden");
    Console.WriteLine($"Ampel:     {Label(snapshot.Posture)}");
    Console.WriteLine($"Geräte:    {snapshot.DevicesOnline}/{snapshot.DevicesTotal} online");
    Console.WriteLine($"Ereignisse insgesamt: {snapshot.TotalEvents}");
    Console.WriteLine($"  davon geblockt:     {snapshot.BlockedConnections}");
    Console.WriteLine($"  davon kritisch:     {snapshot.CriticalEvents}");
    if (snapshot.TopSourceCountries.Count > 0)
        Console.WriteLine("Top-Herkunftsländer: " +
            string.Join(", ", snapshot.TopSourceCountries.Select(kv => $"{kv.Key} ({kv.Value})")));
}

static string Label(SecurityPosture p) => p switch
{
    SecurityPosture.Calm => "🟢 Lage ruhig",
    SecurityPosture.Elevated => "🟡 Lage erhöht",
    SecurityPosture.UnderFire => "🔴 Unter Beschuss",
    _ => "⚪ Unbekannt",
};
