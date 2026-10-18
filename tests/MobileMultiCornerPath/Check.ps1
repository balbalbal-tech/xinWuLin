param([string]$SourceRoot=(Split-Path (Split-Path $PSScriptRoot -Parent) -Parent))
$ErrorActionPreference='Stop';$checks=0
function Check([bool]$ok,[string]$label){if(-not $ok){throw $label};$script:checks++;Write-Output "PASS $label"}
function Parse([string]$path){$tokens=$null;$errors=$null;$ast=[System.Management.Automation.Language.Parser]::ParseFile($path,[ref]$tokens,[ref]$errors);if($errors.Count){throw($errors|Out-String)};return $ast}
$mobile=Parse (Join-Path $SourceRoot 'scripts/Start-MobileRepeatedLocal.ps1');$ordinary=Parse (Join-Path $SourceRoot 'scripts/Start-BusinessLocal.ps1')
foreach($spec in @(@($mobile,'Get-RepeatedPathArguments'),@($ordinary,'Import-LocalConfig'),@($ordinary,'Save-LocalConfig'))){$name=$spec[1];$fn=$spec[0].Find({param($n)$n -is [System.Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name},$true);if(-not $fn){throw "missing actual function $name"};.([scriptblock]::Create($fn.Extent.Text))}
$read=$mobile.FindAll({param($n)$n -is [System.Management.Automation.Language.IfStatementAst]},$true)|Where-Object {$_.Extent.Text.StartsWith('if (-not $PairedCombatPreset -and (Test-Path -LiteralPath $ConfigPath))')}|Select-Object -First 1
Check ($null -ne $read) 'actual strict optional JSON reader found'
$MobileMultiCornerPath=$false;$MobileMap=25;$OrdinaryCreature=$false;$CrossMap=$false;$TwoPlayer=$false;$TwoPlayerCrossMap=$false;$EquipmentPreview=$false;$EquipmentCrossMap=$false;$PairedCombatPreset=$false
Check (@(Get-RepeatedPathArguments).Count -eq 0) 'defaultoff adds no capability'
$MobileMultiCornerPath=$true
foreach($Target in @('Server','Client')){Check ((@(Get-RepeatedPathArguments)-join '|') -ceq '--mobile-multicorner-path|true') "actual $Target exact paired flag"}
foreach($name in @('OrdinaryCreature','CrossMap','TwoPlayer','TwoPlayerCrossMap','EquipmentPreview','EquipmentCrossMap','PairedCombatPreset')){Set-Variable $name $true;$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$_.Exception.Message.Contains('isolated single-player repeated map25')};Check $caught "reject $name";Set-Variable $name $false}
$MobileMap=8;$caught=$false;try{$null=Get-RepeatedPathArguments}catch{$caught=$_.Exception.Message.Contains('isolated single-player repeated map25')};Check $caught 'map8 rejected';$MobileMap=25
$work=Join-Path ([IO.Path]::GetTempPath()) ('multicorner-launcher-'+[Guid]::NewGuid().ToString('N'));$null=New-Item -ItemType Directory $work;$ConfigPath=Join-Path $work 'config.json';$Root=$work;Set-Content $ConfigPath '{}'
try {
 foreach($bad in @('"false"','1','null','[]','{}')){
  $saved=('{"MobileMultiCornerPath":'+$bad+'}')|ConvertFrom-Json;$caught=$false;try{Invoke-Expression $read.Extent.Text}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "mobile rejects $bad"
  Set-Content $ConfigPath ('{"MobileMultiCornerPath":'+$bad+'}');$Config=@{};$caught=$false;try{Import-LocalConfig}catch{$caught=$_.Exception.Message.Contains('must be a JSON boolean')};Check $caught "ordinary persistence rejects $bad"
 }
 foreach($enabled in @($false,$true)){
  $saved=('{"MobileMultiCornerPath":'+$enabled.ToString().ToLowerInvariant()+'}')|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check ($MobileMultiCornerPath -is [bool] -and $MobileMultiCornerPath -eq $enabled) "actual strict JSON $enabled"
  @{MobileMultiCornerPath=$enabled}|ConvertTo-Json|Set-Content $ConfigPath;$Config=@{};Import-LocalConfig;Save-LocalConfig;$saved=Get-Content $ConfigPath -Raw|ConvertFrom-Json;Check ($saved.MobileMultiCornerPath -is [bool] -and $saved.MobileMultiCornerPath -eq $enabled) "ordinary roundtrip $enabled"
 }
 $PairedCombatPreset=$true;$MobileMultiCornerPath=$false;$saved='{"MobileMultiCornerPath":true}'|ConvertFrom-Json;Invoke-Expression $read.Extent.Text;Check (-not $MobileMultiCornerPath) 'old fixed presets ignore optional shared JSON'
 Check ($mobile.Extent.Text.Contains('$GrowthArguments = @(Get-RepeatedGrowthArguments) + $PathArguments') -and $mobile.Extent.Text.Contains('$HostArguments += $GrowthArguments') -and $mobile.Extent.Text.Contains('$ClientArguments += $GrowthArguments')) 'both real process arrays receive same validated path arguments'
 Check ($mobile.Extent.Text.Contains("`$SaveFolder = 'runtime/saves-mobile-multicorner-path-v1'")) 'new mode selects separate save without editing old JSON'
 Check ($mobile.Extent.Text.Contains('-Target Client -MobileMultiCornerPath. Both processes require the flag.')) 'explicit server guidance cannot send user to unflagged old client'
 Check (-not $ordinary.Extent.Text.Contains('--mobile-multicorner-path')) 'ordinary launcher preserves boolean only and never enables movement'
 Write-Output "PASS $checks actual PowerShell parameter checks; no SDK or game process"
} finally {Remove-Item -LiteralPath $work -Recurse -Force}
