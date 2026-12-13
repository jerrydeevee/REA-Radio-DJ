# 0009 — Mengkanalen beschrijven zelf hun rol

**Status:** aangenomen (december 2026), voor de 2.0-branch

## Context

`AudioRouter.Start` maakt een vaste set mengkanalen. Wat een kanaal *is*, wordt in ongeveer tien bestanden uit zijn
id afgeleid (`"mic"` staat er zestien keer letterlijk):
- of het zakt onder de open microfoon (`MusicStrips`);
- of het zakt onder een clip (`MusicFlowStrips`);
- of het VoIP is, welke kleur en welke plek op de Mackie het krijgt.

Dat het overlaykanaal, de AI-presentator, VoIP en de ingangen nooit zakken, staat nergens als regel. `StripDto`
heeft geen rol, dus de studio raadt ook naar de id. Er is één microfoon, terwijl de UMC404HD vier ingangen heeft.
De flexibele mixergraaf uit [ADR 0007](0007-wat-2x-is.md) moet dit eerst openbreken.

## Besluit

**Wanneer.** Dit is de eerste stap op de 2.0-branch. In 1.2.x blijft de mixer zoals hij is.

**De module.** Er komt een nieuwe module `MixerGraph` in `Core/Audio`, zonder BASS. Hij bevat per kanaal één
`StripDef`:
- id en zichtbare naam;
- **soort**: Automatisering, Speler, Cartwall, Presentator, Overlay, DJ, Voorbeluisteren, VoIP, Microfoon of
  Ingang;
- bus: zender of voorbeluisteren;
- zakt onder de open microfoon, zakt onder een clip;
- kleur en volgorde.

De soort geeft de standaardwaarden van de eigenschappen; per kanaal zijn ze aan te passen. `AudioRouter` bouwt de
kanalen uit de graaf en vraagt eigenschappen alleen daar op. De studio, de Mackie, de commandobus, de automatische
fader en de uitzendopname vragen naar soort of eigenschap, nooit meer naar een id. `StripDto` krijgt de soort en de
eigenschappen erbij. De commandobus kan daarna elk kanaal bedienen.

**Ids en namen.**
- De huidige ids blijven (`log`, `standby`, `standby2`, `cart`, `mic`, `voip1`, …), zodat opgeslagen uitgangen,
  de Mackie-indeling en commando's blijven werken.
- Nieuwe kanalen krijgen een id met volgnummer, zoals `mic2` of `voip3`.
- De zichtbare naam staat los van de id.

**De lijst veranderen.**
- De graaf staat in een eigen tabel in de stationsdatabase. De overstap van 1.x vult die met de vaste kanalen van
  nu. Alle instellingen van het mengpaneel op één plek komt daarna op dezelfde branch, met dezelfde tabel.
- Microfoon, Ingang, VoIP en Speler kun je toevoegen en weghalen; Speler tot maximaal 4. De andere soorten bestaan
  precies één keer.
- Toevoegen en eigenschappen veranderen kan live. Weghalen kan alleen als het kanaal stil is: geen geluid, geen
  open microfoon, niet in gebruik door een speler of verbinding. Anders weigert de engine met een melding.
- Alleen de rol Beheerder mag de graaf veranderen. Een afstandsbediener bedient hoogstens faders en knoppen.

**Microfoons en ingangen.**
- Elke Microfoon heeft een eigen kaartingang en een eigen knop voor open en dicht.
- De muziek zakt zodra één microfoon open is en komt terug als alle microfoons dicht zijn.
- `MIC ON` en `MIC OFF` blijven voor `mic`; andere microfoons krijgen een commando met hun id.
- Microfoon en Ingang delen de code. Een Microfoon staat dicht bij het starten en laat muziek zakken; een Ingang
  heeft de ZENDER-knop en laat niets zakken.

**VoIP.** Elk VoIP-kanaal krijgt automatisch een eigen terugkanaal zonder zichzelf, zolang er uitgangen vrij zijn.

**Mackie.** De faders volgen de volgorde in de graaf, per 8 met de bankknoppen. Voorbeluisteren komt niet op een
fader. Een V1-X schuift er 8 bij. Een zelf ingestelde indeling gaat voor. Definitief na de H4-test met de V1-M.

**Buiten deze stap.** Het wisselen tussen speler A en B in de automatisering, alle instellingen van het mengpaneel
op één plek, en de gedeelde commandolaag. Die komen later op dezelfde branch.

## Gevolgen

- De eerste test legt vast dat de standaardgraaf precies het gedrag van nu geeft: welke kanalen zakken onder de
  microfoon en onder een clip, de bus en de volgorde. Die test draait zonder BASS. Daarna worden de aanroepers één
  voor één omgezet, met die test als vangnet.
- `MusicStrips`, `MusicFlowStrips` en de vaste id-constanten verdwijnen als bron van gedrag. De constanten blijven
  alleen als ids van de standaardkanalen.
- Een kanaal toevoegen vraagt geen code meer, en dat is de controle uit FUNCTIEDEKKING (fase B4).
