# Installation und Rückkehr zum Original

Der Patch ist für Mental Omega 3.3.6 unter Windows x64 mit .NET Framework 4.8 vorbereitet. Ihr braucht eine eigene, funktionierende Installation mit den deutschen Dateien von Alarmstufe Rot 2 und Yuris Rache. Die geprüfte `langmd.mix` hat 96.735.318 Bytes. Andere Sprachfassungen und abweichende Builds können die Prüfung nicht bestehen.

## Vor dem Start

Startet zuerst eine Mission in Mental Omega ohne Sprachpatch. Falls bei Steam oder der EA App die Mission abbricht und Ares die Spielversion ablehnt, prüft die [aktuellen Hinweise des Mod-Teams](https://mentalomega.com/index.php?page=issues). Auf der [Ares-Downloadseite](https://launchpad.net/ares/+download) gibt es den Fix [syringe_0.7.3.0_mo.rar](https://launchpad.net/ares/3.0/3.0p1/+download/syringe_0.7.3.0_mo.rar) für Mental Omega bis 3.3.6. Dafür ist kein Discord-Konto erforderlich.

### Optionaler Startfix für Steam und EA App

Wenn eure Missionen bereits starten, könnt ihr den Fix überspringen. Das Setup enthält die unveränderte MO-Fassung von Syringe. Der Fix lässt sich offline und unabhängig von der Sprache installieren.

1. Schließt Spiel, Launcher und Karteneditor. Wählt im Setup über **Spiel wählen** die `MentalOmegaClient.exe` im Mod-Ordner.
2. Unter **Startfix für Steam und EA App** steht das Ergebnis der Dateiprüfung. Bei einer passenden Installation klickt auf **Startfix installieren**. Bestätigt die [Lizenz für Syringe](Lizenzen/Syringe/license_syringe.txt) nur, wenn ihr die Steam- oder EA-App-Fassung verwendet und mit der Lizenz einverstanden seid.
3. Testet eine Mission. **Deutsch installieren** schaltet Texte und Stimmen ein. Dieser Knopf verändert den Startfix nicht.

Die Erkennung nutzt den Inhalt der Spieldateien. Sie benötigt keinen Zugriff auf euer Steam- oder EA-Konto. Die deutsche EA-Fassung ist als Vergleich hinterlegt. Bei passenden Dateimerkmalen, aber unbekannter Prüfsumme, weist das Setup ausdrücklich auf die Unsicherheit hin. Eine eigenständige Steam-Installation wurde noch nicht im Spiel getestet. Eine fremde `Syringe.exe` wird nie überschrieben. Das Setup fasst weder `gamemd.exe` noch den Karteneditor an.

**Startfix entfernen** stellt die von YSD gesicherte Datei wieder her. **Alles zurücksetzen** stellt zusätzlich die Sprache zurück. Ein zuvor von Hand installierter Fix bleibt in beiden Fällen erhalten. Bei einer beschädigten Sicherung stoppt das Setup. Bewahrt in diesem Fall den Ordner `MO-Deutsch-Sicherung/Ares` auf.


### Installation vorbereiten

- Sichert eigene Änderungen und eure Spielstände. Schließt Spiel, Launcher und Karteneditor.
- Bei einem Update zuerst mit dem zur installierten Version gehörenden Setup **Alles zurücksetzen**. Das [Setup für 0.9.0](https://github.com/Saryx22/mental-omega-deutsch/releases/tag/v0.9.0) bleibt verfügbar.
- Ladet die [Setup-EXE](https://github.com/Saryx22/mental-omega-deutsch/releases/download/v0.9.1/Mental-Omega-Deutsch-0.9.1-Setup.exe) herunter. Der automatische Quellcode-Download enthält nur den Installer-Quellcode, Dokumentation und Hörproben.
- Lasst im Spielordner mindestens 1 GB frei. Das Setup entpackt zunächst in einen temporären Unterordner. Es benötigt Schreibzugriff und führt die Installation offline aus.

## Die Schalter

Wählt im Setup die Datei `MentalOmegaClient.exe`. Kontrolliert den angezeigten Ordner, bevor ihr bestätigt.

| Schalter | Wirkung |
| --- | --- |
| Deutsch installieren | Aktiviert das Stimmenpaket und die deutschen Texte. |
| Deutsche Stimmen einschalten / ausschalten | Wechselt ausschließlich die Einheitenstimmen und Systemmeldungen. Beim Ausschalten hört ihr wieder die Stimmen eurer bisherigen Spielinstallation. |
| Deutsche Texte einschalten / ausschalten | Wechselt ausschließlich das Textarchiv, die Menüdateien und Schaltflächen. |
| Startfix installieren / entfernen | Wechselt ausschließlich die von YSD verwaltete Syringe-Datei und die dazugehörigen Sicherungs- und Lizenzdateien. |
| Alles zurücksetzen | Stellt die gesicherten Originaldateien wieder her und entfernt die Ergänzungen dieser Version. |

Der Stimmen-Schalter befindet sich in der Setup-EXE. Öffnet sie zum Wechseln erneut. Die Sicherung der 43 ersetzten Sprach- und Menüdateien bleibt unter `MO-Deutsch-Sicherung` im Spielordner. Musik, Balance-INI und Spielstände gehören nicht zum Patch.

## Wenn das Setup anhält

- **Andere Version oder eigene Änderung** · Schaltet vor dem Wechsel einen älteren Sprachpatch mit dessen eigener Verwaltung aus. Auch andere Mods können die gleichen Dateien verwenden. Überschreibt keine unbekannten Dateien.
- **Abweichende Ausgangsdaten** · Prüft die Version 3.3.6 und die Archive `langmd.mix` und `expandmo97.mix`. Eine identische Dateigröße allein genügt nicht.
- **Fehlende Sicherung** · Stellt die Originaldateien aus eurer eigenen Sicherung derselben Spielversion wieder her. Behält das Setup nach einer fehlgeschlagenen Wiederherstellung einen Ordner `.mo-de-…` zurück, bewahrt ihn zur Fehleranalyse auf.

Vor einem Spiel- oder Mod-Update **Alles zurücksetzen** und prüfen, ob der Patch zur neuen Version passt.

## Karten und Spielmenü

Für die Kartenliste, die Zufallsauswahl und die Angaben unter der Kartenvorschau ändert das Setup auch feste Beschriftungen in `Resources/clientdx.exe`, `clientogl.exe` und `clientxna.exe` (2.6.10.3). Für Optionen und Dialoge aktualisiert es die Beschriftungen in `DTAConfig.dll` und `ClientGUI.dll` für alle drei Varianten unter `Resources/Binaries`. Es enthält dafür nur die Unterschiede und prüft vorab die drei Originaldateien. Bei einer abweichenden Fassung bricht die Installation ab. **Alles zurücksetzen** stellt die gesicherten Originale wieder her.

Die Karten behalten ihre Dateinamen und Spielerzahlen. Eigennamen können in der deutschen Liste unverändert stehen. Eigene Karten sind von der Übersetzung ausgenommen.
