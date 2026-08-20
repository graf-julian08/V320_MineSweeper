# Minesweeper Konsolenanwendung

Eine objektorientierte C# Konsolenanwendung des Klassikers Minesweeper. Das Spiel wurde ursprünglich während eines Berufspraktikums von Julian Graf und Philipp Crista entwickelt. Im Rahmen des Moduls V320 wurde die Anwendung gemeinsam mit Philipp Crista und Tim Langenauer umfassend überarbeitet, strukturiert und optimiert.

Die Anwendung zeichnet sich durch den konsequenten Einsatz bekannter Software Design Patterns aus. Dazu gehören das Model View Controller Muster, das Strategie Muster für flexible Schwierigkeitsgrade sowie das Memento Muster für eine funktionierende Undo Logik.

## Übersicht der Funktionen

### 1. Auswählbare Schwierigkeitsgrade
* **Einfach**: Spielfeldgrösse 8 x 8 Felder mit 10 versteckten Minen.
* **Mittel**: Spielfeldgrösse 16 x 16 Felder mit 40 versteckten Minen.
* **Schwer**: Spielfeldgrösse 30 x 16 Felder mit 99 versteckten Minen.

### 2. Spiellogik und Aufdecken
* Eingabe von Koordinaten im Format `x,y` über die Konsole.
* Automatische Berechnung aller umgebenden Minen für jedes Feld.
* Rekursives automatisches Aufdecken angrenzender Felder, sobald ein leeres Feld mit 0 Nachbarminen aufgedeckt wird.
* Farbcodierte Konsolenausgabe zur schnellen Orientierung (Cyan für verdeckte Felder, Rot für Minen, Grün für Zahlenwerte).

### 3. Rückgängig machen (Undo Funktion)
* Jeder Spielzug wird in der Zustandshistorie gespeichert.
* Durch Eingabe von `u` kann der jeweils letzte Spielzug rückgängig gemacht werden.
* Sollte eine Mine aufgedeckt werden, bietet das Spiel die Option, den entscheidenden Schritt direkt rückgängig zu machen und weiterzuspielen.

## Architektur und Design Patterns

Das Projekt demonstriert den sauberen Einsatz objektorientierter Entwurfsmuster:

### Model View Controller (MVC)
* **Model (`Board.cs`, `Feld.cs`)**: Verarbeitet die Spiellogik, Minenplatzierung, Nachbarberechnung und Überprüfung des Spielzustands.
* **View (`ConsoleView.cs`)**: Verantwortlich für das Zeichnen des Spielfelds in der Konsole sowie das Einlesen von Benutzereingaben.
* **Controller (`GameController.cs`)**: Steuert den gesamten Spielablauf, verbindet View und Model und reagiert auf Eingaben.

### Strategie Muster (Strategy Pattern)
* Interface `ISchwierigkeit` zur Entkopplung der Konfiguration.
* Konkrete Klassen `Einfach`, `Mittel` und `Schwer` stellen jeweilige Parameter für Breite, Höhe und Minenanzahl bereit.

### Memento Muster (Memento Pattern)
* **`Memento.cs`**: Speichert eine Kopie des aktuellen Spielfeldzustands.
* **`Caretaker.cs`**: Verwaltet die Historie aller Mementos in einem Stack und erlaubt das Wiederherstellen vorheriger Zustände.

## Repository Struktur

* **`V320_MineSweeper/Program.cs`**: Einstiegspunkt der Konsolenanwendung.
* **`V320_MineSweeper/GameController.cs`**: Hauptsteuerung des Spielablaufs.
* **`V320_MineSweeper/Board.cs`**: Spielfeld Logik und Rekursion.
* **`V320_MineSweeper/ConsoleView.cs`**: Konsolenausgabe mit Farben.
* **`V320_MineSweeper/Feld.cs`**: Datenmodell für ein einzelnes Feld.
* **`V320_MineSweeper/ISchwierigkeit.cs`**: Schnittstelle für Schwierigkeitsgrade (`Einfach.cs`, `Mittel.cs`, `Schwer.cs`).
* **`V320_MineSweeper/Memento.cs` & `Caretaker.cs`**: Implementierung der Undo Funktion.
* **`Klassendiagramm.png`**: Grafische Übersicht der Klassenstruktur.
* **`Sequenzdiagramm.jpg`**: Übersicht des zeitlichen Ablaufs und der Objektinteraktionen.

## Voraussetzungen und Ausführung

### Voraussetzungen
* .NET SDK 8.0 oder neuer

### Anwendung ausführen
1. Repository klonen:
```bash
git clone https://github.com/graf-julian08/V320_MineSweeper.git
```
2. In das Projektverzeichnis wechseln:
```bash
cd V320_MineSweeper
```
3. Projekt über die Konsole ausführen:
```bash
dotnet run --project V320_MineSweeper
```
