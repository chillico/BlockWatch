; Inno Setup script for BlockWatch.
;
; The app is published self-contained and single-file, so there is exactly one payload
; file and no .NET runtime prerequisite - the installer's whole job is to put it
; somewhere sensible, add shortcuts, and register an uninstaller.
;
; Build:  ISCC.exe /DAppVersion=1.0.2 installer\BlockWatch.iss
; Expects the published exe at ..\publish\BlockWatch.exe and writes to ..\dist\ .

#define AppName "BlockWatch"
#define AppPublisher "Chillico Enterprises"
#define AppUrl "https://github.com/chillico/BlockWatch"

#ifndef AppVersion
  #define AppVersion "0.0.0"
#endif

[Setup]
; Never change AppId - it is how Windows recognises an existing install as the same
; product and offers an upgrade rather than a second entry in Add/Remove Programs.
AppId={{ACBB9F53-C6D3-486B-8793-615D3C60882F}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
VersionInfoVersion={#AppVersion}

; Per-user install into %LOCALAPPDATA%\Programs, which needs no administrator rights and
; so raises no UAC prompt. For a small personal utility that is a friendlier first run
; than an elevation dialog, and it keeps the settings file and the app in the same
; per-user world.
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\BlockWatch.exe
UninstallDisplayName={#AppName} {#AppVersion}

ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

OutputDir=..\dist
OutputBaseFilename=BlockWatch-Setup-{#AppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
LicenseFile=..\LICENSE

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\publish\BlockWatch.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\BlockWatch.exe"
Name: "{group}\Uninstall {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\BlockWatch.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\BlockWatch.exe"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent

; Deliberately NOT removing %APPDATA%\BlockWatch\settings.json on uninstall - the alert
; checkboxes are the user's data, and an upgrade should not silently reset them.
