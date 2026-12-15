#requires -Version 5.1
<#
    Package-Release.ps1  -  Build, pack, hash and (optionally) publish Fangz HD.

    Two player zips and the save editor are written to dist\:
        FangzHD_Win64_core.zip       everything except the big resources bundle
        FangzHD_Win64_resources.zip  FangzHD_Data\resources.assets alone
        FangzHD_SaveEditor.zip       the standalone profile editor

    The player zips use the FangzHD\ prefix, so extracting one over the other
    gives a complete player. The editor zip has its own FangzHD_SaveEditor\
    folder. SHA256SUMS.txt is written next to them.

    The script refuses to pack if resources.assets has reached the 2^31-byte
    ceiling, and refuses to publish if the tag already exists.

    Usage:
        .\Package-Release.ps1 -Version v2.19.7-windows
        .\Package-Release.ps1 -Version v2.19.7-windows -SkipBuild
        .\Package-Release.ps1 -Version v2.19.7-windows -NotesFile notes.md -Publish

    -Publish tags and pushes the current branch, creates the GitHub release as
    the latest, and checks the uploaded asset sizes against the local ones.
    Without it the script only builds, packs and hashes.

    Other parameters: -BuildDir / -OutDir (default Build\ and dist\),
    -Unity <path> (passed to Build-Windows.ps1), -Gh / -Git <path to the tool>.
    -Publish needs -NotesFile.
#>
param(
    [Parameter(Mandatory = $true)]
    [string]$Version,

    [string]$ProjectPath = '',
    [string]$BuildDir    = '',
    [string]$OutDir      = '',
    [string]$NotesFile   = '',
    [string]$Unity       = '',
    [string]$Gh          = 'gh',
    [string]$Git         = 'git',

    [switch]$SkipBuild,
    [switch]$Publish
)

$ErrorActionPreference = 'Stop'

# $PSScriptRoot is empty while -File bindings are evaluated, so default late.
if (-not $ProjectPath) { $ProjectPath = $PSScriptRoot }
if (-not $ProjectPath) { $ProjectPath = (Get-Location).Path }

function Fail([string]$message) {
    Write-Host "ERROR: $message" -ForegroundColor Red
    exit 1
}

# Resolve a tool from an explicit path, from PATH, or from its usual install
# locations, so -Publish works from a plain PowerShell without extra setup.
function Find-Tool([string]$Name, [string]$Explicit, [string]$ExeName) {
    if ($Explicit -and (Test-Path -LiteralPath $Explicit -PathType Leaf)) {
        return (Resolve-Path -LiteralPath $Explicit).Path
    }
    $names = @($Explicit, $Name) | Where-Object { $_ }
    foreach ($n in $names) {
        $cmd = Get-Command $n -ErrorAction SilentlyContinue
        if ($cmd -and $cmd.Source) { return $cmd.Source }
    }
    $candidates = @()
    if ($ExeName -eq 'gh.exe') {
        if ($env:LOCALAPPDATA)   { $candidates += Join-Path $env:LOCALAPPDATA "GitHubCLI\bin\$ExeName" }
        if ($env:ProgramFiles)   { $candidates += Join-Path $env:ProgramFiles "GitHub CLI\$ExeName" }
        if (${env:ProgramFiles(x86)}) { $candidates += Join-Path ${env:ProgramFiles(x86)} "GitHub CLI\$ExeName" }
    } else {
        if ($env:ProgramFiles)   { $candidates += Join-Path $env:ProgramFiles "Git\cmd\$ExeName" }
        if (${env:ProgramFiles(x86)}) { $candidates += Join-Path ${env:ProgramFiles(x86)} "Git\cmd\$ExeName" }
    }
    foreach ($c in $candidates) {
        if ($c -and (Test-Path -LiteralPath $c -PathType Leaf)) { return $c }
    }
    return $null
}

if ($Version -notmatch '^v\d+\.\d+\.\d+(-[A-Za-z0-9]+)?$') {
    Fail "Version must look like v2.19.7 or v2.19.7-windows (got '$Version')."
}
# Every player release is tagged v2.x.y-windows; accept the bare number too.
if ($Version -notmatch '-') {
    $Version = "$Version-windows"
}
if (-not (Test-Path $ProjectPath)) {
    Fail "Project not found: $ProjectPath"
}
if (-not $BuildDir) { $BuildDir = Join-Path $ProjectPath 'Build' }
if (-not $OutDir)   { $OutDir   = Join-Path $ProjectPath 'dist' }

$exe  = Join-Path $BuildDir 'FangzHD.exe'
$data = Join-Path $BuildDir 'FangzHD_Data'
$guide = Join-Path $ProjectPath 'GAME_README.md'
$editorScript = Join-Path $ProjectPath 'Build-SaveEditor.ps1'
$editorExe    = Join-Path $ProjectPath 'Tools\SaveEditor\bin\FangzHD.SaveEditor.exe'
$editorGuide  = Join-Path $ProjectPath 'Tools\SaveEditor\README.md'

# ---------------------------------------------------------------- build
if (-not $SkipBuild) {
    $buildScript = Join-Path $ProjectPath 'Build-Windows.ps1'
    if (-not (Test-Path $buildScript)) { Fail "Missing Build-Windows.ps1" }
    Write-Host "[1/4] Building..."
    & $buildScript -ProjectPath $ProjectPath -Unity $Unity
    if (-not $?) { Fail "Build-Windows.ps1 failed." }
} else {
    Write-Host '[1/4] Build skipped (-SkipBuild).'
}

# The editor is small and independent of the Unity build, so it is always
# rebuilt; a release must never carry a stale or missing tool.
if (-not (Test-Path $editorScript)) { Fail "Missing Build-SaveEditor.ps1" }
Write-Host '      Building the save editor...'
& $editorScript -ProjectPath $ProjectPath
if (-not $?) { Fail 'Build-SaveEditor.ps1 failed.' }

if (-not (Test-Path $exe)) { Fail "No player at $exe" }
if (-not (Test-Path $data)) { Fail "No data folder at $data" }
if (-not (Test-Path $guide)) { Fail "Missing GAME_README.md" }
if (-not (Test-Path $editorExe)) { Fail "No save editor at $editorExe" }
if (-not (Test-Path $editorGuide)) { Fail "Missing Tools\SaveEditor\README.md" }

$resources = Join-Path $data 'resources.assets'
if (-not (Test-Path $resources)) { Fail "Missing $resources" }
$resourcesSize = (Get-Item $resources).Length
$ceiling = 2147483648
if ($resourcesSize -ge $ceiling) {
    Fail ("resources.assets is {0:N0} bytes, at or over 2^31; GitHub cannot host it." -f $resourcesSize)
}
Write-Host ("      resources.assets: {0:N0} bytes ({1:N0} bytes of headroom)" -f $resourcesSize, ($ceiling - $resourcesSize))

# ---------------------------------------------------------------- pack
Write-Host '[2/4] Packing...'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Path $OutDir | Out-Null }

$coreZip = Join-Path $OutDir 'FangzHD_Win64_core.zip'
$resZip  = Join-Path $OutDir 'FangzHD_Win64_resources.zip'
$editorZip = Join-Path $OutDir 'FangzHD_SaveEditor.zip'
$coreTmp = "$coreZip.tmp"
$resTmp  = "$resZip.tmp"
$editorTmp = "$editorZip.tmp"
foreach ($p in @($coreZip, $resZip, $editorZip, $coreTmp, $resTmp, $editorTmp)) {
    if (Test-Path $p) { Remove-Item $p -Force }
}

$skip = @('resources.assets', 'FangzHD.save', 'FangzHD.save.bak', 'output_log.txt')
$files = @(Get-Item $exe)
$files += @(Get-ChildItem $data -Recurse -File |
    Where-Object { $skip -notcontains $_.Name -and $_.Name -notlike 'uishot_*' -and $_.Name -notlike 'padshot_*' })

# A half-populated Build folder would silently produce a tiny player. The
# current build has 101 core files; anything far below that is a bad path.
if ($files.Count -lt 90) {
    Fail ("Only {0} core files under {1}; is this a complete build?" -f $files.Count, $BuildDir)
}

function Add-ZipFile($zip, [string]$path, [string]$entry) {
    $src = [IO.File]::OpenRead($path)
    try {
        $e = $zip.CreateEntry($entry, [IO.Compression.CompressionLevel]::Optimal)
        # Fixed timestamp: the same build content always hashes to the same zip,
        # so a rebuilt release can be compared byte-for-byte with an old one.
        $e.LastWriteTime = [DateTimeOffset]::new(1980, 1, 1, 0, 0, 0, [TimeSpan]::Zero)
        $dst = $e.Open()
        try { $src.CopyTo($dst, 1048576) } finally { $dst.Dispose() }
    } finally { $src.Dispose() }
}

$zip = [IO.Compression.ZipFile]::Open($coreTmp, 'Create')
try {
    foreach ($f in $files) {
        $rel = $f.FullName.Substring($BuildDir.Length + 1).Replace('\', '/')
        Add-ZipFile $zip $f.FullName ('FangzHD/' + $rel)
    }
    Add-ZipFile $zip $guide 'FangzHD/README.md'
} finally {
    $zip.Dispose()
}

$zip = [IO.Compression.ZipFile]::Open($resTmp, 'Create')
try {
    Add-ZipFile $zip $resources 'FangzHD/FangzHD_Data/resources.assets'
} finally {
    $zip.Dispose()
}

$zip = [IO.Compression.ZipFile]::Open($editorTmp, 'Create')
try {
    Add-ZipFile $zip $editorExe 'FangzHD_SaveEditor/FangzHD.SaveEditor.exe'
    Add-ZipFile $zip $editorGuide 'FangzHD_SaveEditor/README.md'
} finally {
    $zip.Dispose()
}

# Only publish names the zips carry once every zip is complete, so a failed run
# can never leave a truncated zip sitting where release assets are expected.
Move-Item -Path $coreTmp -Destination $coreZip -Force
Move-Item -Path $resTmp  -Destination $resZip  -Force
Move-Item -Path $editorTmp -Destination $editorZip -Force

# ---------------------------------------------------------------- hash
Write-Host '[3/4] Hashing...'
$sums = foreach ($z in @($coreZip, $resZip, $editorZip)) {
    $hash = (Get-FileHash $z -Algorithm SHA256).Hash
    $name = Split-Path $z -Leaf
    $size = (Get-Item $z).Length
    Write-Host ("      {0}  {1} ({2:N0} bytes)" -f $name, $size, $size)
    '{0}  {1}' -f $hash, $name
}
$sumsFile = Join-Path $OutDir 'SHA256SUMS.txt'
Set-Content -Path $sumsFile -Value $sums -Encoding ASCII
Write-Host "      $sumsFile"

if (-not $Publish) {
    Write-Host '[4/4] Publish skipped (pass -Publish to tag and create the release).'
    Write-Host "Done: $OutDir"
    exit 0
}

# ---------------------------------------------------------------- publish
if (-not $NotesFile) { Fail '-Publish needs -NotesFile <path>.' }
if (-not (Test-Path $NotesFile)) { Fail "Notes file not found: $NotesFile" }
$NotesFile = (Resolve-Path $NotesFile).Path

$git = Find-Tool 'git' $Git 'git.exe'
if (-not $git) { Fail 'git not found (pass -Git <path to git.exe>).' }
$ghExe = Find-Tool 'gh' $Gh 'gh.exe'
if (-not $ghExe) { Fail "GitHub CLI not found (looked for '$Gh'). Pass -Gh <path to gh.exe>." }

function Invoke-Git {
    param([Parameter(ValueFromRemainingArguments = $true)][string[]]$Arguments)
    # git writes its push progress to stderr. Capture both streams while
    # non-terminating errors are allowed, then echo them, so the run does not
    # abort or leave an error record behind.
    $previous = $ErrorActionPreference
    $ErrorActionPreference = 'Continue'
    $output = & $git @Arguments 2>&1
    $code = $LASTEXITCODE
    $ErrorActionPreference = $previous
    $output | ForEach-Object { Write-Host $_ }
    if ($code -ne 0) { Fail ("git {0} failed." -f ($Arguments -join ' ')) }
}

Push-Location $ProjectPath
try {
    $dirty = (& $git status --porcelain) -join "`n"
    if ($dirty) {
        Write-Warning 'Working tree has uncommitted changes; they will not be in the tag until committed.'
    }
    $existing = & $git tag --list $Version
    if ($existing) { Fail "Tag $Version already exists." }
    $remoteTag = & $git ls-remote --tags origin "refs/tags/$Version"
    if ($remoteTag) { Fail "Tag $Version already exists on origin." }
    $branch = (& $git rev-parse --abbrev-ref HEAD).Trim()
    if ($branch -eq 'HEAD') { Fail 'Not on a branch.' }

    Write-Host "[4/4] Tagging $Version on $branch and pushing..."
    Invoke-Git tag $Version
    Invoke-Git push origin $branch
    Invoke-Git push origin $Version
} finally {
    Pop-Location
}

Write-Host '      Creating the release...'
$title = 'Fangz HD {0} - Windows 64-bit' -f ($Version -replace '-windows$', '')
& $ghExe release create $Version $coreZip $resZip $editorZip `
    --title $title `
    --notes-file $NotesFile --latest
if ($LASTEXITCODE -ne 0) { Fail 'gh release create failed.' }

$repo = (& $ghExe repo view --json nameWithOwner --jq .nameWithOwner).Trim()
$latest = (& $ghExe api "repos/$repo/releases/latest" --jq .tag_name).Trim()
if ($latest -ne $Version) {
    Fail "Release was created but $repo reports '$latest' as latest."
}
$remote = (& $ghExe api "repos/$repo/releases/tags/$Version") | ConvertFrom-Json
if (-not $remote -or $remote.tag_name -ne $Version) {
    Fail "Could not read back release $Version from $repo."
}
$assets = @($remote.assets)
if ($assets.Count -ne 3) {
    Fail ("Release $Version has {0} assets; expected 3." -f $assets.Count)
}
foreach ($asset in $assets) {
    $local = Join-Path $OutDir $asset.name
    if (-not (Test-Path $local)) { Fail "Uploaded asset $($asset.name) has no local file." }
    if ((Get-Item $local).Length -ne $asset.size) {
        Fail ("$($asset.name): local {0} bytes, uploaded {1}." -f (Get-Item $local).Length, $asset.size)
    }
}
Write-Host "Published $Version as latest: https://github.com/$repo/releases/tag/$Version"
exit 0
