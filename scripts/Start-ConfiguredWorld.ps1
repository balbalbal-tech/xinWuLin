param(
    [Parameter(Mandatory=$true)][ValidateSet('Server','Client')][string]$Target,
    [string]$Godot = '',
    [ValidateRange(1024,65535)][int]$Port = 9007,
    [uint32]$StartMap = 0,
    [string]$SaveDirectory = '',
    [switch]$NoBuild,
    [switch]$NativeOnly,
    [switch]$Quest1201,
    [switch]$Combat1202,
    [switch]$Guide1203,
    [switch]$SourceMotion,
    [switch]$All31Combat,
    [switch]$All31SourceMotion,
    [switch]$ManualLevel,
    [switch]$CharacterDirectory,
    [switch]$RootEntry,
    [switch]$TravelResult,
    [switch]$BackgroundNativeMap,
    [switch]$StagedNativeMap,
    [switch]$KillExperience25,
    [switch]$PreparedStrike,
    [switch]$DisableOrdinaryProximity,
    [switch]$InventoryRead,
    [switch]$NpcStatus,
    [switch]$GenericTalk1204,
    [switch]$GenericTalkFamily,
    [switch]$KillTask,
    [string]$KillSource = '',
    [string]$GenericCreation = '',
    [string]$GenericDeployment = '',
    [string]$GenericDialogue = '',
    [switch]$FieldAi,
    [switch]$FieldAiV2,
    [switch]$FieldAiV3,
    [switch]$FieldAiV4,
    [string]$FieldAiPolicy = '',
    [string]$FieldAiConfiguration = '',
    [switch]$PlayerHealth,
    [switch]$WindupFeedback,
    [switch]$WindupPresentation,
    [string]$PlayerHealthConfiguration = '',
    [switch]$FieldProactive,
    [string]$FieldProactiveConfiguration = ''
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$Root = [IO.Path]::GetFullPath((Split-Path $PSScriptRoot -Parent))
$ClientRoot = Join-Path $Root 'client'
# Root BATs select the ordinary directory only when no explicit alternate profile was selected.
# Direct script callers and explicit -CharacterDirectory (including :$false) keep their choice.
if ($RootEntry -and -not $PSBoundParameters.ContainsKey('CharacterDirectory') -and -not ($NativeOnly -or $Quest1201 -or $Combat1202 -or $Guide1203 -or $SourceMotion -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $FieldProactive)) { $CharacterDirectory = $true }
# Ordinary two-BAT startup includes read-only inventory on the existing root.
# Explicit profiles retain their defaults; an explicit -InventoryRead:$false wins.
if ($ManualLevel -and -not $PSBoundParameters.ContainsKey('InventoryRead') -and -not ($FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask)) { $InventoryRead = $true }
# Ordinary two-BAT source NPC status is read-only; explicit -NpcStatus:$false wins.
# Keep legacy/experimental profiles opt-in and preserve all existing validation below.
if ($All31Combat -and $All31SourceMotion -and $ManualLevel -and $CharacterDirectory -and -not $PSBoundParameters.ContainsKey('NpcStatus') -and -not ($NativeOnly -or $Quest1201 -or $Combat1202 -or $Guide1203 -or $SourceMotion -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $FieldProactive)) { $NpcStatus = $true }
if ($InventoryRead -and -not $ManualLevel) { throw '-InventoryRead requires explicit -ManualLevel; read-only same-root inventory only.' }
if ($NpcStatus -and -not $ManualLevel) { throw '-NpcStatus requires explicit schema5 -ManualLevel; no profile or save migration.' }
if ($ManualLevel -and (-not $All31Combat -or -not $All31SourceMotion)) { throw '-ManualLevel requires explicit -All31Combat and -All31SourceMotion; use separate schema5 fresh saves only.' }
# Internal paired-client validation opt-in. The two BAT defaults are not changed here.
if ($CharacterDirectory -and (-not $ManualLevel -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $PlayerHealth)) { throw '-CharacterDirectory requires the ordinary ManualLevel/All31 source closure, not an explicit legacy test profile.' }
# NEW paired ordinary travel result is explicit opt-in, not implied by RootEntry.
# Independent NEW schema24 directory; never adopts or modifies the schema14 namespace.
if ($KillExperience25 -and (-not $CharacterDirectory -or -not $ManualLevel -or -not $All31Combat -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $FieldProactive -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $TravelResult -or $PreparedStrike)) { throw '-KillExperience25 requires isolated paired CharacterDirectory/ManualLevel/All31 mode; other experimental gameplay profiles are not combined.' }
# Source-contract/default1267 modes have no pass-through in this launcher.
if ($BackgroundNativeMap -and $KillExperience25) { throw '-BackgroundNativeMap and -KillExperience25 are not a supported combined mode.' }
if ($PSBoundParameters.ContainsKey('StagedNativeMap') -and $Target -ne 'Client') { throw '-StagedNativeMap is client-only.' }
if ($StagedNativeMap -and -not $BackgroundNativeMap) { throw '-StagedNativeMap requires explicit -BackgroundNativeMap and its supported ordinary mode.' }
if ($PSBoundParameters.ContainsKey('BackgroundNativeMap') -and $Target -ne 'Client') { throw '-BackgroundNativeMap is client-only; the server does not accept this switch.' }
if ($BackgroundNativeMap -and (-not $CharacterDirectory -or -not $ManualLevel -or -not $All31Combat -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $FieldProactive -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask)) { throw '-BackgroundNativeMap requires ordinary CharacterDirectory/ManualLevel/All31 client mode; unsupported modes are not enabled.' }
if ($TravelResult -and (-not $CharacterDirectory -or -not $ManualLevel -or -not $All31Combat -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $FieldProactive -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask)) { throw '-TravelResult requires the paired ordinary CharacterDirectory/ManualLevel/All31 mode; field, health, legacy combat and generic modes are not supported.' }
# NEW temporary map3/1183 proximity is selected only by the normal server entry.
# server.bat -DisableOrdinaryProximity retains the previous hit-only behavior.
if ($PSBoundParameters.ContainsKey('DisableOrdinaryProximity') -and ($Target -ne 'Server' -or -not $CharacterDirectory -or -not $ManualLevel -or $FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask -or $PlayerHealth)) { throw '-DisableOrdinaryProximity is only valid for the normal CharacterDirectory/ManualLevel server.' }
# NEW preparation foundation is opt-in; neither BAT enables it and no empty client UI is advertised.
$PreparedStrikeServerArguments = @()
if ($PreparedStrike) {
    if ($Target -ne 'Server' -or -not $CharacterDirectory -or -not $ManualLevel) { throw '-PreparedStrike requires the ordinary CharacterDirectory/ManualLevel server; no client UI is enabled.' }
    $PreparedStrikeServerArguments = @('--configured-world-prepared-strike','NEW-configured-prepared-ordinary-strike-v1')
    Write-Host 'NEW prepared attack enabled for explicit client Open negotiation; not an original learned skill.'
}
$OrdinaryProximityServerArguments = @()
if ($Target -eq 'Server' -and $CharacterDirectory -and $ManualLevel -and -not $DisableOrdinaryProximity -and -not $KillExperience25) {
    $OrdinaryProximityServerArguments = @('--configured-world-ordinary-proximity','NEW-ordinary-map3-prototype1183-proximity-pilot-v1')
    Write-Host 'NEW map3/1183 proximity enabled: original hostility unknown; source spawns, damage and skills unchanged. Disable with server.bat -DisableOrdinaryProximity.'
}
# Explicit source1204 fresh-character test, never selected by the ordinary two BAT defaults.
$GenericArguments = @()
$GenericServerArguments = @()
if (($GenericTalk1204 -and $GenericTalkFamily) -or ($KillTask -and ($GenericTalk1204 -or $GenericTalkFamily))) { throw '-GenericTalk1204 and -GenericTalkFamily are distinct mutually exclusive modes.' }
if ($PSBoundParameters.ContainsKey('GenericCreation') -and ((-not $GenericTalkFamily -and -not $KillTask) -or $Target -ne 'Server')) { throw '-GenericCreation is a server-only family configuration; it is never passed to Client.' }
if (($PSBoundParameters.ContainsKey('GenericDeployment') -or $PSBoundParameters.ContainsKey('GenericDialogue')) -and -not $GenericTalk1204 -and -not $GenericTalkFamily -and -not $KillTask) { throw '-GenericDeployment/-GenericDialogue require explicit -GenericTalk1204 or -GenericTalkFamily.' }
if ($GenericTalk1204) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-GenericTalk1204 requires the existing server.bat/client.bat manual-level flags. Direct PowerShell callers must provide all three explicitly.' }
    if ($FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $NpcStatus -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion) { throw '-GenericTalk1204 is a separate explicit fresh-character test; do not combine other opt-in profiles.' }
    if ($StartMap -notin @(0,1)) { throw '-GenericTalk1204 creates its new character on source map1. Ordinary startup remains map25.' }
    $StartMap = 1
    if (-not $GenericDeployment) { $GenericDeployment = 'config/new-configured-world/quest1204-generic-fresh-deployment.v1.json' }
    if (-not $GenericDialogue) { $GenericDialogue = 'config/new-configured-world/quest1204-source-condition-dialogue.v1.json' }
    if (-not [IO.Path]::IsPathRooted($GenericDeployment)) { $GenericDeployment = Join-Path $Root $GenericDeployment }
    if (-not [IO.Path]::IsPathRooted($GenericDialogue)) { $GenericDialogue = Join-Path $Root $GenericDialogue }
    $GenericDeployment = [IO.Path]::GetFullPath($GenericDeployment)
    $GenericDialogue = [IO.Path]::GetFullPath($GenericDialogue)
    foreach ($sourceFile in @($GenericDeployment,$GenericDialogue)) {
        if (-not (Test-Path -LiteralPath $sourceFile -PathType Leaf)) { throw "Source1204 binding input missing: $sourceFile" }
        $sourceItem = Get-Item -LiteralPath $sourceFile
        if (($sourceItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $sourceItem.Length -lt 1 -or $sourceItem.Length -gt 32768) { throw 'Source1204 inputs must be regular files of at most32KiB. Nothing was modified.' }
    }
    # Size is only a transport bound, not a fixed digest/format pin. Both typed source binders remain authoritative.
    $GenericArguments = @('--configured-world-generic-talk','NEW-talk1204-career2-root-fresh-test-v1','--configured-world-generic-deployment',$GenericDeployment,'--configured-world-generic-dialogue',$GenericDialogue)
}
# One source-driven family; the deployment chooses tasks, never a quest-specific BAT/mode.
if ($GenericTalkFamily) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-GenericTalkFamily requires the existing two-BAT ManualLevel/All31 flags; direct PowerShell callers must provide them once.' }
    if ($FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $NpcStatus -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion) { throw '-GenericTalkFamily cannot combine field/health or other opt-in profiles.' }
    if ($StartMap -notin @(0,1)) { throw '-GenericTalkFamily admits only source map1; ordinary startup remains map25.' }
    if ([string]::IsNullOrWhiteSpace($SaveDirectory)) { throw '-GenericTalkFamily requires an explicit separate -SaveDirectory on both ends; no existing character is reset or converted.' }
    if ([string]::IsNullOrWhiteSpace($GenericDeployment) -or [string]::IsNullOrWhiteSpace($GenericDialogue)) { throw '-GenericTalkFamily requires both owned source -GenericDeployment and -GenericDialogue files.' }
    $StartMap = 1
    if (-not [IO.Path]::IsPathRooted($GenericDeployment)) { $GenericDeployment = Join-Path $Root $GenericDeployment }
    if (-not [IO.Path]::IsPathRooted($GenericDialogue)) { $GenericDialogue = Join-Path $Root $GenericDialogue }
    $GenericDeployment = [IO.Path]::GetFullPath($GenericDeployment)
    $GenericDialogue = [IO.Path]::GetFullPath($GenericDialogue)
    foreach ($inputSpec in @(@($GenericDeployment,262144),@($GenericDialogue,524288))) {
        $sourceFile = [string]$inputSpec[0]
        if (-not (Test-Path -LiteralPath $sourceFile -PathType Leaf)) { throw "Talk-family source input missing: $sourceFile" }
        $sourceItem = Get-Item -LiteralPath $sourceFile
        if (($sourceItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $sourceItem.Length -lt 1 -or $sourceItem.Length -gt [int]$inputSpec[1]) { throw 'Talk-family source inputs must be bounded regular files. No content was changed.' }
    }
    # Bounds are not historic raw-byte/hash pins. Both typed owned source binders decide semantics.
    $GenericArguments = @('--configured-world-generic-talk','NEW-configured-source-talk-family-fresh-v1','--configured-world-generic-deployment',$GenericDeployment,'--configured-world-generic-dialogue',$GenericDialogue)
    if ($Target -eq 'Server') {
        if ([string]::IsNullOrWhiteSpace($GenericCreation)) { throw 'Family Server requires -GenericCreation pointing to a separately enabled fresh Career2/3 JSON copy.' }
        if (-not [IO.Path]::IsPathRooted($GenericCreation)) { $GenericCreation = Join-Path $Root $GenericCreation }
        $GenericCreation = [IO.Path]::GetFullPath($GenericCreation)
        if (-not (Test-Path -LiteralPath $GenericCreation -PathType Leaf)) { throw "Family creation configuration missing: $GenericCreation" }
        $creationItem = Get-Item -LiteralPath $GenericCreation
        if (($creationItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $creationItem.Length -lt 1 -or $creationItem.Length -gt 4096) { throw 'Family creation configuration must be a regular JSON file of at most4KiB.' }
        # Convenience preflight only; Host validates exact fields, source deployment identity and eligibility before any save write.
        $creation = [IO.File]::ReadAllText($GenericCreation) | ConvertFrom-Json
        $creationEnabled = $creation.PSObject.Properties['enabled']
        if ($null -eq $creationEnabled -or $creationEnabled.Value -isnot [bool] -or -not $creationEnabled.Value) { throw 'Family creation must explicitly have boolean enabled=true. Published examples remain disabled; nothing was modified.' }
        $GenericServerArguments = @('--configured-world-generic-talk-creation',$GenericCreation)
    }
}
if ($PSBoundParameters.ContainsKey('KillSource') -and -not $KillTask) { throw '-KillSource requires explicit -KillTask.' }
# NEW ordinary map1 Talk prerequisite + server-only committed-death progression.
if ($KillTask) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-KillTask requires the existing two-BAT ManualLevel/All31 flags; direct PowerShell callers must provide them once.' }
    if ($FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $PlayerHealth -or $NpcStatus -or $NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion) { throw '-KillTask cannot combine field/health or other opt-in profiles.' }
    if ($StartMap -notin @(0,1)) { throw '-KillTask admits only source map1; ordinary startup remains map25.' }
    if ([string]::IsNullOrWhiteSpace($SaveDirectory)) { throw '-KillTask requires an explicit separate -SaveDirectory on both ends; no existing character is reset or converted.' }
    if ([string]::IsNullOrWhiteSpace($GenericDeployment) -or [string]::IsNullOrWhiteSpace($GenericDialogue)) { throw '-KillTask requires both owned source -GenericDeployment and -GenericDialogue files.' }
    if ([string]::IsNullOrWhiteSpace($KillSource)) { throw '-KillTask requires the owned -KillSource packet.' }
    if (-not [IO.Path]::IsPathRooted($KillSource)) { $KillSource = Join-Path $Root $KillSource }
    $KillSource = [IO.Path]::GetFullPath($KillSource)
    $StartMap = 1
    if (-not [IO.Path]::IsPathRooted($GenericDeployment)) { $GenericDeployment = Join-Path $Root $GenericDeployment }
    if (-not [IO.Path]::IsPathRooted($GenericDialogue)) { $GenericDialogue = Join-Path $Root $GenericDialogue }
    $GenericDeployment = [IO.Path]::GetFullPath($GenericDeployment)
    $GenericDialogue = [IO.Path]::GetFullPath($GenericDialogue)
    foreach ($inputSpec in @(@($GenericDeployment,262144),@($GenericDialogue,524288),@($KillSource,524288))) {
        $sourceFile = [string]$inputSpec[0]
        if (-not (Test-Path -LiteralPath $sourceFile -PathType Leaf)) { throw "Talk+Kill source input missing: $sourceFile" }
        $sourceItem = Get-Item -LiteralPath $sourceFile
        if (($sourceItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $sourceItem.Length -lt 1 -or $sourceItem.Length -gt [int]$inputSpec[1]) { throw 'Talk+Kill source inputs must be bounded regular files. No content was changed.' }
    }
    # Bounds are not historic raw-byte/hash pins. Both typed owned source binders decide semantics.
    $GenericArguments = @('--configured-world-generic-talk','NEW-configured-source-kill-task-fresh-v1','--configured-world-generic-deployment',$GenericDeployment,'--configured-world-generic-dialogue',$GenericDialogue,'--configured-world-kill-source',$KillSource)
    if ($Target -eq 'Server') {
        if ([string]::IsNullOrWhiteSpace($GenericCreation)) { throw 'Talk+Kill Server requires -GenericCreation pointing to a separately enabled fresh Career2/3 JSON copy.' }
        if (-not [IO.Path]::IsPathRooted($GenericCreation)) { $GenericCreation = Join-Path $Root $GenericCreation }
        $GenericCreation = [IO.Path]::GetFullPath($GenericCreation)
        if (-not (Test-Path -LiteralPath $GenericCreation -PathType Leaf)) { throw "Family creation configuration missing: $GenericCreation" }
        $creationItem = Get-Item -LiteralPath $GenericCreation
        if (($creationItem.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $creationItem.Length -lt 1 -or $creationItem.Length -gt 4096) { throw 'Family creation configuration must be a regular JSON file of at most4KiB.' }
        # Convenience preflight only; Host validates exact fields, source deployment identity and eligibility before any save write.
        $creation = [IO.File]::ReadAllText($GenericCreation) | ConvertFrom-Json
        $creationEnabled = $creation.PSObject.Properties['enabled']
        if ($null -eq $creationEnabled -or $creationEnabled.Value -isnot [bool] -or -not $creationEnabled.Value) { throw 'Family creation must explicitly have boolean enabled=true. Published examples remain disabled; nothing was modified.' }
        $GenericServerArguments = @('--configured-world-generic-talk-creation',$GenericCreation)
    }
}
# Field AI is an explicit NEW isolated profile, never implied by ordinary manual-level startup.
$FieldAiServerArguments = @()
$FieldAiClientArguments = @()
if (($FieldAi -and $FieldAiV2) -or ($FieldAi -and $FieldAiV3) -or ($FieldAiV2 -and $FieldAiV3) -or ($FieldAiV4 -and ($FieldAi -or $FieldAiV2 -or $FieldAiV3))) { throw '-FieldAi, -FieldAiV2, -FieldAiV3 and -FieldAiV4 are mutually exclusive. No automatic conversion.' }
if ($FieldAiPolicy -and -not $FieldAiV2 -and -not $FieldAiV3 -and -not $FieldAiV4) { throw '-FieldAiPolicy requires explicit -FieldAiV2, -FieldAiV3 or -FieldAiV4; the v1 configuration is separate.' }
if ($FieldAiConfiguration -and -not $FieldAi) { throw '-FieldAiConfiguration requires explicit -FieldAi.' }
if ($FieldAi) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-FieldAi requires -ManualLevel -All31Combat -All31SourceMotion; use server.bat/client.bat with explicit -FieldAi.' }
    if ($StartMap -notin @(0,3)) { throw '-FieldAi supports only NEW map3. Other worldmap destinations are disabled.' }
    if ([string]::IsNullOrWhiteSpace($FieldAiConfiguration)) { throw '-FieldAi requires -FieldAiConfiguration pointing to your separate explicitly enabled JSON copy. Published configuration stays disabled.' }
    if (-not [IO.Path]::IsPathRooted($FieldAiConfiguration)) { $FieldAiConfiguration = Join-Path $Root $FieldAiConfiguration }
    $FieldAiConfiguration = [IO.Path]::GetFullPath($FieldAiConfiguration)
    if (-not (Test-Path -LiteralPath $FieldAiConfiguration -PathType Leaf)) { throw "Field AI configuration missing: $FieldAiConfiguration" }
    $fieldFile = Get-Item -LiteralPath $FieldAiConfiguration
    if (($fieldFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $fieldFile.Length -lt 1 -or $fieldFile.Length -gt 65536) { throw 'Field AI configuration must be a regular JSON file of at most64KiB.' }
    # Convenience preflight only. Host's strict typed parser remains authoritative for every field.
    $fieldConfig = [IO.File]::ReadAllText($FieldAiConfiguration) | ConvertFrom-Json
    $enabled = $fieldConfig.PSObject.Properties['enabled']
    $profile = $fieldConfig.PSObject.Properties['profile']
    if ($null -eq $enabled -or $enabled.Value -isnot [bool] -or -not $enabled.Value -or $null -eq $profile -or $profile.Value -cne 'NEW-map3-prototype1183-contact-cue-v1') { throw 'Field AI requires the explicit NEW contact-cue configuration with boolean enabled=true. Nothing was modified.' }
    $StartMap = 3
    $FieldAiServerArguments = @('--configured-world-field-save-profile','NEW-map3-field-runtime-hit-fresh-v1','--configured-world-field-ai','NEW-map3-wulai-presentation-v1','--configured-world-field-ai-config',$FieldAiConfiguration)
    $FieldAiClientArguments = @('--configured-world-field-ai','NEW-map3-wulai-presentation-v1')
}
# v2 is a separate negotiated policy-bound fresh profile; never upgrades existing v1 saves.
if ($FieldAiV2) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-FieldAiV2 requires -ManualLevel -All31Combat -All31SourceMotion; use the existing server.bat/client.bat entry.' }
    if ($StartMap -notin @(0,3)) { throw '-FieldAiV2 supports only NEW map3. Cross-map travel is disabled.' }
    if ([string]::IsNullOrWhiteSpace($FieldAiPolicy)) { throw '-FieldAiV2 requires -FieldAiPolicy pointing to a separate explicitly enabled policy JSON copy; the published policy remains disabled.' }
    if (-not [IO.Path]::IsPathRooted($FieldAiPolicy)) { $FieldAiPolicy = Join-Path $Root $FieldAiPolicy }
    $FieldAiPolicy = [IO.Path]::GetFullPath($FieldAiPolicy)
    if (-not (Test-Path -LiteralPath $FieldAiPolicy -PathType Leaf)) { throw "Field v2 policy missing: $FieldAiPolicy" }
    $policyFile = Get-Item -LiteralPath $FieldAiPolicy
    if (($policyFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $policyFile.Length -lt 1 -or $policyFile.Length -gt 65536) { throw 'Field v2 policy must be a regular JSON file of at most64KiB.' }
    # Convenience preflight only: both actual typed parsers validate every policy rule and source binding.
    $policyConfig = [IO.File]::ReadAllText($FieldAiPolicy) | ConvertFrom-Json
    $policyEnabled = $policyConfig.PSObject.Properties['enabled']
    $policyProfile = $policyConfig.PSObject.Properties['profile']
    $policyVersion = $policyConfig.PSObject.Properties['version']
    $policyMap = $policyConfig.PSObject.Properties['mapId']
    if ($null -eq $policyEnabled -or $policyEnabled.Value -isnot [bool] -or -not $policyEnabled.Value -or $null -eq $policyProfile -or $policyProfile.Value -cne 'NEW-configured-field-prototype-policy-v2' -or $null -eq $policyVersion -or $policyVersion.Value -ne 2 -or $null -eq $policyMap -or $policyMap.Value -ne 3) { throw 'Field v2 requires explicit enabled=true, version2, map3, and the NEW prototype-policy profile. Nothing was modified.' }
    $StartMap = 3
    $FieldAiServerArguments = @('--configured-world-field-save-profile','NEW-map3-canonical-prototype-field-fresh-v2','--configured-world-field-ai','NEW-configured-field-presentation-v2','--configured-world-field-ai-policy',$FieldAiPolicy)
    $FieldAiClientArguments = @('--configured-world-field-ai','NEW-configured-field-presentation-v2','--configured-world-field-ai-policy',$FieldAiPolicy)
}
# v3 is a separate full164 source policy; eight no-attack stakes stay static.
if ($FieldAiV3) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-FieldAiV3 requires -ManualLevel -All31Combat -All31SourceMotion; use the existing server.bat/client.bat entry.' }
    if ($StartMap -notin @(0,3)) { throw '-FieldAiV3 supports only NEW map3. Cross-map travel is disabled.' }
    if ([string]::IsNullOrWhiteSpace($FieldAiPolicy)) { throw '-FieldAiV3 requires -FieldAiPolicy pointing to a separate explicitly enabled policy JSON copy; the published policy remains disabled.' }
    if (-not [IO.Path]::IsPathRooted($FieldAiPolicy)) { $FieldAiPolicy = Join-Path $Root $FieldAiPolicy }
    $FieldAiPolicy = [IO.Path]::GetFullPath($FieldAiPolicy)
    if (-not (Test-Path -LiteralPath $FieldAiPolicy -PathType Leaf)) { throw "Field v3 policy missing: $FieldAiPolicy" }
    $policyFile = Get-Item -LiteralPath $FieldAiPolicy
    if (($policyFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $policyFile.Length -lt 1 -or $policyFile.Length -gt 65536) { throw 'Field v3 policy must be a regular JSON file of at most64KiB.' }
    # Convenience preflight only: both actual typed parsers validate every policy rule and source binding.
    $policyConfig = [IO.File]::ReadAllText($FieldAiPolicy) | ConvertFrom-Json
    $policyEnabled = $policyConfig.PSObject.Properties['enabled']
    $policyProfile = $policyConfig.PSObject.Properties['profile']
    $policyVersion = $policyConfig.PSObject.Properties['version']
    $policyMap = $policyConfig.PSObject.Properties['mapId']
    if ($null -eq $policyEnabled -or $policyEnabled.Value -isnot [bool] -or -not $policyEnabled.Value -or $null -eq $policyProfile -or $policyProfile.Value -cne 'NEW-map3-full-roster-field-policy-v3' -or $null -eq $policyVersion -or $policyVersion.Value -ne 3 -or $null -eq $policyMap -or $policyMap.Value -ne 3) { throw 'Field v3 requires explicit enabled=true, version3, map3, and the NEW prototype-policy profile. Nothing was modified.' }
    $StartMap = 3
    $FieldAiServerArguments = @('--configured-world-field-save-profile','NEW-map3-full-roster-field-fresh-v3','--configured-world-field-ai','NEW-map3-full-roster-field-presentation-v3','--configured-world-field-ai-policy',$FieldAiPolicy)
    $FieldAiClientArguments = @('--configured-world-field-ai','NEW-map3-full-roster-field-presentation-v3','--configured-world-field-ai-policy',$FieldAiPolicy)
}
# V4 keeps its existing mode/profile; explicit current config owns required93 and optional9/39.
$FieldBundleMapIds = @()
if ($FieldAiV4) {
    if (-not $ManualLevel -or -not $All31Combat -or -not $All31SourceMotion) { throw '-FieldAiV4 requires -ManualLevel -All31Combat -All31SourceMotion; use the existing server.bat/client.bat entry.' }
    if ($StartMap -notin @(0,9,39,93)) { throw '-FieldAiV4 startup must be a current configured member (93, optionally9/39).' }
    if ([string]::IsNullOrWhiteSpace($FieldAiPolicy)) { throw '-FieldAiV4 requires -FieldAiPolicy pointing to a separate explicitly enabled policy JSON copy; the published policy remains disabled.' }
    if (-not [IO.Path]::IsPathRooted($FieldAiPolicy)) { $FieldAiPolicy = Join-Path $Root $FieldAiPolicy }
    $FieldAiPolicy = [IO.Path]::GetFullPath($FieldAiPolicy)
    if (-not (Test-Path -LiteralPath $FieldAiPolicy -PathType Leaf)) { throw "Field v4 policy missing: $FieldAiPolicy" }
    $policyFile = Get-Item -LiteralPath $FieldAiPolicy
    if (($policyFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $policyFile.Length -lt 1 -or $policyFile.Length -gt 65536) { throw 'Field v4 policy must be a regular JSON file of at most64KiB.' }
    # Convenience preflight only: both actual typed parsers validate every policy rule and source binding.
    $policyConfig = [IO.File]::ReadAllText($FieldAiPolicy) | ConvertFrom-Json
    $policyEnabled = $policyConfig.PSObject.Properties['enabled']
    $policyProfile = $policyConfig.PSObject.Properties['profile']
    $policyVersion = $policyConfig.PSObject.Properties['version']
    $policyMaps = $policyConfig.PSObject.Properties['maps']
    if ($null -eq $policyEnabled -or $policyEnabled.Value -isnot [bool] -or -not $policyEnabled.Value -or $null -eq $policyProfile -or $policyProfile.Value -cne 'NEW-map93-full-roster-field-policy-v4' -or $null -eq $policyVersion -or $policyVersion.Value -ne 4 -or $null -eq $policyMaps -or $policyMaps.Value -isnot [System.Array]) { throw 'Field v4 requires enabled=true, version4, the existing NEW profile, and maps[]; no old-file conversion is performed.' }
    foreach ($member in $policyMaps.Value) {
        if ($null -eq $member) { throw 'Field v4 contains a null map member.' }
        $memberMap = $member.PSObject.Properties['mapId']
        if ($null -eq $memberMap -or ($memberMap.Value -isnot [int] -and $memberMap.Value -isnot [long] -and $memberMap.Value -isnot [uint32]) -or $memberMap.Value -notin @(9,39,93)) { throw 'Field v4 map members are required93 and optional9/39 only.' }
        $FieldBundleMapIds += [uint32]$memberMap.Value
    }
    if ($FieldBundleMapIds.Count -lt 1 -or $FieldBundleMapIds.Count -gt 3 -or 93 -notin $FieldBundleMapIds -or @($FieldBundleMapIds | Select-Object -Unique).Count -ne $FieldBundleMapIds.Count) { throw 'Field v4 requires one unique map93 member and at most optional9/39.' }
    if ($StartMap -eq 0) { $StartMap = 93 }
    if ($StartMap -notin $FieldBundleMapIds) { throw 'Field v4 StartMap is absent from the explicitly configured bundle.' }
    $FieldAiServerArguments = @('--configured-world-field-save-profile','NEW-map-scoped-full-roster-field-fresh-v4','--configured-world-field-ai','NEW-map93-full-roster-field-presentation-v4','--configured-world-field-ai-policy',$FieldAiPolicy)
    $FieldAiClientArguments = @('--configured-world-field-ai','NEW-map93-full-roster-field-presentation-v4','--configured-world-field-ai-policy',$FieldAiPolicy)
}
# Player health is a second explicit NEW opt-in; neither FieldAi nor NpcStatus implies it.
$PlayerHealthServerArguments = @()
if ($WindupPresentation -and (-not $FieldAiV4 -or -not $PlayerHealth)) { throw '-WindupPresentation requires explicit -FieldAiV4 and -PlayerHealth.' }
if ($WindupFeedback -and (-not $FieldAiV4 -or -not $PlayerHealth)) { throw '-WindupFeedback requires explicit -FieldAiV4 and -PlayerHealth.' }
$PlayerHealthClientArguments = @()
if ($PSBoundParameters.ContainsKey('PlayerHealthConfiguration') -and -not $PlayerHealth) { throw '-PlayerHealthConfiguration requires explicit -PlayerHealth.' }
if ($PlayerHealth) {
    if (-not $FieldAi -and -not $FieldAiV2 -and -not $FieldAiV3 -and -not $FieldAiV4) { throw '-PlayerHealth requires an explicit field mode and its enabled configuration. Default and field-only gameplay are unchanged.' }
    if ([string]::IsNullOrWhiteSpace($PlayerHealthConfiguration)) { throw '-PlayerHealth requires -PlayerHealthConfiguration pointing to your separate enabled JSON copy; the published default stays disabled.' }
    if (-not [IO.Path]::IsPathRooted($PlayerHealthConfiguration)) { $PlayerHealthConfiguration = Join-Path $Root $PlayerHealthConfiguration }
    $PlayerHealthConfiguration = [IO.Path]::GetFullPath($PlayerHealthConfiguration)
    if (-not (Test-Path -LiteralPath $PlayerHealthConfiguration -PathType Leaf)) { throw "Player health configuration missing: $PlayerHealthConfiguration" }
    $healthFile = Get-Item -LiteralPath $PlayerHealthConfiguration
    if (($healthFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $healthFile.Length -lt 1 -or $healthFile.Length -gt 4096) { throw 'Player health configuration must be a regular JSON file of at most4KiB.' }
    # Convenience preflight only. Host validates the full exact policy before opening/creating any save.
    $healthConfig = [IO.File]::ReadAllText($PlayerHealthConfiguration) | ConvertFrom-Json
    $healthEnabled = $healthConfig.PSObject.Properties['enabled']
    $healthProfile = $healthConfig.PSObject.Properties['profile']
    $healthMode = if ($FieldAiV4) { 'NEW-map-owned-session-hp100-contact10-v2' } else { 'NEW-map3-session-hp100-contact10-v1' }
    $healthVersion = $healthConfig.PSObject.Properties['version']
    if ($FieldAiV4 -and ($null -eq $healthVersion -or $healthVersion.Value -ne 2)) { throw 'Map-owned player health requires configuration version2. Nothing was modified.' }
    if ($null -eq $healthEnabled -or $healthEnabled.Value -isnot [bool] -or -not $healthEnabled.Value -or $null -eq $healthProfile -or $healthProfile.Value -cne $healthMode) { throw 'Player health requires its explicit NEW HP100 configuration with boolean enabled=true. Damage comes only from the exact selected bundle attack-prototype table (default10). Nothing was modified.' }
    if ($FieldAiV4) {
        $healthTravel = $healthConfig.PSObject.Properties['travel']
        if ($null -eq $healthTravel -or $healthTravel.Value -cne 'NEW-preserve-health-owned-map-transfer') { throw 'V4 health requires explicit NEW-preserve-health-owned-map-transfer; target owner/full roster ACK/proof preserve current HP. Nothing was modified.' }
    }
    $PlayerHealthServerArguments = @('--configured-world-player-health',$healthMode,'--configured-world-player-health-config',$PlayerHealthConfiguration)
    $PlayerHealthClientArguments = @('--configured-world-player-health',$healthMode)
    if ($WindupPresentation) {
        $timing = $healthConfig.PSObject.Properties['damageTiming']
        if ($null -eq $timing -or $timing.Value -cne 'NEW-source-policy-windup-hit-interrupt-protect-next') { throw '-WindupPresentation requires explicit hit-interrupt health configuration.' }
        $PlayerHealthClientArguments += @('--configured-world-windup-presentation','NEW-field-windup-presentation-v1')
    }
    if ($WindupFeedback) {
        $timing = $healthConfig.PSObject.Properties['damageTiming']
        if ($null -eq $timing -or $timing.Value -cne 'NEW-source-policy-windup-hit-interrupt-protect-next') { throw '-WindupFeedback requires the explicit hit-interrupt health configuration.' }
        $PlayerHealthClientArguments += @('--configured-world-windup-feedback','NEW-field-windup-hit-feedback-v1')
    }
}
# NEW server-only proactive rule. These PowerShell options work through the existing two BATs.
$ProactiveServerArguments = @()
if ($PSBoundParameters.ContainsKey('FieldProactiveConfiguration') -and -not $FieldProactive) { throw '-FieldProactiveConfiguration requires -FieldProactive.' }
if ($FieldProactive) {
    if (-not $FieldAiV4 -or -not $PlayerHealth -or $GenericTalk1204 -or $GenericTalkFamily) { throw '-FieldProactive requires the distinct V4 field and trusted player-health mode; no generic Talk/Kill/ordinary mode combination.' }
    if ([string]::IsNullOrWhiteSpace($SaveDirectory)) { throw '-FieldProactive requires the SAME explicit separate fresh -SaveDirectory on Server and Client. No old root is migrated.' }
    if ([string]::IsNullOrWhiteSpace($FieldProactiveConfiguration)) { throw '-FieldProactive requires a separate enabled NEW JSON copy via -FieldProactiveConfiguration.' }
    $timing = $healthConfig.PSObject.Properties['damageTiming']
    if (-not [IO.Path]::IsPathRooted($FieldProactiveConfiguration)) { $FieldProactiveConfiguration = Join-Path $Root $FieldProactiveConfiguration }
    $FieldProactiveConfiguration = [IO.Path]::GetFullPath($FieldProactiveConfiguration)
    if (-not (Test-Path -LiteralPath $FieldProactiveConfiguration -PathType Leaf)) { throw "NEW proactive configuration missing: $FieldProactiveConfiguration" }
    $proactiveFile = Get-Item -LiteralPath $FieldProactiveConfiguration
    if (($proactiveFile.Attributes -band [IO.FileAttributes]::ReparsePoint) -ne 0 -or $proactiveFile.Length -lt 1 -or $proactiveFile.Length -gt 4096) { throw 'NEW proactive configuration must be a regular JSON file, maximum4KiB, not a fixed length or digest pin.' }
    $proactiveConfig = [IO.File]::ReadAllText($FieldProactiveConfiguration) | ConvertFrom-Json
    $patrolAssistProfile = $proactiveConfig.profile -ceq 'NEW-map93-owner-patrol-assist-fresh-v1'
    $patrolProfile = $proactiveConfig.profile -ceq 'NEW-map93-owner-proactive-patrol-fresh-v1'
    $hitDisplacementProfile = $proactiveConfig.profile -ceq 'NEW-map93-owner-hit-displacement-fresh-v1'
    $proactiveVersion = if ($patrolAssistProfile) { 4 } elseif ($hitDisplacementProfile) { 3 } elseif ($patrolProfile) { 2 } else { 1 }
    $expectedKeys = if ($patrolAssistProfile) { @('assistRadius','enabled','intervalMilliseconds','mapId','maximumAssistants','patrolIntervalMilliseconds','patrolRadius','profile','prototypeId','version','vision') } elseif ($hitDisplacementProfile) { @('enabled','hitDisplacementDistance','intervalMilliseconds','mapId','profile','prototypeId','version','vision') } elseif ($patrolProfile) { @('enabled','intervalMilliseconds','mapId','patrolIntervalMilliseconds','patrolRadius','profile','prototypeId','version','vision') } else { @('enabled','intervalMilliseconds','mapId','profile','prototypeId','version','vision') }
    $actualKeys = @($proactiveConfig.PSObject.Properties.Name | Sort-Object)
    if (($actualKeys -join ',') -cne ($expectedKeys -join ',')) { throw 'NEW proactive configuration has missing/unknown keys. Typed Host remains authoritative for duplicate/type validation.' }
    if ($proactiveConfig.enabled -isnot [bool] -or -not $proactiveConfig.enabled -or $proactiveConfig.version -ne $proactiveVersion -or $proactiveConfig.profile -cnotin @('NEW-map93-owner-proactive-fresh-v1','NEW-map93-owner-proactive-interrupt-fresh-v1','NEW-map93-owner-proactive-interrupt-enrage25-fresh-v1','NEW-map93-owner-proactive-patrol-fresh-v1','NEW-map93-owner-hit-displacement-fresh-v1','NEW-map93-owner-patrol-assist-fresh-v1') -or $proactiveConfig.mapId -ne 93 -or $proactiveConfig.prototypeId -ne 2009) { throw 'NEW proactive requires enabled=true exact map93/prototype2009 configuration.' }
    if ($patrolProfile -and ($proactiveConfig.patrolRadius -ne 1 -or $proactiveConfig.patrolIntervalMilliseconds -ne 250)) { throw 'NEW patrol requires fixed radius1 / interval250ms; no original behavior is implied.' }
    if ($patrolAssistProfile -and ($proactiveConfig.patrolRadius -ne 1 -or $proactiveConfig.patrolIntervalMilliseconds -ne 250 -or $proactiveConfig.assistRadius -ne 6 -or $proactiveConfig.maximumAssistants -ne 2)) { throw 'NEW patrol-assist requires exact 1/250 patrol and 6/2 assistance rules; not original squad AI. Nothing was rewritten.' }
    if ($hitDisplacementProfile -and $proactiveConfig.hitDisplacementDistance -ne 0.5) { throw 'NEW hit displacement requires fixed0.5 projection units; not original GS knockback.' }
    $requiredProactiveTiming = if ($proactiveConfig.profile -cin @('NEW-map93-owner-proactive-interrupt-fresh-v1','NEW-map93-owner-proactive-interrupt-enrage25-fresh-v1')) { 'NEW-source-policy-windup-hit-interrupt-protect-next' } else { 'NEW-source-policy-windup-current-contact-impact' }
    if ($null -eq $timing -or $timing.Value -cne $requiredProactiveTiming) { throw '-FieldProactive requires the exact health timing paired with its selected fresh profile; no old root is migrated.' }
    $vision = [double]$proactiveConfig.vision
    $interval = [double]$proactiveConfig.intervalMilliseconds
    if ([double]::IsNaN($vision) -or [double]::IsInfinity($vision) -or $vision -le 0 -or $vision -gt 6 -or [double]::IsNaN($interval) -or [double]::IsInfinity($interval) -or $interval -lt 1 -or $interval -gt 60000 -or [Math]::Floor($interval) -ne $interval) { throw 'Invalid NEW proactive vision/interval; no GS unit conversion is implied.' }
    $ProactiveServerArguments = @('--configured-world-field-proactive',$FieldProactiveConfiguration)
}
# StartMap is used only for a new save; existing characters resume their stored position.
if ($ManualLevel -and $StartMap -eq 0) { $StartMap = 25 }
if ($All31SourceMotion -and -not $All31Combat) { throw '-All31SourceMotion requires explicit -All31Combat; it is presentation only and does not select gameplay or migrate saves.' }
if ($All31Combat) {
    if ($NativeOnly -or $Combat1202 -or $Guide1203 -or $SourceMotion) { throw '-All31Combat is a separate profile; do not combine NativeOnly, Combat1202, Guide1203 or SourceMotion.' }
    $Quest1201 = $true
}
if ($Guide1203) { $Combat1202 = $true }
if ($Combat1202) {
    if ($NativeOnly) { throw '-Combat1202 requires its separate map1 combat profile; NativeOnly cannot be combined.' }
    if ($StartMap -notin @(0,1)) { throw '-Combat1202 supports only source map1; existing 31-map modes remain separate.' }
    $Quest1201 = $true
    $StartMap = 1
}
if ($SourceMotion -and -not $Combat1202) { throw '-SourceMotion requires explicit -Combat1202 or -Guide1203; it does not select or migrate gameplay saves.' }
if ($Quest1201 -and $NativeOnly) { throw '-Quest1201 requires the current 31-map profile; do not combine it with -NativeOnly.' }
# Both ends select the same immutable catalog and navigation policy.
# NativeOnly retains the prior 29-map catalog and save without migration.
$MapsRelative = if ($NativeOnly) { 'config/configured-world/maps.v1.json' } else { 'config/configured-world/maps.NEW168-170.v1.json' }
$Navigation = if ($NativeOnly) { 'native-only' } else { 'NEW-map168-map170-point-agent-isolated-test-v1' }
$DefaultSave = if ($KillExperience25) { 'runtime/characters-kill-experience25-schema24-v1' } elseif ($CharacterDirectory) { 'runtime/characters-ordinary-instance-damage-fresh-v3' } elseif ($GenericTalk1204) { 'runtime/saves-new-world-talk1204-career2-schema8-v1' } elseif ($FieldAiV4 -and $PlayerHealth) { 'runtime/saves-new-world-map-bundle-player-health-schema5-v2' } elseif ($FieldAiV4) { 'runtime/saves-new-world-map-bundle-v4-schema5' } elseif ($FieldAiV3 -and $PlayerHealth) { 'runtime/saves-new-world-map3-full-roster-v3-player-health-schema5' } elseif ($FieldAiV3) { 'runtime/saves-new-world-map3-full-roster-v3-schema5' } elseif ($FieldAiV2 -and $PlayerHealth) { 'runtime/saves-new-world-map3-prototype-field-v2-player-health-schema5' } elseif ($FieldAiV2) { 'runtime/saves-new-world-map3-prototype-field-v2-schema5' } elseif ($PlayerHealth) { 'runtime/saves-new-world-map3-player-health-schema5-v1' } elseif ($FieldAi) { 'runtime/saves-new-world-map3-field-runtime-schema5-v1' } elseif ($ManualLevel) { 'runtime/saves-new-world-ordinary-generic-talk-kill-schema12-v2' } elseif ($All31Combat) { 'runtime/saves-new-world-all31-combat-v1' } elseif ($Guide1203) { 'runtime/saves-new-world-guide1203-v1' } elseif ($Combat1202) { 'runtime/saves-new-world-combat1202-v1' } elseif ($Quest1201) { 'runtime/new-world-quest1201-fresh-v1-save' } elseif ($NativeOnly) { 'runtime/new-configured-world-v1-save' } else { 'runtime/new-configured-world-road168-170-v1-save' }
$Maps = Join-Path $Root $MapsRelative
$Population = Join-Path $Root 'config/new-configured-world/population.packed.v1.json'
$NpcSource = Join-Path $Root 'config/new-configured-world/npc-readonly-source.v1.json.gz'
$QuestArguments = @()
if ($Quest1201) {
    $QuestPolicy = Join-Path $Root 'config/new-configured-world/quest1201-new-policy.v1.json'
    if (-not (Test-Path -LiteralPath $QuestPolicy -PathType Leaf)) { throw "Quest1201 policy missing: $QuestPolicy" }
    $QuestArguments = @('--configured-world-quest-execution','NEW-worlddb-quest1201-execution-v1','--configured-world-quest-policy',$QuestPolicy)
}
if ($Combat1202) {
    $CombatRegistry = Join-Path $Root 'config/new-configured-world/monster1087-registry.v1.json'
    if (-not (Test-Path -LiteralPath $CombatRegistry -PathType Leaf)) { throw "Combat registry missing: $CombatRegistry" }
    $QuestArguments += @('--configured-world-combat','NEW-worlddb-quest1201-combat1202-v1','--configured-world-combat-registry',$CombatRegistry)
}
if ($Guide1203) { $QuestArguments += @('--configured-world-guide','NEW-worlddb-quest1203-explicit-guide2-test-v1') }
if ($All31Combat) {
    $All31Registry = Join-Path $Root 'config/new-configured-world/all31-monster-registry.v1.json'
    if (-not (Test-Path -LiteralPath $All31Registry -PathType Leaf)) { throw "All31 combat registry missing: $All31Registry" }
    $QuestArguments += @('--configured-world-all31-combat','NEW-all31-source-gated-combat-quest1201-1203-v1','--configured-world-all31-registry',$All31Registry)
}
if ($ManualLevel) { $QuestArguments += @('--configured-world-manual-level','NEW-all31-manual-level-durable-v1') }
$QuestArguments += $GenericArguments
if ($CharacterDirectory) { $QuestArguments += @('--configured-world-character-directory','NEW-ordinary-training-careers-lobby-v2') }
if ($KillExperience25) { $QuestArguments += @('--configured-world-kill-experience','NEW-ordinary-kill-experience25-fresh-v1') }
if ($TravelResult) { $QuestArguments += @('--new-travel-result','NEW-ordinary-travel-result-v1') }
if ($InventoryRead) { $QuestArguments += @('--configured-world-inventory-read','NEW-configured-root-inventory-readonly-v1') }
if ($NpcStatus) { $QuestArguments += @('--configured-world-npc-status','NEW-source-npc-status-schema5-v1') }
# Only the absent default changes. Never rewrite an explicit user SaveDirectory.
if (-not $SaveDirectory) { $SaveDirectory = Join-Path $Root $DefaultSave }
if ($CharacterDirectory) { Write-Host 'NEW empty character directory: no character is created automatically. Create/select through the paired client; existing roots are never imported or reset.' } elseif ($ManualLevel -and -not ($FieldAi -or $FieldAiV2 -or $FieldAiV3 -or $FieldAiV4 -or $GenericTalk1204 -or $GenericTalkFamily -or $KillTask)) { Write-Host 'Default schema12: fresh character/save required; old saves are not migrated or deleted. Default career remains1.' }
$SaveDirectory = [IO.Path]::GetFullPath($SaveDirectory)
if ($FieldAiV2) {
    foreach ($oldDefault in @('runtime/saves-new-world-all31-manual-motion-schema5-v1','runtime/saves-new-world-ordinary-player-life-schema10-v1','runtime/saves-new-world-ordinary-pose-schema11-v1','runtime/saves-new-world-map3-field-runtime-schema5-v1','runtime/saves-new-world-map3-player-health-schema5-v1')) {
        $oldSavePath = [IO.Path]::GetFullPath((Join-Path $Root $oldDefault))
        if ([string]::Equals($SaveDirectory.TrimEnd([char[]]'\/'),$oldSavePath.TrimEnd([char[]]'\/'),[StringComparison]::OrdinalIgnoreCase)) { throw 'Field v2 cannot use a prior ordinary/v1 default save. Select a new policy-bound directory; no migration or reset.' }
    }
}
if ($FieldAiV3) {
    foreach ($oldDefault in @('runtime/saves-new-world-all31-manual-motion-schema5-v1','runtime/saves-new-world-ordinary-player-life-schema10-v1','runtime/saves-new-world-ordinary-pose-schema11-v1','runtime/saves-new-world-map3-field-runtime-schema5-v1','runtime/saves-new-world-map3-player-health-schema5-v1','runtime/saves-new-world-map3-prototype-field-v2-schema5','runtime/saves-new-world-map3-prototype-field-v2-player-health-schema5')) {
        $oldSavePath = [IO.Path]::GetFullPath((Join-Path $Root $oldDefault))
        if ([string]::Equals($SaveDirectory.TrimEnd([char[]]'\/'),$oldSavePath.TrimEnd([char[]]'\/'),[StringComparison]::OrdinalIgnoreCase)) { throw 'Field v3 cannot use a prior ordinary/v1/v2 default save. Select a new policy-bound directory; no migration or reset.' }
    }
}
if ($FieldAiV4) {
    foreach ($oldDefault in @('runtime/saves-new-world-all31-manual-motion-schema5-v1','runtime/saves-new-world-ordinary-player-life-schema10-v1','runtime/saves-new-world-ordinary-pose-schema11-v1','runtime/saves-new-world-map3-field-runtime-schema5-v1','runtime/saves-new-world-map3-player-health-schema5-v1','runtime/saves-new-world-map3-prototype-field-v2-schema5','runtime/saves-new-world-map3-prototype-field-v2-player-health-schema5','runtime/saves-new-world-map3-full-roster-v3-schema5','runtime/saves-new-world-map3-full-roster-v3-player-health-schema5')) {
        $oldSavePath = [IO.Path]::GetFullPath((Join-Path $Root $oldDefault))
        if ([string]::Equals($SaveDirectory.TrimEnd([char[]]'\/'),$oldSavePath.TrimEnd([char[]]'\/'),[StringComparison]::OrdinalIgnoreCase)) { throw 'Field v4 cannot use a prior ordinary/v1/v2/v3 default save. Select a new policy-bound directory; no migration or reset.' }
    }
}
if ($FieldAi) {
    foreach ($ordinaryRelative in @('runtime/saves-new-world-all31-manual-motion-schema5-v1','runtime/saves-new-world-ordinary-player-life-schema10-v1','runtime/saves-new-world-ordinary-pose-schema11-v1')) {
        $ordinaryManualSave = [IO.Path]::GetFullPath((Join-Path $Root $ordinaryRelative))
        if ([string]::Equals($SaveDirectory.TrimEnd([char[]]'\/'),$ordinaryManualSave.TrimEnd([char[]]'\/'),[StringComparison]::OrdinalIgnoreCase)) { throw 'Field AI cannot use an ordinary default manual-level save directory. Select a separate field directory; no migration or reset is performed.' }
    }
}
if (-not (Test-Path -LiteralPath $Maps -PathType Leaf)) { throw "Configured world catalog missing: $Maps" }
if (-not (Test-Path -LiteralPath $Population -PathType Leaf)) { throw "Population configuration missing: $Population" }
if (-not (Test-Path -LiteralPath $NpcSource -PathType Leaf)) { throw "NPC source catalog missing: $NpcSource" }
. (Join-Path $Root 'scripts/Windows-BusinessCommon.ps1')
Require-WindowsBusiness
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
Write-Host 'NEW independent configured world. This entry is NOT menu25, NOT original GS recovery, and does not import old saves.'
if ($KillExperience25) { Write-Host "NEW schema24 kill-XP directory: $(Join-Path $SaveDirectory 'ordinary-kill-experience25-schema24-v1'); map1/prototype1087 finite210 only, 25 per confirmed lethal commit; no original XP claim or old-root import." } elseif ($CharacterDirectory) { Write-Host "Local training character directory: $(Join-Path $SaveDirectory 'ordinary-training-damage-careers-v3-guides1206-1209')"; Write-Host "Schema14 NEW reviewed six-task guides1206/1209 careers 1/2/3 training (fixed model1011, NEW unarmed attack25 with source-formula hit/miss, equipped source-instance range plus NEW25; not original player attributes or career skills) requires a NEW character in this separate namespace. Old characters are not listed; old files are preserved unchanged, with no migration, reset, deletion or fallback." } else { Write-Host "Separate local character save: $SaveDirectory" }
if ($FieldProactive) { Write-Host "NEW OWNER PROACTIVE (not original GS): map93/2009 only; map9/39 retain hit-only response. Explicit config: $FieldProactiveConfiguration" }
if ($FieldAi) {
    if (-not $PlayerHealth) { Write-Host 'NEW map3 FIELD TEST:40 prototype1183 retaliating/chasing monsters;164 source health rows. Other travel is disabled. Current test has NO monster-to-player damage or player hurt.' }
    Write-Host 'Separate fresh-only field profile/token; old saves are never imported/reset/migrated. Reconnect keeps monster HP/life but resets runtime pose/aggro.11971/act is source presentation, not recovered GS skill level/formula.'
    Write-Host "Explicit enabled field configuration (not modified): $FieldAiConfiguration"
}
if ($FieldAiV2) {
    Write-Host 'NEW map3 FIELD V2: explicit prototype-policy test; bundled policy selects40 source1183 plus47 source1184. Full164 health/source rows remain; cross-map travel disabled. No original GS AI/skill/balance claim.'
    Write-Host '1184 retains source model4050 but uses explicitly labeled Wulai placeholder; this is NOT restoration of monster_10011. Policy changes require a matching new directory, never old-save migration.'
    if (-not $PlayerHealth) { Write-Host 'Player health remains OFF. Add explicit -PlayerHealth and its own enabled configuration only if desired.' }
    Write-Host "Both ends must use the same policy semantics: $FieldAiPolicy"
}
if ($FieldAiV3) {
    Write-Host 'NEW map3 FIELD V3:164 source identities;156 configured NEW chase/strike candidates and8 static no-attack stakes. Source1186 does not respawn; no original GS AI or skill formula claim.'
    Write-Host 'Only40 source1183 bodies use the verified original Wulai closure. Other124 preserve source identity with explicit Wulai placeholders; missing original models are NOT restored.'
    Write-Host 'Separate policy/domain-bound fresh save; no v1/v2 import, reset or migration. Six complete parts required for presentation, never partial-frame movement.'
    if (-not $PlayerHealth) { Write-Host 'Player health remains OFF. HP100/contact10 and NPC status are separate explicit options.' }
    Write-Host "Both ends must use the same v3 policy semantics: $FieldAiPolicy"
}
if ($FieldAiV4) {
    Write-Host "NEW configured field members: $($FieldBundleMapIds -join ','). Source identities: map93=55, map9=181(4 static), map39=254(4 static); complete2/6/8-part frames only."
    Write-Host 'Verified model bindings or explicit placeholders preserve source identity; NEW chase/contact is not original GS AI or skill damage.'
    if (-not $PlayerHealth) { Write-Host 'Player health remains OFF unless explicitly selected with its version2 enabled configuration.' }
    if ($PlayerHealth) { Write-Host 'Explicit HP capability preserves current HP/life through server-validated owned-map guide Travel; target full entry/ACK and transfer proof are mandatory. Same-map portals are disabled.' } else { Write-Host 'Cue-only mode permits server-validated source/NEW-guide travel only between configured members; no remote teleport.' }
    Write-Host 'NpcStatus remains a separate explicit option. Use a fresh character directory; no import, deletion, reset or migration.'
    Write-Host "Explicit enabled field-v4 policy (not modified): $FieldAiPolicy"
}
if ($PlayerHealth) {
    Write-Host 'NEW explicit session-only HP100: immediate source-configured contact damage, NOT original GS balance or attack timing. Death blocks actions; only explicit revive restores HP after authoritative current-map re-entry.'
    if (-not $FieldAiV4) { Write-Host 'Map3 health modes still prohibit all Travel.' }
    Write-Host 'Reconnect full HP / no XP or item loss is a temporary NEW rule. HP is not written to the character save. Ordinary and field-only launch remain unchanged; no save migration/reset.'
    Write-Host "Explicit enabled player-health configuration (not modified): $PlayerHealthConfiguration"
}
if ($GenericTalk1204) {
    Write-Host 'NEW source1204 test: independent fresh schema8 character, fixed Career2, level1 and map1. Ordinary two-BAT startup remains Quanzhou/map25. Existing saves are never reset.'
    Write-Host 'Source career value4 is interpreted by an explicit NEW bitmask policy, not recovered original GS career semantics. Source NPC13154 -> NPC13421; full condition1204200 page ACK then explicit Submit awards70 XP once in the same root.'
    Write-Host 'Opening, approaching or closing a dialogue does not complete it. Current-version reconnect resumes this separate test character; no old-save import is attempted.'
    Write-Host "Source1204 deployment: $GenericDeployment"
    Write-Host "Source1204 condition dialogue: $GenericDialogue"
}
if ($GenericTalkFamily) {
    Write-Host 'NEW source-bound Talk family: configured fresh Career2/3, level1, map1, no Travel. Ordinary two-BAT startup remains Quanzhou/map25.'
    Write-Host 'Every configured QuestId keeps its own source NPC, pages, last-page ACK and one-time same-root reward. Closing/reading alone is not completion; server eligibility is never bypassed.'
    Write-Host 'Career bitmask eligibility and fresh choice are explicit NEW rules, not recovered GS semantics. Cumulative Generic earned XP and current available root XP are separate labels, not separate XP ledgers.'
    Write-Host "Family deployment: $GenericDeployment"
    Write-Host "Family source pages: $GenericDialogue"
}
if ($KillTask) {
    Write-Host 'NEW Talk+Kill test: fresh Career2/3, map1 only; ordinary startup stays Quanzhou/map25 and all31 catalog.'
    Write-Host 'Complete real Talk1204/1207 pages and explicit70 reward, then source1087 x3 and explicit200 once in the SAME root. Seven Kill before pages are preview, not completion ACK.'
    Write-Host 'Ordinary stationary source monsters only; NOT FieldV4/moving runtime monsters or recovered GS AI. Creation JSON must bind canonical full4-task deployment, not raw bytes or Talk-only projection.'
    Write-Host "Kill packet: $KillSource"
}
if ($ManualLevel) {
    if (-not $GenericTalk1204 -and -not $GenericTalkFamily -and -not $KillTask -and -not $FieldAi -and -not $FieldAiV2 -and -not $FieldAiV3 -and -not $FieldAiV4) { Write-Host 'NEW ordinary default: fresh schema12 same-root HP/life/pose/quests; bounded point-agent navigation and independent per-monster response, not recovered GS AI. Default career remains1 and source quest eligibility is enforced. Reconnect preserves health. Existing saves are not imported, migrated or reset.' }
    Write-Host 'Temporary explicit per-level XP deduction, NOT original GS XP-growth recovery. Derived level does not change creation level1, HP, attributes, class growth, skills or existing combat balance.'
}
if ($Quest1201) {
    if ($All31Combat) {
        if (-not $FieldAi -and -not $FieldAiV2 -and -not $FieldAiV3 -and -not $FieldAiV4) { Write-Host 'NEW separate31-map combat profile: source-gated6088 kill candidates;9 source-protected monsters remain read-only. Temporary HP100; new-character source-formula with NEW unarmed attack25 and hit parameters, equipped source-instance range plus NEW25; legacy non-training fixed25; cooldown750ms, source-permitted respawn30s; not original GS combat or balance.' }
        if (-not $GenericTalk1204 -and -not $GenericTalkFamily -and -not $KillTask -and -not $FieldAi -and -not $FieldAiV2 -and -not $FieldAiV3 -and -not $FieldAiV4) { Write-Host 'Same aggregate1201/1202/explicit Guide2 replacement1203 only on source map1. No original escort/battle story. Inactive-map combat clocks pause. Each map preserves HP/life across travel and restart.' }
    } elseif ($Guide1203) {
        Write-Host 'NEW TEST REPLACEMENT: source quest1203 original escort/combat story is NOT executed or recovered. Only explicit Guide2 location confirmation is implemented by temporary policy.'
        Write-Host 'Fresh separate schema2, map1 only. Genuine1201/1202 prerequisites, then explicit1203 confirmation and one650XP submit; total920. Old31/1201/1202 profiles and saves remain separate.'
    } elseif ($Combat1202) {
        Write-Host 'NEW isolated MAP1 combat1202: original1201 prerequisite flow, NEW authoritative1087 monster combat and source1202 task. Fixed damage/HP/200XP policy, not original GS skill or balance recovery.'
        Write-Host 'Only source map1 is playable in this opt-in. Worldmap/guide cannot travel to the other catalog maps. Default31-map entry is unchanged.'
    } else { Write-Host 'NEW isolated quest1201 ONLY: source NPC Accept / condition dialogue / Submit, fixed 70 XP. Other quests remain read-only. Not original GS task recovery.' }
    if ($All31Combat) { Write-Host 'NEW All31 append-only limits: aggregate commit bound131072; each map combat mutation bound4096; each aggregate/map payload cap24MiB; total save cap512MiB. Movement commits share aggregate budget. Writes deny at limits; no automatic pruning or migration.' } else { Write-Host 'Temporary append-only save limit: MaximumCommitCount=4096; world position saves consume the same budget. At exhaustion writes are denied; no automatic pruning or migration.' }
    Write-Host 'Requires a separate fresh save. No migration/reset. Windows local fixed NTFS only; process-crash contract, no power-loss guarantee. Windows execution NOT_RUN in cloud validation.'
} else { Write-Host 'NPC source menus/dialogue are read-only previews. Quest accept/complete/rewards are not enabled by this entry.' }
if (-not $NativeOnly -and -not $Combat1202) { Write-Host 'Maps 168 and 170 use NEW point-agent road navigation, not recovered original NavMesh. Existing saves are never migrated or reset.' }
$IntegratedMaps = if ($GenericTalkFamily -or $KillTask) { 1 } elseif ($FieldAiV4) { $FieldBundleMapIds.Count } elseif ($FieldAiV3) { 1 } elseif ($FieldAi) { 1 } elseif ($Combat1202) { 1 } elseif ($NativeOnly) { 29 } else { 31 }
Write-Host "Currently integrated: $IntegratedMaps maps. Configuration catalog: 189 entries (not the original game's implemented-map total). Unmatched entries are configuration references, not proof that original-game maps are missing or unreleased."
if ($Target -eq 'Server') {
    $project = Join-Path $Root 'server-business/Online/Jianxia2.BusinessHost.csproj'
    $dll = Join-Path $Root 'server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll'
    if (-not $NoBuild) { & $dotnet build $project -c Release; if ($LASTEXITCODE -ne 0) { throw 'Server build failed; nothing launched.' } }
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) { throw "Built server missing: $dll" }
    $arguments = @($dll,'--configured-world-profile','new-configured-world-v1','--configured-world-config',$Maps,
        '--configured-world-navigation',$Navigation,'--configured-world-npc-source',$NpcSource,'--configured-world-assets',$ClientRoot,'--configured-world-population',$Population,'--data-dir',$SaveDirectory,'--port',"$Port")
    $arguments += $QuestArguments
    $arguments += $GenericServerArguments
    $arguments += $FieldAiServerArguments
    $arguments += $PlayerHealthServerArguments
    $arguments += $ProactiveServerArguments
    $arguments += $OrdinaryProximityServerArguments
    $arguments += $PreparedStrikeServerArguments
    if ($StartMap -gt 0) { $arguments += @('--configured-world-start-map',"$StartMap") }
    & $dotnet @arguments
    exit $LASTEXITCODE
}
$TokenName = if ($CharacterDirectory) { 'ordinary-character-directory.access-token' } elseif ($ManualLevel) { 'all31manuallevel.access-token' } elseif ($All31Combat) { 'all31combat.access-token' } elseif ($Guide1203) { 'guide1203.access-token' } elseif ($Combat1202) { 'combat1202.access-token' } elseif ($Quest1201) { 'quest1201.access-token' } else { 'new-configured-world.access-token' }
$TokenDirectory = if ($KillExperience25) { Join-Path $SaveDirectory 'ordinary-kill-experience25-schema24-v1' } elseif ($CharacterDirectory) { Join-Path $SaveDirectory 'ordinary-training-damage-careers-v3-guides1206-1209' } else { $SaveDirectory }
$token = Join-Path $TokenDirectory $TokenName
if ($FieldProactive) {
    $proactiveMarker = Join-Path $SaveDirectory 'all31manuallevel-world.profile.json'
    if (-not (Test-Path -LiteralPath $proactiveMarker -PathType Leaf)) { throw 'Start the NEW proactive Server first, using the identical -SaveDirectory; Client never creates or changes this root.' }
    $envelope = [IO.File]::ReadAllText($proactiveMarker) | ConvertFrom-Json
    $envelopeProfile = $envelope.PSObject.Properties['profile']
    $envelopeConfig = $envelope.PSObject.Properties['configuration']
    if ($null -eq $envelopeProfile -or $envelopeProfile.Value -cne $proactiveConfig.profile -or $null -eq $envelopeConfig) { throw 'Client SaveDirectory is not the enabled NEW proactive root; use the same Server directory.' }
    $ownedProactive = $envelopeConfig.Value | ConvertFrom-Json
    if ($ownedProactive.profile -cne $proactiveConfig.profile -or $ownedProactive.version -ne $proactiveVersion -or $ownedProactive.vision -ne $vision -or $ownedProactive.intervalMilliseconds -ne $interval -or -not $ownedProactive.enabled -or $ownedProactive.mapId -ne 93 -or $ownedProactive.prototypeId -ne 2009) { throw 'Client configuration differs from the Server-owned fresh profile. Nothing was rewritten.' }
    if ($patrolProfile -and ($ownedProactive.patrolRadius -ne 1 -or $ownedProactive.patrolIntervalMilliseconds -ne 250)) { throw 'Client patrol configuration differs from the Server-owned fresh profile. Nothing was rewritten.' }
    if ($patrolAssistProfile -and ($ownedProactive.patrolRadius -ne 1 -or $ownedProactive.patrolIntervalMilliseconds -ne 250 -or $ownedProactive.assistRadius -ne 6 -or $ownedProactive.maximumAssistants -ne 2)) { throw 'NEW patrol-assist requires exact 1/250 patrol and 6/2 assistance rules; not original squad AI. Nothing was rewritten.' }
    if ($hitDisplacementProfile -and $ownedProactive.hitDisplacementDistance -ne 0.5) { throw 'Client displacement configuration differs from the Server-owned fresh profile. Nothing was rewritten.' }
}
# No server-only proactive CLI is forwarded to Godot; existing V4/health RPCs remain unchanged.
if (-not (Test-Path -LiteralPath $token -PathType Leaf)) { throw 'Start the matching NEW configured-world server first. Never point this at an old save.' }
# Read only the existing Godot executable path. Never inherit old Maps,
# NativeLibrary, SaveDirectory, profile or gameplay flags, and never rewrite JSON.
if (-not $Godot) {
    foreach ($configPath in @((Join-Path $Root 'runtime/business-launcher.local.json'), (Join-Path $Root 'runtime/mobile-field-combat.local.json'))) {
        if (-not (Test-Path -LiteralPath $configPath -PathType Leaf)) { continue }
        $text = Get-Content -LiteralPath $configPath -Raw
        if (-not $text.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $configPath. No settings were changed." }
        $saved = $text | ConvertFrom-Json
        $property = $saved.PSObject.Properties['Godot']
        if ($null -ne $property) {
            if ($property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) { throw "Invalid Godot path in $configPath. No settings were changed." }
            $Godot = $property.Value.Trim().Trim('"')
        }
    }
}
if (-not $Godot) {
    $directoryName = 'Godot_v4.6.3-stable_mono_win64'
    $candidates = @()
    foreach ($directory in @((Join-Path (Split-Path $Root -Parent) $directoryName), "D:\$directoryName", (Join-Path $Root $directoryName), (Join-Path $Root "runtime/$directoryName"), (Join-Path $Root "tools/$directoryName"))) {
        $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64_console.exe'
        $candidates += Join-Path $directory 'Godot_v4.6.3-stable_mono_win64.exe'
    }
    foreach ($candidate in $candidates) { if (Test-Path -LiteralPath $candidate -PathType Leaf) { $Godot=$candidate; break } }
    if (-not $Godot) { $command = Get-Command godot -ErrorAction SilentlyContinue; if ($command) { $Godot=$command.Source } }
    if (-not $Godot) { $Godot = (Read-Host 'Full path of the existing Godot .NET executable').Trim().Trim('"') }
}
$Godot = $Godot.Trim().Trim('"')
if (-not [IO.Path]::IsPathRooted($Godot)) { $Godot = Join-Path $Root $Godot }
if (-not (Test-Path -LiteralPath $Godot -PathType Leaf)) { throw "Godot .NET executable not found: $Godot" }
$version = & $Godot --version
if ($LASTEXITCODE -ne 0 -or ($version -join '') -notmatch '^4\.6\.3\..*mono') { throw 'Use the existing Godot 4.6.3 .NET (mono) Windows x64 executable, matching the client SDK.' }
if (-not $NoBuild) {
    Write-Host '[build] Building NEW client. Keep this window open until the process exits.'
    & $dotnet build (Join-Path $ClientRoot 'Jianxia2.Client.csproj') -c Debug -m:1 --nologo
    if ($LASTEXITCODE -ne 0) { throw 'Client build failed; nothing launched.' }
}
# NEW runtime consumers read source PNG/TTF/model bytes directly. Do not run a
# full-library editor import on every launch or create duplicate import caches.
if (-not (Test-Path -LiteralPath (Join-Path $ClientRoot '.godot/mono/temp/bin/Debug/Jianxia2.Client.dll') -PathType Leaf)) { throw 'Built client missing. Run without -NoBuild after pulling changes.' }
$ClientPresentationArguments = @()
if ($BackgroundNativeMap) { $ClientPresentationArguments += @('--new-background-native-map') }
if ($StagedNativeMap) { $ClientPresentationArguments += @('--new-staged-native-map') }
$ClientPresentationArguments += $FieldAiClientArguments
$ClientPresentationArguments += $PlayerHealthClientArguments
if ($SourceMotion) {
    $ClientPresentationArguments += @('--configured-world-source-motion','new-server-receipt-source-v1')
    Write-Host 'NEW optional server-receipt source motion: empty-hand attack and Wulai placeholder hurt/death. Not original combat timing, full skeleton or target-facing recovery.'
}
if ($All31SourceMotion) {
    $ClientPresentationArguments += @('--configured-world-all31-source-motion','NEW-all31-receipt-source-finished-v1')
    Write-Host 'NEW All31 optional receipt-driven source motion with face-target presentation and actual animation-finished corpse retirement. Not original GS timing or full skeleton recovery.'
}
$ClientCredentialArguments = if ($CharacterDirectory) { @('--configured-world-character-directory-token-file',$token) } else { @('--configured-world-token-file',$token) }
& $Godot --path $ClientRoot 'res://Business/Business.tscn' -- '--configured-world-profile' 'new-configured-world-v1' '--configured-world-config' $Maps '--configured-world-navigation' $Navigation '--configured-world-population' $Population '--configured-world-npc-source' $NpcSource @ClientCredentialArguments '--port' "$Port" @QuestArguments @ClientPresentationArguments
exit $LASTEXITCODE
