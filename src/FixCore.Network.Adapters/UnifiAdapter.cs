namespace FixCore.Network.Adapters;

/// Ubiquiti UniFi — Controller-API. Benutzer braucht die Controller-URL
/// (self-hosted oder UniFi-OS), Benutzername und Passwort. Nach dem Login
/// liefert der Controller Devices und Alerts.
///
/// Hinweise für die Integration:
///   • Login: POST /api/login mit {username, password} (Classic), oder
///            POST /api/auth/login (UniFi OS). Cookie bleibt gültig.
///   • Devices: GET /api/s/{site}/stat/device
///   • Alerts: GET /api/s/{site}/stat/alarm
///   • Self-signed Zertifikate sind üblich — Benutzer kann "Zertifikat
///     akzeptieren" anklicken.
public sealed class UnifiAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.UbiquitiUniFi;
    public override string DisplayName => "Ubiquiti UniFi";

    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[]
    {
        new CredentialField("controller_url", "Controller-Adresse",
            "z. B. https://unifi.lokal:8443 oder https://unifi.beispiel.de",
            IsSecret: false, IsRequired: true),
        new CredentialField("username", "Benutzername", null, IsSecret: false, IsRequired: true),
        new CredentialField("password", "Passwort", null, IsSecret: true, IsRequired: true),
        new CredentialField("site", "Site-Kennung", "Standard ist 'default'",
            IsSecret: false, IsRequired: false),
        new CredentialField("accept_self_signed", "Selbstsigniertes Zertifikat akzeptieren",
            "true/false", IsSecret: false, IsRequired: false),
    };

    // Echte Umsetzung bleibt für den nächsten Schritt — der Dialog, das
    // Credential-Shape und der Device-Mapping-Code stehen schon.
    // Siehe docs/anbieter.md für den konkreten Request-Ablauf.
}
