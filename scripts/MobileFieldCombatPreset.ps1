# Pure preset/path helpers. No process launch, SDK, native load, or save mutation.
function Get-MobileFieldCombatPreset([ValidateSet('Server','Client')][string]$Target) {
    return @{
        Name = 'field-combat-test-20261017-v1'
        SaveFolder = 'runtime/saves-mobile-field-combat-20261017-v1'
        ClientLauncher = 'Start-MobileFieldCombat-Client.bat'
        EquipmentCrossMap = $true
        BoundedPortalLifetime = ($Target -eq 'Server')
        EnabledSwitches = @(
            'MobileManualLevelUp','MobileStarter261','MobileCombatPractice',
            'MobileCombatDensity','MobileCombatField','MobileCombatRetaliation',
            'MobileCombatMedicine','MobileCombatHpMedicine',
            'MobileCombatWander','MobileCombatDensityWander','MobileCombatFieldWander',
            'MobileCombatChase','MobileCombatDensityChase',
            'MobileMedicineShortcut','MobileHpMedicineShortcut'
        )
    }
}

function Import-MobileFieldCombatPaths([string]$SharedConfigPath, [string]$PresetConfigPath) {
    $paths = @{}
    foreach ($entry in @(@{Path=$SharedConfigPath; Dedicated=$false}, @{Path=$PresetConfigPath; Dedicated=$true})) {
        if (-not (Test-Path -LiteralPath $entry.Path -PathType Leaf)) { continue }
        $text = Get-Content -LiteralPath $entry.Path -Raw
        if (-not $text.TrimStart().StartsWith('{')) { throw "Expected a JSON object in $($entry.Path). No settings were changed." }
        $saved = $text | ConvertFrom-Json
        foreach ($property in $saved.PSObject.Properties) {
            if ($property.Name -notin @('Maps','NativeLibrary','Godot')) {
                if ($entry.Dedicated) { throw "Unsupported FieldCombat path setting '$($property.Name)' in $($entry.Path). Only Maps, NativeLibrary and Godot are allowed; saves and capabilities are fixed by this preset." }
                continue # Shared feature flags, SaveDirectory and realm are never inherited.
            }
            if ($property.Value -isnot [string] -or [string]::IsNullOrWhiteSpace($property.Value)) {
                throw "Invalid $($property.Name) path in $($entry.Path). No settings were changed."
            }
            $paths[$property.Name] = $property.Value
        }
    }
    return $paths
}
