param([Parameter(Mandatory=$true)][string]$Root,[string]$BaselineRoot='')
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
function Parse([string]$Path){$tokens=$null;$errors=$null;$a=[Management.Automation.Language.Parser]::ParseFile($Path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $a}
function FunctionText($Ast,[string]$Name){$fn=$Ast.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $Name},$true);if(-not $fn){throw "missing actual function $Name"};return $fn.Extent.Text}
function PrepareHarness([string]$InputRoot,[string]$WorkRoot){
 $path=Join-Path $InputRoot 'scripts/Start-MobileRepeatedLocal.ps1';$ast=Parse $path;$text=Get-Content $path -Raw
 $outer=@($ast.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
 $setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};$setup+=$st.Extent.Text;if($st.Extent.Text -match '^\$GrowthArguments\s*='){break}}
 Check ($setup.Count -gt 0 -and $setup[-1] -match '^\$GrowthArguments\s*=') 'actual production setup stops before process SDK native or save'
 $null=New-Item -ItemType Directory (Join-Path $WorkRoot 'scripts') -Force
 foreach($f in Get-ChildItem (Join-Path $InputRoot 'scripts') -Filter 'Mobile*Preset.ps1'){Copy-Item $f.FullName (Join-Path $WorkRoot 'scripts')}
 Copy-Item (Join-Path $InputRoot 'scripts/Windows-BusinessCommon.ps1') (Join-Path $WorkRoot 'scripts')
 $tail='[pscustomobject]@{Target=$Target;SaveFolder=$SaveFolder;ClientLauncher=$ClientLauncher;GrowthArguments=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;ServerOnly=@(Get-RepeatedServerOnlyArguments)}'
 $harness=Join-Path $WorkRoot 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $harness -Encoding UTF8
 foreach($relative in @('runtime','server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory (Join-Path $WorkRoot $relative) -Force}
 Set-Content (Join-Path $WorkRoot 'runtime/business-launcher.local.json') '{"Maps":"old-maps.pak","Godot":"old-godot.exe","NativeLibrary":"old-native.dll","SaveDirectory":"old-save","MobileCombatLuohanStop":false,"MobileRemoteCombatPreview":true,"MobileRemoteCombatJiayePreview":true,"MobileRemoteCombatFuhuPreview":true,"MobileCombatDaxumi":true,"MobileWeaponInstance":true,"MobileCombatFuhu":true,"MobileCombatWeituo":true,"MobileCombatBasicAttack":true}'
 return $harness
}
$temp=Join-Path ([IO.Path]::GetTempPath()) ('practice-stop-'+[Guid]::NewGuid().ToString('N'))
$newRoot=Join-Path $temp 'candidate';$oldRoot=Join-Path $temp 'baseline'
try{
 $prep=@(PrepareHarness $Root $newRoot);$h=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output
 $prep=@(PrepareHarness $BaselineRoot $oldRoot);$old=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output
 $prior=(Get-FileHash (Join-Path $newRoot 'runtime/business-launcher.local.json')).Hash
 $expected='--mobile-manual-level-up|--mobile-starter-261|--mobile-combat-practice|--mobile-combat-density|--mobile-combat-second|--mobile-combat-fuhu|--mobile-combat-fuhu-timing|--mobile-combat-luohan-timing|--mobile-combat-luohan-stop|--mobile-combat-jiaye-stop|--mobile-combat-fuhu-stop|--mobile-combat-jiaye-timing'
 foreach($target in @('Server','Client')){
  $v=& $h -Target $target -PracticeStopCombatPreset
  $flags=@($v.GrowthArguments|Where-Object{$_ -like '--mobile-*'})
  Check (($flags -join '|') -ceq $expected -and $flags.Count -eq 12) "$target exact twelve dependencies"
  foreach($flag in $flags){$i=[Array]::IndexOf($v.GrowthArguments,$flag);Check ($v.GrowthArguments[$i+1] -ceq 'true') "$target $flag=true"}
  $n=if($target -ceq 'Server'){30}else{24};Check ($v.GrowthArguments.Count -eq $n -and $v.ServerOnly.Count -eq 0) "$target exact complete args and no source-loop"
  Check ($v.Equipment -and $v.Bounded -eq ($target -ceq 'Server') -and $v.SaveFolder -ceq 'runtime/saves-mobile-practice-stop-20261017-v1') "$target bounded original channel and isolated save"
  Check ($v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'old-maps.pak' -and $v.Paths.NativeLibrary -ceq 'old-native.dll' -and $v.Paths.Godot -ceq 'old-godot.exe') "$target reuses only exact three paths"
 }
 $a=Parse (Join-Path $Root 'scripts/Start-MobileTestMenu.ps1');$oa=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileTestMenu.ps1')
 $oldDef=FunctionText $oa 'Get-MobileTestPresetDefinitions';$newDef=((FunctionText $a 'Get-MobileTestPresetDefinitions') -split "`n"|Where-Object{$_ -notmatch "Key='PracticeStop'"}) -join "`n"
 Check ($oldDef -ceq $newDef) 'old17 definitions in unchanged order and bytes'
 . ([scriptblock]::Create($oldDef));$defs=@(Get-MobileTestPresetDefinitions);Check ($defs.Count -eq 17) 'exact sealed17 baseline'
 foreach($e in $defs){
  foreach($target in @('Server','Client')){
   $args=@{Target=$target};$args[$e.Switch]=$true;$v=& $h @args;$b=& $old @args
   Check (($v.GrowthArguments -join '|').Replace($newRoot,'<ROOT>') -ceq ($b.GrowthArguments -join '|').Replace($oldRoot,'<ROOT>') -and $v.SaveFolder -ceq $b.SaveFolder -and $v.ClientLauncher -ceq $b.ClientLauncher -and $v.Equipment -eq $b.Equipment -and $v.Bounded -eq $b.Bounded -and ($v.ServerOnly -join '|') -ceq ($b.ServerOnly -join '|')) "$target/$($e.Key) actual full prepared args save channel unchanged"
  }
  Check ((Get-FileHash (Join-Path $Root ('scripts/'+$e.Helper))).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot ('scripts/'+$e.Helper))).Hash) "$($e.Key) helper byte-identical"
 }
 foreach($name in @('MobileCombatJiayeStop','MobileCombatFuhuStop','MobileCombatLuohanStop','MobileRemoteCombatPreview','EquipmentCrossMap')){
  $args=@{Target='Client';PracticeStopCombatPreset=$true};$args[$name]=$false;$caught=$false;try{$null=& $h @args}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught "explicit override $name rejected"
 }
 $caught=$false;try{$null=& $h -Target Client -PracticeStopCombatPreset -LuohanStopCombatPreset}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught 'new and old17 mutually exclusive'
 $ast=Parse (Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1');$oldAst=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileRepeatedLocal.ps1')
 foreach($name in @('Get-RepeatedGrowthArguments','Get-RepeatedServerOnlyArguments','Start-RepeatedClient')){Check ((FunctionText $ast $name) -ceq (FunctionText $oldAst $name)) "unchanged original function $name"}
 foreach($rel in @('Start-MobileTest-Server.bat','Start-MobileTest-Client.bat','scripts/Windows-BusinessCommon.ps1','scripts/MobilePythonPreflight.ps1')){Check ((Get-FileHash (Join-Path $Root $rel)).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot $rel)).Hash) "unchanged $rel"}
 Check ((Get-FileHash (Join-Path $newRoot 'runtime/business-launcher.local.json')).Hash -ceq $prior -and @(Get-ChildItem (Join-Path $newRoot 'runtime') -Directory).Count -eq 0) 'no game save or shared config writes'
 Write-Output "FINALPASS $checks actual preparation and sealed17 equivalence; no SDK native or game process"
}finally{if(Test-Path $temp){Remove-Item $temp -Recurse -Force}}
