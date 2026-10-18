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
# PrepareHarness emits PASS records; select its final returned path, not the assertion output.
$path=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1';$ast=Parse $path;$text=Get-Content $path -Raw
Check ($null -ne $ast) 'actual candidate launcher parses'
$temp=Join-Path ([IO.Path]::GetTempPath()) ('luohan-stop-preset-'+[Guid]::NewGuid().ToString('N'))
$newRoot=Join-Path $temp 'candidate';$oldRoot=Join-Path $temp 'baseline'
try{
 $prep=@(PrepareHarness $Root $newRoot);$harness=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output
 $shared=Join-Path $newRoot 'runtime/business-launcher.local.json';$prior=(Get-FileHash $shared).Hash
 $server=& $harness -Target Server -LuohanStopCombatPreset;$client=& $harness -Target Client -LuohanStopCombatPreset
 $expected='--mobile-manual-level-up|--mobile-starter-261|--mobile-combat-practice|--mobile-combat-density|--mobile-combat-luohan-timing|--mobile-combat-luohan-stop'
 foreach($result in @($server,$client)){
  $flags=@($result.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
  Check (($flags -join '|') -ceq $expected -and $flags.Count -eq 6) "$($result.Target) exact six owner35 capabilities without Remote or other advanced capabilities"
  foreach($flag in $flags){$i=[Array]::IndexOf($result.GrowthArguments,$flag);Check ($result.GrowthArguments[$i+1] -ceq 'true') "$($result.Target) $flag true"}
  Check ($result.SaveFolder -ceq 'runtime/saves-mobile-luohan-stop-20261017-v1' -and $result.ClientLauncher -ceq 'Start-MobileTest-Client.bat' -and $result.Equipment) "$($result.Target) independent save and equipment-crossmap channel"
  Check ($result.Paths.Count -eq 3 -and $result.Paths.Maps -ceq 'old-maps.pak' -and $result.Paths.NativeLibrary -ceq 'old-native.dll' -and $result.Paths.Godot -ceq 'old-godot.exe') "$($result.Target) only three resource paths reused"
  Check ($result.ServerOnly.Count -eq 0) "$($result.Target) no experimental source-loop"
  $expectedCount=if($result.Target -ceq 'Server'){18}else{12};Check ($result.GrowthArguments.Count -eq $expectedCount) "$($result.Target) exact complete argument cardinality"
 }
 Check ($server.Bounded -and -not $client.Bounded) 'bounded portal only on server'
 Check ((Get-FileHash $shared).Hash -ceq $prior -and -not(Test-Path (Join-Path $newRoot $server.SaveFolder))) 'shared JSON ignored flags remain unchanged and no game save created'
 . (Join-Path $Root 'scripts/MobileLuohanStopCombatPreset.ps1')
 foreach($target in @('Server','Client')){
  $v=Get-MobileLuohanStopCombatPreset $target
  Check ($v.Count -eq 6 -and $v.Name -ceq 'luohan-stop-test-20261017-v1' -and ($v.EnabledSwitches -join ',') -ceq 'MobileManualLevelUp,MobileStarter261,MobileCombatPractice,MobileCombatDensity,MobileCombatLuohanTiming,MobileCombatLuohanStop') "$target helper exact independent schema and six caps"
 }
 $old=@(@{Switch='FieldCombatPreset';Count=15},@{Switch='WeituoCombatPreset';Count=16},@{Switch='IronSpearCombatPreset';Count=17},@{Switch='DaxumiCombatPreset';Count=18},@{Switch='WeaponSupplyCombatPreset';Count=18},@{Switch='FuhuTimingCombatPreset';Count=20},@{Switch='LuohanTimingCombatPreset';Count=21},@{Switch='JiayeTimingCombatPreset';Count=23},@{Switch='WeaponInstanceCombatPreset';Count=22},@{Switch='SourceLoopCombatPreset';Count=23},@{Switch='BasicAttackCombatPreset';Count=5},@{Switch='CombinedCombatPreset';Count=26},@{Switch='EquipmentCombatPreset';Count=20},@{Switch='RemoteCombatPreset';Count=6},@{Switch='RemoteJiayeCombatPreset';Count=9},@{Switch='RemoteFuhuCombatPreset';Count=12})
 if($BaselineRoot){$prep=@(PrepareHarness $BaselineRoot $oldRoot);$baseline=$prep[-1];$prep[0..($prep.Count-2)]|Write-Output}
 foreach($entry in $old){
  foreach($target in @('Server','Client')){
   $a=@{Target=$target};$a[$entry.Switch]=$true;$v=& $harness @a;$flags=@($v.GrowthArguments|Where-Object {$_ -like '--mobile-*'})
   Check ($flags.Count -eq $entry.Count -and $flags -notcontains '--mobile-combat-luohan-stop' -and $v.SaveFolder -cne $client.SaveFolder) "old $target/$($entry.Switch) retains count and distinct save without owner197"
   if($BaselineRoot){
    $before=& $baseline @a
    Check (($v.GrowthArguments -join '|').Replace($newRoot,'<ROOT>') -ceq ($before.GrowthArguments -join '|').Replace($oldRoot,'<ROOT>') -and $v.SaveFolder -ceq $before.SaveFolder -and $v.ClientLauncher -ceq $before.ClientLauncher -and $v.Bounded -eq $before.Bounded -and $v.Equipment -eq $before.Equipment -and ($v.ServerOnly -join '|') -ceq ($before.ServerOnly -join '|')) "old $target/$($entry.Switch) exact baseline arguments save and channel preserved"
   }
  }
  $a=@{Target='Client';LuohanStopCombatPreset=$true};$a[$entry.Switch]=$true;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*presets cannot be combined*'};Check $caught "cannot combine $($entry.Switch)"
 }
 $fixedNames=@($ast.ParamBlock.Parameters.Name.VariablePath.UserPath|Where-Object {$_ -cnotin (@('Target','LuohanStopCombatPreset','SkipClientBuild')+@($old.Switch))})
 foreach($name in $fixedNames){
  $values=if($name -ceq 'MobileMap'){@(8,25)}else{@($false,$true)}
  foreach($value in $values){
   $a=@{Target='Client';LuohanStopCombatPreset=$true};$a[$name]=$value;$caught=$false;try{$null=& $harness @a}catch{$caught=$_.Exception.Message -like '*fixed paired capabilities*'};Check $caught "fixed preset rejects explicit $name=$value"
  }
 }
 # Existing generic reuse remains available; no second-client prompt is added for17.
 $reuse=& $harness -Target Client -LuohanStopCombatPreset -SkipClientBuild
 Check (($reuse.GrowthArguments -join '|') -ceq ($client.GrowthArguments -join '|') -and $reuse.SaveFolder -ceq $client.SaveFolder) 'optional generic client reuse changes no capabilities or save'
 $caught=$false;try{$null=& $harness -Target Server -LuohanStopCombatPreset -SkipClientBuild}catch{$caught=$true};Check $caught 'server rejects SkipClientBuild before launch'
 $dedicated=Join-Path $newRoot 'runtime/mobile-field-combat.local.json'
 foreach($bad in @('{"SaveDirectory":"old-save"}','{"MobileCombatLuohanStop":false}','{"MobileRemoteCombatPreview":true}')){
  Set-Content $dedicated $bad;$before=(Get-FileHash $dedicated).Hash;$caught=$false;try{$null=& $harness -Target Client -LuohanStopCombatPreset}catch{$caught=$_.Exception.Message -like '*Only Maps, NativeLibrary and Godot are allowed*'};Check ($caught -and (Get-FileHash $dedicated).Hash -ceq $before) "dedicated config rejects fixed setting $bad without mutation"
 }
 Set-Content $dedicated '{"Maps":"new-maps.pak"}';$v=& $harness -Target Client -LuohanStopCombatPreset
 Check ($v.Paths.Maps -ceq 'new-maps.pak' -and $v.Paths.Godot -ceq 'old-godot.exe' -and $v.Paths.NativeLibrary -ceq 'old-native.dll' -and $v.SaveFolder -ceq $client.SaveFolder -and ($v.GrowthArguments -join '|') -ceq ($client.GrowthArguments -join '|')) 'dedicated resource-only override retains exact save and six capabilities'
 $menu=Parse (Join-Path $Root 'scripts/Start-MobileTestMenu.ps1')
 if($BaselineRoot){
  $oldMenu=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileTestMenu.ps1')
  $oldDefinitions=FunctionText $oldMenu 'Get-MobileTestPresetDefinitions'
  $newDefinitions=((FunctionText $menu 'Get-MobileTestPresetDefinitions') -split "`n"|Where-Object {$_ -notmatch "Key='LuohanStop'"}) -join "`n"
  Check ($newDefinitions -ceq $oldDefinitions) 'all sixteen original menu entries byte-for-byte preserved in original order'
  foreach($name in @('Get-MobileTestPresets','Read-MobileTestServerSelection','Save-MobileTestServerSelection','Resolve-MobileTestChoice','Resolve-MobileRemoteClientBuildChoice','Invoke-MobileTestPreset')){
   Check ((FunctionText $menu $name) -ceq (FunctionText $oldMenu $name)) "unchanged actual menu function $name"
  }
  $oldLauncher=Parse (Join-Path $BaselineRoot 'scripts/Start-MobileRepeatedLocal.ps1')
  foreach($name in @('Get-RepeatedGrowthArguments','Get-RepeatedServerOnlyArguments','Start-RepeatedClient')){
   Check ((FunctionText $ast $name) -ceq (FunctionText $oldLauncher $name)) "unchanged actual launcher function $name"
  }
  $helpers=@(Get-ChildItem (Join-Path $BaselineRoot 'scripts') -Filter 'Mobile*Preset.ps1');Check ($helpers.Count -eq 16) 'baseline has exactly sixteen original helpers'
  foreach($f in $helpers){Check ((Get-FileHash $f.FullName).Hash -ceq (Get-FileHash (Join-Path (Join-Path $Root 'scripts') $f.Name)).Hash) "old helper bytes unchanged $($f.Name)"}
  foreach($rel in @('Start-MobileTest-Server.bat','Start-MobileTest-Client.bat','scripts/Start-BusinessLocal.ps1')){Check ((Get-FileHash (Join-Path $Root $rel)).Hash -ceq (Get-FileHash (Join-Path $BaselineRoot $rel)).Hash) "unchanged bytes $rel"}
 }
 Check ((Get-FileHash $shared).Hash -ceq $prior -and @(Get-ChildItem (Join-Path $newRoot 'runtime') -Directory).Count -eq 0) 'all checks leave shared JSON and game saves untouched'
 Write-Output "SOURCE_SHA256 $((Get-FileHash -Algorithm SHA256 $path).Hash.ToLowerInvariant()) scripts/Start-MobileRepeatedLocal.ps1"
 Write-Output "HELPER_SHA256 $((Get-FileHash -Algorithm SHA256 (Join-Path $Root 'scripts/MobileLuohanStopCombatPreset.ps1')).Hash.ToLowerInvariant()) scripts/MobileLuohanStopCombatPreset.ps1"
 Write-Output "FINALPASS $checks actual preset preparation and baseline checks; no process SDK native or game started"
}finally{if(Test-Path $temp){Remove-Item $temp -Recurse -Force}}
