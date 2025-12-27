; =============================================
;   FireSecurity Installer (x86/x64 + .NET 4.8 + e_sqlite3 in two locations)
; =============================================

[Setup]
AppName=FireSecurity
AppVersion=1.0
DefaultDirName=C:\FireSecurity
DefaultGroupName=FireSecurity
OutputBaseFilename=FireSecurity_Installer
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
SetupIconFile="D:\VisualStudio\FireSecurity\Images\FireSecurity.ico"
WizardStyle=modern
UninstallDisplayIcon="{app}\FireSecurity.exe"

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Files]
; --- Основные бинарники ---
Source: "D:\VisualStudio\FireSecurity\bin\x86\Release\*"; DestDir: "{app}"; \
    Check: not Is64BitInstallMode; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "D:\VisualStudio\FireSecurity\bin\x64\Release\*"; DestDir: "{app}"; \
    Check: Is64BitInstallMode; Flags: ignoreversion recursesubdirs createallsubdirs

; --- Общие файлы ---
Source: "D:\VisualStudio\FireSecurity\FSBase.db"; DestDir: "{app}"; Flags: ignoreversion
Source: "D:\VisualStudio\FireSecurity\Alarm.wav"; DestDir: "{app}"; Flags: ignoreversion

; --- e_sqlite3.dll для x86 ---
; 1. В подпапку packages
Source: "D:\VisualStudio\FireSecurity\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x86\native\e_sqlite3.dll"; \
    DestDir: "{app}\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x86\native"; \
    Check: not Is64BitInstallMode; Flags: ignoreversion recursesubdirs createallsubdirs
; 2. В корень
Source: "D:\VisualStudio\FireSecurity\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x86\native\e_sqlite3.dll"; \
    DestDir: "{app}"; \
    Check: not Is64BitInstallMode; Flags: ignoreversion

; --- e_sqlite3.dll для x64 ---
; 1. В подпапку packages
Source: "D:\VisualStudio\FireSecurity\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x64\native\e_sqlite3.dll"; \
    DestDir: "{app}\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x64\native"; \
    Check: Is64BitInstallMode; Flags: ignoreversion recursesubdirs createallsubdirs
; 2. В корень
Source: "D:\VisualStudio\FireSecurity\packages\SourceGear.sqlite3.3.50.4.2\runtimes\win-x64\native\e_sqlite3.dll"; \
    DestDir: "{app}"; \
    Check: Is64BitInstallMode; Flags: ignoreversion

; --- (Необязательно) локальный установщик .NET 4.8 ---
Source: "D:\VisualStudio\FireSecurity\NDP481-x86-x64-AllOS-ENU.exe"; DestDir: "{tmp}"; Flags: dontcopy noencryption

[Icons]
Name: "{group}\FireSecurity"; Filename: "{app}\FireSecurity.exe"; IconFilename: "{app}\FireSecurity.exe"
Name: "{commondesktop}\FireSecurity"; Filename: "{app}\FireSecurity.exe"; IconFilename: "{app}\FireSecurity.exe"

[Run]
Filename: "{app}\FireSecurity.exe"; Description: "Запустить FireSecurity"; Flags: nowait postinstall skipifsilent

[Code]
function IsDotNet48Installed(): Boolean;
var
  success: Boolean;
  release: Cardinal;
begin
  Result := False;
  success := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', release);
  if success and (release >= 528040) then
    Result := True;
end;

function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
  DotNetPath: string;
begin
  Result := True;

  if not IsDotNet48Installed() then
  begin
    MsgBox('Для работы FireSecurity требуется .NET Framework 4.8.' + #13#13 +
           'Будет выполнена установка .NET Framework 4.8.', mbInformation, MB_OK);

    DotNetPath := ExpandConstant('{tmp}\NDP481-x86-x64-AllOS-ENU.exe');
    if FileExists(DotNetPath) then
    begin
      ShellExec('', DotNetPath, '/q /norestart', '', SW_SHOWNORMAL, ewWaitUntilTerminated, ErrorCode);
    end
    else
    begin
      MsgBox('Файл NDP481-x86-x64-AllOS-ENU.exe не найден в установщике.' + #13#13 +
             'Будет открыта страница загрузки .NET Framework 4.8.', mbInformation, MB_OK);
      ShellExec('', 'https://go.microsoft.com/fwlink/?linkid=2088631', '', '', SW_SHOWNORMAL, ewNoWait, ErrorCode);
      Result := False;
    end;
  end;
end;
