# Cursor Halo 1.0.4

Plugin für XIVLauncher mit Dalamud API 15. Der Ring folgt dem Klickpunkt. Das Plugin zeichnet keinen eigenen Mauszeiger und verändert keine Eingaben.

## Installation und Updates

1. Falls Cursor Halo bereits als Entwicklungs-DLL läuft, in `/xlplugins` deaktivieren und den Eintrag unter `/xlsettings` → **Experimental → Dev Plugin Locations** entfernen. Die Konfiguration behalten.
2. Unter **Custom Plugin Repositories** den [gemeinsamen Feed](https://raw.githubusercontent.com/Shintaxo/FFXIV-Plugins/main/pluginmaster.json) einmalig hinzufügen und aktivieren, sofern er noch fehlt.
3. In `/xlplugins` die Liste aktualisieren und **Cursor Halo** installieren. Weitere Releases erscheinen dort als Updates.

**Freeze on left/right press** hält den Ring an der letzten Position vor dem Klick fest. Das Plugin liest dafür den Zustand beider Maustasten über Windows, solange FFXIV im Vordergrund ist. Auch beim Ziehen von Spielmenüs kann der Ring stehen bleiben. Der Cursor selbst bleibt frei beweglich. Die Option lässt sich über `/cursorhalo` abschalten.

Mit simulierten Eingaben getestet. Der Test im Spiel steht aus.

## Verwendung

- **Show only in combat** blendet den Ring samt Glow außerhalb von Kämpfen aus. Der Spielcursor bleibt unverändert. Die Option ist standardmäßig aus.
- `/cursor` oder `/cursorhalo` öffnet oder schließt die Einstellungen. Änderungen werden automatisch gespeichert.
- `/cursor on`, `/cursor off` und `/cursor toggle` steuern die Anzeige. Falls ein anderes Plugin `/cursor` belegt, funktionieren diese Befehle auch mit `/cursorhalo`.
- **Ring color** und **Glow color** öffnen per Klick auf das Farbfeld die Farbauswahl mit Transparenz. **Cycle ring colors** wechselt die Ringfarbe alle acht Sekunden durch das gesamte Spektrum.
- **Glow** aktiviert einen separaten Lichtschein. **Pulse glow** lässt ihn sanft pulsieren. Bei kleinen Radien wird die Ausdehnung begrenzt, damit die Mitte frei bleibt.
- **Restore defaults** setzt den Ring auf Warmweiß, 21 px Radius und 3 px Stärke ohne Effekte zurück.

Der Ring erscheint nach dem Login bei sichtbarem Spielcursor. Zum Entfernen das Plugin in `/xlplugins` deinstallieren.

## Build

.NET 10 SDK und Dalamud API 15. Bei abweichendem Installationspfad DALAMUD_HOME auf den Ordner mit Dalamud.dll setzen. Im Quellordner `dotnet build -c Release` ausführen. Ausgabe unter bin/Release.

[Dalamud-Dokumentation](https://dalamud.dev/faq/getting-started/)
