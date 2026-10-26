#requires -Version 5.1
<#!
Read-only source collector. No network, credentials, game execution, deletion or
source writes. Only a new unique child of OutputParent is written.
Default: smallest blocked map 518. Use -All for the eight known blocked maps.
!#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$SourceRoot,
    [ValidateSet(169,171,513,514,515,516,517,518)][int[]]$MapId = @(518),
    [switch]$All,
    [string]$OutputParent = [Environment]::GetFolderPath('Desktop')
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$MaxZipBytes = [int64](24 * 1024 * 1024)
$CatalogSha256 = 'aa0d8bbcccf791bb2a5ea00f3c65b49f9fd72e14a9f91df2e4bf281bf9f7d25d'
$OutputDirectory = $null
$OutputCreated = $false
$Rows = [System.Collections.Generic.List[object]]::new()
$Archives = [System.Collections.Generic.List[object]]::new()
$LockedSources = [System.Collections.Generic.List[object]]::new()
$FatalError = $null
$FinalStatus = 'FAILED'
$ExitCode = 3
$Utf8 = [System.Text.UTF8Encoding]::new($false)

function Get-StreamSha256([System.IO.Stream]$Stream) {
    $hash = [System.Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($hash.ComputeHash($Stream)).Replace('-', '').ToLowerInvariant() }
    finally { $hash.Dispose() }
}
function Get-FileSha256([string]$Path) {
    $file = [System.IO.File]::Open($Path, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
    try { return (Get-StreamSha256 $file) } finally { $file.Dispose() }
}
function Assert-NoReparsePath([string]$Path) {
    $cursor = [System.IO.Path]::GetFullPath($Path)
    while (-not [string]::IsNullOrEmpty($cursor)) {
        $attributes = [System.IO.File]::GetAttributes($cursor)
        if (($attributes -band [System.IO.FileAttributes]::ReparsePoint) -ne 0) { throw 'REPARSE_POINT_REFUSED' }
        $parent = [System.IO.Directory]::GetParent($cursor)
        if ($null -eq $parent) { break }
        $cursor = $parent.FullName
    }
}
function Get-ErrorCode($ErrorRecord) {
    $exception = $ErrorRecord.Exception
    while ($null -ne $exception.InnerException) { $exception = $exception.InnerException }
    if (($exception -is [System.IO.FileNotFoundException]) -or ($exception -is [System.IO.DirectoryNotFoundException])) { return 'MISSING' }
    if ($exception -is [System.UnauthorizedAccessException]) { return 'ACCESS_DENIED' }
    if ($exception.Message -eq 'REPARSE_POINT_REFUSED') { return 'REPARSE_POINT_REFUSED' }
    return 'IO_ERROR_OR_SOURCE_LOCKED'
}
function Write-Json([string]$Path, $Value) {
    [System.IO.File]::WriteAllText($Path, ($Value | ConvertTo-Json -Depth 20) + [Environment]::NewLine, $Utf8)
}
function Get-ZipBudget($Row) {
    # Stored/deflate block overhead plus conservative headers and UTF8 names.
    # The actual closed ZIP is checked again; this estimate is never final proof.
    $nameBytes = [System.Text.Encoding]::UTF8.GetByteCount([string]$Row.path)
    return [int64]$Row.expectedBytes + [int64]([Math]::Ceiling($Row.expectedBytes / 65535.0) + 2) * 5 + 1024 + 2 * $nameBytes
}
function Get-Partitions($Sources) {
    $groups = [System.Collections.Generic.List[object]]::new()
    foreach ($source in ($Sources | Sort-Object @{Expression = { $_.Row.expectedBytes }; Descending = $true}, @{Expression = { $_.Row.path }; Ascending = $true})) {
        $budget = Get-ZipBudget $source.Row
        if ($budget + 4096 -gt $MaxZipBytes) { throw 'SINGLE_FILE_EXCEEDS_ZIP_BUDGET' }
        $chosen = $null
        foreach ($group in $groups) { if ($group.budgetBytes + $budget -le $MaxZipBytes) { $chosen = $group; break } }
        if ($null -eq $chosen) {
            $chosen = [pscustomobject]@{ budgetBytes = [int64]4096; Sources = [System.Collections.Generic.List[object]]::new() }
            $groups.Add($chosen)
        }
        $chosen.budgetBytes += $budget
        $chosen.Sources.Add($source)
    }
    return $groups.ToArray()
}
function Write-VerifiedArchive($Group, [int]$Number) {
    $name = 'bundles-{0:D2}.zip' -f $Number
    $partial = Join-Path $OutputDirectory ($name + '.partial')
    $final = Join-Path $OutputDirectory $name
    $out = [System.IO.File]::Open($partial, [System.IO.FileMode]::CreateNew, [System.IO.FileAccess]::ReadWrite, [System.IO.FileShare]::None)
    $zip = $null
    try {
        $zip = [System.IO.Compression.ZipArchive]::new($out, [System.IO.Compression.ZipArchiveMode]::Create, $true, [System.Text.Encoding]::UTF8)
        foreach ($source in $Group.Sources) {
            $entry = $zip.CreateEntry([string]$source.Row.path, [System.IO.Compression.CompressionLevel]::NoCompression)
            $entry.LastWriteTime = [DateTimeOffset]::new(1980, 1, 1, 0, 0, 0, [TimeSpan]::Zero)
            $target = $entry.Open()
            try { $source.Stream.Position = 0; $source.Stream.CopyTo($target, 131072) } finally { $target.Dispose() }
        }
    } finally { if ($null -ne $zip) { $zip.Dispose() }; $out.Dispose() }
    $size = ([System.IO.FileInfo]$partial).Length
    if ($size -gt $MaxZipBytes) { throw 'ACTUAL_ZIP_EXCEEDS_24_MIB' }
    $expected = @{}
    foreach ($source in $Group.Sources) { $expected[[string]$source.Row.path] = $source.Row }
    $seen = @{}
    $readback = [System.IO.File]::Open($partial, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
    $reader = $null
    try {
        $reader = [System.IO.Compression.ZipArchive]::new($readback, [System.IO.Compression.ZipArchiveMode]::Read, $true)
        if ($reader.Entries.Count -ne $expected.Count) { throw 'ZIP_ENTRY_COUNT_MISMATCH' }
        foreach ($entry in $reader.Entries) {
            if ((-not $expected.ContainsKey($entry.FullName)) -or $seen.ContainsKey($entry.FullName)) { throw 'ZIP_EXTRA_OR_DUPLICATE_ENTRY' }
            $row = $expected[$entry.FullName]
            if ($entry.FullName -cne $row.path) { throw 'ZIP_ENTRY_NAME_CASE_MISMATCH' }
            if ($entry.Length -ne $row.expectedBytes) { throw 'ZIP_ENTRY_SIZE_MISMATCH' }
            $input = $entry.Open()
            try { $actualHash = Get-StreamSha256 $input } finally { $input.Dispose() }
            if ($actualHash -cne $row.expectedSha256) { throw 'ZIP_ENTRY_SHA256_MISMATCH' }
            $seen[$entry.FullName] = $true
        }
    } finally { if ($null -ne $reader) { $reader.Dispose() }; $readback.Dispose() }
    $archiveHash = Get-FileSha256 $partial
    [System.IO.File]::Move($partial, $final) # fails rather than overwrite an existing file
    foreach ($source in $Group.Sources) { $source.Row.archive = $name; $source.Row.zipReadbackVerified = $true }
    return [pscustomobject]@{ name = $name; bytes = $size; sha256 = $archiveHash; entryCount = $expected.Count; entryPaths = @($expected.Keys | Sort-Object); maxBytes = $MaxZipBytes; everyEntryHashReadBack = $true }
}

try {
    if ($All -and $PSBoundParameters.ContainsKey('MapId')) { throw 'CHOOSE_MAPID_OR_ALL_NOT_BOTH' }
    if ([string]::IsNullOrWhiteSpace($OutputParent)) { throw 'OUTPUT_PARENT_REQUIRED_EXISTING_LOCAL_DIRECTORY' }
    # Reject UNC/network shares. The collector performs no intentional network access.
    foreach ($path in @($SourceRoot, $OutputParent)) { if ($path.StartsWith('\\') -or $path -match '^[a-zA-Z]+://') { throw 'LOCAL_PATHS_ONLY_NO_UNC_OR_URL' } }
    $sourceRootFull = [System.IO.Path]::GetFullPath($SourceRoot)
    $parentFull = [System.IO.Path]::GetFullPath($OutputParent)
    if ($sourceRootFull.Length -gt 3) { $sourceRootFull = $sourceRootFull.TrimEnd('\', '/') }
    if ($parentFull.Length -gt 3) { $parentFull = $parentFull.TrimEnd('\', '/') }
    foreach ($path in @($sourceRootFull, $parentFull)) {
        $drive = [System.IO.DriveInfo]::new([System.IO.Path]::GetPathRoot($path))
        if ($drive.DriveType -eq [System.IO.DriveType]::Network) { throw 'MAPPED_NETWORK_DRIVES_REFUSED' }
    }
    $sourcePrefix = $sourceRootFull.TrimEnd('\', '/') + '\'
    if ((-not [System.IO.Directory]::Exists($sourceRootFull)) -or (-not [System.IO.Directory]::Exists($parentFull))) { throw 'SOURCE_ROOT_AND_OUTPUT_PARENT_MUST_EXIST' }
    Assert-NoReparsePath $sourceRootFull; Assert-NoReparsePath $parentFull
    if ($parentFull.Equals($sourceRootFull, [StringComparison]::OrdinalIgnoreCase) -or $parentFull.StartsWith($sourcePrefix, [StringComparison]::OrdinalIgnoreCase)) { throw 'OUTPUT_MUST_BE_OUTSIDE_SOURCE_ROOT' }
    $catalogPath = Join-Path $PSScriptRoot 'missing-eight-scene-bundles.json'
    if ((Get-FileSha256 $catalogPath) -cne $CatalogSha256) { throw 'COLLECTOR_CATALOG_PIN_MISMATCH' }
    $catalog = [System.IO.File]::ReadAllText($catalogPath, [System.Text.Encoding]::UTF8) | ConvertFrom-Json
    $selectedMaps = @(if ($All) { $catalog.mapIds | Sort-Object -Unique } else { $MapId | Sort-Object -Unique })
    if ($selectedMaps.Count -eq 0) { throw 'NO_MAPS_SELECTED' }
    $selected = @($catalog.files | Where-Object { $entryMaps = $_.maps; @($selectedMaps | Where-Object { $entryMaps -contains $_ }).Count -gt 0 })
    $OutputDirectory = Join-Path $parentFull ('jx2-bundles-' + [DateTime]::UtcNow.ToString('yyyyMMddTHHmmssfffZ') + '-' + [Guid]::NewGuid().ToString('N'))
    $null = New-Item -Path $OutputDirectory -ItemType Directory -ErrorAction Stop
    $OutputCreated = $true
    Add-Type -AssemblyName System.IO.Compression
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    foreach ($file in $selected) {
        $row = [pscustomobject]@{ path = [string]$file.path; maps = @($file.maps); expectedBytes = [int64]$file.bytes; expectedSha256 = [string]$file.sha256; status = 'NOT_CHECKED'; actualBytes = $null; actualSha256 = $null; archive = $null; zipReadbackVerified = $false }
        $Rows.Add($row); $stream = $null
        try {
            if ($row.path -match '(^/|\\|:|(^|/)\.\.?(/|$))') { throw 'CATALOG_RELATIVE_PATH_INVALID' }
            $full = [System.IO.Path]::GetFullPath((Join-Path $sourceRootFull $row.path.Replace('/', '\')))
            if (-not $full.StartsWith($sourcePrefix, [StringComparison]::OrdinalIgnoreCase)) { throw 'SOURCE_PATH_ESCAPES_ROOT' }
            Assert-NoReparsePath $full
            # FileShare.Read prevents concurrent source writes/deletion while all
            # verified streams are retained through archive readback on Windows.
            $stream = [System.IO.File]::Open($full, [System.IO.FileMode]::Open, [System.IO.FileAccess]::Read, [System.IO.FileShare]::Read)
            $row.actualBytes = $stream.Length
            $prefix = New-Object byte[] 512; $read = $stream.Read($prefix, 0, $prefix.Length); $stream.Position = 0
            $prefixText = [System.Text.Encoding]::UTF8.GetString($prefix, 0, $read).TrimStart([char]0xFEFF)
            if ($prefixText.StartsWith('version https://git-lfs.github.com/spec/v1', [StringComparison]::Ordinal)) { $row.status = 'LFS_POINTER_NOT_PAYLOAD'; continue }
            if ($stream.Length -ne $row.expectedBytes) { $row.status = 'SIZE_MISMATCH'; continue }
            $row.actualSha256 = Get-StreamSha256 $stream
            if ($row.actualSha256 -cne $row.expectedSha256) { $row.status = 'SHA256_MISMATCH_DIFFERENT_VERSION_OR_CORRUPT'; continue }
            $row.status = 'VERIFIED_PAYLOAD'; $LockedSources.Add([pscustomobject]@{ Row = $row; Stream = $stream }); $stream = $null
        } catch { $row.status = Get-ErrorCode $_ }
        finally { if ($null -ne $stream) { $stream.Dispose() } }
    }
    $number = 0
    foreach ($group in @(Get-Partitions $LockedSources)) { $number++; $Archives.Add((Write-VerifiedArchive $group $number)) }
    $bad = @($Rows | Where-Object { $_.status -ne 'VERIFIED_PAYLOAD' }).Count
    if ($bad -eq 0 -and $Rows.Count -eq $selected.Count) { $FinalStatus = 'ALL_SELECTED_PAYLOADS_VERIFIED_AND_ZIP_READBACK_PASSED'; $ExitCode = 0 }
    elseif ($LockedSources.Count -gt 0) { $FinalStatus = 'PARTIAL_VERIFIED_PAYLOADS_COLLECTED'; $ExitCode = 2 }
    else { $FinalStatus = 'NO_VERIFIED_PAYLOADS_COLLECTED'; $ExitCode = 2 }
} catch { $FatalError = $_.Exception.Message; $FinalStatus = 'FAILED'; $ExitCode = 3 }
finally {
    foreach ($source in $LockedSources) { $source.Stream.Dispose() }
    if ($OutputCreated -and [System.IO.Directory]::Exists($OutputDirectory)) {
        $manifest = [pscustomobject]@{ schemaVersion = 1; status = $FinalStatus; exitCode = $ExitCode; sourceRepository = 'balbalbal-tech/jx2Res'; sourceRevision = '80d85636b0cd82bd5f334a2a6a360f507f4abdb7'; collectorCatalogSha256 = $CatalogSha256; createdUtc = [DateTime]::UtcNow.ToString('o'); sourceRootAbsolutePathRecorded = $false; selectedMapIds = @($selectedMaps); files = $Rows.ToArray(); archives = $Archives.ToArray(); fatalError = $FatalError; sourceFilesDeletedOrWritten = $false; networkOrCredentialsUsed = $false; originalGameExecuted = $false; cloudOriginalPayloadAvailableAtPreparation = $false; typedDecodeAndSourceVersionPairingStillRequired = $true; recoveryGuaranteed = $false; partialZipFilesMustNotBeUploaded = $true }
        Write-Json (Join-Path $OutputDirectory 'collection-manifest.json') $manifest
        $lines = @(
            ('Status: ' + $FinalStatus)
            ('Selected maps: ' + ($selectedMaps -join ', '))
            'Do not upload *.partial. Send final bundles-*.zip and collection-manifest.json only after review.'
            'This does not prove map recovery or source-version pairing. Typed validation is still required.'
        )
        foreach ($row in $Rows) { $lines += ($row.status + '  ' + $row.path) }
        [System.IO.File]::WriteAllText((Join-Path $OutputDirectory 'SUMMARY.txt'), ($lines -join [Environment]::NewLine) + [Environment]::NewLine, $Utf8)
        Write-Output ('Output: ' + $OutputDirectory)
    }
}
Write-Output ('Status: ' + $FinalStatus)
if ($null -ne $FatalError) { Write-Error $FatalError -ErrorAction Continue }
exit $ExitCode
