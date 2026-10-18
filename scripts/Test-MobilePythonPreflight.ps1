param([string]$RepositoryRoot = (Split-Path $PSScriptRoot -Parent))
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $RepositoryRoot 'scripts/MobilePythonPreflight.ps1')
$script:checks = 0
$script:calls = 0
$script:mode = 'valid'
function Assert-Check([bool]$Condition, [string]$Label) {
    if (-not $Condition) { throw "FAIL $Label" }
    $script:checks++; Write-Host "PASS $Label"
}
function PythonRuntimeMock {
    $script:calls++
    if ($args.Count -ne 2 -or $args[0] -cne '-c' -or $args[1] -notmatch 'sys.version_info' -or
        $args[1] -notmatch "struct.calcsize\('P'\)" -or $args[1] -notmatch 'sys.executable') { throw 'Unexpected runtime probe arguments' }
    $global:LASTEXITCODE = 0
    switch ($script:mode) {
        'valid' { '{"major":3,"bits":64,"executable":"C:\\Python With Spaces\\python.exe"}'; return }
        'x86' { '{"major":3,"bits":32,"executable":"C:\\Python32\\python.exe"}'; return }
        'old' { '{"major":2,"bits":64,"executable":"C:\\Python27\\python.exe"}'; return }
        'alias' { $global:LASTEXITCODE = 9009; 'Python was not found'; return }
        'malformed' { 'WindowsApps\python.exe'; return }
        'emptyExe' { '{"major":3,"bits":64,"executable":""}'; return }
        'failure' { throw 'Cannot start interpreter' }
        default { throw 'Unknown test mode' }
    }
}
function Expect-Rejection([string]$Mode,[string]$Expected) {
    $script:mode = $Mode; $errorText = $null
    try { $null = Assert-MobilePython64 'PythonRuntimeMock' } catch { $errorText = $_.Exception.Message }
    Assert-Check ($null -ne $errorText -and $errorText -like "*$Expected*" -and $errorText -like '*where.exe python*') $Mode
}
$before = $script:calls; $missing = $null
try { $null = Assert-MobilePython64 ('MissingPython_' + [Guid]::NewGuid().ToString('N')) } catch { $missing = $_.Exception.Message }
Assert-Check ($null -ne $missing -and $missing -like '*was not found*' -and $script:calls -eq $before) 'missing command rejected before execution'
$result = Assert-MobilePython64 'PythonRuntimeMock'
Assert-Check ($result.Major -eq 3 -and $result.Bits -eq 64 -and $result.Executable -like '*Python With Spaces*') 'valid actual runtime identity accepted'
Expect-Rejection 'x86' '32-bit'
Expect-Rejection 'old' 'Python 2'
Expect-Rejection 'alias' 'code 9009'
Expect-Rejection 'malformed' 'no valid interpreter identity'
Expect-Rejection 'emptyExe' 'no valid interpreter identity'
Expect-Rejection 'failure' 'could not run'
Write-Host "FINALPASS $script:checks Python preflight checks; only mocked runtime invocation, no DLL, build, install, Host, Godot or save touched."
