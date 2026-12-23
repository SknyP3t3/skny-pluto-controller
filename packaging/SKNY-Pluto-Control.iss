; SKNY Labs — native per-user Windows installer
#define AppName "SKNY Pluto Control"
#define AppFullTitle "SKNY LABS — PLUTO CONTROL"
#define AppPublisher "SKNY Labs"
#define AppVersion "0.1.0"
#define AppBuild "SKNY-WPF-20261222.1"
#define AppExe "SKNY.PlutoControl.exe"

[Setup]
AppId={{DB032FD4-FBC5-51BC-A738-0DE9C5FBA03D}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppFullTitle} {#AppVersion}
AppPublisher={#AppPublisher}
AppComments=Native RF control and experimentation console. Native radio I/O is not implemented; displays and radio states are simulated.
VersionInfoCompany={#AppPublisher}
VersionInfoDescription=SKNY Labs PlutoSDR and SDRangel Control Center
VersionInfoProductName={#AppName}
VersionInfoProductVersion=0.1.0.0
VersionInfoTextVersion=0.1.0.0
VersionInfoVersion=0.1.0.0
VersionInfoCopyright=Copyright © 2026 SKNY Labs
DefaultDirName={autopf}\SKNY Labs\SKNY Pluto Control
DefaultGroupName=SKNY Labs\SKNY Pluto Control
UsePreviousAppDir=yes
UsePreviousGroup=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=
OutputDir=..\artifacts
OutputBaseFilename=SKNY-Pluto-Control-Setup
; Inno Setup applies this icon to the combined setup/uninstall executable.
SetupIconFile=..\app\native\SKNY.PlutoControl\Assets\SknyLabs.ico
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}
WizardImageFile=assets\SKNY-Setup-Wizard.bmp
WizardSmallImageFile=assets\SKNY-Setup-Small.bmp
WizardStyle=modern
InfoBeforeFile=..\app\native\SKNY.PlutoControl\THIRD_PARTY_NOTICES.txt
MinVersion=10.0.17763
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
Compression=lzma2/max
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
AppMutex=Local\SKNYLabs.SKNYPlutoControl.Mutex
CreateUninstallRegKey=yes
Uninstallable=yes
DisableFinishedPage=no
DisableProgramGroupPage=no
ShowLanguageDialog=no
SetupLogging=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\artifacts\portable\*"; DestDir: "{app}"; Excludes: "*.pdb,*.log,SKNY-Pluto-Control-diagnostics-*.json"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\app\native\SKNY.PlutoControl\THIRD_PARTY_NOTICES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\SKNY Pluto Control"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"; IconFilename: "{app}\{#AppExe}"; AppUserModelID: "SKNYLabs.SKNYPlutoControl"; Comment: "SKNY RF Control & Experimentation Console"
Name: "{group}\Third-Party Notices"; Filename: "{app}\THIRD_PARTY_NOTICES.txt"; WorkingDir: "{app}"
Name: "{autodesktop}\SKNY Pluto Control"; Filename: "{app}\{#AppExe}"; WorkingDir: "{app}"; IconFilename: "{app}\{#AppExe}"; AppUserModelID: "SKNYLabs.SKNYPlutoControl"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent unchecked

[Code]
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  RemoveData: Boolean;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    RemoveData := MsgBox(
      'Installed SKNY binaries and shortcuts have been removed.' #13#10#13#10 +
      'Do you also want to permanently delete your SKNY configuration, custom presets, logs, diagnostics, and recordings?' #13#10#13#10 +
      'Choose No to preserve all user data for a future installation.',
      mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES;
    if RemoveData then
    begin
      DelTree(ExpandConstant('{userappdata}\SKNY Labs\SKNY Pluto Control'), True, True, True);
      DelTree(ExpandConstant('{userlocalappdata}\SKNY Labs\SKNY Pluto Control'), True, True, True);
      DelTree(ExpandConstant('{userdocs}\SKNY Pluto Control\Recordings'), True, True, True);
    end;
  end;
end;
