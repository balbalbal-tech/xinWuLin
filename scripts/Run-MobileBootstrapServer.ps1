param(
    [Parameter(Mandatory=$true)][string]$Maps,
    [Parameter(Mandatory=$true)][string]$NativeLibrary,
    [Parameter(Mandatory=$true)][string]$SaveDirectory,
    [string]$Projection,
    [string]$Python = 'python',
    [ValidateRange(1024,65535)][int]$Port = 9001,
    [switch]$Resume
)
. (Join-Path $PSScriptRoot 'Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$Root = Split-Path $PSScriptRoot -Parent
$Profile = 'godot-static-bootstrap-v1'
$SourceSha256 = '84969d34e014c9861f85dbff4eaa14ee265b8b9fe1d620b6fe4d6cb6a758b40e'
# This marker identifies a separately created profile. It is not a migration or
# permission to relabel an ordinary save; the Host independently validates it.
if (-not [IO.Path]::IsPathRooted($SaveDirectory)) { throw 'Supply an absolute, separate mobile-bootstrap SaveDirectory.' }
$SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
$Marker = Join-Path $SaveDirectory 'mobile-bootstrap-save.json'
$CreatingSave = -not (Test-Path -LiteralPath $SaveDirectory)
if (-not $CreatingSave) {
    if (-not $Resume) { throw 'SaveDirectory already exists. Choose a new folder, or use -Resume for this exact mobile profile.' }
    $null = Require-BusinessPath $SaveDirectory 'Container'
    $null = Require-BusinessPath $Marker
    [string]$markerJson = Get-Content -LiteralPath $Marker -Raw
    if (-not $markerJson.TrimStart().StartsWith('{')) { throw 'Expected a mobile-bootstrap save marker object.' }
    $saved = $markerJson | ConvertFrom-Json
    foreach ($name in @('schema', 'profile', 'sourceSha256')) {
        $property = $saved.PSObject.Properties[$name]
        if ($null -eq $property -or $property.Value -isnot [string]) { throw 'Unrecognized mobile-bootstrap save marker.' }
    }
    if ($saved.schema -cne 'mobile-bootstrap-separate-save-v1' -or $saved.profile -cne $Profile -or $saved.sourceSha256 -cne $SourceSha256) {
        throw 'Save profile mismatch. Choose a fresh separate folder; do not edit, migrate or relabel a save.'
    }
} elseif ($Resume) { throw 'Cannot resume a missing mobile-bootstrap save.' }
if (-not $Projection) { $Projection = Join-Path $Root 'docs/mobile-bootstrap-godot/godot-static-projection.json' }
$Projection = Require-BusinessPath $Projection
$Maps = Require-BusinessPath $Maps
$NativeLibrary = Require-BusinessPath $NativeLibrary
if ([IO.Path]::GetFileName($NativeLibrary) -ne 'business_lua.dll') { throw 'Expected business_lua.dll.' }
if (-not (Get-Command $Python -ErrorAction SilentlyContinue)) { throw 'x64 Python is required for the native ABI probe.' }
& $Python (Join-Path $Root 'tools/modern_lua_business/probe_native.py') --library $NativeLibrary
if ($LASTEXITCODE -ne 0) { throw 'Native DLL validation failed; no server was started.' }
$BusinessData = Require-BusinessPath (Join-Path $Root 'server-business/ModernLua/data/npc-learning') 'Container'
$Navigation = Require-BusinessPath (Join-Path $Root 'client/assets/maps/10025_quanzhou/navigation.json.gz')
$Check = [Net.Sockets.TcpListener]::new([Net.IPAddress]::Loopback, $Port)
try { $Check.Start() } finally { $Check.Stop() }
Push-Location $Root
$OldPath = $env:PATH
try {
    & dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Debug -m:1 --nologo
    if ($LASTEXITCODE -ne 0) { throw 'BusinessHost build failed.' }
    $HostDirectory = Join-Path $Root 'server-business/Online/bin/Debug/net8.0'
    $HostDll = Require-BusinessPath (Join-Path $HostDirectory 'Jianxia2.BusinessHost.dll')
    $AdjacentNative = Join-Path $HostDirectory 'business_lua.dll'
    if (Test-Path -LiteralPath $AdjacentNative) {
        if ((Get-FileHash -LiteralPath $AdjacentNative -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $NativeLibrary -Algorithm SHA256).Hash) {
            throw 'A different business_lua.dll exists beside BusinessHost. Review it manually; this script will not replace it.'
        }
    } else { Copy-Item -LiteralPath $NativeLibrary -Destination $AdjacentNative -ErrorAction Stop }
    if ($CreatingSave -and (Test-Path -LiteralPath $SaveDirectory)) { throw 'SaveDirectory appeared during startup. Choose a new folder; no save was opened.' }
    $env:PATH = (Split-Path $NativeLibrary -Parent) + ';' + $OldPath
    # Exactly the finite static profile. Do not reuse Run-BusinessServer.ps1,
    # whose ordinary gameplay capabilities intentionally differ from this one.
    $HostArguments = @(
        $HostDll, '--business-data', $BusinessData, '--maps', $Maps,
        '--data-dir', $SaveDirectory, '--adventure-navigation', $Navigation,
        '--mobile-bootstrap-profile', $Profile, '--mobile-bootstrap-projection', $Projection,
        '--port', "$Port"
    )
    Write-Host 'Mobile decompressed static bootstrap: GS100 / mobile25 type1 / Godot asset10025.'
    Write-Host 'New male1011 characters with empty owned inventory and skills only. Movement is not enabled.'
    Write-Host 'Hero CharPrototype is NEW diagnostic metadata and is unused by Godot; no verified Unity row is claimed.'
    Write-Host "Separate save: $SaveDirectory"
    Write-Host "Wait for business-ui listening 127.0.0.1:$Port, then run Run-BusinessClient.ps1 -MobileBootstrap. Ctrl+C stops the server."
    & dotnet @HostArguments
    if ($LASTEXITCODE -ne 0) { throw "BusinessHost exited with code $LASTEXITCODE" }
} finally {
    $env:PATH = $OldPath
    Pop-Location
}
