#requires -Version 5.1
<#
    Build-Windows.ps1  -  Rebuild "Fangz HD" as a Windows Standalone player.

    Prerequisite: Unity 4.5.4f1 (recommended: 64-bit player, Pro license) or
    Unity 4.1.3f3 (32-bit player), installed AND activated.
    Installer:    https://download.unity3d.com/download_unity/UnitySetup-4.1.3.exe

    Unity 4.x needs a legacy serial number; a normal Unity Personal account cannot
    activate it. If the editor is not activated, the build stops with
    "Unity has not been activated with a valid License".

    On Unity 4.5+ the build helper automatically produces a 64-bit player;
    on 4.1.3 it produces the 32-bit player. Use the menu item
    "Fangz -> Build Windows Player (32-bit)" to force 32-bit.

    Usage:
        .\Build-Windows.ps1
        .\Build-Windows.ps1 -Unity "C:\Program Files (x86)\Unity\Editor\Unity.exe"
        .\Build-Windows.ps1 -OpenEditor
#>
param(
    [string]$ProjectPath = '',
    [string]$Unity       = '',
    [switch]$OpenEditor
)

$ErrorActionPreference = 'Stop'

# $PSScriptRoot is empty while -File bindings are evaluated, so default late.
if (-not $ProjectPath) { $ProjectPath = $PSScriptRoot }
if (-not $ProjectPath) { $ProjectPath = (Get-Location).Path }

function Find-Unity {
    param([string]$Preferred)

    if ($Preferred -and (Test-Path $Preferred)) { return $Preferred }

    $candidates = @(
        'C:\Program Files (x86)\Unity\Editor\Unity.exe',
        'C:\Program Files\Unity\Editor\Unity.exe',
        'C:\Program Files (x86)\Unity 4.1.3\Editor\Unity.exe',
        (Join-Path $env:ProgramFiles 'Unity\Editor\Unity.exe')
    )
    foreach ($c in $candidates) { if (Test-Path $c) { return $c } }

    $found = Get-ChildItem -Path 'C:\Program Files*' -Filter Unity.exe -Recurse -ErrorAction SilentlyContinue |
             Where-Object { $_.FullName -match 'Unity.*\\Editor\\Unity\.exe' } |
             Select-Object -First 1
    if ($found) { return $found.FullName }

    throw "Unity.exe not found. Install Unity 4.1.3f3 (https://download.unity3d.com/download_unity/UnitySetup-4.1.3.exe) or pass -Unity <path>."
}

if (-not (Test-Path $ProjectPath)) {
    throw "Project not found: $ProjectPath"
}
if (-not (Test-Path (Join-Path $ProjectPath 'Assets'))) {
    throw "Not a Unity project (no Assets folder): $ProjectPath"
}

# The build helper must be inside the project.
$editorDir = Join-Path $ProjectPath 'Assets\Editor'
$helper    = Join-Path $editorDir 'BuildWindows.cs'
if (-not (Test-Path $helper)) {
    throw "Missing Assets/Editor/BuildWindows.cs in $ProjectPath"
}

$unityExe = Find-Unity -Preferred $Unity
Write-Host "Unity  : $unityExe"
Write-Host "Project: $ProjectPath"

if ($OpenEditor) {
    Start-Process -FilePath $unityExe -ArgumentList @('-projectPath', "`"$ProjectPath`"")
    return
}

$log = Join-Path $ProjectPath 'build-windows.log'
if (Test-Path $log) { Remove-Item $log -Force }

$unityArgs = @(
    '-batchmode',
    '-quit',
    '-nographics',
    '-projectPath', "`"$ProjectPath`"",
    '-executeMethod', 'BuildWindows.Build',
    '-logFile', "`"$log`""
)

Write-Host "Running batch build (this can take a while)..."
$p = Start-Process -FilePath $unityExe -ArgumentList $unityArgs -Wait -PassThru -NoNewWindow
Write-Host "Unity exit code: $($p.ExitCode)"

$exe = Join-Path $ProjectPath 'Build\FangzHD.exe'
if (Test-Path $exe) {
    $size = [math]::Round((Get-Item $exe).Length / 1MB, 1)
    Write-Host "SUCCESS: $exe ($size MB)"
    Write-Host "Player data folder: $(Join-Path $ProjectPath 'Build\FangzHD_Data')"
} else {
    if ((Test-Path $log) -and (Select-String -Path $log -Pattern 'has not been activated with a valid License' -Quiet)) {
        Write-Host ""
        Write-Host "Unity is not activated. Unity 4.x requires a legacy serial number;" -ForegroundColor Yellow
        Write-Host "Unity Personal licensing only covers 2019.4 and newer." -ForegroundColor Yellow
        Write-Host "Activate the editor, then run this script again." -ForegroundColor Yellow
        exit 2
    }
    Write-Host "Build did not produce an executable. Tail of log:"
    if (Test-Path $log) { Get-Content $log -Tail 60 }
    exit 1
}
