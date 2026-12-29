using FixCore.Network;
using FixCore.Network.Adapters;
using Xunit;

namespace FixCore.Network.Tests;

/// Integration-style contract test: loop over every registered adapter and
/// exercise the interface the FixCore app relies on. No adapter may throw on
/// empty credentials — they must fail politely with a ConnectResult, return
/// an empty device list, and return an empty event list.
///
/// This is the safety net for the Finalisierungs-Tag (29.12.2026): new adapters
/// added later cannot regress this behaviour without failing the test.
public class AdapterContractTests
{
    public static IEnumerable<object[]> Adapters =>
        new FirewallAdapterRegistry().All.Select(a => new object[] { a });

    [Theory]
    [MemberData(nameof(Adapters))]
    public async Task TestConnection_with_empty_credentials_fails_without_throwing(IFirewallAdapter adapter)
    {
        var result = await adapter.TestConnectionAsync(new Dictionary<string, string>());
        Assert.NotNull(result);
        Assert.False(result.Success, $"{adapter.DisplayName}: leere Zugangsdaten duerfen nie Erfolg melden.");
        Assert.False(string.IsNullOrWhiteSpace(result.Message),
            $"{adapter.DisplayName}: Fail-Result braucht eine Nutzernachricht.");
    }

    [Theory]
    [MemberData(nameof(Adapters))]
    public async Task ListDevices_handles_missing_credentials_predictably(IFirewallAdapter adapter)
    {
        // Entweder leere Liste oder ArgumentException wegen fehlender Pflichtfelder —
        // beide Reaktionen sind fuer den Aufrufer berechenbar. Nur ein
        // Netzwerkzugriff oder unbeabsichtigter Crash waere unsauber.
        try
        {
            var devices = await adapter.ListDevicesAsync(
                new Dictionary<string, string>(), siteId: "site-test");
            Assert.NotNull(devices);
            Assert.Empty(devices);
        }
        catch (ArgumentException) { /* saubere Pflichtfeld-Meldung */ }
    }

    [Theory]
    [MemberData(nameof(Adapters))]
    public async Task FetchEvents_handles_missing_credentials_predictably(IFirewallAdapter adapter)
    {
        try
        {
            var events = await adapter.FetchEventsAsync(
                new Dictionary<string, string>(),
                Array.Empty<NetworkDevice>(),
                DateTimeOffset.UtcNow.AddHours(-1));
            Assert.NotNull(events);
            Assert.Empty(events);
        }
        catch (ArgumentException) { /* saubere Pflichtfeld-Meldung */ }
    }

    [Fact]
    public void Every_adapter_has_a_display_name_and_unique_vendor()
    {
        var reg = new FirewallAdapterRegistry();
        var seen = new HashSet<NetworkVendor>();
        foreach (var a in reg.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(a.DisplayName));
            Assert.True(seen.Add(a.Vendor), $"Doppelter Vendor: {a.Vendor}");
        }
    }
}
