# 0008 — De webinterface vult de studio aan; toegang van buiten via VPN

**Status:** aangenomen (december 2026)

## Context

De engine serveert al een paar webpagina's: de hoofdpagina, `/remote/` en `/voicetrack/`. Het station wil meer op
afstand kunnen bedienen, ook vanaf een telefoon. Een webinterface die van buiten bereikbaar is, is ook een ingang
voor misbruik.

## Besluit

**Rol.** De webinterface is een **aanvulling** op de desktopstudio, geen vervanging. Die blijft de hoofdwerkplek.
Het web is voor **op afstand en op de telefoon**:
- de programmalog bekijken en schuiven, en items toevoegen uit de bibliotheek (met zoeken);
- spelers starten en stoppen, volgende;
- de cartwall;
- meldingen en wensen;
- uit de uitzending knippen;
- voicetracks inspreken (bestaat al).

Instellingen en beheer blijven in de desktopstudio.

**Geen live microfoon in de browser.** Live presenteren op afstand gaat via de verbindingen (SIP/codec) of via
voicetracks. De webinterface bedient alleen.

**Techniek.**
- Gewone HTML, CSS en JavaScript die de engine zelf serveert, **zonder framework en zonder bouwstap**.
- Dezelfde kleuren en stijlregels als in de studio.
- De vier talen via `tr.js`.
- Het werkt op telefoon, tablet en pc.
- Alles gaat via dezelfde API en commandobus als de studio ([ADR 0001](0001-engine-en-studio.md)).

**Toegang.**
- De engine komt **niet rechtstreeks op internet**. Toegang van buiten gaat via een **VPN** naar het netwerk van het
  station.
- Binnen het netwerk gelden HTTPS, gebruikers met een pincode en hun rol, en de afstandsbedieners met eigen rechten.
- Een rechtstreekse internetkoppeling komt er alleen na een eigen ADR.

## Gevolgen

- Een nieuwe functie in de webinterface heeft eerst een API in de engine nodig, met dezelfde rechtencontrole als in
  de studio.
- Pagina's moeten met een aanraakscherm en een smal scherm werken.
- Voor presenteren vanuit huis is de fase "Verbindingen" nodig, niet de webinterface.
