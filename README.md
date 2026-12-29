# FixCore Network — der ruhige Blick aufs Netz

Ein Prototyp, der Firewalls und Access Points mit FixCore verbindet. Egal von welchem Hersteller: der Nutzer drückt einen Knopf, wählt die Marke aus, gibt die Zugangsdaten ein, benennt den Standort — und FixCore liest ab da mit.

## Was der Nutzer sieht

Oben im Dashboard eine Ampel pro Standort:

- 🟢 **Lage ruhig** — alles im Rahmen. So sieht ein normaler Tag aus.
- 🟡 **Lage erhöht** — ein paar Angriffsversuche mehr als sonst, aber die Firewall hält.
- 🔴 **Unter Beschuss** — es kommt gerade richtig was rein. FixCore schickt eine Push-Nachricht aufs Handy.

Darunter drei einfache Kacheln:

- **Geblockt heute** — wie viele Verbindungen die Firewall abgewiesen hat.
- **Top-Herkunft** — aus welchen Ländern die meisten Versuche kamen.
- **Geräte online** — welche Geräte gerade erreichbar sind.

Keine Logs, keine Fachbegriffe, keine kryptischen Codes. Wer mehr wissen will, klickt rein — aber muss nicht.

## Warum das wichtig ist

Eine Arztpraxis, ein Anwaltsbüro oder ein kleiner Mittelständler hat selten jemand im Haus, der Firewall-Logs lesen kann. Dann liegt die Firewall da und tut ihre Arbeit — niemand merkt, wenn sie plötzlich dreimal so viel wegräumen muss wie normal. Genau das ist aber oft das erste Zeichen, dass etwas nicht stimmt.

FixCore übersetzt das Firewall-Gemurmel in eine Ampel, die jeder versteht.

## Welche Hersteller gehen

Von Anfang an auf dem Reißbrett: **21 Hersteller und Systeme**. Jeder bekommt einen eigenen kleinen Übersetzer (Adapter). Neue Hersteller sind Fleißarbeit, kein Umbau.

| # | Hersteller | Zugang | Status |
| --- | --- | --- | --- |
| 1 | Cisco Meraki | Cloud-API | ✓ Verbindung + Geräte + Ereignisse |
| 2 | Ubiquiti UniFi | lokal / Cloud | Dialog steht, API folgt |
| 3 | Cisco ASA | ASDM/REST | Dialog steht, API folgt |
| 4 | Cisco Firepower | FMC-REST | Dialog steht, API folgt |
| 5 | Fortinet FortiGate | FortiOS-API | Dialog steht, API folgt |
| 6 | Palo Alto PAN-OS | XML-API | Dialog steht, API folgt |
| 7 | Sophos Central | Central-API | Dialog steht, API folgt |
| 8 | Sophos XG | XG-REST | Dialog steht, API folgt |
| 9 | pfSense | FauxAPI / REST | Dialog steht, API folgt |
| 10 | OPNsense | REST | Dialog steht, API folgt |
| 11 | WatchGuard | Fireware-API | Dialog steht, API folgt |
| 12 | SonicWall | SonicOS-API | Dialog steht, API folgt |
| 13 | Check Point | Management-API | Dialog steht, API folgt |
| 14 | Juniper SRX | NETCONF | Dialog steht, API folgt |
| 15 | MikroTik RouterOS | RouterOS-API | Dialog steht, API folgt |
| 16 | TP-Link Omada | Omada-Controller | Dialog steht, API folgt |
| 17 | Aruba Instant On | Instant-On-API | Dialog steht, API folgt |
| 18 | Aruba Central | Central-API | Dialog steht, API folgt |
| 19 | Zyxel Nebula | Nebula-API | Dialog steht, API folgt |
| 20 | Teltonika RMS | RMS-API | Dialog steht, API folgt |
| 21 | Generic Syslog | RFC 5424 | Rettungsanker für alles ohne eigene API |

Reihenfolge der Umsetzung: Meraki ist fertig, UniFi ist der nächste, danach ASA, Fortinet und Palo Alto, dann der Rest nach dem, was in der Realität am meisten gebraucht wird.

Reihenfolge der Umsetzung: Meraki ist fertig, UniFi ist der nächste, danach ASA, Fortinet und Palo Alto, dann der Rest nach dem, was in der Realität am meisten gebraucht wird.

## Wie das in FixCore reinpasst

Dieser Prototyp spiegelt die Typen aus `FixCore.Core` (Signaturen bleiben gleich, Kopien werden beim Einbauen gegen die echten getauscht). Die Gerätetypen, die Ampel und die Ereignisse sprechen dieselbe Sprache wie der Rest der App:

- Ein **Firewall-Ereignis** wandert durch dieselbe Verhaltens-Analyse wie ein Temperatur-Wert. "Dreimal so viele Blocks wie sonst" ist die gleiche Frage wie "GPU heute heißer als sonst".
- Ein **Standort** ist einfach eine Gruppe von Geräten mit gemeinsamer Ampel.
- Die **Zugangsdaten** werden unter Windows mit Bordmitteln (DPAPI) verschlüsselt gespeichert. Nie im Klartext, nie in der Cloud.

## Kleiner Test für dich zuhause

```powershell
dotnet build .\FixCore.Network.Spike.sln -c Release
dotnet test .\FixCore.Network.Spike.sln -c Release --no-build
```

Und die Demo:

```powershell
dotnet run --project .\src\FixCore.Network.Demo -- --list-vendors
dotnet run --project .\src\FixCore.Network.Demo -- --demo
```

Die Demo erzeugt Beispiel-Ereignisse und zeigt, wie aus dem Strom "40 geblockte Verbindungen + 5 IPS-Treffer in der letzten Stunde" die Ampel wird.

Seit Version 0.3 zeigt `--demo` **zwei Standorte** (Berlin + München) nebeneinander — der Mehrstandort-Fall wird so gleich beim ersten Lauf sichtbar.

## Mehrstandort — ein Nutzer, mehrere Praxen

Wer zwei Standorte betreut (zweite Praxis, Filiale), bekommt pro Standort eine eigene Ampel. Die Geräte sind an einem `NetworkSite` aufgehängt, der Berechnungs-Kern (`SecurityPostureCalculator`) arbeitet pro Standort unabhängig — niemand muss Ereignisse aus Berlin mit denen aus München vergleichen. Die App listet die Standorte darunter auf und meldet pauschal "Netzwerk ruhig / etwas auf / Alarm an Standort X".

## Für Entwickler

### Projekte

- `FixCore.Network` — Kern-Typen (`NetworkDevice`, `FirewallEvent`, `NetworkSnapshot`), Interfaces (`IFirewallAdapter`, `IFirewallAdapterRegistry`), `SecurityPostureCalculator`. Keine externen Abhängigkeiten.
- `FixCore.Network.Adapters` — Adapter pro Hersteller. `MerakiAdapter` ist die Referenz-Implementierung.
- `FixCore.Network.Demo` — CLI zum Testen (Verbindung, Geräte, Events, Snapshot).
- `FixCore.Network.Tests` — xUnit.

### Adapter-Muster

Jeder neue Hersteller erbt von `AdapterBase` und überschreibt drei Methoden:

```csharp
public sealed class MyVendorAdapter : AdapterBase
{
    public override NetworkVendor Vendor => NetworkVendor.MyVendor;
    public override string DisplayName => "My Vendor";
    public override IReadOnlyList<CredentialField> CredentialFields { get; } = new[] { ... };

    public override Task<ConnectResult> TestConnectionAsync(...) { ... }
    public override Task<IReadOnlyList<NetworkDevice>> ListDevicesAsync(...) { ... }
    public override Task<IReadOnlyList<FirewallEvent>> FetchEventsAsync(...) { ... }
}
```

Dann eine Zeile in `FirewallAdapterRegistry` dazu — fertig. Der Add-Dialog in FixCore rendert die `CredentialField`-Liste automatisch.

### Ampel-Berechnung

`SecurityPostureCalculator` zählt in einem Zeitfenster blockierte Verbindungen und kritische Treffer und vergleicht mit Schwellen aus `PostureOptions` (überschreibbar). Standardwerte sind bewusst niedrig, damit auch kleine Umgebungen schnell "gelb" sehen.

### Verzahnung mit `fixcore-spike-finding-engine`

Das Interface `INetworkFindingEngine.Analyze` ist der Haken: Firewall-Ereignisse werden in dieselbe statistische Analyse geschoben wie Sensor-Zeitreihen (Median + MAD, robuste Z-Scores, Autokorrelation für Rhythmus). Die Implementierung lebt im anderen Spike.

### Sicherheit — Credential-Handling

- **DPAPI (CurrentUser)** verschlüsselt alle Geheimnisse (API-Keys, Passwörter) gegen das Windows-Konto. Ein zweiter Nutzer am selben Rechner, oder ein kopiertes Profil, bekommt den Klartext nie zu sehen.
- **Kein Klartext in Logs**, in den Snapshots oder im Cloud-Sync. Vor dem Senden werden Secret-Felder geschwärzt (`CredentialField.IsSecret`).
- **Selbstsignierte Zertifikate** werden abgefragt, nicht ungefragt akzeptiert.
- **API-Keys nur lesend**, wo der Hersteller das trennt (Meraki Read-only, Sophos Central Monitor-Role).
- **Rotation**: ein neuer API-Key ersetzt den alten atomar — kein Zwischenzustand, in dem beide gleichzeitig gültig sind.
- Spätere Option: Hardware-TPM-Binding, wenn der Rechner ein TPM 2.0 hat.

## Noch nicht drin, bewusst

- **Kein Senden, Blocken oder Konfig-Ändern.** Dieser Prototyp liest nur. Später aktiv steuern ist eine eigene Entscheidung.
- **Keine lokale Datenbank.** Die Ereignis-Persistenz übernimmt FixCore selbst (SQLite im `%LocalAppData%`).
- **Keine UI.** Das ist Spike-Code, die WPF-Oberfläche entsteht beim Einbau in FixCore.

## Lizenz und Repo

Privater Spike, keine Veröffentlichung. Code wird beim Einbau in FixCore unter `src/FixCore.Network/` übernommen.
