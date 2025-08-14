# FunctionPlotterWPF

FunctionPlotterWPF ist eine WPF-Anwendung zum Plotten mathematischer Funktionen. Das Projekt entstand im Rahmen des Informatikstudiums und wurde zur Vertiefung von WPF, MVVM und Softwarearchitektur entwickelt.

## Features

- Unterstützt unterschiedliche Funktionstypen wie Polynome und trigonometrische Funktionen. Jede Funktion wird als `PlotFunction` mit frei wählbaren Parametern modelliert.
- Funktionen können interaktiv hinzugefügt, bearbeitet und wieder entfernt werden.
- Achsen, Gitternetz, Zoom sowie die Darstellung der Funktionen lassen sich über ein Einstellungsfenster anpassen.
- Import und Export von Funktionskonfigurationen im Format `.fplot` sowie Speichern und Laden des kompletten Plot-Zustands (`application.fplotstate`).
- Enthält eine eigene `UtilityControls`-Bibliothek mit einem ColorPicker zur komfortablen Farbauswahl.

## Projektstruktur

- **Hausuebung3** – Hauptprojekt mit View, ViewModel, Model und Services.
- **UtilityControls** – Zusätzliche UI-Komponenten, insbesondere der ColorPicker.

## Verwendung

1. Lösung `Hausuebung3.sln` mit Visual Studio (mindestens 2019) unter Windows öffnen.
2. Projekt mit dem .NET Framework 4.7.2 kompilieren und starten.
3. Über das Menü können neue Funktionen erstellt, Einstellungen angepasst sowie Funktionen exportiert oder importiert werden.
4. Beim Beenden speichert die Anwendung den aktuellen Plot-Zustand automatisch in `application.fplotstate`.
