# Overzicht

Wat er staat en wat nog moet, staat sinds december 2026 in **[FUNCTIEDEKKING.md](FUNCTIEDEKKING.md)**, het enige
plan ([ADR 0007](adr/0007-wat-2x-is.md)). Welke tests met echte apparatuur nog moeten, staat in
[TESTPLAN.md](TESTPLAN.md) (de H-reeks). De oude versie van dit overzicht staat nog in de git-geschiedenis.

Wat hieronder staat, zijn de antwoorden van het station, die nog steeds gelden.

## Antwoorden van het station (10 november 2026)

De gevolgen staan als werk in de [werklijst](WERKLIJST.md) en in FUNCTIEDEKKING.

| Vraag | Antwoord |
|---|---|
| Wat bij stilte? | Een aparte reserve-afspeellijst, of willekeurig uit de muziekbibliotheek |
| Uitgangen naar de mengtafel | 4 tot 6, waarvan 2 voor VoIP |
| Software of mengtafel? | Beide: normaal mengt de tafel live, bij automatisering de software |
| VST nodig? | Ja, voor de proof of concept |
| Licht thema? | Ja, meerdere thema's, met afgeronde vormen, goede bedienbaarheid en kleuren |
| DJ-controller | Hercules en Pioneer, ook oudere typen |
| Automatisering onder de DJ | Onhoorbaar laten doorlopen, en duidelijk tonen met een oplichtende knop of veld |
| SIP-aanbieder | PortaOne-centrale, nu voip.sipnl.net; flexibel instelbaar |
| Bereikbaarheid van buiten | Externe telefonie via de SIP-server van voip.sipnl.net |
| Streamservers en formaten | Alle gangbare servers en formaten van bekende stream-encoders |
| Bewaren van uitzendingen | Instelbaar, normaal een jaar |
| Rapportagesjabloon | Geen voorbeeld; een eigen indeling. Voor reclame ook een los afspeelrapport als bewijs voor klanten en stichtingen, later te koppelen aan een eigen systeem |
| Hardware in de studio | D&R Airence en D&R Webstation; geschikt maken voor meerdere fabrikanten |

## Antwoorden van het station (december 2026)

| Vraag | Antwoord |
|---|---|
| Wat is 2.x? | Zie [ADR 0007](adr/0007-wat-2x-is.md): mixergraaf, agenda-laag, tijdlijn en een nieuwe stijl in 2.0; de webinterface in 2.1 en later |
| Webinterface | Een aanvulling op de studio, voor bedienen op afstand en op de telefoon; van buiten via VPN ([ADR 0008](adr/0008-webinterface-en-toegang.md)) |
| BASS | Lokale omroep zonder winstoogmerk; gratis gebruik ([ADR 0003](adr/0003-bass-voor-geluid.md)) |
| Zoeken naar updates | Blijft standaard aan |
| Nieuwe hardware | iCON V1-M (later V1-X) en Behringer UMC404HD; testen in 1.2.x |
