param([Parameter(Mandatory=$true)][string]$Root)
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
$path=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1';$tokens=$null;$errors=$null
$ast=[Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);Check ($errors.Count -eq 0) 'actual launcher parses'
$text=Get-Content $path -Raw;$outer=@($ast.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
$setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};$setup+=$st.Extent.Text;if($st.Extent.Text -match '^\$GrowthArguments\s*='){break}}
Check ($setup[-1] -match '^\$GrowthArguments\s*=') 'stop before process SDK native or save'
$temp=Join-Path ([IO.Path]::GetTempPath()) ('combined-combat-preset-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory (Join-Path $temp 'scripts') -Force
try{
 foreach($f in Get-ChildItem (Join-Path $Root 'scripts') -Filter 'Mobile*Preset.ps1'){Copy-Item $f.FullName (Join-Path $temp 'scripts')}
 Copy-Item (Join-Path $Root 'scripts/Windows-BusinessCommon.ps1') (Join-Path $temp 'scripts')
 $tail='[pscustomobject]@{Target=$Target;SaveFolder=$SaveFolder;ClientLauncher=$ClientLauncher;GrowthArguments=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;ServerOnly=@(Get-RepeatedServerOnlyArguments)}'
 $harness=Join-Path $temp 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $harness -Encoding UTF8
 foreach($relative in @('runtime','server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory (Join-Path $temp $relative) -Force}
 $shared=Join-Path $temp 'runtime/business-launcher.local.json'
 Set-Content $shared '{"Maps":"old-maps.pak","Godot":"old-godot.exe","NativeLibrary":"old-native.dll","SaveDirectory":"old-save","MobileCombatWenshu":true,"MobileCombatRevive":true,"MobileCombatRemoteLife":true}'
 $prior=(Get-FileHash $shared).Hash
 $server=& $harness -Target Server -CombinedCombatPreset;$client=& $harness -Target Client -CombinedCombatPreset
 $expected=@('--mobile-manual-level-up','--mobile-starter-261','--mobile-combat-practice','--mobile-combat-density','--mobile-combat-field','--mobile-combat-retaliation','--mobile-combat-medicine','--mobile-combat-hp-medicine','--mobile-combat-wander','--mobile-combat-density-wander','--mobile-combat-field-wander','--mobile-combat-chase','--mobile-combat-density-chase','--mobile-medicine-shortcut','--mobile-hp-medicine-shortcut','--mobile-combat-weituo','--mobile-iron-spear','--mobile-weapon-supply','--mobile-combat-fuhu','--mobile-combat-fuhu-timing','--mobile-combat-luohan-timing','--mobile-combat-second','--mobile-combat-jiaye-timing','--mobile-combat-daxumi','--mobile-weapon-instance','--mobile-combat-basic-attack')
 foreach($result in @($server,$client)){
  $flags=@($result.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check ((($flags|Sort-Object) -join '|') -ceq (($expected|Sort-Object) -join '|') -and @($flags|Select-Object -Unique).Count -eq 26) "$($result.Target) exact twenty-six unique capabilities"
  foreach($flag in $flags){$i=[Array]::IndexOf($result.GrowthArguments,$flag);Check ($result.GrowthArguments[$i+1] -ceq 'true') "$($result.Target) $flag true"}
  Check ($result.SaveFolder -ceq 'runtime/saves-mobile-combined-combat-20261017-v1' -and $result.ClientLauncher -ceq 'Start-MobileTest-Client.bat' -and $result.Equipment) "$($result.Target) independent save and equipment-crossmap channel"
  Check ($result.Paths.Count -eq 3 -and $result.Paths.Maps -ceq 'old-maps.pak' -and $result.Paths.NativeLibrary -ceq 'old-native.dll' -and $result.Paths.Godot -ceq 'old-godot.exe') "$($result.Target) only three resource paths reused"
  Check ($result.ServerOnly.Count -eq 0) "$($result.Target) no experimental source-loop"
 }
 Check ($server.Bounded -and -not $client.Bounded) 'bounded portal only on server'
 Check ((Get-FileHash $shared).Hash -ceq $prior -and -not(Test-Path (Join-Path $temp $server.SaveFolder))) 'no old JSON mutation or save creation'
 $old=@(@{Switch='FieldCombatPreset';Count=15},@{Switch='WeituoCombatPreset';Count=16},@{Switch='IronSpearCombatPreset';Count=17},@{Switch='DaxumiCombatPreset';Count=18},@{Switch='WeaponSupplyCombatPreset';Count=18},@{Switch='FuhuTimingCombatPreset';Count=20},@{Switch='LuohanTimingCombatPreset';Count=21},@{Switch='JiayeTimingCombatPreset';Count=23},@{Switch='WeaponInstanceCombatPreset';Count=22},@{Switch='SourceLoopCombatPreset';Count=23},@{Switch='BasicAttackCombatPreset';Count=5})
 foreach($entry in $old){
  $a=@{Target='Client'};$a[$entry.Switch]=$true;$v=& $harness @a;$flags=@($v.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check ($flags.Count -eq $entry.Count -and (($entry.Switch -ceq 'BasicAttackCombatPreset') -eq ($flags -contains '--mobile-combat-basic-attack')) -and $v.SaveFolder -cne $client.SaveFolder -and $v.ServerOnly.Count -eq 0) "old $($entry.Switch) retains capabilities and independent save"
  $a.CombinedCombatPreset=$true;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught "cannot combine $($entry.Switch)"
 }
 foreach($flag in @('MobileCombatBasicAttack','MobileCombatPractice','MobileStarter261','MobileManualLevelUp','MobileCombatDensity','MobileCombatDaxumi','MobileWeaponInstance','MobileCombatWeituo')){
  $a=@{Target='Client';CombinedCombatPreset=$true};$a[$flag]=$false;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught "cannot disable $flag on one side"
 }
 $source=& $harness -Target Server -SourceLoopCombatPreset;Check (($source.ServerOnly -join '|') -ceq '--mobile-source-loop|true') 'old SourceLoop explicit server scheduling preserved'
 Check ($text.Contains('A held weapon blocks this unarmed request; unequip and wait for server confirmation.') -and $text.Contains('For learned skills, complete261, earn level2, learn35 then separately36,46,38; learn41 only after38.')) 'actual launcher instructions distinguish unarmed and learned skill requirements'
 Write-Output "FINALPASS $checks actual preset preparation checks; no process SDK native or game started"
}finally{Remove-Item $temp -Recurse -Force}
