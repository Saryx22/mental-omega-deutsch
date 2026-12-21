# Setup aus dem Quellcode bauen

Der C#-Code verwendet Windows Forms und .NET Framework 4.8 unter Windows x64. Der Quellcode enthält keine vollständigen Spieldateien. Die fertigen Patchdaten stecken in der Ressource `patch.zip` der [veröffentlichten EXE](https://github.com/Saryx22/mental-omega-deutsch/releases/tag/v0.9.1). Sie werden für einen Neubau benötigt. Die Entwicklungsumgebung der Sprachproduktion und die Modelle sind nicht enthalten.

1. Quellcode und Setup-EXE derselben Version herunterladen. Prüfsumme der EXE mit der Release-Datei abgleichen.
2. Im Hauptordner des Quellcodes `Bauen.cmd "C:\Downloads\Mental-Omega-Deutsch-0.9.1-Setup.exe"` ausführen.
3. Das Skript liest die Ressource mit Windows PowerShell aus, prüft deren SHA-256 gegen den Wert in `Patch.cs` und kompiliert `Build\MO-Deutsch.exe`. Die neue EXE kann wegen der Build-Metadaten einen anderen Hash haben.

## Datenformat

`Dateien.tsv` führt pro Datei Gruppe, relativen Pfad und beide SHA-256-Werte auf. Ein Bindestrich bedeutet, dass es vor der Installation keine Datei gab. Die Menüdateien und das Textarchiv werden aus eigenen Änderungen und Verweisen auf lokale Daten rekonstruiert. Die Audiodifferenzen für sechs archivierte Aufnahmen verwenden 512-Byte-Blöcke mit IMA ADPCM aus der deutschen `langmd.mix`. Die EXE prüft alle fertigen Ergebnisse vor der Übernahme.

## Automatisierte Tests

Nur in einer separaten Testinstallation verwenden. Der Aufruf `MO-Deutsch.exe <Modus> "<Spielordner>"` führt die Auswahl direkt aus. Die Modi sind `an`, `aus`, `stimmen-an`, `stimmen-aus`, `texte-an` und `texte-aus`. Exitcode 0 bedeutet Erfolg. Im normalen Aufruf öffnet sich die grafische Oberfläche mit Bestätigung.

## Kompatibilität

Der Nachbau verwendet die Sprachdaten aus dem zugehörigen Release. Das Setup rekonstruiert die geänderten Clienttexte aus den lokal vorhandenen Dateien für DirectX, OpenGL und XNA. Das gilt auch für die Einstellungsbibliotheken. Die Prüfsummen der Ausgangsdateien müssen stimmen. Die Option `aus` setzt auch einen durch dieses Setup installierten Startfix zurück. Ein extern installierter Fix bleibt erhalten.
