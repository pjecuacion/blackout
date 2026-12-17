# Changelog (technical)

## [1.1.0] - 2026-12-17

### Files

- `src/Native.cs`: added `VK_D`, `WS_EX_TRANSPARENT`, and `WS_EX_LAYERED`.
- `src/HotkeyWindow.cs`: added `DimId` (`Ctrl + Alt + D`) registration and cleanup.
- `src/Settings.cs`: added `DimPresets` (`70, 85, 92, 96`), `DefaultDimLevel`
  (`85`), and `DimLevel` registry property (`HKCU\Software\BlackoutApp\DimLevel`,
  `REG_DWORD`).
- `src/BlackoutForm.cs`: added `opacity` and `clickThrough` parameters plus
  `SetOpacity(double)` for live dim-level updates; applies `WS_EX_TRANSPARENT |
  WS_EX_LAYERED` when `clickThrough` is true.
- `src/Blackouter.cs`: added `CoverMode` (`Off`, `Blackout`, `Dim`),
  `TurnOn(CoverMode)`, and `SetDimLevel(int)`; dim mode keeps the cursor
  visible, skips `DeepBlack` and `Esc` capture, and still prevents display
  sleep.
- `src/TrayApp.cs`: added `Dim screens` (`Ctrl + Alt + D`) and `Dim level`
  submenu; renamed `Screens to black out` to `Screens to cover`.
- `src/AssemblyInfo.cs`: 1.1.0.
- `tests/unit/dim-settings.test.ps1` and `tests/integration/dim-mode.test.ps1`
  (new).

### Interface changes

- Registry: adds `DimLevel` (`REG_DWORD`) under `HKCU\Software\BlackoutApp`
  (automatically removed by uninstall).

### Migration

- None. Existing installations default to `DimLevel = 85`.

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
