# 0002 — Eén SQLite-database per station, alleen de engine schrijft

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

Een station heeft een bibliotheek met metingen (cuepunten, loudness, golfvorm, beat, toonsoort), klokken, een
weekgrid, reclame, gebruikers en instellingen. Dat moet zonder databaseserver kunnen draaien, in één keer te
bewaren zijn en na een crash heel blijven.

## Besluit

- Elk station heeft **één eigen SQLite-database** (`StationDb`) in zijn datamap.
- **Alleen de engine schrijft** in die database. Studio's gaan altijd via de API van de engine.
- Wijzigingen aan de opbouw gaan via genummerde schemaversies (`SchemaV…`) die bij het starten worden bijgewerkt.
  Een beschadigde database wordt niet bijgewerkt. Opent een oudere engine een nieuwere database, dan meldt hij dat
  bij het starten.
- Een **reservekopie** bevat altijd de hele stationsdatabase. Daarnaast is er een dagelijkse automatische kopie met
  een bewaartermijn.
- Een **centrale bibliotheek** vervangt de eigen database niet. Eén engine scant en meet als bron; andere stations
  nemen zijn catalogus met alle metingen over in hun **eigen** database.

## Gevolgen

- Er is geen databaseserver nodig, en verhuizen is een kwestie van de datamap kopiëren.
- Meerdere stations betekent meerdere engines, elk met zijn eigen database.
- Bestanden (muziek, jingles, opnames) staan niet in de database; die bewaart alleen hun pad.
