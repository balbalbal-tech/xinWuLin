param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop'; $checks=0
function Check([bool]$ok,[string]$label){if(-not $ok){throw $label};$script:checks++;Write-Output "PASS $label"}
function Parse([string]$path){$tokens=$null;$errors=$null;$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);if($errors.Count){throw ($errors|Out-String)};return $ast}
$mobilePath=Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1';$ordinaryPath=Join-Path $SourceRoot 'scripts/Start-BusinessLocal.ps1'
$mobile=Parse $mobilePath;$ordinary=Parse $ordinaryPath
foreach($spec in @(@($mobile,'Get-RepeatedGrowthArguments'),@($ordinary,'Import-LocalConfig'),@($ordinary,'Save-LocalConfig'))){$name=$spec[1];$fn=$spec[0].Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true);if(-not $fn){throw "missing actual function $name"};. ([scriptblock]::Create($fn.Extent.Text))}
# No launcher, game, native library or SDK is started. Execute the exact function bodies.
function Require-BusinessPath([string]$Value,[string]$Kind='Leaf'){if(-not(Test-Path -LiteralPath $Value -PathType $Kind)){throw "required path missing: $Value"};return (Resolve-Path -LiteralPath $Value).Path}
$read=$mobile.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)|Where-Object {$_.Extent.Text.StartsWith('if (Test-Path') -and $_.Extent.Text.Contains('Set-Variable -Name $key')}|Select-Object -First 1
Check ($null -ne $read) 'actual strict JSON reader found'
$work=Join-Path ([IO.Path]::GetTempPath()) ('hp-launcher-'+[Guid]::NewGuid().ToString('N'));$null=New-Item -ItemType Directory $work
$Root=$work;$ConfigPath=Join-Path $work 'config.json';Set-Content $ConfigPath '{}'
try {
 foreach($p in $mobile.ParamBlock.Parameters){$name=$p.Name.VariablePath.UserPath;if($name.StartsWith('Mobile') -and $name -ne 'MobileMap'){Set-Variable $name $false}}
 $Target='Client';$EquipmentCrossMap=$false;$BoundedPortalLifetime=$false
 Check (@(Get-RepeatedGrowthArguments).Count -eq 0) 'default HP false emits no flag and requires no source directories'
 $MobileHpMedicineShortcut=$true
 $caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message -eq 'MobileHpMedicineShortcut requires MobileCombatHpMedicine=true and MobileMedicineShortcut=true.'};Check $caught 'HP shortcut true requires both explicit prerequisites before paths'
 $MobileCombatHpMedicine=$true
 $caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileMedicineShortcut=true')};Check $caught 'HP medicine alone cannot enable shortcut'
 $MobileCombatHpMedicine=$false;$MobileMedicineShortcut=$true
 $caught=$false;try{$null=Get-RepeatedGrowthArguments}catch{$caught=$_.Exception.Message.Contains('MobileCombatHpMedicine=true')};Check $caught 'MP shortcut alone cannot enable HP shortcut'
 $MobileCombatHpMedicine=$true
 $MobileCombatMedicine=$true;$MobileCombatPractice=$true;$MobileManualLevelUp=$true;$MobileStarter261=$true;$EquipmentCrossMap=$true
 $actual=@(Get-RepeatedGrowthArguments)
 Check (($actual -join '|') -ceq '--mobile-manual-level-up|true|--mobile-starter-261|true|--mobile-combat-practice|true|--mobile-combat-medicine|true|--mobile-combat-hp-medicine|true|--mobile-medicine-shortcut|true|--mobile-hp-medicine-shortcut|true') 'Client exact HP and MP flag pairs preserve prerequisites'
 foreach($relative in @('server-business/ModernLua/data/mobile-growth/growth','server-business/ModernLua/data/mobile-growth/experience','server-business/Online/StarterStory/Resources')){$null=New-Item -ItemType Directory -Path (Join-Path $Root $relative) -Force}
 $Target='Server';$BoundedPortalLifetime=$true;$actual=@(Get-RepeatedGrowthArguments)
 Check ($actual[-4] -ceq '--mobile-medicine-shortcut' -and $actual[-3] -ceq 'true' -and $actual[-2] -ceq '--mobile-hp-medicine-shortcut' -and $actual[-1] -ceq 'true') 'Server actual function emits MP and HP pairs once'
 Check (($actual|Where-Object {$_ -eq '--mobile-hp-medicine-shortcut'}).Count -eq 1 -and $actual.Count -eq 20) 'Server preserves exact source-root and prerequisite argument count'
 $MobileHpMedicineShortcut=$false;$actual=@(Get-RepeatedGrowthArguments)
 Check (-not($actual -contains '--mobile-hp-medicine-shortcut') -and $actual -contains '--mobile-combat-medicine') 'HP false leaves existing MP launch intact'
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileHpMedicineShortcut":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "mobile HP JSON rejects $bad"
  Set-Content $ConfigPath ('{"MobileHpMedicineShortcut":'+$bad+'}');$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "ordinary HP JSON rejects $bad"
 }
 foreach($enabled in @($false,$true)){
  $saved=('{"MobileHpMedicineShortcut":'+$enabled.ToString().ToLowerInvariant()+'}')|ConvertFrom-Json;Invoke-Expression $read.Extent.Text
  Check ($MobileHpMedicineShortcut -is [bool] -and $MobileHpMedicineShortcut -eq $enabled) "actual mobile JSON accepts boolean $enabled"
  @{Maps='maps.pak';MobileHpMedicineShortcut=$enabled}|ConvertTo-Json|Set-Content $ConfigPath;$Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json
  Check ($saved.MobileHpMedicineShortcut -is [bool] -and $saved.MobileHpMedicineShortcut -eq $enabled) "ordinary actual import/save preserves HP boolean $enabled"
 }
 & {param([switch]$MobileHpMedicineShortcut) $saved='{"MobileHpMedicineShortcut":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileHpMedicineShortcut) 'explicit HP switch false overrides saved JSON true'} -MobileHpMedicineShortcut:$false
 & {param([switch]$MobileHpMedicineShortcut) $saved='{"MobileHpMedicineShortcut":false}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ([bool]$MobileHpMedicineShortcut) 'explicit HP switch true overrides saved JSON false'} -MobileHpMedicineShortcut
 Check ($mobile.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $mobile.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'both actual launcher process argument arrays consume validated flags'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-hp-medicine-shortcut')) 'ordinary launcher preserves configuration without activating HP'
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $mobilePath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-MobileRepeatedLocal.ps1')
 Write-Output ('SOURCE_SHA256 '+(Get-FileHash $ordinaryPath -Algorithm SHA256).Hash.ToLowerInvariant()+' scripts/Start-BusinessLocal.ps1')
 Write-Output "FINALPASS $checks HP shortcut launcher checks; no game or SDK launched"
} finally {Remove-Item -LiteralPath $work -Recurse -Force}
