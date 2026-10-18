param([string]$RepositoryRoot = (Split-Path $PSScriptRoot -Parent))
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $RepositoryRoot 'scripts/Windows-BusinessCommon.ps1')
$script:mode = 'valid'; $script:calls = 0; $script:checks = 0
function Get-Command {
    param([string]$Name, [string]$ErrorAction)
    if ($Name -cne 'dotnet') { throw 'Only dotnet command discovery is expected by this fixture' }
    if ($script:mode -ne 'missing') { return [pscustomobject]@{Name='dotnet'; CommandType='Function'} }
}
function dotnet {
    if ($args.Count -ne 1 -or $args[0] -notin @('--list-sdks','--info')) { throw 'Unexpected dotnet invocation; no real tool will run' }
    $script:calls++; $global:LASTEXITCODE = 0
    if ($args[0] -ceq '--list-sdks') {
        switch ($script:mode) {
            'noSdk' { return }
            'otherSdk' { '9.0.100 [mock sdk path]'; return }
            'sdkExit' { $global:LASTEXITCODE=7; return }
            'sdkThrows' { throw 'mock executable cannot run' }
            default { '8.0.426 [mock sdk path]'; return }
        }
    }
    if ($script:mode -ceq 'infoExit') { $global:LASTEXITCODE=9; return }
    if ($script:mode -ceq 'wrongArch') { 'RID: win-x86'; return }
    'RID: win-x64'
}
function Check([bool]$Condition,[string]$Label) {
    if (-not $Condition) { throw "FAIL $Label" }
    $script:checks++; Write-Host "PASS $Label"
}
function Reject([string]$Mode,[string]$Text,[int]$Calls) {
    $script:mode=$Mode; $script:calls=0; $errorText=$null
    try { Require-WindowsBusiness } catch { $errorText=$_.Exception.Message }
    Check ($null -ne $errorText -and $errorText -like "*$Text*" -and $errorText -like '*dotnet --list-sdks*' -and $script:calls -eq $Calls) $Mode
}
$oldOs=$env:OS
try {
    # This environment flag only selects the Windows branch in this isolated
    # mock process. It is not proof of a Windows execution or an OS change.
    $env:OS='Windows_NT'
    Reject 'missing' 'command was not found' 0
    Reject 'noSdk' 'reported no installed SDK' 1
    Reject 'otherSdk' 'none is .NET SDK 8' 1
    Reject 'sdkExit' 'exit code 7' 1
    Reject 'sdkThrows' 'could not query installed SDKs' 1
    Reject 'wrongArch' 'does not report win-x64' 2
    Reject 'infoExit' 'exit code 9' 2
    $script:mode='valid'; $script:calls=0; Require-WindowsBusiness
    Check ($script:calls -eq 2) 'SDK8 x64 preserves the two original read-only queries'
} finally { $env:OS=$oldOs }
Write-Host "FINALPASS $script:checks dotnet diagnostics checks; mocked discovery/query only, no build, installation, PATH, user save or real Windows execution."
