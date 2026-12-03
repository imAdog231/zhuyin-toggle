#define AppExe "..\src\bin\Release\ZhuyinToggle.exe"
[Setup]
AppId={{C8C1724A-C635-45D6-9AFF-26966651328A}
AppName=ZhuyinToggle 微軟注音繁簡切換
AppVersion={#GetVersionNumbersString(AppExe)}
AppMutex=Global\ZhuyinToggle.{code:ProcessUserSid}
DefaultDirName={localappdata}\Programs\ZhuyinToggle
PrivilegesRequired=lowest
MinVersion=10.0.18362
DisableProgramGroupPage=yes
DisableDirPage=yes
UninstallDisplayIcon={app}\ZhuyinToggle.exe
OutputDir=..\dist
OutputBaseFilename=ZhuyinToggle-Setup
Compression=zip
SolidCompression=no
WizardStyle=modern

[Languages]
Name: "zhTW"; MessagesFile: "ChineseTraditional.isl"

[Messages]
SetupAppRunningError=請先在通知區對「注音繁簡切換」按右鍵，選擇「結束」，再按「確定」繼續安裝。
UninstallAppRunningError=請先在通知區對「注音繁簡切換」按右鍵，選擇「結束」，再按「確定」繼續解除安裝。

[Files]
Source: "{#AppExe}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#AppExe}.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\ZhuyinToggle"; Filename: "{app}\ZhuyinToggle.exe"

[Run]
Filename: "{app}\ZhuyinToggle.exe"; Parameters: "--show-settings"; Description: "立即啟動"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: files; Name: "{localappdata}\ZhuyinToggle\preferences.xml"
Type: dirifempty; Name: "{localappdata}\ZhuyinToggle"

[Code]
function GetCurrentProcessId: LongWord;
  external 'GetCurrentProcessId@kernel32.dll stdcall';

function ProcessUserSid(Param: String): String;
var
  Locator, Services, Owner: Variant;
begin
  Locator := CreateOleObject('WbemScripting.SWbemLocator');
  Services := Locator.ConnectServer('.', 'root\cimv2');
  Owner := Services.ExecMethod('Win32_Process.Handle="' + IntToStr(GetCurrentProcessId) + '"', 'GetOwnerSid');
  if Owner.ReturnValue <> 0 then
    RaiseException('無法取得目前使用者 SID，無法確認程式是否正在執行。');
  Result := Owner.Sid;
  if Pos('S-1-', Result) <> 1 then
    RaiseException('無法辨識目前使用者 SID。');
end;

procedure RemoveOwnedShortcut(Name: String);
var
  Path: String;
  Shell, Link: Variant;
begin
  Path := ExpandConstant('{userstartup}\') + Name;
  if FileExists(Path) then begin
    Shell := CreateOleObject('WScript.Shell');
    Link := Shell.CreateShortcut(Path);
    if CompareText(Link.TargetPath, ExpandConstant('{app}\ZhuyinToggle.exe')) = 0 then
      if not DeleteFile(Path) then
        RaiseException('無法移除自啟捷徑：' + Path);
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  { Links can be created after Setup has finished writing the uninstall log. }
  if CurUninstallStep = usUninstall then begin
    RemoveOwnedShortcut('ZhuyinToggle.lnk');
    RemoveOwnedShortcut('ZhuyinToggle-F8.lnk');
  end;
end;
