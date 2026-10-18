param([Parameter(Mandatory=$true)][string]$Root)
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
$path=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1';$tokens=$null;$errors=$null
$ast=[Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);Check ($errors.Count -eq 0) 'actual launcher parses'
$text=Get-Content $path -Raw;$outer=@($ast.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
$setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};$setup+=$st.Extent.Text;if($st.Extent.Text -match '^\$GrowthArguments\s*='){break}}
Check ($setup[-1] -match '^\$GrowthArguments\s*=') 'stop before process SDK native or save'
$temp=Join-Path ([IO.Path]::GetTempPath()) ('remote-fuhu-preset-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory (Join-Path $temp 'scripts') -Force
try{
 foreach($f in Get-ChildItem (Join-Path $Root 'scripts') -Filter 'Mobile*Preset.ps1'){Copy-Item $f.FullName (Join-Path $temp 'scripts')}
 Copy-Item (Join-Path $Root 'scripts/Windows-BusinessCommon.ps1') (Join-Path $temp 'scripts')
 $tail='[pscustomobject]@{Target=$Target;SaveFolder=$SaveFolder;ClientLauncher=$ClientLauncher;GrowthArguments=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;ServerOnly=@(Get-RepeatedServerOnlyArguments)}'
 $harness=Join-Path $temp 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $harness -Encoding UTF8
 foreach($relative in @('runtime','server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory (Join-Path $temp $relative) -Force}
 $shared=Join-Path $temp 'runtime/business-launcher.local.json'
 Set-Content $shared '{"Maps":"old-maps.pak","Godot":"old-godot.exe","NativeLibrary":"old-native.dll","SaveDirectory":"old-save","MobileCombatDaxumi":true,"MobileWeaponInstance":true,"MobileCombatFuhu":true,"MobileCombatWeituo":true}'
 $prior=(Get-FileHash $shared).Hash
 $server=& $harness -Target Server -RemoteFuhuCombatPreset;$client=& $harness -Target Client -RemoteFuhuCombatPreset
 $expected='--mobile-manual-level-up|--mobile-starter-261|--mobile-combat-practice|--mobile-combat-density|--mobile-combat-second|--mobile-combat-fuhu|--mobile-combat-fuhu-timing|--mobile-combat-luohan-timing|--mobile-combat-jiaye-timing|--mobile-remote-combat-preview|--mobile-remote-combat-jiaye-preview|--mobile-remote-combat-fuhu-preview'
 foreach($result in @($server,$client)){
  $flags=@($result.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check (($flags -join '|') -ceq $expected) "$($result.Target) exact twelve bounded remote capabilities"
  foreach($flag in $flags){$i=[Array]::IndexOf($result.GrowthArguments,$flag);Check ($result.GrowthArguments[$i+1] -ceq 'true') "$($result.Target) $flag true"}
  Check ($result.SaveFolder -ceq 'runtime/saves-mobile-remote-fuhu-preview-20261017-v1' -and $result.ClientLauncher -ceq 'Start-MobileTest-Client.bat' -and $result.Equipment) "$($result.Target) independent save and equipment-crossmap channel"
  Check ($result.Paths.Count -eq 3 -and $result.Paths.Maps -ceq 'old-maps.pak' -and $result.Paths.NativeLibrary -ceq 'old-native.dll' -and $result.Paths.Godot -ceq 'old-godot.exe') "$($result.Target) only three resource paths reused"
  Check ($result.ServerOnly.Count -eq 0) "$($result.Target) no experimental source-loop"
 }
 Check ($server.Bounded -and -not $client.Bounded) 'bounded portal only on server'
 Check ((Get-FileHash $shared).Hash -ceq $prior -and -not(Test-Path (Join-Path $temp $server.SaveFolder))) 'no old JSON mutation or save creation'
 $old=@(@{Switch='FieldCombatPreset';Count=15},@{Switch='WeituoCombatPreset';Count=16},@{Switch='IronSpearCombatPreset';Count=17},@{Switch='DaxumiCombatPreset';Count=18},@{Switch='WeaponSupplyCombatPreset';Count=18},@{Switch='FuhuTimingCombatPreset';Count=20},@{Switch='LuohanTimingCombatPreset';Count=21},@{Switch='JiayeTimingCombatPreset';Count=23},@{Switch='WeaponInstanceCombatPreset';Count=22},@{Switch='SourceLoopCombatPreset';Count=23},@{Switch='BasicAttackCombatPreset';Count=5},@{Switch='CombinedCombatPreset';Count=26},@{Switch='EquipmentCombatPreset';Count=20},@{Switch='RemoteCombatPreset';Count=6},@{Switch='RemoteJiayeCombatPreset';Count=9})
 foreach($entry in $old){
  $a=@{Target='Client'};$a[$entry.Switch]=$true;$v=& $harness @a;$flags=@($v.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check ($flags.Count -eq $entry.Count -and $flags -notcontains '--mobile-remote-combat-fuhu-preview' -and $v.SaveFolder -cne $client.SaveFolder -and $v.ServerOnly.Count -eq 0) "old $($entry.Switch) retains capabilities and independent save"
  $a.RemoteFuhuCombatPreset=$true;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught "cannot combine $($entry.Switch)"
 }
 foreach($flag in @('MobileCombatFuhu','MobileCombatFuhuTiming','MobileRemoteCombatFuhuPreview','MobileRemoteCombatJiayePreview','MobileRemoteCombatPreview','MobileCombatSecond','MobileCombatJiayeTiming','MobileCombatLuohanTiming','MobileCombatPractice','MobileStarter261','MobileManualLevelUp','MobileCombatDensity')){
  $a=@{Target='Client';RemoteFuhuCombatPreset=$true};$a[$flag]=$false;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught "cannot disable $flag on one side"
 }
 $source=& $harness -Target Server -SourceLoopCombatPreset;Check (($source.ServerOnly -join '|') -ceq '--mobile-source-loop|true') 'old SourceLoop explicit server scheduling preserved'
 Check ($text.Contains('Caster must actually learn GS35, GS36 and GS46 at level2;') -and $text.Contains('Observer may stay level1 without learning;') -and $text.Contains('if ($RemoteFuhuCombatPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }') -and $text.Contains('if ($RemoteCombatPreset -and $SkipClientBuild) { Assert-MobileRemoteClientReuse $Root }')) 'remote instructions and direct preset reuse preflight present'
 $reuse=& $harness -Target Client -RemoteFuhuCombatPreset -SkipClientBuild
 Check (($reuse.GrowthArguments -join '|') -ceq ($client.GrowthArguments -join '|') -and $reuse.SaveFolder -ceq $client.SaveFolder) 'second client setup keeps exact capabilities and save'
 $caught=$false;try{$null=& $harness -Target Server -RemoteFuhuCombatPreset -SkipClientBuild}catch{$caught=$true};Check $caught 'server cannot skip client build'

 Write-Output "FINALPASS $checks actual preset preparation checks; no process SDK native or game started"
}finally{Remove-Item $temp -Recurse -Force}
