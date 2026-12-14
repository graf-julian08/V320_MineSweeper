# Aufgabenstellung Minesweeper

*Nachträglich anhand der Umsetzung erstellt, da das Originaldokument nicht mehr vorliegt.*

## Ziel

Der Spieleklassiker Minesweeper wird als objektorientierte C# Konsolenanwendung umgesetzt. Im Fokus steht der Einsatz von Entwurfsmustern: Model View Controller, Strategy für die Schwierigkeitsgrade und Memento für eine Undo-Funktion.

## Funktionale Anforderungen

| Nr. | Anforderung |
| --- | --- |
| FA-01 | Nach dem Start wählt der Spieler einen Schwierigkeitsgrad: 1 = Einfach (8 × 8, 10 Minen), 2 = Mittel (16 × 16, 40 Minen), 3 = Schwer (30 × 16, 99 Minen). |
| FA-02 | Die Minen werden zufällig verteilt, pro Feld höchstens eine, genau so viele wie vorgegeben. |
| FA-03 | Das Spielfeld wird mit zweistelligen Spalten- und Zeilennummern angezeigt: verdeckt «.» (cyan), Mine «M» (rot), Zahl der Nachbarminen (grün). |
| FA-04 | Felder werden mit Koordinaten im Format x,y aufgedeckt. |
| FA-05 | Ein aufgedecktes Feld zeigt die Anzahl Minen in den bis zu 8 Nachbarfeldern. |
| FA-06 | Hat ein Feld keine Nachbarminen, werden die Nachbarfelder automatisch aufgedeckt. |
| FA-07 | Mit u wird der letzte Zug rückgängig gemacht. Gibt es keinen, erscheint eine Meldung. |
| FA-08 | Wird eine Mine aufgedeckt, erscheint eine Meldung und die Frage, ob der Zug rückgängig gemacht werden soll (j/n). Bei j geht das Spiel weiter, bei n endet es. |
| FA-09 | Sind alle Felder ohne Mine aufgedeckt, ist das Spiel gewonnen und es erscheint eine Meldung. |
| FA-10 | Ungültige Eingaben werden mit einer Meldung abgelehnt, ohne dass das Programm abstürzt. |

## Nicht-funktionale Anforderungen

- C# mit .NET als Konsolenanwendung in einer Visual Studio Solution
- Model View Controller: Board und Feld (Model), ConsoleView (View), GameController (Controller)
- Strategy: Schwierigkeitsgrade über das Interface ISchwierigkeit
- Memento: Undo über Memento und Caretaker
- Automatisierte Unit-Tests (MSTest) in einem separaten Testprojekt

## Abgabe

- Visual Studio Solution mit Projekt und Testprojekt
- Klassendiagramm und Sequenzdiagramm
- Testkonzept
