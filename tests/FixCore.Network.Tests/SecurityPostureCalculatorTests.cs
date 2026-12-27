using FixCore.Network;
using Xunit;

namespace FixCore.Network.Tests;

public class SecurityPostureCalculatorTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 27, 12, 0, 0, TimeSpan.Zero);

    private static NetworkDevice Online(string id) => new(
        id, "site-1", NetworkVendor.CiscoMeraki, NetworkDeviceKind.Firewall,
        "MX67", "17.10", $"serial-{id}", id, true, Now);

    private static FirewallEvent E(FirewallEventKind k, FirewallEventSeverity sev, int minutesAgo = 5,
        string? country = null)
        => new($"evt-{Guid.NewGuid()}", "dev", Now.AddMinutes(-minutesAgo), k, sev,
            null, null, null, null, null, null, country, "");

    [Fact]
    public void NoDevices_meansUnknown()
    {
        var snap = SecurityPostureCalculator.Build(
            Array.Empty<NetworkDevice>(), Array.Empty<FirewallEvent>(),
            TimeSpan.FromHours(1), Now);
        Assert.Equal(SecurityPosture.Unknown, snap.Posture);
    }

    [Fact]
    public void CalmByDefault()
    {
        var snap = SecurityPostureCalculator.Build(
            new[] { Online("d1") }, new[] { E(FirewallEventKind.Blocked, FirewallEventSeverity.Low) },
            TimeSpan.FromHours(1), Now);
        Assert.Equal(SecurityPosture.Calm, snap.Posture);
    }

    [Fact]
    public void ThreeIpsHitsRaiseElevated()
    {
        var events = Enumerable.Range(0, 3)
            .Select(_ => E(FirewallEventKind.IntrusionPrevention, FirewallEventSeverity.High))
            .ToArray();
        var snap = SecurityPostureCalculator.Build(new[] { Online("d1") }, events,
            TimeSpan.FromHours(1), Now);
        Assert.Equal(SecurityPosture.Elevated, snap.Posture);
    }

    [Fact]
    public void ManyCriticalRaisesUnderFire()
    {
        var events = Enumerable.Range(0, 25)
            .Select(_ => E(FirewallEventKind.IntrusionPrevention, FirewallEventSeverity.Critical))
            .ToArray();
        var snap = SecurityPostureCalculator.Build(new[] { Online("d1") }, events,
            TimeSpan.FromHours(1), Now);
        Assert.Equal(SecurityPosture.UnderFire, snap.Posture);
    }

    [Fact]
    public void OnlyEventsInsideWindowCount()
    {
        var events = new[]
        {
            E(FirewallEventKind.IntrusionPrevention, FirewallEventSeverity.Critical, minutesAgo: 5),
            E(FirewallEventKind.IntrusionPrevention, FirewallEventSeverity.Critical, minutesAgo: 120),
        };
        var snap = SecurityPostureCalculator.Build(new[] { Online("d1") }, events,
            TimeSpan.FromMinutes(30), Now);
        Assert.Equal(1, snap.CriticalEvents);
    }

    [Fact]
    public void TopCountriesAreSorted()
    {
        var events = new[]
        {
            E(FirewallEventKind.Blocked, FirewallEventSeverity.Low, country: "RU"),
            E(FirewallEventKind.Blocked, FirewallEventSeverity.Low, country: "RU"),
            E(FirewallEventKind.Blocked, FirewallEventSeverity.Low, country: "CN"),
        };
        var snap = SecurityPostureCalculator.Build(new[] { Online("d1") }, events,
            TimeSpan.FromHours(1), Now);
        Assert.Equal(2, snap.TopSourceCountries["RU"]);
        Assert.Equal(1, snap.TopSourceCountries["CN"]);
    }
}
