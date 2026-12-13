# 0003 — BASS voor het geluid

**Status:** aangenomen (vastgelegd achteraf, december 2026)

## Context

Een playout-systeem heeft nauwkeurig mixen, cuepunten, ASIO en WASAPI, MP3-, FLAC- en AAC-decodering, encoders voor
streams en opnames, en loudnessmeting nodig. Dit allemaal zelf bouwen in .NET kost jaren. Bij de keuze van een
bibliotheek wogen bedrijfszekerheid en lage latentie zwaarder dan alleen vrije software.

## Besluit

- REA gebruikt de **BASS**-bibliotheken van un4seen developments (bass, bassmix, bassenc, bassenc_mp3, bassloud,
  bassflac, bass_fx en de ASIO-koppeling) voor al het geluid.
- BASS is **geen vrije software**. REA is GPL-3.0 met een aanvullende toestemming om met BASS te linken (zie
  [NOTICE.md](../../NOTICE.md)).
- BASS zit **niet in de broncode**: `scripts/fetch-bass.ps1` haalt het op. De releasedownloads bevatten de DLL's wel,
  zodat het programma direct start.
- **Elk station regelt zelf** of het een BASS-licentie nodig heeft. BASS is gratis voor niet-commercieel gebruik;
  commercieel gebruik vraagt om een licentie van un4seen.
- **Radio Aa en Hunze** is een lokale omroep zonder winstoogmerk en gebruikt BASS daarom gratis (bevestigd door het
  station, december 2026).

## Open punt

NOTICE.md noemt een zender met reclame-inkomsten als voorbeeld van commercieel gebruik. Heeft het station
reclame-inkomsten, dan moet het bij un4seen nagaan of de gratis licentie nog geldt.

## Gevolgen

- De aanroepen naar BASS staan zoveel mogelijk in `BassNative` en `BassRuntime`. Een paar klassen declareren nog
  eigen BASS-functies (bijvoorbeeld `SpeechRecorder` en `RecordingCutter`).
- Overstappen naar een andere geluidsbibliotheek is een groot werk. Dat besluit nemen we alleen met een eigen ADR.
