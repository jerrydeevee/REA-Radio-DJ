# 0006 — De uitzending werkt altijd zonder internet

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

Een lokale zender moet blijven uitzenden als het internet wegvalt, als een dienst ophoudt of als een abonnement
afloopt. REA gebruikt wel een paar diensten op internet: stemmen (ElevenLabs), de wensenlijst (Spotify), het
herkennen van nummers (AcoustID), het zoeken naar updates (GitHub) en de streams naar Icecast/SHOUTcast. Ollama en de
Windows-stemmen draaien lokaal.

## Besluit

- Alles wat nodig is om uit te zenden (spelen, plannen, mixen, opnemen, bediening) werkt **zonder internet**.
- Elke externe dienst is **optioneel** en staat **uit** tot de beheerder hem aanzet. De enige uitzondering is het
  zoeken naar updates (zie Gevolgen).
- Valt een dienst weg, dan geeft dat een **melding**, maar de zender blijft spelen. Wat de dienst had moeten leveren
  (bijvoorbeeld een presentatorblok), wordt overgeslagen of vervangen door iets lokaals.
- **Gegevens van het station** gaan alleen naar een dienst die de beheerder zelf heeft gekozen. In verzoeken staat een
  algemene User-Agent (`REA-Radio-DJ/<versie> (projectadres)`) en geen persoonlijke gegevens.
- Voor elke nieuwe externe dienst is een bewuste keuze nodig; die staat in de CHANGELOG en in de instellingen.

## Gevolgen

- De AI-presentator heeft een lokale route (Ollama en een lokale stem) naast de diensten op internet.
- Een stream naar buiten is iets anders dan de uitzending zelf: valt de stream weg, dan gaat de uitzending via de
  geluidskaart gewoon door.
- Tests mogen geen internet nodig hebben.
- **Uitzondering:** het zoeken naar updates in de studio (`StudioSettings.CheckUpdates`) staat standaard **aan**
  (besloten december 2026). Het vraagt hoogstens één keer per dag de laatste release op bij GitHub en stuurt geen
  gegevens van het station mee. Het is in de studio uit te zetten.
