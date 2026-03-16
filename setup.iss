; AudioChanger Installation Script
; Requires Inno Setup 6.2 or later

[Setup]
AppId={{A1B2C3D4-5E6F-7890-ABCD-EF1234567890}
AppName=AudioChanger
AppVersion=1.0.0
AppPublisher=AudioChanger
DefaultDirName={pf}\AudioChanger
DefaultGroupName=AudioChanger
AllowNoIcons=yes
OutputBaseFilename=AudioChanger-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\AudioChanger.exe
ChangesAssociations=no
DisableDirPage=no
DisableProgramGroupPage=no
DisableFinishedPage=no
DisableWelcomePage=no

[Languages]
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "바탕화면 바로 가기 만들기"; GroupDescription: "추가 아이콘:"
Name: "autostart"; Description: "시작 시 자동 시작"; GroupDescription: "시작 옵션:"

[Files]
Source: "bin\Release\net8.0-windows7.0\AudioChanger.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\AudioChanger.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\AudioSwitcher.AudioApi.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\AudioSwitcher.AudioApi.CoreAudio.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\Hardcodet.NotifyIcon.Wpf.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\AudioChanger.deps.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\Release\net8.0-windows7.0\AudioChanger.runtimeconfig.json"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\AudioChanger"; Filename: "{app}\AudioChanger.exe"; Parameters: "--settings"; IconFilename: "{app}\AudioChanger.exe"
Name: "{autodesktop}\AudioChanger"; Filename: "{app}\AudioChanger.exe"; Parameters: "--settings"; Tasks: desktopicon

[Run]
Filename: "{app}\AudioChanger.exe"; Description: "AudioChanger 실행"; Flags: nowait postinstall skipifsilent

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "AudioChanger"; ValueData: """{app}\AudioChanger.exe"""; Flags: uninsdeletevalue; Check: IsTaskSelected('autostart')

[InstallDelete]
Type: files; Name: "{app}\config.json"
Type: files; Name: "{app}\hotkey_log.txt"

[UninstallDelete]
Type: filesandordirs; Name: "{commonappdata}\AudioChanger"