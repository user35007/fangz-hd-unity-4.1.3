# Builds FangzBootFix.dll with the Visual Studio Build Tools and drops it in
# Assets/Plugins/x86_64 so the 64-bit player imports it.
#
#   powershell -ExecutionPolicy Bypass -File Tools\BootFix\build.ps1
#
# The plugin is linked against the static CRT (/MT) so the player does not
# depend on a particular Visual C++ redistributable being installed.

$ErrorActionPreference = "Stop"

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$repo = Resolve-Path (Join-Path $here "..\..")
$outDir = Join-Path $repo "Assets\Plugins\x86_64"
$objDir = Join-Path $here "obj"
$vcvars = "C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\VC\Auxiliary\Build\vcvars64.bat"

if (-not (Test-Path $vcvars)) {
    throw "vcvars64.bat not found at $vcvars"
}

New-Item -ItemType Directory -Force -Path $outDir | Out-Null
New-Item -ItemType Directory -Force -Path $objDir | Out-Null
$cmd = 'call "' + $vcvars + '" >nul && cd /d "' + $objDir + '" && cl /nologo /LD /MT /O2 /W3 "' +
    (Join-Path $here "FangzBootFix.c") + '" /link /MACHINE:X64 /OUT:"' +
    (Join-Path $outDir "FangzBootFix.dll") + '" user32.lib gdi32.lib'
cmd /c $cmd
if ($LASTEXITCODE -ne 0) {
    throw "cl failed with exit code $LASTEXITCODE"
}
Write-Host "Built" (Join-Path $outDir "FangzBootFix.dll")
