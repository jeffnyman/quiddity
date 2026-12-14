; Cosm's installer for Windows, made with Inno Setup 6 (https://jrsoftware.org/isinfo.php).
; tools/cosm/package.sh publishes Cosm and runs this, giving the version, the version as
; four numbers, and the folder of what is installed:
;
;   ISCC /DAppVersion=0.7.0 /DFileVersion=0.7.0.0 /DSourceDir=...\cosm-0.7.0-win-x64 /DOutputDir=... cosm.iss
;
; It installs for the user running it, with no administrator's rights, into their own
; programs folder, with Cosm in the Start menu and, if asked, on the desktop. Settings >
; Apps uninstalls it; the user's settings and the manuals made from its sources are kept.

#ifndef AppVersion
  #error AppVersion is not defined: run tools/cosm/package.sh
#endif

[Setup]
AppId={{A94CDDE0-C4EF-40C0-994C-BC67A9A2743B}
AppName=Cosm
AppVersion={#AppVersion}
AppVerName=Cosm {#AppVersion}
AppPublisher=Quiddity
AppPublisherURL=https://github.com/jeffnyman/quiddity
VersionInfoVersion={#FileVersion}
DefaultDirName={autopf}\Cosm
DefaultGroupName=Cosm
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#OutputDir}
OutputBaseFilename=cosm-{#AppVersion}-setup
SetupIconFile=..\..\assets\quiddity-icon.ico
UninstallDisplayIcon={app}\cosm.exe
UninstallDisplayName=Cosm
LicenseFile=..\..\LICENSE
WizardStyle=modern
Compression=lzma2
SolidCompression=yes

[Tasks]
Name: "desktopicon"; Description: "A shortcut on the desktop"; Flags: unchecked

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Cosm"; Filename: "{app}\cosm.exe"
Name: "{autodesktop}\Cosm"; Filename: "{app}\cosm.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\cosm.exe"; Description: "Start Cosm"; Flags: nowait postinstall skipifsilent
