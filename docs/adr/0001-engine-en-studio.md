# 0001 — De engine bezit de uitzending, studio's bedienen hem

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

Een radiostation moet blijven uitzenden, ook als de computer van de presentator vastloopt, de studio wordt
afgesloten of iemand thuis meekijkt. Er werken vaak meerdere mensen tegelijk aan één zender: in de studio, in de
productieruimte en op afstand.

## Besluit

- REA bestaat uit twee programma's: de **engine** (`REA-Radio-DJ.exe`) en de **studio** (`REA-Radio-DJ-Studio.exe`).
- Per station draait **één engine**. Die bezit alle toestand: de programmalog, de spelers, de planning, de opnames,
  de instellingen en de database. Wachtwoorden en sleutels blijven in de engine.
- Er kunnen **meerdere studio's** tegelijk met de engine verbonden zijn, ook vanaf andere computers. Ze praten met de
  engine via HTTP en een live toestandsstroom.
- Een studio bewaart alleen wat bij die werkplek hoort: de vensterindeling, de schaal, het uiterlijk en de
  sneltoetsen.
- Valt een studio weg, dan merkt de uitzending daar niets van. Een studio die opnieuw verbindt, haalt alles opnieuw op.
- Alle bediening (studio, commando's, hardware, planner) loopt door dezelfde commandobus in de engine.

## Gevolgen

- De engine moet op zichzelf kunnen draaien, met een waakhond (`--watchdog`) die hem na een crash herstart.
- Nieuwe functies krijgen eerst een API in de engine en pas daarna een venster in de studio.
- Testen gebeurt tegen een aparte testengine met eigen poorten en een eigen datamap, nooit tegen de live engine.
- Een studio mag niets bewaren dat de uitzending nodig heeft.
