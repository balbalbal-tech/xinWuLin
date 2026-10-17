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
$work=Join-Path ([IO.Path]::GetTempPath()) ('jiaye-timing-launcher-'+[Guid]::NewGuid().ToString('N'));$null=New-Item -ItemType Directory $work
$Root=$work;$ConfigPath=Join-Path $work 'config.json';Set-Content $ConfigPath '{}'
try {
 foreach($p in $mobile.ParamBlock.Parameters){$name=$p.Name.VariablePath.UserPath;if($name.StartsWith('Mobile') -and $name -ne 'MobileMap'){Set-Variable $name $false}}
 $Target='Client';$EquipmentCrossMap=$false;$BoundedPortalLifetime=$false;$FieldCombatPreset=$false
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'default false emits no feature flags'
 $MobileCombatJiayeTiming=$true;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message -eq 'MobileCombatJiayeTiming requires MobileCombatPractice=true and MobileCombatSecond=true.'};Check $caught 'JiayeTiming requires practice before resource paths'
 $MobileCombatPractice=$true;$caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message -eq 'MobileCombatJiayeTiming requires MobileCombatPractice=true and MobileCombatSecond=true.'};Check $caught 'JiayeTiming requires second even with practice'
 $MobileCombatSecond=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true
 $actual=@(Get-RepeatedGrowthArguments)
 Check (($actual -join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-second|true|--mobile-combat-jiaye-timing|true') 'Client exact JiayeTiming and Second flags without LuohanTiming or Fuhu dependency'
 foreach($relative in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory -Path (Join-Path $Root $relative) -Force}
 $Target='Server';$BoundedPortalLifetime=$true;$actual=@(Get-RepeatedGrowthArguments)
 Check ($actual[-2] -ceq '--mobile-combat-jiaye-timing' -and $actual[-1] -ceq 'true' -and ($actual|Where-Object {$_ -eq '--mobile-combat-jiaye-timing'}).Count -eq 1 -and -not($actual -contains '--mobile-combat-wenshu')) 'Server emits JiayeTiming once alongside required Second'
 $MobileCombatWenshu=$true;$actual=@(Get-RepeatedGrowthArguments);Check (($actual|Where-Object {$_ -eq '--mobile-combat-jiaye-timing'}).Count -eq 1 -and ($actual|Where-Object {$_ -eq '--mobile-combat-wenshu'}).Count -eq 1) 'both capabilities remain distinct'
 $MobileCombatJiayeTiming=$false;$actual=@(Get-RepeatedGrowthArguments);Check (-not($actual -contains '--mobile-combat-jiaye-timing') -and $actual -contains '--mobile-combat-wenshu') 'JiayeTiming false preserves old Wenshu launch'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileCombatJiayeTiming":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "mobile rejects $bad"
  Set-Content $ConfigPath ('{"MobileCombatJiayeTiming":'+$bad+'}');$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "ordinary rejects $bad"
 }
 foreach($enabled in @($false,$true)){
  $saved=('{"MobileCombatJiayeTiming":'+$enabled.ToString().ToLowerInvariant()+'}')|ConvertFrom-Json;Invoke-Expression $read.Extent.Text
  Check ($MobileCombatJiayeTiming -is [bool] -and $MobileCombatJiayeTiming -eq $enabled) "actual mobile JSON accepts $enabled"
  @{Maps='maps.pak';MobileCombatJiayeTiming=$enabled;MobileCombatWenshu=$false}|ConvertTo-Json|Set-Content $ConfigPath;$Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileCombatJiayeTiming -is [bool] -and $saved.MobileCombatJiayeTiming -eq $enabled -and $saved.MobileCombatWenshu -ceq $false) "ordinary import save preserves independent bool $enabled"
 }
 & {param([switch]$MobileCombatJiayeTiming) $saved='{"MobileCombatJiayeTiming":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileCombatJiayeTiming) 'explicit false overrides saved true'} -MobileCombatJiayeTiming:$false
 & {param([switch]$MobileCombatJiayeTiming) $saved='{"MobileCombatJiayeTiming":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileCombatJiayeTiming) 'explicit true overrides saved false'} -MobileCombatJiayeTiming
 Check ($mobile.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $mobile.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'both process arrays consume validated arguments'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-combat-jiaye-timing')) 'ordinary config persistence does not activate feature'
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $mobilePath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-MobileRepeatedLocal.ps1')
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $ordinaryPath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-BusinessLocal.ps1')
 Write-Output "FINALPASS $checks JiayeTiming launcher checks; no game or SDK launched"
} finally {Remove-Item -LiteralPath $work -Recurse -Force}
