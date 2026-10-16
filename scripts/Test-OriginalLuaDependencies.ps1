param(
    [Parameter(Mandatory=$true)][string]$SourceRoot,
    [string]$OutputDirectory,
    [string]$IndexPath,
    [string[]]$RootPath = @('\script\global\playerloginin.lua'),
    [string]$Python = 'python'
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$RepoRoot = Split-Path $PSScriptRoot -Parent
if ([string]::IsNullOrWhiteSpace($OutputDirectory)) {
    $OutputDirectory = Join-Path $RepoRoot ('runtime/lua-preflight-' + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss') + '-' + [Guid]::NewGuid().ToString('N').Substring(0,8))
}
if ([string]::IsNullOrWhiteSpace($IndexPath)) {
    $IndexPath = Join-Path $RepoRoot 'tools/modern_lua_business/playerlogin-fixed-index.json'
}
if (-not (Test-Path -LiteralPath $SourceRoot -PathType Container)) { throw 'SourceRoot must be your existing original GS folder containing script/ (and settings/ when available).' }
if (-not (Test-Path -LiteralPath $IndexPath -PathType Leaf)) { throw 'Fixed source index not found. Supply -IndexPath with an existing path/blob or gs_path/git_blob JSON index.' }
if (Test-Path -LiteralPath $OutputDirectory) { throw 'OutputDirectory already exists. Choose a new report folder; no files are overwritten.' }
if (-not (Get-Command $Python -ErrorAction SilentlyContinue)) { throw 'Python 3.9+ is required. Supply -Python with your installed Python executable; this script installs nothing.' }
$Tool = Join-Path $RepoRoot 'tools/modern_lua_business/preflight_dependencies.py'
if (-not (Test-Path -LiteralPath $Tool -PathType Leaf)) { throw 'Dependency preflight tool is missing from this checkout.' }
$SourceRoot = (Resolve-Path -LiteralPath $SourceRoot).Path
$IndexPath = (Resolve-Path -LiteralPath $IndexPath).Path
$null = New-Item -ItemType Directory -Path $OutputDirectory
$OutputDirectory = (Resolve-Path -LiteralPath $OutputDirectory).Path
$Report = Join-Path $OutputDirectory 'dependencies.json'
$Paths = Join-Path $OutputDirectory 'reader-paths.json'
$Arguments = @($Tool, '--source-root', $SourceRoot, '--index', $IndexPath, '--output', $Report, '--paths-output', $Paths)
foreach ($Root in $RootPath) {
    if ([string]::IsNullOrWhiteSpace($Root)) { throw 'RootPath cannot be empty.' }
    $Arguments += @('--root', $Root)
}
Write-Host 'Read-only original-byte dependency scan. No Lua, GS, game, compiler, download or install is executed.'
& $Python @Arguments
$Status = $LASTEXITCODE
if ($Status -eq 0) {
    Write-Host "Potential literal closure verified. Report: $Report"
} elseif ($Status -eq 2) {
    Write-Host "Preflight found missing/mismatched sources or unresolved dynamic references. Review: $Report" -ForegroundColor Yellow
} else {
    throw "Dependency scanner failed with exit code $Status. Review its error; no game was started."
}
Write-Host "Actual-reader preflight input: $Paths. Static closure is not proof of Lua execution or reader support."
exit $Status
