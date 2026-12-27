# Einbau in FixCore

Wenn Marco grünes Licht gibt, wandert der Spike in diese Ecken der App:

## Zielstruktur im Hauptrepo

```
src/
├── FixCore.Core/                   (bestehend — hier liegt IncidentSeverity usw.)
├── FixCore.Network/                ← aus diesem Spike
├── FixCore.Network.Adapters/       ← aus diesem Spike
├── FixCore.App/                    (bestehend — WPF)
│   └── Views/Network/              ← neu: Add-Dialog, Dashboard-Seite
├── FixCore.Cloud.Api/              (bestehend)
│   └── Controllers/NetworkController.cs  ← neu
```

## Was beim Einbau wegfällt

- `NetworkModels.cs` — die darin gespiegelten Enums (`IncidentSeverity`) werden gelöscht und gegen `FixCore.Core.IncidentSeverity` ersetzt. Die Signaturen bleiben identisch.

## Was beim Einbau dazukommt

1. **Datenbank-Tabellen** (SQLite):
   - `NetworkSites` (Id, Name, Address)
   - `NetworkDevices` (Id, SiteId, Vendor, Kind, Model, Firmware, VendorDeviceId, DisplayName, IsOnline, LastSeenUtc)
   - `FirewallEvents` (Id, DeviceId, TimestampUtc, Kind, VendorSeverity, SourceIp, DestinationIp, DestinationPort, Protocol, Rule, Signature, CountryCode, RawMessage)
   - `NetworkCredentials` (Id, Vendor, EncryptedBlob) — DPAPI, CurrentUser-Scope
2. **Hintergrundaufgabe**: `NetworkPoller` — alle 1–5 Minuten pro Gerät `FetchEventsAsync` aufrufen, Ereignisse in DB schreiben, `SecurityPostureCalculator` triggern.
3. **ntfy-Push** auf "UnderFire".
4. **WPF-Seite** `NetworkDashboardView`:
   - Oben: Ampel pro Standort.
   - Mitte: Kacheln (Geblockt heute, Top-Herkunft, Geräte online).
   - Rechts: `[+ Hinzufügen]`-Button → `AddFirewallDialog` (Hersteller-Combo, dynamische Felder aus `CredentialFields`).

## Was beim Einbau geprüft gehört

- Zugangsdaten: DPAPI reicht für Single-User-Setup; Flotten-Management braucht KMS/HSM — später.
- Datenvolumen: Firewall-Ereignisse können schnell sehr viele werden. Vor Produktion: Retention-Policy (30 Tage Rohdaten, danach nur Aggregate).
- Lizenzen: Meraki-API ist im Lizenzumfang; Palo Alto braucht "Panorama" für zentrale Abfrage; Fortinet braucht keinen Extra-Key.

## Teststrategie beim Einbau

1. Meraki Dev-API-Key (Sandbox-Org) als Erstes.
2. Marco oder ich stellen eine UniFi-Testumgebung bereit.
3. Pro weiterem Hersteller: ein Testgerät oder eine Demo-Organisation.
