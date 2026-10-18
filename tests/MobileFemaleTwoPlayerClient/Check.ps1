param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent),[string]$ScriptPath='')
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$label){if(-not $ok){throw $label};$script:checks++;Write-Output "PASS $label"}
if(-not $ScriptPath){$ScriptPath=Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1'}
$text=Get-Content $ScriptPath -Raw;$tokens=$null;$errors=$null
$ast=[System.Management.Automation.Language.Parser]::ParseInput($text,[ref]$tokens,[ref]$errors)
Check ($errors.Count -eq 0) 'actual launcher parses'
$prefix=$text.Substring(0,$text.IndexOf("`ntry {`n    Require-WindowsBusiness"))
# Load actual production setup/functions only. The platform/game startup block is excluded.
$prefix=$prefix.Replace('$PSScriptRoot',("'"+(Join-Path $SourceRoot 'scripts').Replace("'","''")+"'"))
$read=$ast.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)|Where-Object{$_.Extent.Text.StartsWith('if (-not $PairedCombatPreset -and -not $FemaleMap25 -and (Test-Path -LiteralPath $ConfigPath))')}|Select-Object -First 1
Check ($null -ne $read) 'actual shared JSON feature reader excludes explicit female profile'
$clientFn=$ast.Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq 'Start-RepeatedClient'},$true).Extent.Text
$start=$clientFn.IndexOf('        $ClientArguments = @(');$end=$clientFn.IndexOf('        & $Godot @ClientArguments',$start)
$clientArgs=$clientFn.Substring($start,$end-$start)
$script=[scriptblock]::Create($prefix+@'
$ConfigPath=[IO.Path]::GetTempFileName();Set-Content $ConfigPath '{}';$saved='{"MobileCombatPractice":true,"MobileMultiCornerPath":true}'|ConvertFrom-Json
try {
'@+"`n"+$read.Extent.Text+@'
$GrowthArguments=@(Get-RepeatedGrowthArguments)+@(Get-RepeatedPathArguments)
'@+"`n"+$clientArgs+@'
[pscustomobject]@{Profile=$Profile;Save=$SaveFolder;Marker=$MarkerProfile;Args=@($ClientArguments);Growth=@($GrowthArguments);Practice=[bool]$MobileCombatPractice;MultiCorner=[bool]$MobileMultiCornerPath;Locked=[bool]$LockedClientBuild;ServerOnly=@(Get-RepeatedServerOnlyArguments);ResourceConfig=$ResourceConfigPath}
}finally{Remove-Item -LiteralPath $ConfigPath -Force}
'@)
foreach($target in @('Server','Client')){
 $actual=&$script -Target $target -FemaleMap25
 Check ($actual.Profile -ceq 'new-mobile-female-map25-v1' -and $actual.Marker -ceq $actual.Profile) "$target exact independent Host/save profile"
 Check ($actual.Save -ceq 'runtime/saves-mobile-female-map25-v1') "$target separate fresh save"
 Check ($actual.Growth.Count -eq 0 -and $actual.ServerOnly.Count -eq 0 -and -not $actual.Practice -and -not $actual.MultiCorner) "$target ignores shared feature switches and sends no gameplay flags"
 Check ((@($actual.Args|Where-Object{$_ -like '--mobile-*'}) -join '|') -ceq '--mobile-repeated-v1|--mobile-female-map25-v1') "$target exact paired client flags"
 Check ($actual.ResourceConfig.EndsWith('runtime/mobile-field-combat.local.json')) "$target reuses only existing resource paths"
}
foreach($extra in @(@{MobileCombatPractice=$true},@{MobileMultiCornerPath=$true},@{MobileMap=8},@{SkipClientBuild=$true},@{FieldCombatPreset=$true})){
 $caught=$false;try{$null=&$script -Target Client -FemaleMap25 @extra}catch{$caught=$_.Exception.Message.Contains('FemaleMap25 is an isolated fixed profile')};Check $caught ('reject override '+($extra.Keys -join ','))
}
# Legacy fixture intentionally reads true feature flags, so evaluate its default setup separately before config import.
$old=[scriptblock]::Create($prefix+"`n[pscustomobject]@{Profile=`$Profile;Save=`$SaveFolder;Female=[bool]`$FemaleMap25}")
$actual=&$old -Target Client
Check ($actual.Profile -ceq 'new-mobile-repeated-v1' -and $actual.Save -ceq 'runtime/saves-mobile-repeated-v1' -and -not $actual.Female) 'old repeated default remains unchanged'
Check ($text.Contains("'--mobile-bootstrap-profile', `$Profile") -and $text.Contains("elseif (`$FemaleMap25) { Write-Host")) 'real Host array and paired client guidance use selected profile'
foreach($target in @('Server','Client')){
 $actual=&$script -Target $target -FemaleEquipmentMap25
 Check ($actual.Profile -ceq 'new-mobile-female-equipment-map25-v1' -and $actual.Marker -ceq $actual.Profile) "$target independent female equipment profile"
 Check ($actual.Save -ceq 'runtime/saves-mobile-female-equipment-map25-v1') "$target independent female equipment save"
 Check ($actual.Growth.Count -eq 0 -and $actual.ServerOnly.Count -eq 0 -and -not $actual.Practice -and -not $actual.MultiCorner) "$target female equipment has no combat/cross-map gameplay flags"
 Check ((@($actual.Args|Where-Object{$_ -like '--mobile-*'}) -join '|') -ceq '--mobile-repeated-v1|--mobile-female-map25-v1|--mobile-female-equipment-map25-v1') "$target exact two female client flags"
}
foreach($extra in @(@{FemaleMap25=$true},@{MobileCombatPractice=$false},@{EquipmentPreview=$true},@{MobileMap=8})){
 $caught=$false;try{$null=&$script -Target Client -FemaleEquipmentMap25 @extra}catch{$caught=$true};Check $caught ('female equipment rejects override '+($extra.Keys -join ','))
}
foreach($target in @('Server','Client')){
 $actual=&$script -Target $target -FemaleEquipmentTwoPlayerMap25
 Check ($actual.Profile -ceq 'new-mobile-two-female-equipment-map25-v1' -and $actual.Marker -ceq $actual.Profile) "$target exact pair runtime"
 Check ($actual.Save -ceq 'runtime/saves-mobile-two-female-equipment-map25-v1') "$target independent fresh pair save"
 Check ($actual.Growth.Count -eq 0 -and $actual.ServerOnly.Count -eq 0 -and -not $actual.Practice -and -not $actual.MultiCorner) "$target no combat or cross-map capabilities"
 Check ((@($actual.Args|Where-Object{$_ -like '--mobile-*'}) -join '|') -ceq '--mobile-repeated-v1|--mobile-female-map25-v1|--mobile-female-equipment-map25-v1|--mobile-two-female-equipment-map25-v1') "$target exact paired flags"
 Check $actual.Locked "$target pair uses existing shared/exclusive client build lease"
}
$actual=&$script -Target Client -FemaleEquipmentTwoPlayerMap25 -SkipClientBuild
Check ($actual.Profile -ceq 'new-mobile-two-female-equipment-map25-v1' -and $actual.Locked) 'second pair client can explicitly reuse first completed build'
foreach($extra in @(@{FemaleMap25=$true},@{FemaleEquipmentMap25=$true},@{EquipmentPreview=$true},@{MobileCombatPractice=$false},@{MultiCornerCrossMapPreset=$true})){
 $caught=$false;try{$null=&$script -Target Client -FemaleEquipmentTwoPlayerMap25 @extra}catch{$caught=$true};Check $caught ('pair rejects override '+($extra.Keys -join ','))
}
$caught=$false;try{$null=&$script -Target Server -FemaleEquipmentTwoPlayerMap25 -SkipClientBuild}catch{$caught=$true};Check $caught 'server cannot use client build bypass'
Write-Output "FINALPASS $checks actual PowerShell checks; no SDK or game process"
