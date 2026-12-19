# Installation und Rückkehr zum Original

Der Patch ist für Mental Omega 3.3.6 unter Windows x64 mit .NET Framework 4.8 vorbereitet. Ihr braucht eine eigene, funktionierende Installation mit den deutschen Dateien von Alarmstufe Rot 2 und Yuris Rache. Die geprüfte `langmd.mix` hat 96.735.318 Bytes. Andere Sprachfassungen und abweichende Builds können die Prüfung nicht bestehen.

## Vor dem Start

- Sichert eigene Änderungen und eure Spielstände. Schließt Spiel, Launcher und Karteneditor.
- Ladet die [Setup-EXE](https://github.com/Saryx22/mental-omega-deutsch/releases/download/v0.9.0/Mental-Omega-Deutsch-0.9.0-Setup.exe) herunter. Der automatische Quellcode-Download enthält nur den Installer-Quellcode, Dokumentation und Hörproben.
- Lasst im Spielordner mindestens 1 GB frei. Das Setup entpackt zunächst in einen temporären Unterordner. Es benötigt Schreibzugriff und führt die Installation offline aus.

## Die Schalter

Wählt im Setup die Datei `MentalOmegaClient.exe`. Kontrolliert den angezeigten Ordner, bevor ihr bestätigt.

| Schalter | Wirkung |
| --- | --- |
| Deutsch installieren | Aktiviert das Stimmenpaket und die bisher übersetzten Texte. |
| Deutsche Stimmen einschalten / ausschalten | Wechselt ausschließlich die Einheitenstimmen und Systemmeldungen. Beim Ausschalten hört ihr wieder die Stimmen eurer bisherigen Spielinstallation. |
| Deutsche Texte einschalten / ausschalten | Wechselt ausschließlich das Textarchiv, die Menüdateien und Schaltflächen. |
| Alles zurücksetzen | Stellt die gesicherten Originaldateien wieder her und entfernt die Ergänzungen dieser Version. |

Der Stimmen-Schalter befindet sich in der Setup-EXE. Öffnet sie zum Wechseln erneut. Die Sicherung der 29 ersetzten Dateien bleibt unter `MO-Deutsch-Sicherung` im Spielordner. Musik, Balance-INI und Spielstände gehören nicht zum Patch.

## Wenn das Setup anhält

- **Andere Version oder eigene Änderung** · Schaltet vor dem Wechsel einen älteren Sprachpatch mit dessen eigener Verwaltung aus. Auch andere Mods können die gleichen Dateien verwenden. Überschreibt keine unbekannten Dateien.
- **Abweichende Ausgangsdaten** · Prüft die Version 3.3.6 und die deutsche `langmd.mix`. Eine identische Dateigröße allein genügt nicht.
- **Fehlende Sicherung** · Stellt die Originaldateien aus eurer eigenen Sicherung derselben Spielversion wieder her. Behält das Setup nach einer fehlgeschlagenen Wiederherstellung einen Ordner `.mo-de-…` zurück, bewahrt ihn zur Fehleranalyse auf.

Vor einem Spiel- oder Mod-Update **Alles zurücksetzen** und prüfen, ob der Patch zur neuen Version passt.
