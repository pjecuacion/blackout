# Changelog (technical)

## [1.0.1] - 2026-12-05

### Files

- `LICENSE` (new): MIT.
- `docs/EULA.txt` removed; its terms conflicted with MIT.
- `packaging/installer.iss`: `LicenseFile` is now `..\LICENSE`, installed as `LICENSE.txt`.
- `src/AssemblyInfo.cs`: 1.0.1.

### Migration

- None. Installing 1.0.1 over 1.0.0 removes the old `EULA.txt` (`[InstallDelete]`).

## [1.0.0] - 2026-12-05

### Files

- `src/AssemblyInfo.cs` (new): `AssemblyVersion`, the single home of the version.
- `src/TrayApp.cs`: disabled "Blackout x.y.z" item at the top of the tray menu.
- `build.ps1`: embeds `assets/app_icon.ico` with `/win32icon`.
- `assets/app_icon.ico` (new), drawn by `tools/make-icon.ps1` (new).
- `packaging/installer.iss` (new): Inno Setup 6 script. Per-user install
  (`PrivilegesRequired=lowest`), `autostart` and `desktopicon` tasks. `[Code]`
  stops `Blackout.exe` with `taskkill` before install and uninstall, and on
  uninstall deletes the `Run\Blackout` value and `HKCU\Software\BlackoutApp`.
- `packaging/build.ps1` (new): builds the exe, then `dist/Blackout-Setup.exe`.
- `packaging/common.ps1` (new): `Get-BlackoutVersion`, `Get-IsccPath`.
- `docs/EULA.txt` (new), shown by the setup and copied to the install folder.
- `tests/unit/version-single-source.test.ps1`,
  `tests/integration/installer-roundtrip.test.ps1` (new).

### Interface changes

- `installer.iss` takes `/DAppVersion=` (required) and `/DAppId=`,
  `/DOutputName=` (optional, used by the tests).
- Registry use is unchanged: `HKCU\...\Run\Blackout` and `HKCU\Software\BlackoutApp`.

### Migration

- None. A copy run straight from a folder keeps working. If its "Start with
  Windows" was on, installing with the startup box ticked repoints it to the
  installed copy.

### Known limits

- The setup file and the exe are not code-signed, so Windows SmartScreen warns
  on first run.
- Updating with the startup box left ticked turns startup back on, even if it
  was turned off from the tray menu.
