param([Parameter(Mandatory=$true)][string]$Root)
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$name){if(-not $ok){throw $name};$script:checks++;Write-Output "PASS $name"}
function Parse([string]$Path){$tokens=$null;$errors=$null;$a=[Management.Automation.Language.Parser]::ParseFile($Path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $a}
$temp=Join-Path ([IO.Path]::GetTempPath()) ('tumo-ui-params-'+[Guid]::NewGuid().ToString('N'))
try {
 $path=Join-Path $Root 'scripts/Start-MobileRepeatedLocal.ps1';$a=Parse $path;$text=Get-Content $path -Raw
 $outer=@($a.EndBlock.Statements|Where-Object {$_ -is [Management.Automation.Language.TryStatementAst]})[-1]
 $setup=@();foreach($st in $outer.Body.Statements){if($st.Extent.Text -eq 'Require-WindowsBusiness'){continue};if($st.Extent.Text.StartsWith('if ($MobileWeaponSupply)')){break};$setup+=$st.Extent.Text}
 Check ($setup.Count -gt 0 -and $setup[-1].StartsWith('if ($MobileMultiCornerPath)')) 'actual finite configuration boundary before processes or save writes'
 $null=New-Item -ItemType Directory (Join-Path $temp 'scripts') -Force
 $null=New-Item -ItemType Directory (Join-Path $temp 'runtime') -Force
 foreach($name in @('MobileFieldCombatPreset.ps1','Windows-BusinessCommon.ps1')){Copy-Item (Join-Path $Root ('scripts/'+$name)) (Join-Path $temp 'scripts')}
 $tail='[pscustomobject]@{Target=$Target;Save=$SaveFolder;Args=@($GrowthArguments);Paths=$Config;Bounded=[bool]$BoundedPortalLifetime;Equipment=[bool]$EquipmentCrossMap;Ordinary=[bool]$OrdinaryCreature;Profile=$Profile;Marker=$MarkerProfile;SourceOnly=@(Get-RepeatedServerOnlyArguments)}'
 $h=Join-Path $temp 'scripts/Harness.ps1';($text.Substring(0,$outer.Extent.StartOffset)+($setup -join "`n")+"`n"+$tail)|Set-Content $h -Encoding UTF8
 $configFile=Join-Path $temp 'runtime/business-launcher.local.json'
 Set-Content $configFile '{"Maps":"saved-map.pak","NativeLibrary":"saved-native.dll","Godot":"saved-godot.exe","SaveDirectory":"old-world","MobileCombatPractice":true,"MobileWeaponSupply":true,"TumoDemo":false}'
 $prior=(Get-FileHash $configFile).Hash
 foreach($target in @('Server','Client')) {
  $v=& $h -Target $target -TumoDemo
  Check (($v.Args -join '|') -ceq '--mobile-multicorner-path|true|--mobile-tumo-demo|true' -and $v.SourceOnly.Count -eq 0) "$target exact two optional flags with no normal combat"
  Check ($v.Equipment -and $v.Ordinary -and $v.Bounded -eq ($target -ceq 'Server')) "$target fixed required channel and bounded server"
  Check ($v.Profile -ceq 'new-mobile-two-player-equipment-crossmap-v1' -and $v.Marker -ceq 'new-mobile-tumo-demo-25-8-v1') "$target existing transport profile distinct demo save identity"
  Check ($v.Save -ceq 'runtime/saves-mobile-tumo-demo-20261018-v1' -and $v.Paths.Count -eq 3 -and $v.Paths.Maps -ceq 'saved-map.pak') "$target exact fresh folder paths-only reuse"
 }
 foreach($key in @('MobileCombatPractice','FemaleMap25','MobileMultiCornerPath','EquipmentCrossMap','SkipClientBuild')) {
  $params=@{Target='Client';TumoDemo=$true};$params[$key]=$false
  $caught=$false;try{$null=& $h @params}catch{$caught=$_.Exception.Message -like '*fixed capabilities*'}
  Check $caught "reject explicit override $key including false"
 }
 Check ((Get-FileHash $configFile).Hash -ceq $prior -and @(Get-ChildItem (Join-Path $temp 'runtime') -Directory).Count -eq 0) 'existing JSON and all saves untouched'
 Set-Content $configFile '{}'
 $v=& $h -Target Client
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'no-switch default unchanged'
 $v=& $h -Target Client -TumoDemo:$false
 Check ($v.Args.Count -eq 0 -and $v.Save -ceq 'runtime/saves-mobile-repeated-v1') 'explicit false default unchanged'
 $legacy=Parse (Join-Path $Root 'scripts/Start-BusinessLocal.ps1')
 $fn=$legacy.Find({param($n)$n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -ceq 'Import-LocalConfig'},$true)
 . ([scriptblock]::Create($fn.Extent.Text));$ConfigPath=$configFile;$Config=@{}
 Set-Content $configFile '{"TumoDemo":true}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*isolated fresh mobile profile*'}
 Check $caught 'ordinary launcher explicitly rejects demo enablement'
 Set-Content $configFile '{"TumoDemo":"false"}';$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message -like '*JSON boolean*'}
 Check $caught 'ordinary JSON false string not accepted'
 Write-Output "FINALPASS $checks Tumo actual preparation checks; no SDK native game or save"
} finally { if(Test-Path $temp){Remove-Item $temp -Recurse -Force} }
