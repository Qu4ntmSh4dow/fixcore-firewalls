namespace FixCore.Network;

/// Rechnet aus einer Liste Firewall-Ereignissen eine einfache Ampel aus. Die
/// Schwellen sind bewusst niedrig gewählt und über Options überschreibbar. Die
/// App zeigt nur das Ergebnis — der Benutzer sieht nie die Zahlen dahinter.
public static class SecurityPostureCalculator
{
    public static NetworkSnapshot Build(
        IReadOnlyList<NetworkDevice> devices,
        IReadOnlyList<FirewallEvent> events,
        TimeSpan window,
        DateTimeOffset nowUtc,
        PostureOptions? options = null)
    {
        options ??= PostureOptions.Default;

        var cutoff = nowUtc - window;
        var filtered = events.Where(e => e.TimestampUtc >= cutoff).ToArray();

        var blocked = filtered.Count(e =>
            e.Kind is FirewallEventKind.Blocked or FirewallEventKind.GeoFilter);

        var critical = filtered.Count(e =>
            e.VendorSeverity is FirewallEventSeverity.High or FirewallEventSeverity.Critical
            || e.Kind is FirewallEventKind.IntrusionPrevention or FirewallEventKind.AntiVirus);

        var byKind = filtered
            .GroupBy(e => e.Kind)
            .ToDictionary(g => g.Key, g => g.Count());

        var byCountry = filtered
            .Where(e => !string.IsNullOrWhiteSpace(e.CountryCode))
            .GroupBy(e => e.CountryCode!)
            .OrderByDescending(g => g.Count())
            .Take(5)
            .ToDictionary(g => g.Key, g => g.Count());

        var onlineDevices = devices.Count(d => d.IsOnline);

        var posture = ClassifyPosture(filtered.Length, critical, onlineDevices, devices.Count, options);

        return new NetworkSnapshot(
            GeneratedAtUtc: nowUtc,
            Window: window,
            Posture: posture,
            TotalEvents: filtered.Length,
            CriticalEvents: critical,
            BlockedConnections: blocked,
            DevicesOnline: onlineDevices,
            DevicesTotal: devices.Count,
            TopSourceCountries: byCountry,
            EventsByKind: byKind);
    }

    private static SecurityPosture ClassifyPosture(
        int total, int critical, int online, int totalDevices, PostureOptions opts)
    {
        if (totalDevices == 0) return SecurityPosture.Unknown;
        if (online == 0) return SecurityPosture.Unknown;

        if (critical >= opts.UnderFireCriticalThreshold ||
            total >= opts.UnderFireTotalThreshold)
            return SecurityPosture.UnderFire;

        if (critical >= opts.ElevatedCriticalThreshold ||
            total >= opts.ElevatedTotalThreshold)
            return SecurityPosture.Elevated;

        return SecurityPosture.Calm;
    }
}

public sealed record PostureOptions(
    int ElevatedTotalThreshold,
    int ElevatedCriticalThreshold,
    int UnderFireTotalThreshold,
    int UnderFireCriticalThreshold)
{
    public static readonly PostureOptions Default = new(
        ElevatedTotalThreshold: 50,
        ElevatedCriticalThreshold: 3,
        UnderFireTotalThreshold: 500,
        UnderFireCriticalThreshold: 20);
}
