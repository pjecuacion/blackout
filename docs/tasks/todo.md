# Plan: Dim mode for Blackout

Status: done (v1.1.0, 2026-12-17).

## Why

Right now Blackout only does full black. While recording on webcam, sometimes
you want to cut almost all screen glow from your face while still dimly seeing
your script, recording controls, or notes — and still clicking and typing
normally.

## Scope

- [x] Add a **Dim screens** mode (`Ctrl + Alt + D`) alongside full **Black out
      screens** (`Ctrl + Alt + B`).
  - Pressing `Ctrl + Alt + D` toggles dim on and off.
  - Pressing `Ctrl + Alt + B` while dimmed switches straight to full blackout
    (and pressing `Ctrl + Alt + D` while blacked out switches straight to dim).
  - Left-clicking the tray icon still toggles full blackout (and turns dim off
    if dim is active).
- [x] While dimmed, you can still click, type, and use `Esc` in your apps
      normally (the dark cover lets mouse clicks pass straight through, keeps
      the mouse pointer visible, and does not grab `Esc`).
- [x] Add a **Dim level** submenu in the tray menu with four presets:
      **70%**, **85%** (default), **92%**, and **96%** dark.
  - Saved automatically in Windows settings (same place as skipped screens, so
    uninstall still cleans it up).
  - Changing the level while dim is already on updates the screen right away.
- [x] Respect **Screens to cover** so unticked screens stay bright in both modes.
- [x] Keep screens awake while dim is on (same as full blackout), and restore
      normal sleep settings when turned off.
- [x] Update the startup balloon tip and tray tooltip to mention both
      `Ctrl + Alt + B` (blackout) and `Ctrl + Alt + D` (dim).
- [x] Bump version to `1.1.0` in `src/AssemblyInfo.cs`, update
      `docs/changelog_plain.md`, `docs/changelog_tech.md`, and `README.md`.
- [x] Rebuild `Blackout.exe` and `dist/Blackout-Setup.exe`.

## Non-goals

- Custom slider / popup window for picking any percentage (presets keep the app
  simple and tray-only).
- Changing how full blackout works (`Ctrl + Alt + B`, 3-second hint, deep black,
  `Esc` to exit).
- Separate per-screen dim levels.

## How it will be tested

- `tests/unit/version-single-source.test.ps1`: version `1.1.0` matches across
  `AssemblyInfo.cs`, `installer.iss`, and both changelogs.
- `tests/unit/dim-settings.test.ps1`: dim level saves, loads, and falls back to
  default (85%) cleanly without leaving test data in the Registry.
- `tests/integration/blackout-covers.test.ps1`: existing full-blackout test
  still passes.
- `tests/integration/dim-mode.test.ps1`: turns dim on with `Ctrl + Alt + D`,
  checks the screen gets much darker (not pure black, not full brightness),
  checks `Esc` does not turn dim off, checks `Ctrl + Alt + D` brings full
  brightness back.
- `tests/integration/installer-roundtrip.test.ps1`: verify install and clean
  uninstall still pass.

## Review

- Built as planned. Dim mode uses click-through semi-transparent covers
  (`WS_EX_TRANSPARENT | WS_EX_LAYERED`) so it works identically whether all
  screens or only some screens are ticked, keeps the mouse pointer visible and
  clicks passing straight through, and leaves `Esc` untouched.
- Unit and integration tests verified: version single-source, dim settings
  persistence/validation, dim mode brightness & `Esc` pass-through, full
  blackout coverage, and installer round-trip.
