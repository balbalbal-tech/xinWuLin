# NEW fresh-only profile. Original birth values remain unknown; old saves are never migrated.
. (Join-Path $PSScriptRoot 'MobileWeaponInstanceCombatPreset.ps1')
function Get-MobileEquipmentCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    $preset = Get-MobileWeaponInstanceCombatPreset $Target
    $preset.Name = 'equipment-combat-five10-gs35-test-20261017-v1'
    $preset.SaveFolder = 'runtime/saves-mobile-equipment-combat-five10-gs35-20261017-v1'
    $preset.EnabledSwitches = @($preset.EnabledSwitches | Where-Object { $_ -notin @('MobileCombatWeituo','MobileCombatFuhu','MobileCombatFuhuTiming') }) + @('MobileEquipmentCombat')
    return $preset
}
