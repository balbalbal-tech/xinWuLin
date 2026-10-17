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
$temp = Join-Path ([IO.Path]::GetTempPath()) ('weapon-supply-combat-preset-' + [Guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path (Join-Path $temp 'scripts')
$null = New-Item -ItemType Directory -Path (Join-Path $temp 'runtime')
try {
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileFieldCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileWeituoCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileIronSpearCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $Root 'scripts/MobileEquipmentCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileWeaponInstanceCombatPreset.ps1') (Join-Path $temp 'scripts')
    foreach($helper in @('MobileWeaponSupplyCombatPreset.ps1','MobileFuhuTimingCombatPreset.ps1','MobileLuohanTimingCombatPreset.ps1')) { Copy-Item (Join-Path $DependencyRoot ('scripts/'+$helper)) (Join-Path $temp 'scripts') }
    Copy-Item (Join-Path $DependencyRoot 'scripts/MobileDaxumiCombatPreset.ps1') (Join-Path $temp 'scripts')
    Copy-Item (Join-Path $DependencyRoot 'scripts/Windows-BusinessCommon.ps1') (Join-Path $temp 'scripts')
    $harness = Join-Path $temp 'scripts/Harness.ps1'
    ($text.Substring(0, $outerTry.Extent.StartOffset) + ($setup -join "`n") + "`n" + $tail) | Set-Content -LiteralPath $harness -Encoding UTF8
    foreach ($path in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')) {
        $null = New-Item -ItemType Directory -Path (Join-Path $temp $path) -Force
    }
    $shared = Join-Path $temp 'runtime/business-launcher.local.json'
    $dedicated = Join-Path $temp 'runtime/mobile-field-combat.local.json'
    $sharedText = '{"Maps":"existing-maps.pak","Godot":"existing-godot.exe","NativeLibrary":"existing-native/business_lua.dll","SaveDirectory":"do-not-use-old-save","MobileCombatPractice":false,"MobileCombatFuhu":true,"MobileCombatWeituo":false,"MobileIronSpear":false,"MobileWeaponSupply":false,"MobileCombatWenshu":true,"MobileCombatRevive":true,"MobileOriginalNpcDialogue":true}'
    [IO.File]::WriteAllText($shared,$sharedText)
    $server = & $harness -Target Server -EquipmentCombatPreset
    $client = & $harness -Target Client -EquipmentCombatPreset
    $expected = @('--mobile-manual-level-up','--mobile-starter-261','--mobile-combat-practice','--mobile-combat-density','--mobile-combat-field','--mobile-combat-retaliation','--mobile-combat-medicine','--mobile-combat-hp-medicine','--mobile-combat-wander','--mobile-combat-density-wander','--mobile-combat-field-wander','--mobile-combat-chase','--mobile-combat-density-chase','--mobile-medicine-shortcut','--mobile-hp-medicine-shortcut','--mobile-iron-spear','--mobile-weapon-supply','--mobile-combat-luohan-timing','--mobile-weapon-instance','--mobile-equipment-combat')
    foreach ($result in @($server,$client)) {
        $enabled = @($result.GrowthArguments | Where-Object { $_ -like '--mobile-*' })
        Check (($enabled.Count -eq 20) -and (@(Compare-Object $enabled $expected).Count -eq 0)) ($result.Target + '_exact_twenty_matching_capabilities')
        $allTrue = $true
        foreach ($flag in $expected) {
            $index = [Array]::IndexOf($result.GrowthArguments, $flag)
            if ($index -lt 0 -or $result.GrowthArguments[$index + 1] -cne 'true') { $allTrue = $false }
        }
        Check $allTrue ($result.Target + '_each_capability_literal_true')
        Check ($result.SaveFolder -eq 'runtime/saves-mobile-equipment-combat-five10-gs35-20261017-v1' -and $result.EquipmentCrossMap) ($result.Target + '_dedicated_save_and_existing_wire_profile')
        Check ($result.ClientLauncher -eq 'Start-MobileTest-Client.bat') ($result.Target + '_correct_paired_client')
        Check (-not $result.NpcModule -and -not $result.NpcRpc -and -not $result.TaskNotifications) ($result.Target + '_unrelated_shared_flags_not_inherited')
        Check ($result.Paths.Maps -eq 'existing-maps.pak' -and $result.Paths.Godot -eq 'existing-godot.exe' -and $result.Paths.NativeLibrary -eq 'existing-native/business_lua.dll') ($result.Target + '_existing_resource_paths_reused')
    }
    Check ($server.BoundedPortalLifetime -and -not $client.BoundedPortalLifetime) 'bounded_portal_server_only'
    Check (($server.GrowthArguments -contains '--ordinary-growth-data') -and -not ($client.GrowthArguments -contains '--ordinary-growth-data')) 'server_source_paths_not_sent_to_godot'
    Check ([IO.File]::ReadAllText($shared) -ceq $sharedText) 'shared_json_bytes_unchanged'
    Check (-not (Test-Path (Join-Path $temp $server.SaveFolder))) 'parameter_checks_do_not_create_or_migrate_saves'
    $second = & $harness -Target Client -EquipmentCombatPreset -SkipClientBuild
    Check $second.SkipClientBuild 'second_client_keeps_explicit_reuse_option'
    $rejected = $false
    try { $null = & $harness -Target Server -EquipmentCombatPreset -MobileCombatFuhu } catch { $rejected = $_.Exception.Message -like '*fixed paired capabilities*' }
    Check $rejected 'preset_rejects_unrelated_explicit_overrides'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset -MobileEquipmentCombat:$false } catch { $rejected = $_.Exception.Message -like '*fixed paired capabilities*' }
    Check $rejected 'fixed_equipment_combat_capability_cannot_be_disabled_on_one_side'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset -FieldCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'old_and_new_presets_cannot_be_combined'
    $old = & $harness -Target Client -FieldCombatPreset
    $oldFlags = @($old.GrowthArguments | Where-Object { $_ -like '--mobile-*' })
    Check ($oldFlags.Count -eq 15 -and -not ($oldFlags -contains '--mobile-combat-weituo') -and -not ($oldFlags -contains '--mobile-iron-spear') -and -not ($oldFlags -contains '--mobile-weapon-supply') -and $old.SaveFolder -eq 'runtime/saves-mobile-field-combat-20261017-v1' -and $old.ClientLauncher -eq 'Start-MobileFieldCombat-Client.bat') 'old_Field15_preset_and_save_unchanged'
    $weituo = & $harness -Target Client -WeituoCombatPreset
    Check ($weituo.GrowthArguments -contains '--mobile-combat-weituo' -and $weituo.GrowthArguments -notcontains '--mobile-iron-spear' -and $weituo.GrowthArguments -notcontains '--mobile-weapon-supply' -and @($weituo.GrowthArguments | Where-Object { $_ -like '--mobile-*' }).Count -eq 16 -and $weituo.SaveFolder -eq 'runtime/saves-mobile-weituo-combat-20261017-v1') 'old_Weituo16_and_save_unchanged'
    $iron = & $harness -Target Client -IronSpearCombatPreset
    $ironFlags = @($iron.GrowthArguments | Where-Object { $_ -like '--mobile-*' })
    Check ($ironFlags.Count -eq 17 -and $ironFlags -contains '--mobile-combat-weituo' -and $ironFlags -contains '--mobile-iron-spear' -and $ironFlags -notcontains '--mobile-weapon-supply' -and $iron.SaveFolder -eq 'runtime/saves-mobile-iron-spear-combat-20261017-v1' -and $iron.ClientLauncher -eq 'Start-MobileIronSpearCombat-Client.bat') 'old_IronSpear17_and_save_unchanged'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset -IronSpearCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'weapon_supply_and_iron_presets_cannot_combine'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset -WeituoCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'weapon_supply_and_Weituo_presets_cannot_combine'
    $daxumi = & $harness -Target Client -DaxumiCombatPreset
    Check ($daxumi.GrowthArguments -contains '--mobile-combat-daxumi' -and $daxumi.GrowthArguments -notcontains '--mobile-weapon-supply' -and @($daxumi.GrowthArguments | Where-Object { $_ -like '--mobile-*' }).Count -eq 18 -and $daxumi.SaveFolder -eq 'runtime/saves-mobile-daxumi-combat-20261017-v1') 'published_Daxumi18_profile_and_save_unchanged'
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset -DaxumiCombatPreset } catch { $rejected = $_.Exception.Message -like '*presets cannot be combined*' }
    Check $rejected 'catalog_and_daxumi_profiles_cannot_combine'
    # Standalone dependency case gets only paths, so deliberately invalid shared
    # feature combinations above cannot fail an unrelated parent first.
    [IO.File]::WriteAllText($shared,'{"Maps":"existing-maps.pak","Godot":"existing-godot.exe","NativeLibrary":"existing-native/business_lua.dll"}')
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCrossMap -MobileWeaponSupply } catch { $rejected = $_.Exception.Message -like '*MobileWeaponSupply requires*' }
    Check $rejected 'standalone_catalog_requires_published_spear_parent'
    [IO.File]::WriteAllText($dedicated,'{"Maps":"dedicated-maps.pak"}')
    $override = & $harness -Target Client -EquipmentCombatPreset
    Check ($override.Paths.Maps -eq 'dedicated-maps.pak' -and $override.Paths.Godot -eq 'existing-godot.exe') 'dedicated_path_override_only'
    [IO.File]::WriteAllText($dedicated,'{"SaveDirectory":"old-save"}')
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset } catch { $rejected = $_.Exception.Message -like '*saves and capabilities are fixed*' }
    Check $rejected 'dedicated_config_cannot_adopt_old_save'
    [IO.File]::WriteAllText($dedicated,'{"Godot":false}')
    $rejected = $false
    try { $null = & $harness -Target Client -EquipmentCombatPreset } catch { $rejected = $_.Exception.Message -like '*Invalid Godot path*' }
    Check $rejected 'dedicated_paths_require_strings'
    [IO.File]::WriteAllText($shared,'{"Maps":"maps.pak","Godot":"godot.exe"}')
    $legacy = & $harness -Target Client -EquipmentCrossMap
    Check ($legacy.SaveFolder -eq 'runtime/saves-mobile-two-player-equipment-crossmap-v1' -and $legacy.GrowthArguments.Count -eq 0) 'old_entry_still_default_off_and_old_separate_save'
    [IO.File]::WriteAllText($dedicated,'{"Maps":"dedicated-maps.pak"}')
    $parent = & $harness -Target Client -LuohanTimingCombatPreset
    Check (@($parent.GrowthArguments | Where-Object { $_ -like '--mobile-*' }).Count -eq 21 -and $parent.GrowthArguments -notcontains '--mobile-weapon-instance' -and $parent.SaveFolder -eq 'runtime/saves-mobile-luohan-timing-combat-20261017-v1') 'old_Luohan21_unchanged'
    $rejected=$false
    try { $null=& $harness -Target Client -EquipmentCrossMap -MobileWeaponInstance } catch { $rejected=$_.Exception.Message -like '*MobileWeaponInstance requires*' }
    Check $rejected 'instance_requires_supply_dependency'
    [IO.File]::WriteAllText($shared,'{"Maps":"maps.pak","Godot":"godot.exe","MobileEquipmentCombat":"true"}')
    $rejected=$false
    try { $null=& $harness -Target Client -EquipmentCrossMap } catch { $rejected=$_.Exception.Message -like '*MobileEquipmentCombat must be a JSON boolean*' }
    Check $rejected 'new JSON flag is strictly boolean'
    [IO.File]::WriteAllText($shared,'{"Maps":"maps.pak","Godot":"godot.exe"}')
    $rejected=$false
    try { $null=& $harness -Target Client -EquipmentCrossMap -MobileEquipmentCombat } catch { $rejected=$_.Exception.Message -like '*MobileEquipmentCombat requires*' }
    Check $rejected 'new flag requires instance and practice before startup'
    $menu=Join-Path $Root 'scripts/Start-MobileTestMenu.ps1'
    $ma=[Management.Automation.Language.Parser]::ParseFile($menu,[ref]$tokens,[ref]$errors)
    Check ($errors.Count -eq 0) 'production_menu_parses'
    $fn=@($ma.FindAll({param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Get-MobileTestPresetDefinitions'},$true))[0]
    Invoke-Expression $fn.Extent.Text
    $entry=@(Get-MobileTestPresetDefinitions | Where-Object {$_.Key -ceq 'EquipmentCombat'})
    Check ($entry.Count -eq 1 -and $entry[0].Switch -ceq 'EquipmentCombatPreset') 'stable_menu_explicit_equipment_combat_choice'
    Write-Host ('EQUIPMENT_COMBAT_PRESET_PASS ' + (@{passed=$true;checks=$checks;scope='Actual PowerShell parameter/config/argument preparation; no native, SDK, process launch or save mutation'} | ConvertTo-Json -Compress))
} finally {
    # Only this test's unique temporary fixture, never the repository or a game save.
    Remove-Item -LiteralPath $temp -Recurse -Force
}
