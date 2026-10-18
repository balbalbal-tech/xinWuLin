# Read-only validation of the same command the launcher will use for its ABI probe.
# No PATH/configuration edits, installation, DLL load, save or game process.
function Assert-MobilePython64([string]$Command) {
    $next = "In a new terminal run 'where.exe python' and 'python --version'; select an existing Python 3 x64 interpreter for this launcher command, then reopen the launcher. This script does not change PATH, install Python, or rebuild a DLL."
    if ([string]::IsNullOrWhiteSpace($Command) -or -not (Get-Command $Command -ErrorAction SilentlyContinue)) {
        throw "Python runtime preflight: command '$Command' was not found. $next"
    }
    # sys.executable proves that an interpreter actually ran. Merely finding a
    # WindowsApps execution alias is not evidence of a usable Python runtime.
    $code = "import json, struct, sys; print(json.dumps({'major': sys.version_info[0], 'bits': struct.calcsize('P') * 8, 'executable': sys.executable}))"
    try {
        $lines = @(& $Command -c $code 2>&1)
        $exitCode = $LASTEXITCODE
    } catch {
        throw "Python runtime preflight: command '$Command' could not run the interpreter check. $next"
    }
    if ($exitCode -ne 0) {
        throw "Python runtime preflight: command '$Command' exited with code $exitCode before DLL validation. A missing interpreter or inactive WindowsApps alias is possible. $next"
    }
    $result = $null
    try {
        if ($lines.Count -ne 1) { throw 'unexpected_output' }
        $text = [string]$lines[0]
        if (-not $text.TrimStart().StartsWith('{')) { throw 'not_object' }
        $result = $text | ConvertFrom-Json -ErrorAction Stop
        $names = @($result.PSObject.Properties.Name)
        if ($names.Count -ne 3 -or -not ($names -ccontains 'major') -or -not ($names -ccontains 'bits') -or
            -not ($names -ccontains 'executable') -or
            ($result.major -isnot [int] -and $result.major -isnot [long]) -or
            ($result.bits -isnot [int] -and $result.bits -isnot [long]) -or
            $result.executable -isnot [string] -or [string]::IsNullOrWhiteSpace($result.executable)) { throw 'invalid_result' }
    } catch {
        throw "Python runtime preflight: command '$Command' returned no valid interpreter identity. A command/WindowsApps alias alone is not enough. $next"
    }
    if ($result.major -ne 3 -or $result.bits -ne 64) {
        throw "Python runtime preflight: '$($result.executable)' is Python $($result.major), $($result.bits)-bit; this native ABI probe requires Python 3, 64-bit. This is an interpreter mismatch, not proof of a faulty DLL. $next"
    }
    return [pscustomobject]@{Major=$result.major; Bits=$result.bits; Executable=$result.executable}
}
