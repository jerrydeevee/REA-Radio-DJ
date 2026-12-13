# 0004 — Clean-room: eigen werk, andere pakketten alleen als checklist

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

REA is gemaakt voor een station dat eerder met andere playout- en DJ-pakketten werkte, en het moet die kunnen
vervangen. Om REA vrij onder de GPL te kunnen verspreiden, mag het niets bevatten dat van een ander pakket is
overgenomen.

## Besluit

- Andere pakketten worden **niet gedecompileerd**. Hun functies dienen alleen als **checklist**: wat moet REA
  kunnen, niet hoe het daar gebouwd is.
- We nemen **geen productnamen, schermen, teksten, skins, merken of bestandsformaten** van andere pakketten over. Ook
  in de docs staan geen productnamen van andere playoutpakketten; we beschrijven de functie.
- Bij het overstappen lezen we alleen **open of openbare formaten** in (M3U, PLS, XSPF, BWF/CART, ID3, CSV).
- **Geheimen** in de configuratie van oude installaties (wachtwoorden, sleutels, licenties) worden niet geopend,
  uitgepakt of gebruikt.
- **DJ-software:** de inlog en authenticatie van accounts en servers van een DJ-pakket bouwen we niet na, en de
  gelicentieerde streamingcatalogus van een DJ-pakket geven we niet door.
- **Audio-over-IP:** de eigen codec en de licentie- of activatiebescherming van een codecapparaat laten we met rust;
  REA gebruikt alleen open protocollen (zie [ADR 0005](0005-open-protocollen-voor-hardware.md)).
- **MIDI- en controllermaps** worden niet verzonnen. Een map is alleen gebaseerd op openbare documentatie van de
  fabrikant of op een meting aan het echte apparaat.

## Gevolgen

- Elke nieuwe functie krijgt een eigen ontwerp, eigen namen en een eigen uitstraling.
- Een functie waarvoor alleen een gesloten formaat of protocol bestaat, bouwen we niet, of pas als er een openbare
  beschrijving is.
