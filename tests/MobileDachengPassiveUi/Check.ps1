param([Parameter(Mandatory=$true)][string]$Root,[string]$Overlay="")
function InputFile([string]$relative){if($Overlay){$candidate=Join-Path $Overlay $relative;if(Test-Path -LiteralPath $candidate){return $candidate}};return (Join-Path $Root $relative)}
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
function Parse([string]$Path){$tokens=$null;$errors=$null;$a=[Management.Automation.Language.Parser]::ParseFile($Path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $a}
$temp=Join-Path ([IO.Path]::GetTempPath()) ('blade-root-ui-params-'+[Guid]::NewGuid().ToString('N'))
try {
 $path=InputFile 'scripts/Start-MobileRepeatedLocal.ps1';$a=Parse $path;$text=Get-Content $path -Raw
 $outer=@($a.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
 $setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};if($st.Extent.Text.StartsWith('if ($MobileWeaponSupply)')){break};$setup+=$st.Extent.Text}
 Check ($setup.Count -gt 0 -and $setup[-1].StartsWith('if ($MobileMultiCornerPath)')) 'actual finite configuration boundary before processes or save writes'
 $null=New-Item -ItemType Directory (Join-Path $temp 'scripts') -Force
 $null=New-Item -ItemType Directory (Join-Path $temp 'runtime') -Force
 foreach($name in @('MobileFieldCombatPreset.ps1','Windows-BusinessCommon.ps1')){Copy-Item (Join-Path $Root ('scripts/'+$name)) (Join-Path $temp 'scripts')}
 $tail='[pscustomobject]@{Target=$Target;Save=$SaveFolder;Args=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;Ordinary=[bool]$OrdinaryCreature;Profile=$Profile;Marker=$MarkerProfile;SourceOnly=@(Get-RepeatedServerOnlyArguments);Skip=[bool]$SkipClientBuild;Locked=[bool]$LockedClientBuild}'
 $h=Join-Path $temp 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $h -Encoding UTF8
 $configFile=Join-Path $temp 'runtime/business-launcher.local.json'
 Set-Content $configFile '{"Maps":"saved-map.pak","NativeLibrary":"saved-native.dll","Godot":"saved-godot.exe","SaveDirectory":"old-world","MobileCombatPractice":true,"MobileWeaponSupply":true,"BladeActionDemo":false}'
 $prior=(Get-FileHash $configFile).Hash
 foreach($target in @('Server','Client')) {
  $v=& $h -Target $target -BladeActionDemo
  Check (($v.Args -join '|') -ceq '--mobile-multicorner-path|true|--mobile-blade-action-demo|true' -and $v.SourceOnly.Count -eq 0) "$target exact two optional flags with no normal combat"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server')) "$target fixed required channel and bounded server"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-blade-action-demo-25-8-v2') "$target existing transport profile distinct demo save identity"
  Check ($v.Save -ceq 'runtime/saves-mobile-blade-action-demo-20261018-v2' -and $v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'saved-map.pak') "$target exact fresh folder paths-only reuse"
 }
 foreach($target in @('Server','Client')) {
  $v=& $h -Target $target -BladeRootCombat
  Check (($v.Args -join '|') -ceq '--mobile-multicorner-path|true|--mobile-blade-root-combat|true' -and $v.SourceOnly.Count -eq 0) "$target exact root-combat optional flags"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server')) "$target root-combat transport parents"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-blade-root-combat-25-8-v1') "$target root-combat distinct marker"
  Check ($v.Save -ceq 'runtime/saves-mobile-blade-root-combat-20261018-v1-catalog18' -and $v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'saved-map.pak') "$target root-combat fresh save resources-only"
 }
 foreach($target in @('Server','Client')) {
  $v=& $h -Target $target -BladeRootField
  Check (($v.Args -join '|') -ceq '--mobile-multicorner-path|true|--mobile-blade-root-field|true' -and $v.SourceOnly.Count -eq 0) "$target exact field optional flags"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server')) "$target field transport parents"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-blade-root-field-25-8-v1') "$target field distinct marker"
  Check ($v.Save -ceq 'runtime/saves-mobile-blade-root-field-20261018-v1-catalog18' -and $v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'saved-map.pak') "$target field fresh save resource-only"
 }
 foreach($target in @('Server','Client')) {
  $v=& $h -Target $target -BladeRootEndurance
  Check (($v.Args -join '|') -ceq '--mobile-multicorner-path|true|--mobile-blade-root-endurance|true' -and $v.SourceOnly.Count -eq 0) "$target exact endurance optional flags"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server')) "$target endurance transport parents"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-blade-root-endurance-25-8-v1') "$target endurance distinct marker"
  Check ($v.Save -ceq 'runtime/saves-mobile-blade-root-endurance-20261018-v1-catalog18' -and $v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'saved-map.pak') "$target endurance fresh save paths-only"
 }
 foreach($mode in @('BladeRootCombat','BladeRootField','BladeRootEndurance')) {
  $first=@{Target='Client'};$first[$mode]=$true;$normal=& $h @first
  foreach($reuse in @($true,$false)) {
   $second=@{Target='Client';SkipClientBuild=$reuse};$second[$mode]=$true;$reused=& $h @second
   Check ($normal.Locked -and $reused.Locked -and $reused.Skip -eq $reuse -and $normal.Save -ceq $reused.Save -and $normal.Marker -ceq $reused.Marker -and $normal.Profile -ceq $reused.Profile -and ($normal.Args -join '|') -ceq ($reused.Args -join '|') -and ($reused.Args -notcontains '--mobile-two-player-v1')) "$mode client reuse keeps exact profile flags save and existing receipt lock ($reuse)"
   $serverReuse=@{Target='Server';SkipClientBuild=$reuse};$serverReuse[$mode]=$true
   $caught=$false;try{$null=& $h @serverReuse}catch{$caught=$_.Exception.Message -like '*only Client may use SkipClientBuild*'}
   Check $caught "$mode server rejects explicit SkipClientBuild ($reuse)"
  }
 }
 foreach($key in @('BladeActionDemo','BladeRootCombat','BladeRootField','MobileCombatPractice','FemaleMap25','MobileMultiCornerPath','EquipmentCrossMap','MobileMap')) {
  $params=@{Target='Client';BladeRootEndurance=$true};$params[$key]=if($key -eq 'MobileMap'){25}else{$false}
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "endurance rejects explicit override $key"
 }
 foreach($other in @('BladeActionDemo','BladeRootCombat','BladeRootField')) {
  $params=@{Target='Client';BladeRootEndurance=$true};$params[$other]=$true
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "endurance rejects enabled $other"
  $params=@{Target='Client';BladeRootEndurance=$false};$params[$other]=$true
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "$other rejects explicit endurance false override"
 }
 foreach($key in @('BladeActionDemo','BladeRootCombat','MobileCombatPractice','FemaleMap25','MobileMultiCornerPath','EquipmentCrossMap')) {
  $params=@{Target='Client';BladeRootField=$true};$params[$key]=$false
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "field rejects explicit override $key"
 }
 foreach($other in @('BladeActionDemo','BladeRootCombat')) {
  $params=@{Target='Client';BladeRootField=$true};$params[$other]=$true
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "field rejects enabled $other"
 }
 foreach($key in @('BladeActionDemo','MobileCombatPractice','FemaleMap25','MobileMultiCornerPath','EquipmentCrossMap')) {
  $params=@{Target='Client';BladeRootCombat=$true};$params[$key]=$false
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "root combat rejects explicit override $key"
 }
 $caught=$false;try{$null=& $h -Target Client -BladeRootCombat -BladeActionDemo}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
 Check $caught 'two blade modes mutually exclusive'
 foreach($key in @('MobileCombatPractice','FemaleMap25','MobileMultiCornerPath','EquipmentCrossMap','SkipClientBuild')) {
  $params=@{Target='Client';BladeActionDemo=$true};$params[$key]=$false
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "reject explicit override $key including false"
 }
 foreach($target in @('Server','Client')) {
  foreach($enabled in @($true,$false)) {
   $caught=$false;try{$null=& $h -Target $target -TumoDemo:$enabled}catch{$caught=$_.Exception.Message -like '*BladeActionDemo v2*'}
   Check $caught "$target legacy Tumo switch rejects with explicit fresh-v2 explanation ($enabled)"
  }
 }
 Check ((Get-FileHash $configFile).Hash -ceq $prior -and @(Get-ChildItem (Join-Path $temp 'runtime') -Directory).Count -eq 0) 'existing JSON and all saves untouched'
 Set-Content $configFile '{}'
 $v=& $h -Target Client
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'no-switch default unchanged'
 $v=& $h -Target Client -BladeActionDemo:$false
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'explicit false default unchanged'
 $v=& $h -Target Client -BladeRootCombat:$false
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'root explicit false keeps default'
 $v=& $h -Target Client -BladeRootField:$false
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'field explicit false keeps default'
 $v=& $h -Target Client -BladeRootEndurance:$false
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'endurance explicit false keeps default'
 $legacy=Parse (InputFile 'scripts/Start-BusinessLocal.ps1')
 $fn=$legacy.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq 'Import-LocalConfig'},$true)
 . ([scriptblock]::Create($fn.Extent.Text));$ConfigPath=$configFile;$Config=@{}
 Set-Content $configFile '{"BladeRootEndurance":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*test menu25*'}
 Check $caught 'ordinary launcher redirects endurance to isolated25'
 Set-Content $configFile '{"BladeRootEndurance":"false"}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*JSON boolean*'}
 Check $caught 'endurance JSON string rejected'
 Set-Content $configFile '{"BladeRootField":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*test menu24*'}
 Check $caught 'ordinary launcher redirects field to isolated24'
 Set-Content $configFile '{"BladeRootField":"false"}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*JSON boolean*'}
 Check $caught 'field JSON string rejected'
 Set-Content $configFile '{"BladeRootCombat":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*test menu23*'}
 Check $caught 'ordinary launcher redirects root combat to isolated23'
 Set-Content $configFile '{"BladeRootCombat":"false"}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*JSON boolean*'}
 Check $caught 'root JSON string rejected'
 Set-Content $configFile '{"BladeActionDemo":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*isolated fresh mobile profile*'}
 Check $caught 'ordinary launcher explicitly rejects demo enablement'
 Set-Content $configFile '{"BladeActionDemo":"false"}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*JSON boolean*'}
 Check $caught 'ordinary JSON false string not accepted'
 Set-Content $configFile '{"TumoDemo":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*旧TumoDemo v1*'}
 Check $caught 'ordinary legacy JSON provides replacement explanation'
 Check ($text.Contains('Complete-MobileClientBuildGeneration $Root $ClientBuildLease $ClientBuildGeneration') -and $text.Contains('Assert-MobileClientBuildReceipt $Root $ClientBuildLease') -and $text.Contains('$LockedClientBuild = $TwoPlayer -or')) 'sealed success-receipt and TwoPlayer build lock retained'
 $baseAst=Parse (Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1')
 foreach($name in @('Start-RepeatedClient','Get-RepeatedServerOnlyArguments','Get-RepeatedPathArguments','Get-RepeatedGrowthArguments')) {
  $currentFunction=$a.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $name},$true)
  $baseFunction=$baseAst.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq $name},$true)
  Check ($null -ne $currentFunction -and $currentFunction.Extent.Text -ceq $baseFunction.Extent.Text) "actual unchanged transport build and receipt function $name"
 }
 Write-Output "FINALPASS $checks catalog18 thirteen-root launch paths plus unchanged two-action Demo actual preparation checks; no SDK native game or save"
} finally { if(Test-Path $temp){Remove-Item $temp -Recurse -Force} }
