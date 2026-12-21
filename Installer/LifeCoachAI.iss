[Setup]
AppId=LifeCoachAI.CagriDemir
AppName=LifeCoach AI
AppVersion=1.0.0
AppPublisher=Cagri Demir
DefaultDirName={localappdata}\Programs\LifeCoachAI
DefaultGroupName=LifeCoach AI
OutputDir=Output
OutputBaseFilename=LifeCoachAI_Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\LifeCoachAI.UI.exe
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaustu kisayolu olustur"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\LifeCoach AI"; Filename: "{app}\LifeCoachAI.UI.exe"
Name: "{autodesktop}\LifeCoach AI"; Filename: "{app}\LifeCoachAI.UI.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\LifeCoachAI.UI.exe"; Description: "LifeCoach AI uygulamasini baslat"; Flags: nowait postinstall skipifsilent
