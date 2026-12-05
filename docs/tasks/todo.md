# Plan: Windows installer for Blackout (for princeapps.app)

Status: done, released as v1.0.0 on 2026-12-05.

## Why

Blackout will be offered to other people on princeapps.app. A stranger needs a
normal "download, click, done" setup, a Start menu entry and a clean uninstall.
It also fixes a real weak spot: "Start with Windows" remembers where the .exe
sits, so it breaks if someone runs it from Downloads and later moves it. An
installer puts the .exe in one fixed place.

## Scope

- [x] Give the app a version, in one place: `src/AssemblyInfo.cs`
      (`AssemblyVersion`), starting at 1.0.0. Show it in the tray menu.
- [x] Add an app icon file (`assets/app_icon.ico`) made from the tray icon
      drawing, used for the .exe, the installer and the Start menu.
- [x] `packaging/installer.iss` (Inno Setup 6, already on this PC), same style
      as the other apps, but:
  - installs for the current user only, so no admin prompt
  - a "Start with Windows" tick-box in the setup (on by default)
  - closes a running Blackout before updating or uninstalling
  - uninstall removes the startup entry and the saved settings
- [x] `docs/EULA.txt` shown in the setup (short, plain: free, no warranty).
- [x] `packaging/build.ps1`: builds the .exe, then `Blackout-Setup.exe` in `dist/`.
- [x] Changelogs (`docs/changelog_plain.md`, `docs/changelog_tech.md`) and README.
- [x] Release: tag `v1.0.0`, attach `Blackout-Setup.exe` to a GitHub release.

## Non-goals

- The princeapps.app page itself (separate task in the `princeapps` repo).
- Code signing (see open questions).
- Auto-update, licence keys, payment.
- Any change to how blackout itself works.

## Tests

- `tests/unit/version-single-source.test.ps1`: the version in
  `AssemblyInfo.cs`, `installer.iss` and both changelogs match.
- `tests/integration/installer-roundtrip.test.ps1`: silent install to a temp
  folder, check the .exe, the uninstall entry and the startup entry exist;
  silent uninstall, check all three are gone and no settings are left behind.
- Existing `tests/integration/blackout-covers.test.ps1` still passes.
- By hand once: run the setup with clicks, sign out and in, confirm it starts.

## Open questions (answered 2026-12-05: free; ship unsigned; public GitHub release)

1. Free or paid? The plan assumes free.
2. Signing: without a paid code-signing certificate, Windows shows a blue
   "Windows protected your PC" warning on first run. Ship unsigned for now?
3. Is the GitHub repo public? The download link needs a public home (a public
   GitHub release, or the file hosted by the website).

## Review

- Built as planned. All three tests pass (version, install and uninstall
  round trip, screen cover).
- Change from the plan: the installer has no version typed in at all. The build
  script reads it from `src/AssemblyInfo.cs` and passes it in, so there is truly
  one place to edit.
- The round-trip test uses its own install ID and a temp folder, and puts the
  PC's own startup entry and settings back, so it is safe to run on a PC that
  has Blackout installed for real.
- Not tested by a machine: clicking through the setup by hand, and a real
  sign-out and sign-in.
- Left open: code signing (SmartScreen warning), and the princeapps.app page.