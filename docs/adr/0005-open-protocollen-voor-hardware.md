# 0005 — Alleen open protocollen voor hardware

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

Een studio heeft knoppen, mengtafels, controllers, lampjes, codecs en telefonie. Veel apparaten hebben een eigen
protocol of een eigen programma. REA moet ze bedienen zonder van één fabrikant afhankelijk te worden en zonder
gesloten protocollen na te bouwen ([ADR 0004](0004-clean-room.md)).

## Besluit

- REA praat met hardware alleen via **open of openbaar beschreven protocollen**: MIDI (met leren), Mackie Control,
  OSC, TCP/UDP-tekstcommando's, HTTP, serieel, Ember+, Livewire, SIP/RTP met open codecs, en USB-HID/GPIO waar dat
  openbaar beschreven is.
- Alle hardware loopt via de **algemene hardwarelaag** en de **commandobus**: een knop geeft een commando, een lampje
  volgt een toestand. Er komt geen code die maar voor één apparaat werkt, tenzij dat apparaat een openbaar protocol
  heeft dat afwijkt.
- Een koppeling heet pas **af** als hij met het **echte apparaat** is getest (TESTPLAN, H-reeks). Tot die tijd is hij
  "gebouwd, nog niet getest".
- Testen gebeurt nooit op de geluidskaarten of poorten van de live zender.

## Gevolgen

- Een apparaat zonder openbaar protocol werkt alleen via wat het wel openbaar spreekt (vaak MIDI of Mackie Control).
- Voor de iCON V1-M is Mackie Control de route; de instelsoftware van de fabrikant (iMAP) blijft daarnaast nodig voor
  het paneel zelf.
