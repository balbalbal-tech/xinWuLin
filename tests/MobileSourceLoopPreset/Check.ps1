param([Parameter(Mandatory=$true)][string]$Root)
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
$path=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1';$tokens=$null;$errors=$null
$ast=[Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);Check ($errors.Count -eq 0) 'actual launcher parses'
$text=Get-Content $path -Raw;$outer=@($ast.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
$setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};$setup+=$st.Extent.Text;if($st.Extent.Text -match '^\$GrowthArguments\s*='){break}}
Check ($setup[-1] -match '^\$GrowthArguments\s*=') 'fixture stops before process native SDK or save'
$temp=Join-Path ([IO.Path]::GetTempPath()) ('source-loop-preset-'+[Guid]::NewGuid().ToString('N'))
$null=New-Item -ItemType Directory (Join-Path $temp 'scripts') -Force
try{
 foreach($name in @('MobileFieldCombatPreset.ps1','MobileWeituoCombatPreset.ps1','MobileIronSpearCombatPreset.ps1','MobileDaxumiCombatPreset.ps1','MobileWeaponSupplyCombatPreset.ps1','MobileFuhuTimingCombatPreset.ps1','MobileLuohanTimingCombatPreset.ps1','MobileJiayeTimingCombatPreset.ps1','MobileWeaponInstanceCombatPreset.ps1','MobileSourceLoopCombatPreset.ps1','Windows-BusinessCommon.ps1')){Copy-Item (Join-Path (Join-Path $Root 'scripts') $name) (Join-Path $temp 'scripts')}
 $tail='[pscustomobject]@{Target=$Target;SaveFolder=$SaveFolder;ClientLauncher=$ClientLauncher;GrowthArguments=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;ServerOnly=@(Get-RepeatedServerOnlyArguments)}'
 $harness=Join-Path $temp 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $harness -Encoding UTF8
 foreach($relative in @('runtime','server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory (Join-Path $temp $relative) -Force}
 $shared=Join-Path $temp 'runtime/business-launcher.local.json';$config='{"Maps":"old-maps.pak","Godot":"old-godot.exe","NativeLibrary":"old-native.dll","SaveDirectory":"old-save","MobileCombatFuhuTiming":false,"MobileCombatDaxumi":true,"MobileCombatWenshu":true}'
 Set-Content $shared $config;$hash=(Get-FileHash $shared).Hash
 $server=& $harness -Target Server -SourceLoopCombatPreset;$client=& $harness -Target Client -SourceLoopCombatPreset
 . (Join-Path $Root 'scripts/MobileWeaponSupplyCombatPreset.ps1')
 foreach($result in @($server,$client)){
  $flags=@($result.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check ($flags.Count -eq 23 -and @($flags|Select-Object -Unique).Count -eq 23) "$($result.Target) twenty-three unique capability flags"
  foreach($flag in @('--mobile-combat-practice','--mobile-combat-fuhu','--mobile-combat-fuhu-timing','--mobile-combat-luohan-timing','--mobile-combat-second','--mobile-combat-jiaye-timing','--mobile-combat-weituo','--mobile-iron-spear','--mobile-weapon-supply')){
   $i=[Array]::IndexOf($result.GrowthArguments,$flag);Check ($i -ge 0 -and $result.GrowthArguments[$i+1] -ceq 'true') "$($result.Target) actual $flag true"
  }
  Check ($flags -notcontains '--mobile-combat-daxumi' -and $flags -notcontains '--mobile-combat-wenshu') "$($result.Target) no unselected skills from shared JSON"
  Check ($result.SaveFolder -ceq 'runtime/saves-mobile-source-loop-jiaye-combat-20261017-v1' -and $result.ClientLauncher -ceq 'Start-MobileTest-Client.bat' -and $result.Equipment) "$($result.Target) independent save and stable client entry"
  Check ($result.Paths.Count -eq 3 -and $result.Paths.Maps -ceq 'old-maps.pak' -and $result.Paths.Godot -ceq 'old-godot.exe' -and $result.Paths.NativeLibrary -ceq 'old-native.dll') "$($result.Target) exactly three resource paths reused"
 }
 Check ($server.Bounded -and -not $client.Bounded) 'bounded portal server only'
 Check (($server.ServerOnly -join '|') -ceq '--mobile-source-loop|true' -and $client.ServerOnly.Count -eq 0) 'actual server-only arguments without client capability'
 Check (-not($server.GrowthArguments -contains '--mobile-source-loop') -and -not($client.GrowthArguments -contains '--mobile-source-loop')) 'source loop never enters paired capability array'
 Check ($text.Contains('$HostArguments += @(Get-RepeatedServerOnlyArguments)') -and -not $text.Contains('$ClientArguments += @(Get-RepeatedServerOnlyArguments)')) 'production process append is server only'
 $jiaye=& $harness -Target Client -JiayeTimingCombatPreset
 Check (($jiaye.GrowthArguments -join '|') -ceq ($client.GrowthArguments -join '|') -and $jiaye.SaveFolder -ceq 'runtime/saves-mobile-jiaye-timing-combat-20261017-v1' -and $jiaye.ServerOnly.Count -eq 0) 'old Jiaye exact args/save and scheduling unchanged'
 $oldServer=& $harness -Target Server -JiayeTimingCombatPreset;Check ($oldServer.ServerOnly.Count -eq 0) 'old server scheduling stays default off'

 Check ((Get-FileHash $shared).Hash -ceq $hash -and -not(Test-Path (Join-Path $temp $server.SaveFolder))) 'old JSON unchanged and no save created by preparation'
 foreach($other in @('FieldCombatPreset','WeituoCombatPreset','IronSpearCombatPreset','DaxumiCombatPreset','WeaponSupplyCombatPreset','FuhuTimingCombatPreset','LuohanTimingCombatPreset','JiayeTimingCombatPreset','WeaponInstanceCombatPreset')){
  $args=@{Target='Client';SourceLoopCombatPreset=$true};$args[$other]=$true;$caught=$false;try{$null=& $harness @args}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught "cannot combine $other"
 }
 $caught=$false;try{$null=& $harness -Target Client -SourceLoopCombatPreset -MobileCombatSecond:$false}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught 'cannot disable required Second parent on one side'
 $oldLuohan=& $harness -Target Client -LuohanTimingCombatPreset;Check (@($oldLuohan.GrowthArguments|Where-Object {$_ -like '--mobile-*'}).Count -eq 21 -and $oldLuohan.GrowthArguments -notcontains '--mobile-combat-second' -and $oldLuohan.GrowthArguments -notcontains '--mobile-combat-jiaye-timing' -and $oldLuohan.SaveFolder -ceq 'runtime/saves-mobile-luohan-timing-combat-20261017-v1') 'old Luohan21 save and capabilities unchanged'
 $oldFuhu=& $harness -Target Client -FuhuTimingCombatPreset;Check (@($oldFuhu.GrowthArguments|Where-Object {$_ -like '--mobile-*'}).Count -eq 20 -and $oldFuhu.GrowthArguments -notcontains '--mobile-combat-luohan-timing' -and $oldFuhu.SaveFolder -ceq 'runtime/saves-mobile-fuhu-timing-combat-20261017-v1') 'old Fuhu20 save and capabilities unchanged'
 $old=@(& $harness -Target Client -WeaponSupplyCombatPreset);Check (@($old[0].GrowthArguments|Where-Object {$_ -like '--mobile-*'}).Count -eq 18 -and $old[0].GrowthArguments -notcontains '--mobile-combat-fuhu' -and $old[0].SaveFolder -ceq 'runtime/saves-mobile-weapon-supply-combat-20261017-v1') 'old bow18 save and capabilities unchanged'
 Write-Output "FINALPASS $checks actual parameter/config/argument checks; no process SDK or native started"
}finally{Remove-Item $temp -Recurse -Force}
