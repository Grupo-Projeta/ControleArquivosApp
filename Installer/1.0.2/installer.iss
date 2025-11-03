[Setup]
AppName=ControleArquivosApp
AppVersion=1.0.2
DefaultDirName={pf}\ControleArquivosApp
DefaultGroupName=ControleArquivosApp
UninstallDisplayIcon={app}\ControleArquivosApp.exe
OutputDir=Output
OutputBaseFilename=ControleArquivosAppInstaller
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64

[Files]
Source: "C:\dev\Planos Urbanos\ControleArquivosApp\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\ControleArquivosApp.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{commondesktop}\ControleArquivosApp"; Filename: "{app}\ControleArquivosApp.exe"
Name: "{group}\ControleArquivosApp"; Filename: "{app}\ControleArquivosApp.exe"

[Run]
Filename: "{app}\ControleArquivosApp.exe"; Description: "Executar ControleArquivosApp agora"; Flags: nowait postinstall skipifsilent