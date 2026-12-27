# Hersteller-Anbindung — Notizen pro Marke

Kurze Spickzettel für die echte API-Anbindung, in der Reihenfolge der Priorität.

## 1. Cisco Meraki (fertig)

- Basis: `https://api.meraki.com/api/v1`
- Auth: `Authorization: Bearer <api_key>`
- Rate-Limit: 10 req/s pro Organisation.
- Interessante Endpunkte:
  - `GET /organizations` — Orgs
  - `GET /organizations/{id}/devices` — alle Geräte (MX/MR/MS)
  - `GET /organizations/{id}/appliance/security/events?timespan=...` — IPS/AMP/Content-Filter-Ereignisse
- Doku: https://developer.cisco.com/meraki/api-v1/

## 2. Ubiquiti UniFi (nächster Schritt)

- Login:
  - Self-hosted Controller: `POST /api/login` mit `{username, password}` → Cookie
  - UniFi OS: `POST /api/auth/login` → `TOKEN` Header
- Devices: `GET /api/s/{site}/stat/device`
- Alarms: `GET /api/s/{site}/stat/alarm`
- Oft selbstsigniertes Zertifikat → `HttpClientHandler.ServerCertificateCustomValidationCallback` nur, wenn der Nutzer zustimmt.

## 3. Cisco ASA / Firepower

- ASA REST-API: `/api/tokenservices` für Login, `/api/monitoring/*` für Live-Daten.
- FTD über FMC: OAuth, `/api/fmc_config/v1/domain/{id}/policy/accesspolicies/...`.

## 4. Fortinet FortiGate

- Preferred: API-Token (`?access_token=...`) aus `config system api-user`.
- Alternativ: POST `/logincheck` mit Benutzer+Passwort → Session-Cookie.
- Interessant: `/api/v2/log/memory/fortiguard/...` (UTM-Events), `/api/v2/monitor/system/status`.

## 5. Palo Alto PAN-OS

- Erst Key holen: `GET /api/?type=keygen&user=...&password=...` → XML mit `<key>`.
- Danach: `GET /api/?type=op&cmd=...&key=...` (XML-API) oder REST unter `/restapi/v10.1/`.

## 6. Sophos Central

- OAuth 2.0: `POST https://id.sophos.com/api/v2/oauth2/token` mit Client-ID + Secret.
- Danach: `GET https://api.central.sophos.com/alerts/v1/alerts`.

## 7. Sophos XG

- Lokale XML-API: `POST /webconsole/APIController` mit XML-Body.

## 8. pfSense / OPNsense

- pfSense FauxAPI oder REST-API-Package: HMAC-Signatur mit API-Key + Secret.
- OPNsense: `GET /api/firewall/...` mit `(api_key, api_secret)` Basic-Auth.

## 9. WatchGuard / SonicWall / Check Point

- WatchGuard Cloud oder lokale Fireware-API.
- SonicWall SonicOS API: `/api/sonicos/...`.
- Check Point Management: `POST /web_api/login`, danach Session-Header.

## 10. Juniper SRX

- Junos REST: `POST /rpc/get-security-log-information` oder NETCONF über SSH.

## 11. MikroTik RouterOS 7

- REST-API: `GET /rest/ip/firewall/filter`, Basic-Auth, aktivieren in `/ip service` → `www`.

## 12. TP-Link Omada

- Controller-API: `POST /api/v2/login` → CSRF-Token in Header + Cookie.
- Devices: `GET /api/v2/sites/{siteId}/devices`.

## 13. Aruba Instant On / Central

- Instant On: OAuth, `GET /customer-service/customer/sites/{id}/devices`.
- Central: OAuth, API-Gateway pro Region (`apigw-prod2.central.arubanetworks.com`).

## 14. Zyxel Nebula

- API-Token aus Nebula Control Center, `GET https://api.nebula.zyxel.com/v2/organizations`.

## 15. Teltonika RMS

- Token aus RMS → `GET https://rms.teltonika-networks.com/api/devices`.

## 16. Syslog-Fallback

- UDP 514 (RFC 3164) oder TCP 601 (RFC 5424).
- Minimaler Parser für Severity + Host, Rest als Rohtext in `FirewallEvent.RawMessage`.
