#requires -Version 5.1
<#
Explicit NEW owner-HP wire fixture acceptance. Builds/runs only when invoked.
Never starts from an ordinary save or enables a client-origin attribute command.
Windows execution has not been validated by the Linux authoring environment.
#>
[CmdletBinding()]
param(
    [string]$RepoRoot = 'D:\xinWuLin',
    [Parameter(Mandatory = $true)][string]$GodotExe,
    [Parameter(Mandatory = $true)][string]$MapPackage,
    [Parameter(Mandatory = $true)][string]$NativeLibraryDirectory,
    [Parameter(Mandatory = $true)][string]$FreshRun,
    [string]$DotNetExe = 'dotnet',
    [ValidateRange(30, 3600)][int]$BuildTimeoutSeconds = 900,
    [ValidateRange(30, 3600)][int]$AcceptanceTimeoutSeconds = 600
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$exitCode = 1
$owned = New-Object 'System.Collections.Generic.List[System.Diagnostics.Process]'
$hostProcess = $null
$hostOutput = $null
$run = $null
$runOwned = $false

function Require-Path([string]$Value, [bool]$Directory) {
    if (-not [IO.Path]::IsPathRooted($Value)) { throw "Absolute path required: $Value" }
    $item = Get-Item -LiteralPath $Value -ErrorAction Stop
    if ([bool]$item.PSIsContainer -ne $Directory) { throw "Wrong path type: $Value" }
    return $item.FullName
}
function Quote-NativeArgument([string]$Value) {
    # Windows filenames cannot contain double quotes. Refuse them rather than
    # interpreting command text; no shell/cmd.exe is used for any child launch.
    if ($Value.Contains('"') -or $Value -match '[\x00-\x1f]') { throw 'Unsupported character in process argument' }
    $trailing = [regex]::Match($Value, '\\+$').Value
    return '"' + $Value + $trailing + '"'
}
function Start-Owned([string]$Exe, [string[]]$Arguments, [string]$LogName) {
    $argumentsText = (($Arguments | ForEach-Object { Quote-NativeArgument $_ }) -join ' ')
    $oldPath = $env:PATH
    try {
        # Child-only inheritance; restore this script's PATH immediately. Never
        # alter registry/system/user PATH and never install native libraries.
        $env:PATH = $script:native + ';' + $oldPath
        $process = Start-Process -FilePath $Exe -ArgumentList $argumentsText -WorkingDirectory $script:repo `
            -NoNewWindow -PassThru -RedirectStandardOutput (Join-Path $script:run "$LogName.stdout.log") `
            -RedirectStandardError (Join-Path $script:run "$LogName.stderr.log")
    } finally { $env:PATH = $oldPath }
    $script:owned.Add($process)
    return $process
}
function Wait-Owned([System.Diagnostics.Process]$Process, [int]$Seconds, [string]$Name) {
    $deadline = [DateTime]::UtcNow.AddSeconds($Seconds)
    while (-not $Process.HasExited) {
        if ([DateTime]::UtcNow -ge $deadline) { throw "$Name timed out; see retained logs" }
        Start-Sleep -Milliseconds 100
        $Process.Refresh()
    }
    # WaitForExit also completes redirected stream processing before readback.
    $Process.WaitForExit()
    if ($Process.ExitCode -ne 0) { throw "$Name exited $($Process.ExitCode); see retained logs" }
}
function Wait-Ready([System.Diagnostics.Process]$Process, [string]$Path) {
    $deadline = [DateTime]::UtcNow.AddSeconds(60)
    $readyError = "ready.json not created"
    while ([DateTime]::UtcNow -lt $deadline) {
        $Process.Refresh()
        if ($Process.HasExited) { $Process.WaitForExit(); throw "Fixture Host exited $($Process.ExitCode) before ready" }
        if (Test-Path -LiteralPath $Path -PathType Leaf) {
            try {
                # File creation and write are separate; tolerate an incomplete
                # ready file while the owning Host is still alive.
                $ready = Get-Content -LiteralPath $Path -Raw | ConvertFrom-Json
                if ($ready.schema -ne 'owner-hp-fixture-qa-v1' -or [int]$ready.port -lt 1 -or [int]$ready.port -gt 65535) {
                    throw 'Unexpected ready schema or port'
                }
                return $ready
            } catch { $readyError = $_.Exception.Message }
        }
        Start-Sleep -Milliseconds 100
    }
    throw "Fixture Host ready timeout: $readyError; inspect host logs and ready.json"
}
try {
    if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) { throw 'This launcher targets Windows only' }
    $script:repo = Require-Path $RepoRoot $true
    $godot = Require-Path $GodotExe $false
    $maps = Require-Path $MapPackage $false
    $script:native = Require-Path $NativeLibraryDirectory $true
    if (-not (Test-Path -LiteralPath (Join-Path $script:native 'business_lua.dll') -PathType Leaf)) {
        throw 'NativeLibraryDirectory must contain the existing Windows business_lua.dll and its dependencies'
    }
    $dotnet = (Get-Command -Name $DotNetExe -CommandType Application -ErrorAction Stop).Source
    if (-not [IO.Path]::IsPathRooted($FreshRun)) { throw 'FreshRun must be an absolute NEW directory' }
    $script:run = [IO.Path]::GetFullPath($FreshRun)
    if (Test-Path -LiteralPath $script:run) { throw 'FreshRun already exists; choose a new directory. Existing saves are never reused or deleted.' }
    $project = Require-Path (Join-Path $script:repo 'tests\MobileAttributeAdmission\MobileAttributeAdmission.csproj') $false
    $clientProject = Require-Path (Join-Path $script:repo 'client\Jianxia2.Client.csproj') $false
    $clientPath = Require-Path (Join-Path $script:repo 'client') $true
    $null = Require-Path (Join-Path $clientPath 'QA\OwnerHpWireAcceptance.tscn') $false
    New-Item -ItemType Directory -Path $script:run | Out-Null
    $runOwned = $true
    $hostOutput = Join-Path $script:run 'host'
    $clientOutput = Join-Path $script:run 'client'
    Write-Host 'NEW owner-HP fixture test: real checker/socket/HP widget; NOT combat or original Player scheduling.'
    Write-Host "Fresh temporary save: $(Join-Path $hostOutput 'save')"
    Write-Host "All evidence/logs retained: $script:run"
    $build = Start-Owned $dotnet @('build', $project, '-c', 'Debug', '-m:1', '-nodeReuse:false', '-p:UseSharedCompilation=false') 'build-harness'
    Wait-Owned $build $BuildTimeoutSeconds 'Harness build'
    $buildClient = Start-Owned $dotnet @('build', $clientProject, '-c', 'Debug', '-m:1', '-nodeReuse:false', '-p:UseSharedCompilation=false') 'build-client'
    Wait-Owned $buildClient $BuildTimeoutSeconds 'Godot client build'
    $import = Start-Owned $godot @('--headless', '--path', $clientPath, '--editor', '--import', '--quit') 'godot-import'
    Wait-Owned $import $BuildTimeoutSeconds 'Godot asset import'
    $dll = Require-Path (Join-Path $script:repo 'tests\MobileAttributeAdmission\bin\Debug\net8.0\Jianxia2.BusinessHost.Tests.dll') $false
    # The harness requires nonexisting host output, and owns its output/save.
    $hostProcess = Start-Owned $dotnet @($dll, $script:repo, $maps, $hostOutput, '--serve') 'host'
    $ready = Wait-Ready $hostProcess (Join-Path $hostOutput 'ready.json')
    Write-Host "Fixture Host ready on port $($ready.port)"
    $scene = Start-Owned $godot @('--headless', '--path', $clientPath, 'res://QA/OwnerHpWireAcceptance.tscn', '--', `
        '--mobile-owner-hp-fixture-v1', '--owner-hp-host-control', $hostOutput, '--owner-hp-output', $clientOutput) 'godot-acceptance'
    Wait-Owned $scene $AcceptanceTimeoutSeconds 'Godot fixture acceptance'
    $reportPath = Join-Path $clientOutput 'report.json'
    $report = Get-Content -LiteralPath $reportPath -Raw | ConvertFrom-Json
    if ($report.status -ne 'PASS' -or $report.initialHpText -ne '100/100' -or $report.updatedHpText -ne '75/100' -or `
        -not $report.heroCreationIdentityPreserved -or -not $report.actorReferencePreserved -or `
        [Math]::Abs([double]$report.hpWidgetFill - 0.75) -gt 0.000001) { throw 'Godot report did not satisfy the owner-HP fixture acceptance contract' }
    $result = Get-Content -LiteralPath (Join-Path $hostOutput 'result-1.json') -Raw | ConvertFrom-Json
    if ($result.Slot -ne 2 -or $result.PendingCount -ne 0 -or $result.CacheHp -ne 75) { throw 'Actual checker result does not match slot/cache/count contract' }
    # Explicit orderly shutdown is part of acceptance, not just best-effort cleanup.
    [IO.File]::WriteAllText((Join-Path $hostOutput 'stop'), '')
    Wait-Owned $hostProcess 15 'Fixture Host shutdown'
    Write-Host "PASS: fixture checker -> socket85 -> actual Godot HP label/bar. Report: $reportPath"
    Write-Host 'Headless engine/widget verification only; no screenshot/pixel inspection or live combat claim.'
    $exitCode = 0
} catch {
    Write-Error -Message ("Owner HP fixture acceptance failed: " + $_.Exception.Message) -ErrorAction Continue
    if ($runOwned -and $null -ne $script:run -and (Test-Path -LiteralPath $script:run -PathType Container)) {
        [IO.File]::WriteAllText((Join-Path $script:run 'launcher-error.txt'), $_.Exception.ToString())
    }
    $exitCode = 1
} finally {
    if ($null -ne $hostOutput -and (Test-Path -LiteralPath $hostOutput -PathType Container)) {
        try { [IO.File]::WriteAllText((Join-Path $hostOutput 'stop'), '') } catch { Write-Warning $_.Exception.Message; $exitCode = 1 }
    }
    # Only handles returned by this invocation. No process-name searches, broad
    # taskkill, deletion of run/save directories, or stopping another Godot/Host.
    foreach ($process in $owned) {
        try {
            $process.Refresh()
            if (-not $process.HasExited -and -not $process.WaitForExit(5000)) { $process.Kill(); $process.WaitForExit(5000) | Out-Null }
            if (-not $process.HasExited) { Write-Warning "Could not stop owned child $($process.Id)"; $exitCode = 1 }
        } catch { Write-Warning $_.Exception.Message; $exitCode = 1 }
    }
}
exit $exitCode
