# Blackout

A small Windows tray app that turns every monitor black while you record with a
webcam, so the glow from the screens does not light your face.

## Use it

1. Download `Blackout-Setup.exe` from the
   [latest release](https://github.com/pjecuacion/blackout/releases/latest) and
   run it. A small monitor icon appears in the tray near the clock.
   Windows may show a blue "Windows protected your PC" box because the file is
   not signed: click **More info**, then **Run anyway**.
2. Press **Ctrl + Alt + B** to black out every screen and hide the mouse pointer.
3. Press **Ctrl + Alt + B** again, or **Esc**, to bring everything back.
4. Or press **Ctrl + Alt + D** to heavily dim your screens while still seeing
   and clicking your apps normally (press **Ctrl + Alt + D** again to undim).

A grey hint with the exit keys shows for 3 seconds in blackout mode, then the
screens go fully black. Start your take after that.

Right-click the tray icon for more:

- **Dim screens**: heavy dim with click-through (`Ctrl + Alt + D`).
- **Dim level**: pick **70%**, **85%** (default), **92%**, or **96%** dark.
- **Screens to cover**: untick a screen to leave it on (for a script, say).
- **Turn screens fully off**: real power-off. Any mouse move wakes them.
- **Start with Windows**.

## How it works

- A pure black, always-on-top window covers each ticked screen. It never takes
  focus, so the recording app keeps running underneath.
- When every screen is ticked, Windows is also told to draw every colour as
  black. This beats other always-on-top widgets that jump above the cover.
  Windows undoes it by itself if the app closes.
- Windows is stopped from sleeping the screens while blackout is on.

## Things to know

- Normal LCD screens still leak a faint grey glow when showing black.
- A recording *of your screen* also comes out black while blackout is on.
  A webcam recording is not affected.

## Build

Nothing to install. It uses the C# compiler that ships inside Windows:

```powershell
.\build.ps1
```

To make the setup file too (`dist\Blackout-Setup.exe`), install
[Inno Setup 6](https://jrsoftware.org/isdl.php) and run:

```powershell
.\packaging\build.ps1
```

The version number lives in one place, `src\AssemblyInfo.cs`.

## Test

Blacks out the screens for about 6 seconds and checks they are pure black:

```powershell
.\tests\integration\blackout-covers.test.ps1
```

## Privacy and licence

Blackout does not collect or send any data and never uses the internet. Its
only saved settings (which screens to skip, your dim level, and whether to
start with Windows) stay on your computer.

Free and open source under the [MIT licence](LICENSE).

