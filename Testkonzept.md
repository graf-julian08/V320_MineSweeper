# Testkonzept Minesweeper

## Testobjekt

Minesweeper Konsolenanwendung (C#, .NET 9) aus diesem Repository, Projekt `V320_MineSweeper`.

## Testumfang

| Klasse | Testart | Begründung |
| --- | --- | --- |
| Board | Unit-Test | Spiellogik: Minen, Nachbarn, Aufdecken, Gewinnen, Undo |
| Feld | Unit-Test | Datenmodell und Kopie für das Memento |
| Memento, Caretaker | Unit-Test | Undo-Funktion |
| Einfach, Mittel, Schwer | Unit-Test | Werte der Schwierigkeitsgrade |
| ConsoleView, GameController, Program | Manueller Systemtest | Ein- und Ausgabe über die Konsole |

## Testumgebung

- Testprojekt `V320_MineSweeper.Tests` (MSTest) in derselben Solution
- Visual Studio 2022, .NET 9
- Ausführung über den Test-Explorer oder `dotnet test`

## Testansatz

Die Minen werden zufällig verteilt. Damit die Tests trotzdem immer gleich laufen, verwenden sie die Testklasse `FesteSchwierigkeit`, die das Interface `ISchwierigkeit` implementiert und eine frei wählbare Feldgrösse und Minenanzahl liefert. So lassen sich kleine Boards bauen, deren Ergebnis eindeutig ist, z. B. 1 × 1 mit einer Mine oder 3 × 3 ohne Mine. Wo eine Minenposition nötig ist, liest der Test sie über `GetField` aus.

Alle Tests sind nach Arrange-Act-Assert aufgebaut, prüfen ein Verhalten und sind voneinander unabhängig.

## Unit-Tests

| Nr. | Klasse | Test | Erwartetes Ergebnis | Fall |
| --- | --- | --- | --- | --- |
| UT-01 | Schwierigkeit | EinfachHatAchtMalAchtFelderUndZehnMinen | 8 × 8, 10 Minen | Normal |
| UT-02 | Schwierigkeit | MittelHatSechzehnMalSechzehnFelderUndVierzigMinen | 16 × 16, 40 Minen | Normal |
| UT-03 | Schwierigkeit | SchwerHatDreissigMalSechzehnFelderUndNeunundneunzigMinen | 30 × 16, 99 Minen | Normal |
| UT-04 | Board | EinfachesBoardIstAchtFelderBreitUndAchtFelderHoch | Breite 8, Höhe 8 | Normal |
| UT-05 | Board | SchweresBoardIstDreissigFelderBreitUndSechzehnFelderHoch | Breite 30, Höhe 16 | Normal |
| UT-06 | Board | BoardHatGenauSoVieleMinenWieVorgegeben | Minenanzahl stimmt (10, 40, 99, 1 und 9 von 9) | Normal, Grenze |
| UT-07 | Board | NachDemStartIstKeinFeldAufgedeckt | Alle Felder verdeckt | Normal |
| UT-08 | Board | JedesFeldKenntDieAnzahlMinenRundherum | Zahl stimmt mit den Minen rundherum überein | Normal |
| UT-09 | Board | FeldMitMineAufdeckenBeendetDasSpiel | Rückgabe false, Feld aufgedeckt | Fehler |
| UT-10 | Board | SicheresFeldAufdeckenLaesstDasSpielWeiterlaufen | Rückgabe true, Feld aufgedeckt | Normal |
| UT-11 | Board | FeldNebenEinerMineDecktNurSichSelbstAuf | Zahl 1, Mine bleibt verdeckt | Normal |
| UT-12 | Board | LeeresFeldDecktAlleNachbarfelderAuf | Alle 9 Felder aufgedeckt | Normal |
| UT-13 | Board | LeeresFeldInDerEckeDecktDasGanzeBoardAuf | Ganzes Board aufgedeckt, Spiel gewonnen | Grenze |
| UT-14 | Board | KoordinateAusserhalbDesBoardsFuehrtNichtZumAbsturz | Kein Absturz bei (-1,0), (0,-1), (8,0), (0,8) | Grenze, Fehler |
| UT-15 | Board | BereitsAufgedecktesFeldNochmalsAufdeckenAendertNichts | Zustand bleibt gleich | Grenze |
| UT-16 | Board | SpielIstNichtGewonnenSolangeSichereFelderVerdecktSind | IstGewonnen false | Normal |
| UT-17 | Board | SpielIstGewonnenWennAlleSicherenFelderAufgedecktSind | IstGewonnen true | Normal |
| UT-18 | Board | WiederhergestelltesBoardIstWieVorDemZug | Feld wieder verdeckt | Normal |
| UT-19 | Board | GespeicherterZustandBleibtGleichWennWeitergespieltWird | Memento unverändert | Normal |
| UT-20 | Memento | MementoMerktSichDieGroesseDesBoards | Breite 5, Höhe 3 | Normal |
| UT-21 | Memento | MementoSpeichertKopienUndNichtDieOriginalFelder | Eigene Feld-Objekte mit gleichen Werten | Normal |
| UT-22 | Caretaker | NeuerCaretakerHatKeineHistorie | HatHistorie false | Grenze |
| UT-23 | Caretaker | OhneHistorieGibtEsKeinenLetztenZustand | Rückgabe null | Fehler |
| UT-24 | Caretaker | NachDemSpeichernHatDerCaretakerEineHistorie | HatHistorie true | Normal |
| UT-25 | Caretaker | ZuletztGespeicherterZustandKommtZuerstZurueck | Zuletzt gespeicherter Zustand zuerst | Normal |
| UT-26 | Caretaker | NachAllenUndosIstDieHistorieLeer | Historie leer, Rückgabe null | Grenze |
| UT-27 | Feld | NeuesFeldIstVerdecktUndOhneMine | Verdeckt, keine Mine, 0 Nachbarminen | Normal |
| UT-28 | Feld | KopieHatDieGleichenWerteWieDasOriginal | Neues Objekt, gleiche Werte | Normal |
| UT-29 | Feld | AenderungAnDerKopieVeraendertDasOriginalNicht | Original bleibt unverändert | Normal |

## Manuelle Systemtests

| Nr. | Schritte | Erwartetes Ergebnis |
| --- | --- | --- |
| ST-01 | Programm starten, 1 eingeben | 8 × 8 Spielfeld mit Spalten- und Zeilennummern, alle Felder verdeckt (cyan) |
| ST-02 | Programm starten, 2 bzw. 3 eingeben | 16 × 16 bzw. 30 × 16 Spielfeld |
| ST-03 | Koordinate eingeben, z. B. 3,4 | Feld aufgedeckt, Zahl grün oder leerer Bereich aufgedeckt |
| ST-04 | Ungültige Eingabe: abc, 3, leer, 99,99 | Meldung, Programm läuft weiter |
| ST-05 | Nach einem Zug u eingeben | Letzter Zug rückgängig gemacht |
| ST-06 | Ohne vorherigen Zug u eingeben | Meldung «Kein Undo möglich!» |
| ST-07 | Mine aufdecken, dann j eingeben | Meldung «BOOM!», danach Spielstand vor dem Zug |
| ST-08 | Mine aufdecken, dann n eingeben | Spiel endet mit Abschiedsmeldung |
| ST-09 | Alle Felder ohne Mine aufdecken | Meldung «Gewonnen!» |

## Abnahmekriterien

- Die Solution lässt sich in Visual Studio ohne Fehler kompilieren.
- Alle Unit-Tests im Test-Explorer sind grün.
- Alle manuellen Systemtests liefern das erwartete Ergebnis; Abweichungen werden dokumentiert.
