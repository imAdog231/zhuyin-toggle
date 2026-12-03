# Run in a clean test profile, after building the Release installer.
$ErrorActionPreference = 'Stop'
$setup = (Get-Item "$PSScriptRoot\..\dist\ZhuyinToggle-Setup.exe").FullName
$folder = Join-Path $env:LOCALAPPDATA 'Programs\ZhuyinToggle'
$exe = Join-Path $folder 'ZhuyinToggle.exe'
$uninstall = Join-Path $folder 'unins000.exe'
$prefs = Join-Path $env:LOCALAPPDATA 'ZhuyinToggle\preferences.xml'
$entry = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{C8C1724A-C635-45D6-9AFF-26966651328A}_is1'
$startMenu = Join-Path ([Environment]::GetFolderPath('Programs')) 'ZhuyinToggle.lnk'
$startup = [Environment]::GetFolderPath('Startup')
$current = Join-Path $startup 'ZhuyinToggle.lnk'
$legacy = Join-Path $startup 'ZhuyinToggle-F8.lnk'
foreach ($path in $folder, $prefs, $entry, $startMenu, $current) {
    if (Test-Path -LiteralPath $path) { throw "Use a clean Windows test profile: $path already exists." }
}
$legacyHash = if (Test-Path -LiteralPath $legacy) { (Get-FileHash -LiteralPath $legacy).Hash }
$shell = New-Object -ComObject WScript.Shell
if ($legacyHash -and $shell.CreateShortcut($legacy).TargetPath -eq $exe) {
    throw 'Use a clean test profile: the existing startup link belongs to this application.'
}
$logs = [IO.Directory]::CreateDirectory((Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()))).FullName

function Invoke-Package($program, $step, [switch]$ExpectBlocked) {
    $log = Join-Path $logs "$step.log"
    $process = Start-Process -FilePath $program -ArgumentList '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART', "/LOG=`"$log`"" -Wait -PassThru
    if ($ExpectBlocked) {
        $messages = [IO.File]::ReadAllText($log)
        if ($process.ExitCode -eq 0 -or !$messages.Contains('請先在通知區')) { throw "$step did not detect AppMutex; see $log" }
    } elseif ($process.ExitCode -ne 0) { throw "$step failed: exit $($process.ExitCode); see $log" }
    Write-Output "PASS $step (exit=$($process.ExitCode))"
}

function Start-App([string[]]$arguments = @()) {
    if ($arguments.Count) { $process = Start-Process -FilePath $exe -ArgumentList $arguments -PassThru }
    else { $process = Start-Process -FilePath $exe -PassThru }
    if (!$process.WaitForInputIdle(10000) -or $process.HasExited) { throw 'App did not start.' }
    return $process
}

function Wait-Window($process, [bool]$visible, $step) {
    $deadline = [DateTime]::UtcNow.AddSeconds(15)
    do {
        Start-Sleep -Milliseconds 200
        $process.Refresh()
        if ($process.HasExited) { throw "$step exited before its window state was verified." }
        $hasWindow = $process.MainWindowHandle -ne [IntPtr]::Zero
    } while ($hasWindow -ne $visible -and [DateTime]::UtcNow -lt $deadline)
    if ($hasWindow -ne $visible) { throw "$step expected window visible=$visible." }
    return $process.MainWindowTitle
}

$app = $null
try {
    Invoke-Package $setup 'fresh-install'
    if (!(Test-Path $exe) -or !(Test-Path $entry)) { throw 'Missing per-user executable or uninstall entry.' }
    $built = Get-FileHash "$PSScriptRoot\..\src\bin\Release\ZhuyinToggle.exe"
    if ((Get-FileHash $exe).Hash -ne $built.Hash) { throw 'Installed executable differs from the portable build input.' }
    $app = Start-App
    $title = Wait-Window $app $true 'first launch'
    if ($title -notlike '*設定快捷鍵*') { throw "First launch showed an unexpected window: $title" }
    $app.Kill()
    $app.WaitForExit()
    $app = $null
    if (!(Test-Path -LiteralPath $prefs)) { throw 'First launch did not create preferences.' }
    Write-Output 'PASS first launch opens the settings window'

    $app = Start-App
    $null = Wait-Window $app $false 'start with existing preferences'
    Write-Output 'PASS existing preferences start quietly in the tray'

    $sid = [Security.Principal.WindowsIdentity]::GetCurrent().User.Value
    [Threading.Mutex]::OpenExisting("Global\ZhuyinToggle.$sid").Dispose()
    $second = Start-Process -FilePath $exe -ArgumentList '--show-settings' -PassThru
    if (!$second.WaitForExit(5000) -or $second.ExitCode -ne 0) { throw 'Second instance did not exit cleanly.' }
    $title = Wait-Window $app $true 'show-settings wake-up'
    if ($title -notlike '*設定快捷鍵*') { throw "show-settings showed an unexpected window: $title" }
    Write-Output 'PASS --show-settings wakes the running instance and shows its settings window'
    $second.Dispose()

    $second = Start-Process -FilePath $exe -PassThru
    if (!$second.WaitForExit(5000) -or $second.ExitCode -ne 0) { throw 'Second instance without arguments did not exit cleanly.' }
    Write-Output 'PASS installed app owns SID-scoped global mutex; second instance exits'
    Invoke-Package $setup 'running-app-blocks-upgrade' -ExpectBlocked
    Invoke-Package $uninstall 'running-app-blocks-uninstall' -ExpectBlocked
    if ($app.HasExited -or !(Test-Path $exe)) { throw 'Running app was replaced or removed.' }
    $app.Kill()
    $app.WaitForExit()
    Invoke-Package $setup 'upgrade-after-exit'

    # Exercise both supported names on CI. Never replace a real legacy link on a developer machine.
    $links = @($current)
    if (!$legacyHash) { $links += $legacy }
    foreach ($path in $links) {
        $link = $shell.CreateShortcut($path)
        $link.TargetPath = $exe
        $link.Save()
        if (!(Test-Path -LiteralPath $path)) { throw 'Failed to set up shortcut fixture.' }
    }
    Invoke-Package $uninstall 'uninstall-after-exit'
    foreach ($path in ($links + @($folder, $entry, $startMenu, $prefs))) {
        if (Test-Path -LiteralPath $path) { throw "Uninstall left $path" }
    }
    if ($legacyHash -and (Get-FileHash -LiteralPath $legacy).Hash -ne $legacyHash) { throw 'Original legacy link was changed.' }
    Write-Output 'PASS uninstall cleanup: startup shortcut(s), preferences, program files, uninstall entry'
    [IO.Directory]::Delete($logs, $true)
} finally {
    if ($app -and !$app.HasExited) { $app.Kill(); $app.WaitForExit() }
    if (Test-Path -LiteralPath $uninstall) { Invoke-Package $uninstall 'cleanup' }
}
