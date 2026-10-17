param([Parameter(Mandatory=$true)][string]$Root, [string]$DependencyRoot = $Root)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$checks = 0
function Check([bool]$Value, [string]$Name) {
    if (-not $Value) { throw "FAIL $Name" }
    $script:checks++; Write-Host "PASS $Name"
}
$launcher = Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1'
$tokens = $null; $errors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile($launcher, [ref]$tokens, [ref]$errors)
Check ($errors.Count -eq 0) 'production_launcher_parses'
$text = Get-Content -LiteralPath $launcher -Raw
$outerTry = @($ast.EndBlock.Statements | Where-Object { $_ -is [Management.Automation.Language.TryStatementAst] })[-1]
# Evaluate the production parameter block, profile setup, exact functions and
# actual config/argument statements. Stop before any process/SDK/native/save code.
$setup = @()
foreach ($statement in $outerTry.Body.Statements) {
    if ($statement.Extent.Text -eq 'Require-WindowsBusiness') { continue }
    $setup += $statement.Extent.Text
    if ($statement.Extent.Text -match '^\$GrowthArguments\s*=') { break }
}
Check ($setup[-1] -match '^\$GrowthArguments\s*=') 'harness_stops_at_argument_preparation'
$tail = @'
[pscustomobject]@{
    Target=$Target; Profile=$Profile; SaveFolder=$SaveFolder; ClientLauncher=$ClientLauncher
    EquipmentCrossMap=[bool]$EquipmentCrossMap; BoundedPortalLifetime=[bool]$BoundedPortalLifetime
    SkipClientBuild=[bool]$SkipClientBuild; GrowthArguments=@($GrowthArguments); Paths=$Config
    NpcModule=[bool]$MobileOriginalNpcDialogue; NpcRpc=[bool]$MobileNpcDialogueTest
    TaskNotifications=[bool]$MobileTaskValueNotifications
}
'@
$temp = Join-Path ([IO.Path]::GetTempPath()) ('iron-spear-combat-preset-' + [Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path (Join-Path $temp 'scripts')
$null = New-Item -ItemType Directory -Path (Join-Path $temp 'runtime')
try {
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileFieldCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileWeituoCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $Root 'scripts/MobileIronSpearCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/Windows-BusinessCommon.ps1') (Join-Path $temp 'scripts')
    $harness = Join-Path $temp 'scripts/Harness.ps1'
    ($text.Substring(0, $outerTry.Extent.StartOffset) + ($setup -join "`n") + "`n" + $tail) | Set-Content -LiteralPath $harness -Encoding UTF8
    foreach ($path in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')) {
        $null = New-Item -ItemType Directory -Path (Join-Path $temp $path) -Force
    }
    $shared = Join-Path $temp 'runtime/business-launcher.local.json'
    $dedicated = Join-Path $temp 'runtime/mobile-field-combat.local.json'
    $sharedText = '{"Maps":"existing-maps.pak","Godot":"existing-godot.exe","NativeLibrary":"existing-native/business_lua.dll","SaveDirectory":"do-not-use-old-save","MobileCombatPractice":false,"MobileCombatFuhu":true,"MobileCombatWeituo":false,"MobileCombatIronSpear":true,"MobileCombatWenshu":true,"MobileCombatRevive":true,"MobileOriginalNpcDialogue":true}'
    [IO.File]::WriteAllText($shared,$sharedText)
    $server = & $harness -Target Server -IronSpearCombatPreset
    $client = & $harness -Target Client -IronSpearCombatPreset
    $expected = @('--mobile-manual-level-up','--mobile-starter-261','--mobile-combat-practice','--mobile-combat-density','--mobile-combat-field','--mobile-combat-retaliation','--mobile-combat-medicine','--mobile-combat-hp-medicine','--mobile-combat-wander','--mobile-combat-density-wander','--mobile-combat-field-wander','--mobile-combat-chase','--mobile-combat-density-chase','--mobile-medicine-shortcut','--mobile-hp-medicine-shortcut','--mobile-combat-weituo','--mobile-iron-spear')
    foreach ($result in @($server,$client)) {
        $enabled = @($result.GrowthArguments | Where-Object { $_ -like '--mobile-*' })
        Check (($enabled.Count -eq 17) -and (@(Compare-Object $enabled $expected).Count -eq 0)) ($result.Target + '_exact_seventeen_matching_capabilities')
        $allTrue = $true
        foreach ($flag in $expected) {
            $index = [Array]::IndexOf($result.GrowthArguments, $flag)
            if ($index -lt 0 -or $result.GrowthArguments[$index + 1] -cne 'true') { $allTrue = $false }
        }
        Check $allTrue ($result.Target + '_each_capability_literal_true')
        Check ($result.SaveFolder -eq 'runtime/saves-mobile-iron-spear-combat-20261017-v1' -and $result.EquipmentCrossMap) ($result.Target + '_dedicated_save_and_existing_wire_profile')
        Check ($result.ClientLauncher -eq 'Start-MobileIronSpearCombat-Client.bat') ($result.Target + '_correct_paired_client')
        Check (-not $result.NpcModule -and -not $result.NpcRpc -and -not $result.TaskNotifications) ($result.Target + '_unrelated_shared_flags_not_inherited')
        Check ($result.Paths.Maps -eq 'existing-maps.pak' -and $result.Paths.Godot -eq 'existing-godot.exe' -and $result.Paths.NativeLibrary -eq 'existing-native/business_lua.dll') ($result.Target + '_existing_resource_paths_reused')
    }
    Check ($server.BoundedPortalLifetime -and -not $client.BoundedPortalLifetime) 'bounded_portal_server_only'
    Check (($server.GrowthArguments -contains '--ordinary-growth-data') -and -not ($client.GrowthArguments -contains '--ordinary-growth-data')) 'server_source_paths_not_sent_to_godot'
    Check ([IO.File]::ReadAllText($shared) -ceq $sharedText) 'shared_json_bytes_unchanged'
    Check (-not (Test-Path (Join-Path $temp $server.SaveFolder))) 'parameter_checks_do_not_create_or_migrate_saves'
    $second = & $harness -Target Client -IronSpearCombatPreset -SkipClientBuild
    Check $second.SkipClientBuild 'second_client_keeps_explicit_reuse_option'
    $rejected = $false
    try { $null = & $harness -Target Server -IronSpearCombatPreset -MobileCombatFuhu } catch { $rejected = $_.Exception.Message -like '*fixed paired capabilities*' }
    Check $rejected 'preset_rejects_unrelated_explicit_overrides'
    $rejected = $false
    try { $null = & $harness -Target Client -IronSpearCombatPreset -MobileIronSpear:$false } catch { $rejected = $_.Exception.Message -like '*fixed paired capabilities*' }
    Check $rejected 'fixed_iron_spear_capability_cannot_be_disabled_on_one_side'
    $rejected = $false
    try { $null = & $harness -Target Client -IronSpearCombatPreset -FieldCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'old_and_new_presets_cannot_be_combined'
    $old = & $harness -Target Client -FieldCombatPreset
    $oldFlags = @($old.GrowthArguments | Where-Object { $_ -like '--mobile-*' })
    Check ($oldFlags.Count -eq 15 -and -not ($oldFlags -contains '--mobile-combat-weituo','--mobile-iron-spear') -and $old.SaveFolder -eq 'runtime/saves-mobile-field-combat-20261017-v1' -and $old.ClientLauncher -eq 'Start-MobileFieldCombat-Client.bat') 'old_Field15_preset_and_save_unchanged'
    $weituo = & $harness -Target Client -WeituoCombatPreset
    Check ($weituo.GrowthArguments -contains '--mobile-combat-weituo' -and $weituo.GrowthArguments -notcontains '--mobile-iron-spear' -and $weituo.SaveFolder -eq 'runtime/saves-mobile-weituo-combat-20261017-v1') 'old_Weituo16_and_save_unchanged'
    $rejected = $false
    try { $null = & $harness -Target Client -IronSpearCombatPreset -WeituoCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'iron_and_Weituo_presets_cannot_combine'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCrossMap -MobileIronSpear } catch { $rejected = $_.Exception.Message -like '*MobileIronSpear requires*' }
    Check $rejected 'standalone_spear_requires_both_gameplay_parents'
    [IO.File]::WriteAllText($dedicated,'{"Maps":"dedicated-maps.pak"}')
    $override = & $harness -Target Client -IronSpearCombatPreset
    Check ($override.Paths.Maps -eq 'dedicated-maps.pak' -and $override.Paths.Godot -eq 'existing-godot.exe') 'dedicated_path_override_only'
    [IO.File]::WriteAllText($dedicated,'{"SaveDirectory":"old-save"}')
    $rejected = $false
    try { $null = & $harness -Target Client -IronSpearCombatPreset } catch { $rejected = $_.Exception.Message -like '*saves and capabilities are fixed*' }
    Check $rejected 'dedicated_config_cannot_adopt_old_save'
    [IO.File]::WriteAllText($dedicated,'{"Godot":false}')
    $rejected = $false
    try { $null = & $harness -Target Client -IronSpearCombatPreset } catch { $rejected = $_.Exception.Message -like '*Invalid Godot path*' }
    Check $rejected 'dedicated_paths_require_strings'
    [IO.File]::WriteAllText($shared,'{"Maps":"maps.pak","Godot":"godot.exe"}')
    $legacy = & $harness -Target Client -EquipmentCrossMap
    Check ($legacy.SaveFolder -eq 'runtime/saves-mobile-two-player-equipment-crossmap-v1' -and $legacy.GrowthArguments.Count -eq 0) 'old_entry_still_default_off_and_old_separate_save'
    foreach ($target in @('Server','Client')) {
        $bat = Get-Content -LiteralPath (Join-Path $Root "Start-MobileIronSpearCombat-$target.bat") -Raw
        Check ($bat.Contains("-Target $target -IronSpearCombatPreset") -and $bat.Contains('pause') -and -not $bat.Contains('ExecutionPolicy')) ($target + '_bat_fixed_preset_and_failure_pause')
    }
    Write-Host ('IRON_SPEAR_COMBAT_PRESET_PASS ' + (@{passed=$true;checks=$checks;scope='Actual PowerShell parameter/config/argument preparation; no native, SDK, process launch or save mutation'} | ConvertTo-Json -Compress))
} finally {
    # Only this test's unique temporary fixture, never the repository or a game save.
    Remove-Item -LiteralPath $temp -Recurse -Force
}
