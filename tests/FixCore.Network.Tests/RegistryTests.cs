using FixCore.Network;
using FixCore.Network.Adapters;
using Xunit;

namespace FixCore.Network.Tests;

public class RegistryTests
{
    [Fact]
    public void RegistryExposesEveryVendor()
    {
        var reg = new FirewallAdapterRegistry();
        var vendorsInEnum = Enum.GetValues<NetworkVendor>();
        foreach (var v in vendorsInEnum)
            Assert.NotNull(reg.Get(v));
    }

    [Fact]
    public void EveryAdapterHasAtLeastOneRequiredField()
    {
        var reg = new FirewallAdapterRegistry();
        foreach (var a in reg.All)
            Assert.Contains(a.CredentialFields, f => f.IsRequired);
    }

    [Fact]
    public void MerakiNeedsApiKey()
    {
        var reg = new FirewallAdapterRegistry();
        var m = reg.Get(NetworkVendor.CiscoMeraki)!;
        Assert.Contains(m.CredentialFields, f => f.Key == "api_key" && f.IsSecret && f.IsRequired);
    }
}
