[Setup]
AppName=Smart Travel Guide
AppVersion=1.0
DefaultDirName={localappdata}\SmartTravel
DefaultGroupName=Smart Travel Guide
DisableDirPage=no
PrivilegesRequired=lowest
OutputDir={userdesktop}
OutputBaseFilename=SmartTravel_Setup
Compression=lzma
SolidCompression=yes

[Files]
Source: "C:\Users\Sıla\source\repos\smart-travel-planner\publish\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{autoprograms}\Smart Travel Guide"; Filename: "{app}\SmartTravel.Desktop.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\Smart Travel Guide"; Filename: "{app}\SmartTravel.Desktop.exe"; WorkingDir: "{app}"

[Run]
Filename: "{app}\SmartTravel.Desktop.exe"; WorkingDir: "{app}"; Description: "Uygulamayı başlat"; Flags: nowait postinstall skipifsilent
