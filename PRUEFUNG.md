# Yuri spricht Deutsch (YSD) · Prüfbericht 0.9.0

Getestet unter Windows x64 mit Mental Omega 3.3.6 und deutschen Spieldateien von Yuris Rache. Die Spieltests liefen in einer separaten EA-Testinstallation mit DirectX. Die Tests erstrecken sich über mehrere Entwicklungsstände. Die folgenden Installations- und Dateiprüfungen gelten für die unten genannten Builds.

## Installation und Wiederherstellung

| Prüfung | Setup | Nachbau |
| --- | ---: | ---: |
| Texte, Stimmen, Rücknahme und Fehlerfälle | 48/48 | 48/48 |
| Optionaler Startfix | 24/24 | 24/24 |

Die Tests umfassen alle vier Kombinationen von Texten und Stimmen, wiederholte Installation, geänderte Dateien, beschädigte Archive, gesperrte Ziele und die Wiederherstellung. Dazu gehören eigene Gegenproben mit abweichenden Clientprogrammen und Einstellungsbibliotheken. Der Installer verweigerte das Überschreiben des vorherigen Teststands. Nach Rücknahme mit dessen Setup gelangen Installation, Rücknahme und erneute Installation.

Der Sprachpatch verwaltet 150 Dateien. Bei der Rücknahme wurden 43 Originale bytegenau wiederhergestellt und 107 Ergänzungen entfernt. Der optionale Startfix verwaltet vier weitere Dateien. Testdateien für Notizen, Musik, Balance und Spielstände blieben erhalten. Der Nachbau verwendet dieselben Nutzdaten wie das veröffentlichungsfertige Setup.

## Spieltexte und Oberfläche

- 8.559 Texte mit dem Einzelprotokoll verglichen. 6.719 wurden redaktionell geändert, 1.840 unverändert bestätigt.
- 97 Kampagneneinträge und Sondereinsätze, 36 Koop-Missionen und 22 Herausforderungen geprüft. Alle 155 Briefings wurden auf Umbruch und Zeichenbreite geprüft. Die 7.511 Zeilen der Missionsmeldungen überschreiten die größte mit der Spielschrift gemessene Originalbreite von 576 Pixeln nicht.
- 708 Gefechtskarteneinträge mit 685 unterschiedlichen Titeln. Alle 766 gelisteten Mehrspielerkarten verweisen auf die ursprünglichen Dateien. Die 778 Kartendateien stimmen mit der Ausgangsinstallation überein. Zwölf davon sind auch im Original nicht gelistet.
- Pro Variante wurden 538 Textverweise im Client, 133 in den Optionen und 14 in den Dialogen geprüft. Die Änderungen an diesen Programmen und Bibliotheken sind auf Texte und ihre Verweise beschränkt.
- In der 23. Sowjetmission wurden sieben Objektbeschriftungen von „Unknown“ in „Unbekannt“ geändert. Nach Rücktausch der sieben Werte ist die Karte bytegleich mit dem Original.

## Ton

Die Prüfung hat 3.043 installierte Aufnahmen dekodiert und mit den freigegebenen Audiodaten verglichen. 2.939 Einheitensprüche und 104 Computeransagen verteilen sich auf 4.166 Verwendungen in 668 Ereignissen. Von 163 geprüften Rollen nutzen 162 das Stimmenpaket. Yuri selbst behält die deutsche Grundspielstimme.

Die Originaldaten enthalten 18 nicht auflösbare Verwendungen benannter Tonkennungen und 49 Leerwerte. Bei SuppressorFear und FortressDie fehlt jede benannte Sprachalternative. Für Auswahl, Bewegung und Angriff sind bei beiden Einheiten alle 78 Verweise auflösbar. Die Originalregeln bleiben unverändert. Die Dateiprüfung ersetzt keinen Hörtest jeder einzelnen Situation.

## Spielproben und Grenzen

Im DirectX-Client wurden unter anderem Kampagnen, Gefecht, Statistik, Optionen und Spielstände angesehen. In der Testreihe liefen „Rote Morgendämmerung“, „Tödlicher Einschlag“ und ein Gefecht gegen die KI auf „Aktion und Reaktion“. Der letzte Stand lud den Spielstand von „Tödlicher Einschlag“ und kehrte regulär ins Menü zurück. Die Kampagnen wurden nicht komplett durchgespielt.

Die Bildschirmproben decken einzelne Szenen ab. Die sieben Objektbeschriftungen wurden in den Kartendaten geprüft. Einzelne Systemtexte, Statistikwerte wie „No“ und eingebettete Videotitel können auf Englisch bleiben. Eigene Karten und Filmton bleiben unverändert.

Steam, XNA und eine Mehrspielerpartie mit einem zweiten Rechner wurden nicht praktisch getestet. Unter OpenGL meldeten sowohl das Original als auch die deutsche Testfassung eine fehlende getready.wav und ein Problem mit dem Format der Menümusik. Beide Testprozesse mussten beendet werden. Eine verlässliche Sichtprüfung gelang dort nicht. Für die Spieltests kam DirectX zum Einsatz.

## SHA-256

| Datei | Prüfsumme |
| --- | --- |
| Setup | `8002024cff3baacc2625816ca643e3eb9e3f5bb2fe2c583e29f4d8cfa27c66ba` |
| Lokaler Nachbau | `60438e99c40248c0adf9e10147241e968aec42c736327822ddb63e44feaeaee0` |
| Gemeinsame Nutzdaten | `3be6576e8e650b17eee04da9c32e9fa748f5f83715bc3cb338f55fc8419ffc66` |
