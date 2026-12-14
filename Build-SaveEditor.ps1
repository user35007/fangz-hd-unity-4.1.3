#requires -Version 5.1
<#
    Build-SaveEditor.ps1  -  Compile the standalone Fangz HD profile editor.

    The editor is one small WinForms executable built with the C# compiler that
    ships with .NET Framework 4.x, so it has no runtime dependencies beyond the
    framework every supported Windows install already has.

    Usage:
        .\Build-SaveEditor.ps1
        .\Build-SaveEditor.ps1 -Test -TestSave C:\path\to\FangzHD.save

    Output:
        Tools\SaveEditor\bin\FangzHD.SaveEditor.exe

    -Test compiles and runs the headless SaveFile checks (round-trip, edits,
    checksum detection/repair, inventory add/delete) against the give profile.
    The profile must be one the game wrote and that has not been edited by hand.
#>
param(
    [string]$ProjectPath = '',
    [string]$OutDir = '',
    [switch]$Test,
    [string]$TestSave = ''
)

$ErrorActionPreference = 'Stop'

if (-not $ProjectPath) { $ProjectPath = $PSScriptRoot }
if (-not $ProjectPath) { $ProjectPath = (Get-Location).Path }
if (-not $OutDir) { $OutDir = Join-Path $ProjectPath 'Tools\SaveEditor\bin' }

$toolDir   = Join-Path $ProjectPath 'Tools\SaveEditor'
$testsDir  = Join-Path $toolDir 'Tests'
$icon      = Join-Path $ProjectPath 'Tools\Icon\FangzHD.ico'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
}
if (-not (Test-Path $csc)) {
    Write-Host 'ERROR: csc.exe from .NET Framework 4.x was not found.' -ForegroundColor Red
    exit 1
}

function Invoke-Compiler([string[]]$Arguments) {
    & $csc @Arguments
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: csc.exe exited with $LASTEXITCODE." -ForegroundColor Red
        exit 1
    }
}

$sources = @(
    (Join-Path $toolDir 'SaveFile.cs'),
    (Join-Path $toolDir 'SaveEditorForm.cs'),
    (Join-Path $toolDir 'Program.cs')
)

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$exe = Join-Path $OutDir 'FangzHD.SaveEditor.exe'

# csc writes the Win32 icon resource next to its output, so keep the working
# directory on the output folder and pass absolute source paths.
Push-Location $OutDir
try {
    $argsList = @(
        '/nologo', '/target:winexe', '/platform:anycpu', '/optimize+',
        ('/out:' + $exe)
    )
    if (Test-Path $icon) {
        $argsList += ('/win32icon:' + $icon)
    }
    $argsList += @(
        '/reference:System.dll',
        '/reference:System.Core.dll',
        '/reference:System.Drawing.dll',
        '/reference:System.Windows.Forms.dll'
    )
    $argsList += $sources
    Invoke-Compiler $argsList
} finally {
    Pop-Location
}

$size = (Get-Item $exe).Length
$hash = (Get-FileHash $exe -Algorithm SHA256).Hash
Write-Host ("Built {0} ({1:N0} bytes)" -f $exe, $size)
Write-Host "SHA-256 $hash"

if ($Test) {
    if (-not $TestSave) {
        $TestSave = Join-Path $ProjectPath 'Build\FangzHD_Data\FangzHD.save'
    }
    if (-not (Test-Path $TestSave)) {
        Write-Host "ERROR: -Test needs a profile; '$TestSave' does not exist." -ForegroundColor Red
        exit 1
    }

    $testBin = Join-Path $testsDir 'bin'
    New-Item -ItemType Directory -Force -Path $testBin | Out-Null
    $testExe = Join-Path $testBin 'SaveFileTests.exe'
    Write-Host 'Running SaveFile checks...'
    Push-Location $testBin
    try {
        Invoke-Compiler @(
            '/nologo', '/target:exe', '/platform:anycpu', '/optimize+',
            ('/out:' + $testExe),
            '/reference:System.dll',
            '/reference:System.Core.dll',
            (Join-Path $toolDir 'SaveFile.cs'),
            (Join-Path $testsDir 'SaveFileTests.cs')
        )
    } finally {
        Pop-Location
    }
    & $testExe $TestSave
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

exit 0
