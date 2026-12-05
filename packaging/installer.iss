; Setup file for Blackout. Build it with packaging\build.ps1, which passes in
; the version from src\AssemblyInfo.cs. Do not type a version number here.

#define AppName "Blackout"
#define AppPublisher "pjecuacion"
#define AppURL "https://princeapps.app"
#define AppExeName "Blackout.exe"
#define RunKey "Software\Microsoft\Windows\CurrentVersion\Run"

#ifndef AppVersion
  #error No version given. Build with packaging\build.ps1 instead.
#endif

; The tests pass their own AppId so they never touch a real install.
#ifndef AppId
  #define AppId "{{3EFB73B2-9953-451D-A67D-F1621148F282}"
#endif

#ifndef OutputName
  #define OutputName "Blackout-Setup"
#endif

[Setup]
AppId={#AppId}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
AppUpdatesURL={#AppURL}
VersionInfoVersion={#AppVersion}
; Installs for the current user only, so Windows never asks for an admin password.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#AppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#AppExeName}
SetupIconFile=..\assets\app_icon.ico
LicenseFile=..\LICENSE
OutputDir=..\dist
OutputBaseFilename={#OutputName}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64compatible
; Blackout has no normal window to close, so the [Code] below stops it instead.
CloseApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "autostart"; Description: "Start {#AppName} when I sign in to Windows"
Name: "desktopicon"; Description: "Create a desktop icon"; Flags: unchecked

[InstallDelete]
; The first release installed its licence under this name.
Type: files; Name: "{app}\EULA.txt"

[Files]
Source: "..\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Registry]
; Same entry the app's own "Start with Windows" menu item writes.
Root: HKCU; Subkey: "{#RunKey}"; ValueType: string; ValueName: "{#AppName}"; \
  ValueData: """{app}\{#AppExeName}"""; Tasks: autostart

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Start {#AppName} now"; Flags: nowait postinstall skipifsilent

[Code]
// Blackout lives in the tray with no window to close, so stop it by name.
procedure StopBlackout;
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#AppExeName}', '',
    SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(500);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  StopBlackout;
  Result := '';
end;

// Leave nothing behind: the startup entry may have been added later from the
// tray menu, and the app keeps its settings under its own registry key.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep = usUninstall then
  begin
    StopBlackout;
    RegDeleteValue(HKEY_CURRENT_USER, '{#RunKey}', '{#AppName}');
    RegDeleteKeyIncludingSubkeys(HKEY_CURRENT_USER, 'Software\BlackoutApp');
  end;
end;
