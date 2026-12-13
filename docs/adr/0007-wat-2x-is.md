# 0007 — Wat 2.x is en in welke volgorde het komt

**Status:** aangenomen (december 2026)

## Context

REA staat op 1.2.0-rc.3. [FUNCTIEDEKKING](../FUNCTIEDEKKING.md) is de checklist van functies, met de fases A tot en
met J en zes bouwstenen die meerdere gaten tegelijk dichten. Er was nog niet vastgelegd wat een nieuw hoofdnummer
betekent en wat er in 2.x komt.

## Besluit

**Wat een hoofdnummer is.** Een nieuw hoofdnummer betekent dat de database of de geluidskern wezenlijk verandert.
Functies die alleen iets toevoegen, komen in een 1.x- of 2.x-tussenversie.

**Voor wie.** In de eerste plaats voor Radio Aa en Hunze, maar zo gebouwd dat andere kleine lokale omroepen het
kunnen installeren. Iets dat maar voor één station geldt, komt in de instellingen en niet in de code.

**Eerst 1.2.0.** 1.2.0 komt pas definitief uit als het station er een tijd live mee heeft gedraaid en de V1-M (H4) en
de UMC404HD getest zijn. Fouten worden tot die tijd hersteld in 1.2.x. Het werk aan 2.0 begint daarna, op een eigen
branch.

**Wat er in 2.0 komt:**
1. de **flexibele mixergraaf**: kanalen en bussen als lijst in de database in plaats van vast;
2. de **agenda-laag** boven het weekgrid: programma's op datum, met herhaling en gedrag bij start en einde;
3. de **tijdlijn**: twee sporen op één tijdas, voor de overgangseditor, voicetracking en knippen;
4. de **nieuwe stijl van de studio** (de lijst "Stap 3"), zodat het uiterlijk maar één keer verandert:
   - één set stijlregels (kleuren, letters, ruimte) voor alle vensters;
   - een licht en een donker thema;
   - een aanraakmodus;
   - indelingen voor 1 tot 4 schermen;
   - eerst de vensters die op de uitzending werken (spelers, cartwall, programmalog), daarna de rest;
   - het blijft Avalonia, met een eigen ontwerp ([ADR 0004](0004-clean-room.md)).

**Wat later in 2.x komt:**
- **2.1 en verder:** de uitgebreide **webinterface** ([ADR 0008](0008-webinterface-en-toegang.md)) en de webpagina's
  op de engine. Die mag eerder komen als het station erom vraagt, want hij verandert niets aan de opbouw.
- **Daarna:** de **rollen voor de engine** (een reserve-engine, studio's die elkaar bedienen). Die hebben eerst het
  bewerkingsslot (I7) nodig.
- De **expressietaal** verandert de opbouw niet en mag al in 1.x komen.

**Van 1.x naar 2.0:**
- De engine van 2.0 werkt een 1.x-database **automatisch** bij.
- Vóór het bijwerken maakt de engine **altijd eerst een volledige reservekopie**. Lukt die niet, dan wordt er niets
  bijgewerkt.
- De vaste mengkanalen worden mengkanalen in de nieuwe graaf, met dezelfde namen en uitgangen. Klokken en weekgrid
  blijven werken; de agenda-laag komt eroverheen.
- Terug naar 1.x kan alleen met die reservekopie.

**Hardware wacht niet.** Wat de tests van de V1-M, de V1-X en de UMC404HD laten zien, wordt in 1.2.x hersteld. Alleen
wat echt de nieuwe mixergraaf nodig heeft (bijvoorbeeld meer kanalen dan er nu vast zijn), wacht op 2.0.

**Hoe een versie naar het station gaat.** Een release candidate draait eerst op de testengine (apparaat 0, eigen
poorten en datamap) en daarna een tijd live op het station. Pas met akkoord van het station wordt het de definitieve
versie. De live engine wordt alleen herstart als het station daar toestemming voor geeft.

**Eén plan.** FUNCTIEDEKKING is het enige plan. ROADMAP en OVERZICHT verwijzen ernaar. WERKLIJST blijft de lijst
voor het dagelijkse werk.

## Gevolgen

- In 2.0 komt een grote databasewijziging. De migratie krijgt eigen tests met een echte 1.x-database als
  uitgangspunt.
- Tot 2.0 komen er geen wijzigingen aan de opbouw van de mixer en de planning in 1.x, behalve als er iets kapot is.
- Het nummer van een tussenversie zegt niets over de omvang. Een 2.1 met alleen webfuncties is net zo goed een
  normale versie.
