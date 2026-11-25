# Blackout

A small Windows tray app that turns every monitor black while you record with a
webcam, so the glow from the screens does not light your face.

## Use it

1. Build it once (see below), then double-click `Blackout.exe`. A small monitor
   icon appears in the tray near the clock.
2. Press **Ctrl + Alt + B** to black out every screen and hide the mouse pointer.
3. Press **Ctrl + Alt + B** again, or **Esc**, to bring everything back.

A grey hint with the exit keys shows for 3 seconds, then the screens go fully
black. Start your take after that.

Right-click the tray icon for more:

- **Screens to black out**: untick a screen to leave it on (for a script, say).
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

## Test

Blacks out the screens for about 6 seconds and checks they are pure black:

```powershell
.\tests\integration\blackout-covers.test.ps1
```
