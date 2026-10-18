param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop'; $checks=0
function Check([bool]$ok,[string]$label){if(-not $ok){throw $label};$script:checks++;Write-Output "PASS $label"}
function Parse([string]$path){$tokens=$null;$errors=$null;$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $ast}
$mobilePath=Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1';$ordinaryPath=Join-Path $SourceRoot 'scripts/Start-BusinessLocal.ps1'
$mobile=Parse $mobilePath;$ordinary=Parse $ordinaryPath
foreach($spec in @(@($mobile,'Get-RepeatedGrowthArguments'),@($ordinary,'Import-LocalConfig'),@($ordinary,'Save-LocalConfig'))){$name=$spec[1];$fn=$spec[0].Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true);if(-not $fn){throw "missing actual function $name"};. ([scriptblock]::Create($fn.Extent.Text))}
function Require-BusinessPath([string]$Value,[string]$Kind='Leaf'){if(-not(Test-Path -LiteralPath $Value -PathType $Kind)){throw "required path missing: $Value"};return (Resolve-Path -LiteralPath $Value).Path}
$read=$mobile.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)|Where-Object {$_.Extent.Text.Contains('Test-Path -LiteralPath $ConfigPath') -and $_.Extent.Text.Contains('Set-Variable -Name $key')}|Select-Object -First 1
Check ($null -ne $read) 'actual strict JSON reader found'
$work=Join-Path ([IO.Path]::GetTempPath()) ('practice-stop-launcher-'+[Guid]::NewGuid().ToString('N'));$null=New-Item -ItemType Directory $work
$Root=$work;$ConfigPath=Join-Path $work 'config.json';Set-Content $ConfigPath '{}'
try {
 foreach($p in $mobile.ParamBlock.Parameters){$name=$p.Name.VariablePath.UserPath;if($name.StartsWith('Mobile') -and $name -ne 'MobileMap'){Set-Variable $name $false}}
 $Target='Client';$EquipmentCrossMap=$false;$BoundedPortalLifetime=$false;$FieldCombatPreset=$false
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'default false emits no feature flags'
 foreach($name in @('Jiaye','Fuhu')){
  $key='MobileCombat'+$name+'Stop';$timing='MobileCombat'+$name+'Timing';$flag='--mobile-combat-'+$name.ToLowerInvariant()+'-stop'
  Set-Variable $key $true
  $caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message -eq "$key requires MobileCombatPractice=true and $timing=true."};Check $caught "$name requires practice"
  $MobileCombatPractice=$true;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message -eq "$key requires MobileCombatPractice=true and $timing=true."};Check $caught "$name requires own timing"
  Set-Variable $timing $true;if($name -eq 'Jiaye'){$MobileCombatSecond=$true}else{$MobileCombatFuhu=$true}
  $MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true
  $actual=@(Get-RepeatedGrowthArguments)
  Check (($actual|Where-Object {$_ -eq $flag}).Count -eq 1 -and -not($actual -contains '--mobile-combat-luohan-stop') -and -not($actual -contains '--mobile-remote-combat-preview')) "$name exact client flag independent of LuohanStop/Remote"
  Set-Variable $key $false;Set-Variable $timing $false;$MobileCombatSecond=$false;$MobileCombatFuhu=$false;$MobileCombatPractice=$false
  foreach($bad in @('"false"','1','null','[]','{}')){
   $saved=('{"'+$key+'":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "mobile $name rejects $bad"
   Set-Content $ConfigPath ('{"'+$key+'":'+$bad+'}');$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "ordinary $name rejects $bad"
  }
  foreach($enabled in @($false,$true)){
   $saved=('{"'+$key+'":'+$enabled.ToString().ToLowerInvariant()+'}')|ConvertFrom-Json;Invoke-Expression $read.Extent.Text
   Check ((Get-Variable $key -ValueOnly) -is [bool] -and (Get-Variable $key -ValueOnly) -eq $enabled) "$name strict mobile bool $enabled"
   @{Maps='maps.pak';$key=$enabled;MobileCombatLuohanStop=$false}|ConvertTo-Json|Set-Content $ConfigPath;$Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
   Check ($saved.$key -is [bool] -and $saved.$key -eq $enabled -and $saved.MobileCombatLuohanStop -ceq $false) "$name ordinary import roundtrip $enabled"
  }
  Set-Variable $key $false
 }
 $MobileCombatPractice=$true;$MobileCombatSecond=$true;$MobileCombatFuhu=$true;$MobileCombatJiayeTiming=$true;$MobileCombatFuhuTiming=$true;$MobileCombatJiayeStop=$true;$MobileCombatFuhuStop=$true
 foreach($relative in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory -Path (Join-Path $Root $relative) -Force}
 $Target='Server';$BoundedPortalLifetime=$true;$actual=@(Get-RepeatedGrowthArguments)
 foreach($flag in @('--mobile-combat-jiaye-stop','--mobile-combat-fuhu-stop')){Check (($actual|Where-Object {$_ -eq $flag}).Count -eq 1) "server emits $flag once"}
 Check (-not($actual -contains '--mobile-combat-luohan-stop') -and -not($actual -contains '--mobile-remote-combat-preview')) 'both server caps independent of other stop/remote'
 Check ($mobile.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $mobile.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'both processes consume validated flags'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-jiaye-stop') -and -not $ordinary.Extent.Text.Contains('--mobile-combat-fuhu-stop')) 'ordinary persistence does not activate caps'
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $mobilePath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-MobileRepeatedLocal.ps1')
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $ordinaryPath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-BusinessLocal.ps1')
 Write-Output "FINALPASS $checks practice stop launcher checks; no game or SDK"
} finally {Remove-Item -LiteralPath $work -Recurse -Force}
