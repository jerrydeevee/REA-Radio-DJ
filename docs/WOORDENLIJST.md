# Woordenlijst

De woorden die we in de docs, de studio en de gesprekken gebruiken, met de naam in de code ernaast. Komt een woord
hier niet voor, dan heeft het (nog) geen vaste betekenis. Besluiten over de opbouw staan in [`adr/`](adr/).

## Station en programma's

| Woord | Betekenis | In de code |
|---|---|---|
| **Station** | Eén zender met één engine, één database en één programmalog. | `StationDb` |
| **Engine** | Het programma dat speelt, plant en opneemt. Er is er één per station en hij bezit alle toestand. Zie [ADR 0001](adr/0001-engine-en-studio.md). | `ReaRadioDj.Server` (`REA-Radio-DJ.exe`) |
| **Studio** | Het programma waarmee iemand de engine bedient. Er kunnen er meerdere tegelijk verbonden zijn. Een studio bewaart alleen zijn eigen indeling en voorkeuren. | `ReaRadioDj.Studio` |
| **Werkblad** / **indeling** | Hoe de vensters in een studio staan. Wordt per studio bewaard. | layout-JSON in het profiel |

## Wat er speelt

| Woord | Betekenis | In de code |
|---|---|---|
| **Item** | Eén geluidsbestand in de bibliotheek, met tags en cuepunten. | `MediaItem` |
| **Soort** | De drie soorten items: **muziek**, **kort item / jingle** (alles wat geen muziek is en niet door een presentator is ingesproken, zoals jingles, reclame, nieuws en interviews) en **stem** (ingesproken door een presentator of de AI). Wat een kort item precies is, zegt de categorie. | `MediaKind.Song`, `.Jingle`, `.Voice` |
| **Categorie** | Een groep items binnen een soort, bijvoorbeeld *Pop 80s*, *Stationsjingles* of *Opnamen*. Plekken in een uurklok wijzen meestal naar een categorie. | `Category` |
| **Cuepunten** | Punten in een item: cue-in (eerste geluid), intro (de tijd om overheen te praten), outro, fade-out, **mix** (waar het volgende item begint), cue-out (laatste geluid) en de **hook** (een herkenbaar stukje voor teasers). | `CueSet` |
| **Bibliotheek** | Alle items van het station, uit de mappen die de engine bewaakt. | `MediaLibrary` |
| **Centrale bibliotheek** | Een engine die als bron dient. Andere stations nemen zijn catalogus met alle metingen over in hun eigen database, zodat ze niets opnieuw hoeven te meten. | `CentralLibrary` |

## De lijsten

| Woord | Betekenis | In de code |
|---|---|---|
| **Programmalog** | De lijst die de engine van boven naar beneden afspeelt: wat nu speelt en wat er komt. Het losse woord *log* gebruiken we niet. | `LogItem` |
| **Container** | Eén regel in de programmalog met een groep items erin (een reclameblok, een vaste jinglereeks). Die groep gaat open zodra hij aan de beurt is. | `LogItemType.Container` |
| **As-run** | Wat er echt is uitgezonden, met tijden. Bedoeld voor verantwoording en rapporten. | `AsRunLog`, `AsRunEntry` |
| **Systeemlog** | De meldingen van de engine zelf: fouten, herstarts, waarschuwingen. | `SystemLog` |

## Plannen

| Woord | Betekenis | In de code |
|---|---|---|
| **Uurklok** | Het format van een uur: plekken die van boven naar beneden worden gevuld (en weer van boven af als het uur langer duurt). | `ClockDef` |
| **Plek** | Eén stap in een uurklok: een item uit een categorie, een vast item, een afspeellijst of een presentatorblok. Dit noemen we geen *regel*. | `ClockRule` (`ClockRuleKind`) |
| **Weekgrid** | Welke uurklok in welk uur van de week geldt. | `GridCell` |
| **Vaste tijd** | Iets dat op een tijdstip gebeurt: **hard** (op de seconde), **zacht** (na het huidige item) of **overlay** (eroverheen, terwijl de muziek zachter gaat). | `TimedEvent`, `EventTiming` |
| **Regel** | Alleen voor beperkingen en voorwaarden, en altijd met een voorvoegsel: **planningsregel** (wat niet na wat mag), **overgangsregel** (hoe twee soorten in elkaar overgaan), **speelduurregel**, **gebeurtenisregel**. | `ScriptRule`, `TransitionRules`, `EventRules` |
| **Rotatie** | De afstand die een nummer of artiest moet houden voordat hij terugkomt. | `RotationOptions` |

## Blokken

Het losse woord *blok* of *break* gebruiken we niet; er staat altijd bij wat voor blok het is.

| Woord | Betekenis | In de code |
|---|---|---|
| **Presentatorblok** | Wat de AI-presentator tussen de nummers zegt, vooraf gemaakt als geluid. | `LogItemType.AiBreak`, `BreakState` |
| **Reclameblok** | Opener, spots en afsluiter, gepland op een vaste tijd. | `AdBreak`, `EventAction.Ads` |
| **Nieuwsblok** | Opener, nieuws en afsluiter, gepland op een vaste tijd. | `NewsBlock`, `EventAction.News` |
| **Voicetrack** | Een stuk tekst dat een presentator vooraf heeft ingesproken voor een bepaalde plek in de programmalog. | `VoiceTracker`, `LogItemType.VoiceTrack` |

## In de studio

| Woord | Betekenis | In de code |
|---|---|---|
| **Cartwall** | Een raster met knoppen die elk een item direct afspelen. | `Cartwall`, `CartSlot` |
| **Standby-speler** | Een losse speler naast de programmalog om met de hand te starten. | `StandbyTool` |
| **Mengkanaal** | Eén kanaal in de mixer: een speler, de microfoon of een ingang, met fader, aan/uit en eigen uitgang. | `MixerStrip` |
| **Uitzendopname** | De opname van wat er uitgezonden wordt: één MP3 per klokuur, waaruit je achteraf een stuk kunt knippen. | `AirRecorder`, `RecordingCutter` |

## Bediening

| Woord | Betekenis | In de code |
|---|---|---|
| **Commando** | Een tekstopdracht zoals `NEXT` of `CART 1 5`. Elke vorm van bediening (TCP, UDP, OSC, HTTP, MIDI, sneltoets) loopt erdoorheen. | `CommandBus` |
| **Afstandsbediener** | Een apparaat of programma met een eigen sleutel of een vast adres, dat alleen de groepen commando's mag gebruiken die het gekregen heeft. | `RemoteClient` |
| **Gebruiker** / **rol** | Een persoon met een pincode en een rol: presentator, technicus of beheerder. De rol bepaalt wat hij in de studio mag. | `UserRole`, `AccessRules` |

## Nieuw in 2.x

Deze woorden horen bij [ADR 0007](adr/0007-wat-2x-is.md) en [ADR 0008](adr/0008-webinterface-en-toegang.md). Ze
krijgen een naam in de code zodra ze gebouwd worden.

| Woord | Betekenis | In de code |
|---|---|---|
| **Mixergraaf** | De mengkanalen en bussen als vrije lijst in de database, in plaats van een vast aantal. Elk kanaal beschrijft zijn eigen rol ([ADR 0009](adr/0009-mengkanalen-beschrijven-hun-rol.md)). | `MixerGraph`, `StripDef` (2.0) |
| **Soort** (mengkanaal) | Wat een mengkanaal is: Automatisering, Speler, Cartwall, Presentator, Overlay, DJ, Voorbeluisteren, VoIP, Microfoon of Ingang. Geeft de standaard voor de bus en of het kanaal zakt onder de microfoon of een clip. Niet te verwarren met de soort van een item. | (2.0) |
| **Bus** | Een plek waar mengkanalen samenkomen, zoals de zender of een subgroep, met een eigen uitgang. | (2.0) |
| **Agenda-laag** | Programma's op een datum, met herhaling en gedrag bij start en einde. Ligt boven het weekgrid. | (2.0) |
| **Programma** | Een uitzending met een naam en een presentator in de agenda-laag, zoals *Ochtendshow*. | (2.0) |
| **Tijdlijn** | Twee sporen op één tijdas, met een omhullende, voor overgangen, voicetracks en knippen. | (2.0) |
| **Webinterface** | De pagina's die de engine zelf serveert, voor bedienen op afstand en op de telefoon. Een aanvulling op de studio. | `wwwroot` |
