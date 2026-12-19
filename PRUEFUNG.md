# Prüfbericht für 0.9.0

## Was getestet wurde

Die Setup-EXE und ein zweiter Build aus dem veröffentlichten Quellcode haben jeweils dieselben 24 automatisierten Tests durchlaufen. Testziel war ein isolierter Ordner mit den benötigten Originaldateien von Mental Omega 3.3.6 und dem deutschen Yuris Rache. Die Prüfung verwendet den Installationscode der EXE. Sie startet kein Gefecht.

| Bereich | Ergebnis |
| --- | --- |
| Erstinstallation | 136 Zieldateien stimmen bytegenau mit dem Referenzstand überein. |
| Getrennte Schalter | Stimmen und Texte einzeln ein- und ausgeschaltet. Die jeweils andere Auswahl blieb erhalten. |
| Wiederholung | Erneutes Installieren und Zurücksetzen desselben Stands blieb ohne weitere Änderung. |
| Fremde Dateien | Abweichende Audiodateien, Schaltfläche, Sicherung und falsche Version führten zum Abbruch. |
| Beschädigte Ausgangsdaten | Gekürztes Spracharchiv und gezielte Einzelbyte-Änderungen in zwei Archiven erkannt. |
| Abbruch während der Übernahme | Bei gesperrter Menüdatei wurden die bereits übernommenen Änderungen zurückgerollt. |
| Wiederherstellung | Alle 29 ersetzten Dateien entsprechen wieder dem Original. Die 107 Zusatzdateien wurden entfernt. Testdateien für Musik, Balance, Spielstand und eigene Notizen blieben unverändert. |

## Sprachprüfung

Der Audiotest hat die Daten aus dem fertigen Spielarchiv und den einzelnen Meldungen wieder ausgelesen. Geprüft wurden 2.939 Einheitenaufnahmen und 104 Systemmeldungen mit insgesamt 4.166 Zuordnungen in den erfassten Spieltabellen. Alle 3.043 Tonspuren stimmten einschließlich der Stille am Anfang und Ende mit den vorgesehenen Exporten überein. Es gab keine zwei vollständigen, bitgleichen Tonspuren unter verschiedenen Kennungen.

Für die Sprachprüfung wurden 10.576 Wortpositionen mit dem Solltext abgeglichen. Zusätzliche Tests betrafen Lautstärken, Zischlaute, Verschlusslaute, digitale Aussetzer und auffällig kurze Endungen. Die höchste mit vierfacher Abtastrate geschätzte Spitze lag bei rund −1 dBTP. Die gemessene Lautheit einzelner Aufnahmen weicht durch Pausen und die Begrenzung von Spitzen vom Original ab.

In einem simulierten Belastungstest mit Explosionsgeräuschen fiel bei 21 Aufnahmen die Ähnlichkeit der automatischen Transkription zum Solltext um mindestens 25 Prozentpunkte. Kurze Rufe sind besonders empfindlich. Die Messung stellt weder einen Hörtest im Spiel noch einen Nachweis von 21 fehlerhaften Aufnahmen dar.

## Bekannte Grenzen

- In den Entwicklungstabellen blieben 296 Kennungen ohne neue Vertonung, darunter Schreie, Lachen und verfremdete Laute. Für 14 weitere Kennungen war keine eindeutige Quelle vorhanden.
- Ein Teil der Texte ist weiterhin englisch. Auch Aussprache, Klangfarbe und Akzente können je nach Rolle schwanken. Die automatische Erkennung kann einzelne Wörter und Endungen falsch zuordnen.
- Offen bleiben der vollständige Durchlauf im Spiel, der Mehrspieler, das Verhalten des Updaters und andere Spielversionen. Die Synchronisation betrifft keine Filmtonspuren.
