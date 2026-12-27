namespace FixCore.Network.Adapters;

/// Zentrale Liste aller gebauten Adapter. Beim Einbinden in FixCore registriert
/// die App diese Klasse einmal und bekommt automatisch alle Hersteller im
/// Add-Dialog angezeigt.
public sealed class FirewallAdapterRegistry : IFirewallAdapterRegistry
{
    private readonly Dictionary<NetworkVendor, IFirewallAdapter> _byVendor;

    public FirewallAdapterRegistry()
    {
        var adapters = new IFirewallAdapter[]
        {
            new MerakiAdapter(),
            new UnifiAdapter(),
            new CiscoAsaAdapter(),
            new CiscoFirepowerAdapter(),
            new FortinetAdapter(),
            new PaloAltoAdapter(),
            new SophosCentralAdapter(),
            new SophosXgAdapter(),
            new PfSenseAdapter(),
            new OpnSenseAdapter(),
            new WatchGuardAdapter(),
            new SonicWallAdapter(),
            new CheckPointAdapter(),
            new JuniperSrxAdapter(),
            new MikrotikAdapter(),
            new TpLinkOmadaAdapter(),
            new ArubaInstantOnAdapter(),
            new ArubaCentralAdapter(),
            new ZyxelNebulaAdapter(),
            new TeltonikaAdapter(),
            new GenericSyslogAdapter(),
        };

        _byVendor = adapters.ToDictionary(a => a.Vendor);
        All = adapters;
    }

    public IReadOnlyList<IFirewallAdapter> All { get; }

    public IFirewallAdapter? Get(NetworkVendor vendor) =>
        _byVendor.TryGetValue(vendor, out var a) ? a : null;
}
