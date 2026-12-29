; Inno Setup 6. Build HeadsetToggle.exe with build.ps1 first.
#define AppVersion GetVersionNumbersString("HeadsetToggle.exe")
#define AppVersion Copy(AppVersion, 1, RPos(".", AppVersion) - 1)

[Setup]
AppId={{6D0B7C1E-52B4-4C0B-9C39-2B1E7E1C7A55}
AppName=HeadsetToggle
AppVersion={#AppVersion}
AppPublisher=henrykbrzoska
AppPublisherURL=https://github.com/henrykbrzoska/HeadsetToggle
DefaultDirName={localappdata}\Programs\HeadsetToggle
DisableProgramGroupPage=yes
DisableDirPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0.22000
OutputDir=.
OutputBaseFilename=HeadsetToggle-{#AppVersion}-setup
SetupIconFile=HeadsetToggle.ico
UninstallDisplayIcon={app}\HeadsetToggle.exe
CloseApplications=no
WizardStyle=modern

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"
Name: "pl"; MessagesFile: "compiler:Languages\Polish.isl"

[CustomMessages]
en.Autostart=Start with Windows
pl.Autostart=Uruchamiaj z Windows

[Tasks]
Name: "autostart"; Description: "{cm:Autostart}"

[Files]
Source: "HeadsetToggle.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\HeadsetToggle"; Filename: "{app}\HeadsetToggle.exe"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "HeadsetToggle"; ValueData: """{app}\HeadsetToggle.exe"""; Tasks: autostart

[Run]
Filename: "{app}\HeadsetToggle.exe"; Description: "{cm:LaunchProgram,HeadsetToggle}"; Flags: nowait postinstall

[Code]
procedure StopTray;
var
  Code: Integer;
begin
  if FileExists(ExpandConstant('{app}\HeadsetToggle.exe')) then
    Exec(ExpandConstant('{app}\HeadsetToggle.exe'), '--quit', '', SW_HIDE, ewWaitUntilTerminated, Code);
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  StopTray;
  Result := '';
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
begin
  if Step = usUninstall then
    StopTray;
  if Step = usPostUninstall then
  begin
    RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'HeadsetToggle');
    RegDeleteKeyIncludingSubkeys(HKCU, 'Software\HeadsetToggle');
  end;
end;
