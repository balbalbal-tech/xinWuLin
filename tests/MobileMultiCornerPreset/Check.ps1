param([Parameter(Mandatory=$true)][string]$Root,[Parameter(Mandatory=$true)][string]$BaselineRoot)
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
function Parse([string]$Path){$tokens=$null;$errors=$null;$a=[Management.Automation.Language.Parser]::ParseFile($Path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $a}
function FunctionText($Ast,[string]$Name){$fn=$Ast.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $Name},$true);if(-not $fn){throw "missing actual function $Name"};return $fn.Extent.Text}
function PrepareHarness([string]$InputRoot,[string]$WorkRoot){
 $path=Join-Path $InputRoot 'scripts/Start-MobileRepeatedLocal.ps1';$ast=Parse $path;$text=Get-Content $path -Raw
 $outer=@($ast.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
 $setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};if($st.Extent.Text.StartsWith('if ($MobileWeaponSupply)')){break};$setup+=$st.Extent.Text}
 Check ($setup.Count -gt 0 -and $setup[-1].StartsWith('if ($MobileMultiCornerPath)')) 'actual setup includes final path save selection and stops before native/process/save'
 $null=New-Item -ItemType Directory (Join-Path $WorkRoot 'scripts') -Force
 foreach($f in Get-ChildItem (Join-Path $InputRoot 'scripts') -Filter 'Mobile*Preset.ps1'){Copy-Item $f.FullName (Join-Path $WorkRoot 'scripts')}
 Copy-Item (Join-Path $InputRoot 'scripts/Windows-BusinessCommon.ps1') (Join-Path $WorkRoot 'scripts')
 $tail='[pscustomobject]@{Target=$Target;SaveFolder=$SaveFolder;ClientLauncher=$ClientLauncher;GrowthArguments=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;Ordinary=[bool]$OrdinaryCreature;SourceOnly=@(Get-RepeatedServerOnlyArguments);LockedBuild=[bool]$LockedClientBuild;SkipBuild=[bool]$SkipClientBuild;Profile=$Profile;Marker=$MarkerProfile}'
 $harness=Join-Path $WorkRoot 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $harness -Encoding UTF8
 foreach($relative in @('runtime','server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory (Join-Path $WorkRoot $relative) -Force}
 Set-Content (Join-Path $WorkRoot 'runtime/business-launcher.local.json') '{"Maps":"old-maps.pak","Godot":"old-godot.exe","NativeLibrary":"old-native.dll","SaveDirectory":"old-save","MobileMultiCornerPath":false,"MobileRemoteCombatPreview":true,"MobileCombatDaxumi":true,"MobileWeaponInstance":true,"MobileCombatBasicAttack":true}'
 return $harness
}
$temp=Join-Path ([IO.Path]::GetTempPath()) ('multicorner-preset-'+[Guid]::NewGuid().ToString('N'))
$newRoot=Join-Path $temp 'candidate';$oldRoot=Join-Path $temp 'baseline'
try{
 $prep=@(PrepareHarness $Root $newRoot);$h=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output
 $prep=@(PrepareHarness $BaselineRoot $oldRoot);$old=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output
 $config=Join-Path $newRoot 'runtime/business-launcher.local.json';$prior=(Get-FileHash $config).Hash
 foreach($target in @('Server','Client')){
  $v=& $h -Target $target -MultiCornerCrossMapPreset
  Check (($v.GrowthArguments -join '|') -ceq '--mobile-multicorner-path|true' -and $v.SourceOnly.Count -eq 0) "$target exact path capability and no combat or source-loop"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server') -and $v.LockedBuild -and -not $v.SkipBuild) "$target actual bounded equipment channel and guarded first build"
  Check ($v.SaveFolder -ceq 'runtime/saves-mobile-multicorner-crossmap-menu-20261018-v1' -and $v.ClientLauncher -ceq 'Start-MobileTest-Client.bat') "$target final save remains new menu-specific folder and old BAT"
  Check ($v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'old-maps.pak' -and $v.Paths.NativeLibrary -ceq 'old-native.dll' -and $v.Paths.Godot -ceq 'old-godot.exe') "$target imports only three configured paths"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-two-player-equipment-crossmap-v1/portal25-8-radius2-v1') "$target existing equipment profile and marker semantics"
 }
 $v=& $h -Target Client -MultiCornerCrossMapPreset -SkipClientBuild
 Check ($v.SkipBuild -and $v.LockedBuild -and ($v.GrowthArguments -join '|') -ceq '--mobile-multicorner-path|true') 'second client reuses build without dropping accepted capability'
 $caught=$false;try{$null=& $h -Target Server -MultiCornerCrossMapPreset -SkipClientBuild}catch{$caught=$true};Check $caught 'server rejects second-client build switch'
 foreach($name in @('MobileMultiCornerPath','MobileCombatPractice','EquipmentCrossMap','BoundedPortalLifetime','MobileMap')){
  $args=@{Target='Client';MultiCornerCrossMapPreset=$true};$args[$name]=if($name -ceq 'MobileMap'){25}else{$false}
  $caught=$false;try{$null=& $h @args}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught "explicit override $name rejected even false"
 }
 $caught=$false;try{$null=& $h -Target Client -MultiCornerCrossMapPreset -PracticeStopCombatPreset}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught 'new and previous presets cannot combine'
 $a=Parse (Join-Path $Root 'scripts/Start-MobileTestMenu.ps1');$oa=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileTestMenu.ps1')
 $oldDef=FunctionText $oa 'Get-MobileTestPresetDefinitions';$newDef=((FunctionText $a 'Get-MobileTestPresetDefinitions') -split "`n"|Where-Object{$_ -notmatch "Key='MultiCornerCrossMap'"}) -join "`n"
 Check ($oldDef -ceq $newDef) 'old18 menu definitions retain exact bytes and order'
 . ([scriptblock]::Create($oldDef));$defs=@(Get-MobileTestPresetDefinitions);Check ($defs.Count -eq 18) 'exact sealed18 baseline'
 foreach($e in $defs){
  foreach($target in @('Server','Client')){
   $args=@{Target=$target};$args[$e.Switch]=$true;$v=& $h @args;$b=& $old @args
   Check (($v.GrowthArguments -join '|').Replace($newRoot,'<ROOT>') -ceq ($b.GrowthArguments -join '|').Replace($oldRoot,'<ROOT>') -and $v.SaveFolder -ceq $b.SaveFolder -and $v.ClientLauncher -ceq $b.ClientLauncher -and $v.Equipment -eq $b.Equipment -and $v.Bounded -eq $b.Bounded -and ($v.SourceOnly -join '|') -ceq ($b.SourceOnly -join '|') -and $v.Marker -ceq $b.Marker) "$target/$($e.Key) full prepared args save channel unchanged"
  }
  Check ((Get-FileHash (Join-Path $Root ('scripts/'+$e.Helper))).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot ('scripts/'+$e.Helper))).Hash) "$($e.Key) helper byte-identical"
 }
 $ast=Parse (Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1');$oldAst=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileRepeatedLocal.ps1')
 foreach($name in @('Get-RepeatedGrowthArguments','Get-RepeatedServerOnlyArguments')){Check ((FunctionText $ast $name) -ceq (FunctionText $oldAst $name)) "unchanged original function $name"}
 $client=FunctionText $ast 'Start-RepeatedClient';$oldClient=FunctionText $oldAst 'Start-RepeatedClient'
 Check ($client.Replace("    if (`$MultiCornerCrossMapPreset -and `$SkipClientBuild) { Assert-MobileRemoteClientReuse `$Root }`n",'') -ceq $oldClient) 'client launch delta only reuses original second-build guard'
 foreach($rel in @('Start-MobileTest-Server.bat','Start-MobileTest-Client.bat','scripts/Windows-BusinessCommon.ps1','scripts/MobilePythonPreflight.ps1','scripts/Test-MobileDotnetPreflight.ps1')){Check ((Get-FileHash (Join-Path $Root $rel)).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot $rel)).Hash) "unchanged $rel"}
 Check ((Get-FileHash $config).Hash -ceq $prior -and @(Get-ChildItem (Join-Path $newRoot 'runtime') -Directory).Count -eq 0) 'no old JSON writes and no save directories created'
 # Optional dedicated resource overrides remain paths-only and cannot select a save or flags.
 $dedicated=Join-Path $newRoot 'runtime/mobile-field-combat.local.json'
 Set-Content $dedicated '{"Maps":"dedicated-map.pak","NativeLibrary":"dedicated.dll","Godot":"dedicated.exe"}'
 $v=& $h -Target Client -MultiCornerCrossMapPreset
 Check ($v.Paths.Maps -ceq 'dedicated-map.pak' -and $v.Paths.NativeLibrary -ceq 'dedicated.dll' -and $v.Paths.Godot -ceq 'dedicated.exe') 'existing dedicated resource paths take precedence'
 foreach($bad in @('{"SaveDirectory":"old-save"}','{"MobileMultiCornerPath":false}','{"Maps":false}')){
  Set-Content $dedicated $bad;$before=(Get-FileHash $dedicated).Hash;$caught=$false;try{$null=& $h -Target Client -MultiCornerCrossMapPreset}catch{$caught=$true}
  Check ($caught -and (Get-FileHash $dedicated).Hash -ceq $before) "reject unsafe or invalid dedicated paths $bad"
 }
 Write-Output "FINALPASS $checks actual path-preset preparation and sealed18 equivalence; no SDK native or game process"
}finally{if(Test-Path $temp){Remove-Item $temp -Recurse -Force}}
